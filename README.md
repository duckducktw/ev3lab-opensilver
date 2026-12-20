# EV3 Lab in the browser — OpenSilver / WebAssembly port

Unofficial port of **LEGO MINDSTORMS EV3 Lab** (the National Instruments "X3" Silverlight application)
to run in a modern browser.

The Silverlight XAP assemblies were decompiled with ILSpy, re-targeted to
[OpenSilver](https://opensilver.net) 3.4.2 / .NET 10, and are hosted by a Blazor WebAssembly app.

## Status

Working in headless Chromium:

- Lobby screen → **New programming project** → studio shell
- Block diagram editor: `Program` tab, toolbar, Start Block on the canvas, 6-category block palette,
  EV3 hardware page (Available Bricks / Port View / Brick Info)
- Program tabs (`+`), project properties view

Work in progress (see `ev3lab-host/TASK_AGY2.md` / `AGY_REPORT*.md`):

- block pictograms in the palette (image URIs currently 404)
- drag & drop blocks from the palette onto the canvas / wiring
- keyboard shortcuts (Silverlight `Key` enum values vs OpenSilver)
- localized strings (the `NationalInstruments.X3.Localization` resx values are empty in this dump)
- compile / download to a brick

## Layout

```
ev3lab-re/
  decompiled/        91 csproj — the decompiled + ported app source (~7,300 .cs, ~700 .xaml)
  tools/             helper scripts used while decompiling/converting
  FINDINGS.md        original reverse-engineering notes
ev3lab-host/
  Ev3LabHost/            shared host library
  Ev3LabHost.Browser/    Blazor WebAssembly host (wwwroot/ev3res.zip is unpacked into the WASM FS)
  STATUS.md              running progress notes (zh-TW)
  AGY_REPORT*.md         agent work reports
  TASK_AGY*.md           task briefs
```

## Build & run

Requires the .NET 10 SDK.

```bash
cd ev3lab-host
dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o ../out
python3 -m http.server 5199 --bind 127.0.0.1 --directory ../out/wwwroot
# open http://127.0.0.1:5199/  (append ?pw=N to bust the cache)
```

On startup the host's `Pages/Index.cs` extracts `wwwroot/ev3res.zip` into the WASM in-memory
filesystem at `/LEGO/MINDSTORMS EV3` and creates `Silverlight/Languages/en-US`.

## How the port works (short)

- **XAML** — `decompiled/Directory.Build.props` includes every `*.xaml` as `<Page>`, so OpenSilver's
  XAML compiler generates the factory classes. Code-behind files were turned `partial` with their
  `x:Name` fields restored.
- **Resource dictionaries** — `NationalInstruments.Core/.../ResourceHelpers.cs::LoadDictionary`
  resolves `asm;component/path.xaml` to the generated OpenSilver XAML factory instead of Silverlight's
  resource stream.
- **WASM shims** — no threads (MenuManager early-returns), no sockets
  (`SocketClientBase.IssueRequest`), `ConfigTokens` browser defaults (e.g. `CrashReportPath=""`),
  MEF catalog built from `AppDomain.CurrentDomain.GetAssemblies()`.
- **OpenSilver vs Silverlight behaviour gaps** were patched minimally (logical-child handling in
  Divelements.SandDock, `Loaded` ordering, `RoutedUIEventArgs` ctor, `KeyGesture` enum values, …);
  the details are listed in `ev3lab-host/STATUS.md` and `AGY_REPORT.md`.

## Legal

Unofficial, unaffiliated interoperability/research project. LEGO, MINDSTORMS and EV3 are trademarks
of the LEGO Group; EV3 Lab is © National Instruments / LEGO Education. This repository contains
decompiled code and assets derived from the original application and is published for study and
preservation purposes only.
