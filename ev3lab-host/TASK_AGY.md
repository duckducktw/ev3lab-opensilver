# Task: Get the EV3 Lab editor working in the browser

You are taking over an in-progress port. Read this whole file before doing anything.

## What this project is

We decompiled the LEGO MINDSTORMS EV3 Lab (National Instruments "X3" / LabVIEW-ish) Silverlight app
into C# and are compiling it with OpenSilver 3.4.2 (net10.0) into a Blazor WASM host, so it runs
in a browser.

- **Decompiled app source (edit here):** `/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/`
  (100+ csproj, **no git repo** — be careful, keep edits minimal and prefixed with a comment when non-obvious)
- **WASM host:** `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/Ev3LabHost.Browser.csproj`
  (Blazor WASM host, `Pages/Index.cs` extracts `wwwroot/ev3res.zip` into MEMFS at `/LEGO/MINDSTORMS EV3`
  and creates `Silverlight/Languages/en-US` dir; then `Runner.RunApplicationAsync<NationalInstruments.X3.TestApp.App>()`)
- Progress notes: `/home/user/Data/Dev/LEGO/ev3lab-host/STATUS.md`
- Resource zip: `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/wwwroot/ev3res.zip`
  (extracted from `ev3lab-re/x/app/EV3EDU1DIR` Resources+Silverlight minus Firmware)

## Build / run / test loop

```bash
# publish (takes ~2-4 min; keep the machine otherwise idle, RAM is tight ~14 GB total)
cd /home/user/Data/Dev/LEGO/ev3lab-host
export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH
dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o /tmp/ev3pub 2>&1 | grep -E 'error|-> /tmp/ev3pub' | tail -3
```

Static file server (there is already one on port 5199 that belongs to the parent agent — DON'T kill it,
start your own on another port):

```bash
sed 's/5199/5210/' /tmp/nosrv.py > /tmp/nosrv_agy.py
python3 /tmp/nosrv_agy.py &   # serves /tmp/ev3pub/wwwroot with Cache-Control: no-store on 127.0.0.1:5210
```

Test with Playwright (python + chromium headless is installed; `import playwright`, `from playwright.sync_api import sync_playwright`):

```python
page.goto("http://localhost:5210/?pw=1")   # bump pw each run
# WASM startup is slow: wait ~30-40 s until the lobby text appears
page.wait_for_selector(...)  # or loop until body text / screenshot changes
page.screenshot(path="/tmp/shot.png")
```

Notes for testing:
- OpenSilver renders real DOM. Clickable text: `page.get_by_text("New programming project").click()` may work;
  otherwise click by coordinates from a screenshot.
- Unhandled exceptions are shown as a `<pre>` text block (`UNHANDLED: ...` with stack) — visible in `page.inner_text('body')`.
- Dialog message text lives in a TextBox; sometimes NOT in innerText. Read it with:
  `page.evaluate("Array.from(document.querySelectorAll('input,textarea')).map(e=>e.value).join('\\n')")`
- After clicking "New programming project" the app creates `Program.ev3p` and opens the studio shell
  (Project tab, panels "1"/"2", Program.ev3p row) — that part works.

## Current failure (where we stopped)

After clicking **New programming project**, the workspace shows the studio shell, then an error dialog
appears whose text (shown by our debug instrumentation) is:

```
MD: || EditComplete EX: System.ComponentModel.Composition.CompositionException: ... 
TypeInitialization_Type, NationalInstruments.LabVIEW.VISourceModel.VINameMappingProvider
ReflectionModel_PartConstructorThrewException, NationalInstruments.LabVIEW.VISourceModel.VINameMappingProvider
ImportEngine_PartCannotActivate ...
```

i.e. MEF composition fails to activate `NationalInstruments.LabVIEW.VISourceModel.VINameMappingProvider`
because its **static type initializer threw** (or its ctor threw). This happens during
`SourceFileReference.BeginGetSourceFile` → `SourceFile.Load` → ... → probably a static ctor doing
file/reflection/assembly lookups that don't work on WASM.

**Task: find the real inner exception and fix it; then keep going** — fix every subsequent
exception the same way until the EV3 program editor (block diagram canvas / palette / project tree)
actually shows up in the browser and you can interact with it (e.g. the Program tab shows the editor,
not a blank panel).

## How to see exceptions (debug instrumentation already in place — DO NOT REMOVE)

1. `NationalInstruments.X3.Base/.../MessageDialog.cs::ShowErrorInternal`:
   - if `message != null` it shows `"MD:" + message`
   - if `message` is empty it shows `"EMPTYMSG CALLERS: <3-5 NationalInstruments caller frames> || <full stack>"`
2. `NationalInstruments.X3.TestApp/.../Page.cs::ShowErrorDialog` appends `NIMessageBox.LastMessage`
   for `GenericError` (`NIMessageBox.Show()` discards the message text otherwise — that's why dialogs used to be blank).
3. `NationalInstruments.SourceModel/.../DocumentExtensions.cs::EditComplete`: on `sourceFile == null`
   calls `NIMessageBox.Show("EditComplete EX: " + e.GetType().FullName + ": " + e.Message + "\n" + e.StackTrace + INNER...)`
   ⇒ the full exception (with inner) shows in that dialog.
4. `NationalInstruments.X3.TestApp/.../App.cs`: `Application_UnhandledException` sets `RootVisual` to a
   `TextBlock` with `DumpException(e)` (recursive over `CompositionException.Errors`, `InnerException`, StackTrace).
5. `NationalInstruments.X3.Model/.../BlockCollectionModelCore.cs::OnImportsSatisfied` has a try/catch wrapper
   that rethrows with prefix.

CompositionException hides the inner error — you can also look at the underlying cause by catching
inside the type initializer or by adding try/catch + rethrow with details at the suspect static ctor.

Hints about the environment (already learned, don't rediscover):
- **Empty resx strings**: `NationalInstruments.X3.Localization/*.resx` values are empty (the real English strings came
  from a language pack DLL we don't have). So any dialog text from resources looks blank — that's expected, not a bug.
- **WASM constraints**: no threads (`new Thread` must be skipped), no sockets (`SocketClientBase.IssueRequest`
  returns early), `ConfigTokens` browsers defaults: `CrashReportPath=""`, `SocketServerPort/WebServerPort="0"`,
  `RootDirectoryAbsolutePath="/LEGO/MINDSTORMS EV3"`, `DefaultBrickType="EV3"`.
- **KeyGesture enum**: OpenSilver's `KeyGesture` validates `Enum.IsDefined(Key)`; several decompiled
  `(Key)N` literals from Silverlight were mapped to valid keys already (14/15/16/17/10/11 → Left/Up/Right/Down/PageUp/PageDown,
  63 → Key.F). If you hit another `InvalidEnumArgumentException ... KeyGesture`, scan for invalid `(Key)N` literals
  and map them similarly.
- **OpenSilver differences already worked around**:
  - ItemsControl items are logical children ⇒ `Divelements.SandDock` `DockSitePanel`/`SplitContainer` need
    `Divelements.SandDock/OpenSilverCompat.cs::AddChild` (detach logical parent via reflection before adding).
  - `Loaded` fires synchronously during attach, before StudioWindow ctor sets `DocumentManager.ActiveAde`
    ⇒ `GraphProgrammingWindow_Loaded` defers via Dispatcher if `ActiveAde == null`.
  - Several `DatalggingTabControl_SelectionChanged` style handlers use index `[3]` of Items during
    XAML load → guarded with `.Count > 3` (`PaletteEquivalent.cs`).
- **Trimming is ON** (`PublishTrimmed=true` in host csproj). Reflection on protected/internal members may be
  stripped; prefer direct calls / public APIs. If needed, change the csproj only as a last resort and say so.

## Rules

- Only edit source under `/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/` (plus, only if truly required,
  the host project `/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/`).
- Keep the debug instrumentation in place.
- Don't touch the parent agent's server on port 5199 (use your own port 5210 for your copies).
- Don't run other heavy things concurrently; publish is memory hungry.
- Iterate: change → publish → serve/reload → screenshot (+ read dialog text) → next error.
- If a fix requires choosing an arbitrary key/value mapping, pick a sensible one and note it in a comment.
- Work until the EV3 program editor actually appears (block diagram view for Program) and no error dialog blocks it.
  If you hit a hard wall, stop and write a precise report of what is left (which exception, which file/line, what you tried).

## Report when done (or stuck)

Write your final report to `/home/user/Data/Dev/LEGO/ev3lab-host/AGY_REPORT.md` and also print it at the end:
1. Root cause of the VINameMappingProvider CompositionException (+ how fixed, files changed)
2. Every subsequent issue fixed (one line each, with file)
3. Final verification: the exact command(s) you ran, screenshot path, what the screen shows
4. What still doesn't work / next steps
