# Task AGY-2: Make the browser EV3 Lab functionally match the Windows app

Follow-up to `TASK_AGY.md` / `AGY_REPORT.md` (editor now renders: Start Block, palette tabs, hardware page).
Read `/home/user/Data/Dev/LEGO/ev3lab-host/AGY_REPORT.md` §4 and `STATUS.md` for the known gap list.

## Goal (one sentence)

Keep going until the browser version behaves like the Windows EV3 Lab for *the whole authoring workflow*:
create/open/save a project, drag blocks from the palette onto the canvas, wire them, edit block parameters,
select/move/delete/copy/paste/undo/redo, switch between programs, project explorer tree, project properties,
and — if at all possible — compile a program ("Download" / "Run") without crashing.

It must not be "looks right" only: each checklist item below must be exercised by an automated
headless-Chromium test with a screenshot + assertion, and the result recorded.

## Environment (same as before)

- Source: `/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/` (edit here)
- Host: `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/` (only touch if necessary, e.g. to serve `Resources/` over HTTP or add wwwroot files — allowed and likely needed for the icon 404 fix)
- Build: `cd /home/user/Data/Dev/LEGO/ev3lab-host && export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH && dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o /tmp/ev3pub -m:2`
- No-store server script exists: `/tmp/nosrv_agy.py` (port 5210, serves `/tmp/ev3pub/wwwroot`). It is **not running** right now — start it in background for your tests: `python3 /tmp/nosrv_agy.py &`
- Headless verification template exists: `/tmp/verify_ev3_final.py` (Playwright + /usr/bin/google-chrome). Extend / copy it.
- Lobby button "New programming project" → studio shell → Program document.
- RAM is ~14 GB and the build is hungry: keep only one chromium page at a time.

## Checklist — P1 (must fix, visible breakage)

1. **Palette / block icon images load.** Right now `Client.GetUriForFileRead(path)` returns `file:///LEGO/MINDSTORMS EV3/Resources/...` and OpenSilver turns it into a relative HTTP path → 404, block tiles show no pictogram.
   Suggested fix: host the extracted `Resources/` tree under wwwroot (Index.cs already extracts `ev3res.zip` into MEMFS `/LEGO/MINDSTORMS EV3`; you may also extract `Resources/` next to the zip or serve it), and make `GetUriForFileRead` return a URL that actually resolves (e.g. `http://<origin>/res/Resources/...` or a relative path). Any alternative (BitmapImage.SetSource from MEMFS bytes, service worker, ...) is fine — just verify zero 404s for block icons and that images visibly render in the tiles and on the canvas.
2. **Drag a block from the palette onto the canvas.** Must work: dragging (pointer press/move/release) a palette block over the diagram creates the block node, it appears on the canvas, and its parameters are editable; the block can be chained after the Start Block (sequence plug connection) and/or wired (data wires).
3. **Wire two blocks** (data wire drag from an output plug to an input plug). Verify the wire is drawn.
4. **Select / move / delete** blocks (click-select, drag-move, Delete key, context menus if any).
5. **Undo / redo, copy / paste, cut** via toolbar buttons and keyboard shortcuts.
6. **Keyboard shortcuts map correctly** — convert remaining Silverlight numeric `KeyGesture((Key)N, ...)` (incl. Ctrl+Z/S/C/V/X/Y/A, F-keys, Delete, etc.) to named OpenSilver `Key.*` values. Find them by scanning for `KeyGesture` in the decompiled tree and checking against the `System.Windows.Input.Key` enum in OpenSilver 3.4.2.
7. **Save / open project** — "Save" must not throw; project file(s) should persist in MEMFS and be reloadable within the session (and ideally offer a download via browser). "Open project" list / "New programming project" / project rename should work.
8. **Program management** — `+` adds a program, tab switching, closing, renaming (`Program 2`), project properties view.
9. **Project Explorer tree** — shows the project items (Programs, Images, Sounds, ...) and its context/ribbon actions don't throw.
10. **Localized UI strings** — `NationalInstruments.X3.Localization` resx values are empty so dialogs/menus are blank. Try to recover the real English strings (look in `ev3lab-re/x/` — `cab_edu`, `app`, `xap` for a language pack / satellite resources; `strings` on DLLs, `tbl_*.csv`, `*.msi` etc.). If genuinely unavailable, **synthesize human-readable English labels from the resource key names** (e.g. `DocumentLoadError` → "Document load error") by filling the .resx values (a small script is fine), and verify menus/dialog titles are readable. Do not leave blank strings.

## Checklist — P2 (Windows parity features, best effort, in this order)

11. **Compile ("Download" button)** — pressing Download / Download & Run should run the in-browser compiler (EV3 VM compiler is pure .NET) and produce a `.rxe` (no exception dialog). Test that clicking Download with a valid 1-2 block program does not throw; report what it outputs. Brick transport over USB/BT is NOT expected to work headless — if nothing reasonable can be done for the transport, show a clear message instead of an exception.
12. **Brick / Hardware page**: "Available Bricks" list may be empty (no desktop server). Verify Port View / Brick Info tabs, Download buttons, the panel's own backend don't throw.
13. **Other editors** — Sound Editor, Image Editor (opening the corresponding node), Content Editor/Help button, "Data" / data logging experiment views: open them and ensure no exceptions.
14. **Zoom/pan, snapping, auto-wire cleanup, comment tool**, ribbon tab switching (Project/Edit/Palette/...), toolbar buttons — click each major one and assert no error dialog.
15. **Lobby** — "Open project" flow, recent projects / templates (may be empty because there is no desktop server; at least the dialog must open cleanly).

## Method

- After every code change: publish → (server already running) → reload with a fresh `?pw=N` → run your Playwright script → look at screenshots (`page.screenshot`) + read page text + dialog text (`Array.from(document.querySelectorAll('input,textarea')).map(e=>e.value).join('\n')`) + collect console errors + collect failed network requests (`page.on('response')` 404s).
- Keep the debug instrumentation from the previous round (MessageDialog "MD:"/"EMPTYMSG CALLERS" prefixes, NIMessageBox.LastMessage, EditComplete exception dump, App.cs "UNHANDLED:" overlay) in place.
- Probe with `get_by_text(...)` first; if OpenSilver's DOM doesn't expose the element, click by screenshot coordinates.
- Do NOT stop after the first few fixes: keep looping through the checklist, updating it, until P1 is all green and P2 has been attempted.
- Keep a running record: `/home/user/Data/Dev/LEGO/ev3lab-host/PARITY_CHECKLIST.md` — a table `item | status (PASS/FAIL/PARTIAL) | evidence (test script + screenshot path) | notes`. Update it as you verify.
- When done (or if you hit a hard blocker like missing hardware API), write `/home/user/Data/Dev/LEGO/ev3lab-host/AGY_REPORT2.md` describing:
  - every item: PASS/FAIL + how verified
  - root causes fixed (file + one line each)
  - what's genuinely impossible in a browser vs just not done yet.

## Rules

- Only edit `/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/` (+ `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/` when the fix requires it, e.g. serving Resources over HTTP).
- Don't remove existing debug instrumentation; don't revert previous fixes.
- Keep the app working at every step (don't trade a fixed item for a regression elsewhere) — re-run the P1 checks after big changes.
