# Task AGY-3: Finish the EV3 Lab browser port — close every remaining gap

Follow-up to `TASK_AGY2.md` / `AGY_REPORT2.md`. Read `PARITY_CHECKLIST.md`, `AGY_REPORT2.md` (especially the
last section "Browser Limitations vs Not Done Yet") and `STATUS.md` before touching anything.

## Goal (one sentence)

Nothing "feasible in a browser" is left undone: the Sound Editor and Image Editor plugins actually run in the
WASM host (#13 → PASS), saved `.ev3` projects and compiled `.rbf` files can be downloaded to / uploaded from
the user's disk, the app has an on-screen File/Edit/Tools menu bar, projects survive a page reload, and the
brick-connection story is either implemented (WebHID/WebBluetooth, best effort) or documented as impossible
with a clean user-facing message instead of an exception.

## Environment (same as round 2, plus what changed)

- Source to edit: `/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/`
- Host to edit when needed: `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/`
- Plugin DLLs (Silverlight, NOT yet decompiled):
  `/home/user/Data/Dev/LEGO/ev3lab-re/x/app/EV3EDU1DIR/Silverlight/Tools/`
  → `NationalInstruments.X3.Plugins.Common.dll`, `NationalInstruments.X3.Plugins.SoundEditor.dll`,
  `NationalInstruments.X3.Plugins.ImageEditor.dll`
- Decompile: `DOTNET_ROOT=~/.dotnet DOTNET_ROLL_FORWARD=LatestMajor ~/.dotnet/tools/ilspycmd -p -o decompiled/<AsmName> <dll>`
  (decompile `Common` first; the other two reference it). Keep the untouched ilspy output in `/tmp/origcs/<Asm>/` as before.
- Build + publish:
  `cd /home/user/Data/Dev/LEGO/ev3lab-host && export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH && dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o /tmp/ev3pub -m:2`
- Server: `python3 /tmp/nosrv_agy.py &` → `http://127.0.0.1:5210/` (no-store, serves `/tmp/ev3pub/wwwroot`).
  It may already be running (`ss -ltnp | grep 5210`). If `/tmp/nosrv_agy.py` or `/tmp/verify_all_parity.py`
  are missing (a reboot clears `/tmp`), recreate them: no-store handler + `ThreadingHTTPServer(('127.0.0.1', 5210))`.
- Verification harness: `/tmp/verify_all_parity.py` (Playwright + `/usr/bin/google-chrome`, headless).
  **Run it FIRST as the baseline** (all 15 previous items must be green before you change anything), and
  again after every batch. Copy/extend it for the new checks (`/tmp/verify_round3.py`).
- Machine is shared and RAM is tight right now (another long job is running on this box): keep only one
  chromium page at a time, keep `-m:2`, and if `dotnet publish` stalls, check `free -g` before suspecting code.
- Git: repo root is `/home/user/Data/Dev/LEGO`, baseline commit is the one that adds this file.
  **Do not commit, do not push** — the parent reviews and commits.

## Items

### A (P0) Sound Editor & Image Editor — finish #13

How the desktop app opens them (already in the decompiled tree): `MenuRibbonProvider.OnOpenSoundEditor` /
`OnOpenImageEditor` create a `ToolChildWindow` + `PluginWrapperControl("SoundEditor" | "ImageEditor")`, which
calls `PluginManager.CreateInstancedPluginAsync(uniqueID, …)`. The plugins are MEF-exported types living in
the `Tools/*.dll` assemblies — they are not referenced or compiled into the host today.

1. Decompile the 3 DLLs, convert the csproj with `tools/convert.py`, add the `ProjectReference`s, and make
   sure the plugin manager's catalog (browser: `AppDomain.CurrentDomain.GetAssemblies()`) finds the exported
   plugin types.
2. Fix the OpenSilver compat issues the same way as the main tree (partial/x:Name, `KeyGesture` numeric keys,
   `new Thread`, isolated storage, `BitmapImage`/`file://` URIs → HTTP, etc.).
3. There is no native `Tools` menu in the browser → add in-app triggers (ribbon/toolbar buttons, or the menu
   bar from item C) that invoke the existing `MenuRibbonProvider.OpenSoundEditor` / `OpenImageEditor` commands.
4. Verify: open Sound Editor → window opens, editor UI renders (sample list / waveform / transport controls),
   no exception dialog; open Image Editor → window opens, editor UI renders, can pick an image from MEMFS
   resources. Screenshot both, 0 page errors, 0 404s.
5. If a specific sub-feature is genuinely blocked by a browser API (e.g. live microphone capture), say exactly
   which one, still open the editor with a clear message, and record it as the only remaining PARTIAL sub-item.

### B (P0) Browser download / upload bridge (`.ev3` + `.rbf`)

- Save dialog (and/or after a successful save): a **"Download to computer"** action that pushes the saved
  `.ev3` bytes to the browser as a file download (JS interop: Blob + `<a download>` or `showSaveFilePicker`).
- Lobby / Open dialog: **"Open from computer"** → JS file input → read bytes → write into
  `/LEGO/Projects/<name>.ev3` in MEMFS → open it normally.
- After "Download" compiles: offer the compiled `.rbf`/`.rxe` files as a browser download too (single file or zip).
- Verify with Playwright: `page.expect_download()` → assert non-zero size and a valid `.ev3` (zip, starts `PK`)
  and `.rbf` header; upload via `set_input_files` on the file input → assert the project opens with its blocks.
- Keep the injected JS minimal (index.html or `Index.cs`), no external libs.

### C (P0) On-screen File / Edit / Tools menu bar

- A thin menu bar at the top of the shell (plain HTML/CSS in `index.html` or an OpenSilver control):
  - **File**: New Project, Open…, Save, Save As…, Close
  - **Edit**: Undo, Redo, Cut, Copy, Paste, Delete, Select All
  - **Tools**: Sound Editor, Image Editor (+ My Block Builder / Block Import-Export if a command exists)
  - **Help**: About
- Each entry must call the **existing** command (see `X3MenuDefinition` / `MenuRibbonProvider` / `MenuManager`),
  not re-implement behaviour.
- Decide and document whether the bar is visible in the Lobby or only when a document is open.
- Verify: open each menu, click every item, assert no exception dialog; screenshot the open menus.

### D (P1) Projects survive a page reload (IndexedDB or OPFS)

- Persist `/LEGO/Projects` (and `/LEGO/Projects/Compiled`) to IndexedDB (or OPFS) on every save/compile, and
  restore it into MEMFS at startup **before** the Lobby builds the recent-projects list.
- Verify: save `Demo.ev3` → hard reload with a fresh `?pw=N` → Lobby still lists `Demo.ev3` under
  "Open a recent project" and it opens with blocks/params/wire intact.

### E (P2 stretch) Brick transport in the browser

- The desktop app talks to the brick through a native launcher SocketServer (TCP) + HID. In the browser the
  socket path is impossible; WebHID (USB) / WebBluetooth (BLE) could work in principle.
- First locate the abstraction point (`Client` / `SocketClientBase` / `IClient`) and decide whether a browser
  transport can plug in without touching the protocol layers.
- Best effort: implement a feature-detected **"Connect brick (USB)"** path (WebHID) on the Hardware page that
  degrades to a clear message when the API is unavailable (headless Chrome has no HID). Never throw.
- If it cannot be done safely this round: leave the clear message and write the exact reason in the report.
  **Do not fake success and do not claim a test you could not run.**

## Method / rules

- Baseline first: run `/tmp/verify_all_parity.py` unchanged and record the result (must be all green).
- After each batch: publish → reload with fresh `?pw=N` → run the harness → look at the screenshots → read
  dialog text → collect console errors and failed requests (`page.on('response')`).
- No regressions: the previous 15 items stay PASS; re-run the parity harness after big changes.
- Keep the existing debug instrumentation; do not revert earlier fixes.
- Update `PARITY_CHECKLIST.md`: #13 → PASS (or PARTIAL naming the exact sub-item), add rows **16–20** for
  items A–E with evidence (test script path + screenshot path).
- Write `AGY_REPORT3.md` at the end: per item PASS/PARTIAL/FAIL + how verified; root causes fixed
  (file + one line each); what is genuinely impossible in a browser and why.
- Update `STATUS.md`.
- Only edit `ev3lab-re/decompiled/` and `ev3lab-host/` (docs: `PARITY_CHECKLIST.md`, `AGY_REPORT3.md`,
  `STATUS.md`). Do not commit or push.
- Do not stop after the first few fixes: loop through A–E until A–D are green and E is resolved.
