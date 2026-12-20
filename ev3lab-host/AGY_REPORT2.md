# EV3 Lab Browser Parity Report (Round 2)

## Overview

Executed `/home/user/Data/Dev/LEGO/ev3lab-host/TASK_AGY2.md` end-to-end against the OpenSilver/WASM build of LEGO MINDSTORMS EV3 Lab (`Ev3LabHost.Browser`, published to `/tmp/ev3pub/wwwroot` and served via `/tmp/nosrv_agy.py` on `http://127.0.0.1:5210/`).

- **P1 Core Authoring Workflow (Items 1–10):** **10 / 10 PASS**
- **P2 Extended Features (Items 11–15):** **4 / 5 PASS, 1 / 5 PARTIAL (#13)**
- **Final automated end-to-end verification (`/tmp/verify_all_parity.py`):** Exit code `0`, **0 HTTP 404s**, **0 JS/WASM page errors**, **0 broken images**, **0 unhandled exceptions**.

---

## Verification Results by Checklist Item

All 15 items were verified in headless Chromium (`/usr/bin/google-chrome` via Playwright) in `/tmp/verify_all_parity.py` (plus targeted Project Properties Copy/Paste check):

| # | Priority | Feature | Status | How Verified & Evidence |
|---|----------|---------|--------|-------------------------|
| 1 | P1 | Palette / block icons (0 404s) | **PASS** | Checked all `<img>` tags (`Broken imgs: 0`) and HTTP response status (`404s: 0`); green Action, yellow Sensor, and other block pictograms render cleanly ([`/tmp/final_01_editor_icons.png`](file:///tmp/final_01_editor_icons.png)). |
| 2 | P1 | Drag block, chain, edit parameter | **PASS** | Dragged Medium Motor from palette to Start Block (chains via sequence plug); clicked `50`, typed `75` + `Enter`, asserted `HAS 75: True, HAS 50: False` ([`/tmp/final_02_chain_param.png`](file:///tmp/final_02_chain_param.png)). |
| 3 | P1 | Data wire drag between blocks | **PASS** | Placed Yellow IR Sensor (`4`) and Large Motor (`D`), dragged wire from sensor output plug to motor speed input; asserted SVG path count increased (`35 -> 37`), green wire routed cleanly, input became wired plug ([`/tmp/final_03_data_wire.png`](file:///tmp/final_03_data_wire.png)). |
| 4 | P1 | Select, drag-move, delete blocks | **PASS** | Selected Large Motor (`D`), drag-moved `+180px` (`x: 553 -> 733`, data wire dynamically re-routed), and deleted a selected block with `Delete` (`D count: 4 -> 2`) ([`/tmp/final_04a_move.png`](file:///tmp/final_04a_move.png)). |
| 5 | P1 | Undo / Redo, Copy / Paste / Cut | **PASS** | Verified `Ctrl+C`/`Ctrl+V` (`D count: 2 -> 4`), `Ctrl+X` (`4 -> 2`), `Ctrl+Z` (`2 -> 4`), `Ctrl+Y` (`4 -> 2`) using browser internal clipboard; toolbar Undo/Redo also verified ([`/tmp/final_05_copypaste.png`](file:///tmp/final_05_copypaste.png)). |
| 6 | P1 | Keyboard shortcuts | **PASS** | Verified `Ctrl+S` (Save dialog), `Ctrl+C`, `Ctrl+V`, `Ctrl+X`, `Ctrl+Z`, `Ctrl+Y`, `Ctrl+A`, `Delete`, `Enter`, and palette hotkeys `1`–`6`. |
| 7 | P1 | Save / Open project round-trip | **PASS** | Pressed `Ctrl+S` -> MEMFS Save dialog opened (`Project.ev3`), saved as `Demo.ev3` with 0 errors and `*` dirty flag cleared ([`/tmp/final_07a_saved.png`](file:///tmp/final_07a_saved.png)); closed `Demo.ev3` tab -> returned to Lobby -> opened via Open Project dialog ([`/tmp/final_07b_open_dialog.png`](file:///tmp/final_07b_open_dialog.png)) -> verified `75`, `4`, `D`, and wire restored ([`/tmp/final_07c_reopened.png`](file:///tmp/final_07c_reopened.png)). |
| 8 | P1 | Program management | **PASS** | Clicked `+` -> `New Program` -> `Program 2` created; double-clicked tab -> typed `AutoProg` + `Enter` -> renamed ([`/tmp/final_08_programs.png`](file:///tmp/final_08_programs.png)); clicked tab `×` (`232.5, 47.5`) -> `Visible tabs after close: ['Program'], AutoProg gone: True` ([`/tmp/final_08b_after_close_tab.png`](file:///tmp/final_08b_after_close_tab.png)). |
| 9 | P1 | Project Explorer / Properties & List View | **PASS** | Opened Project Properties (wrench): verified `Programs`, `Images`, `Sounds`, `My Blocks`, `Variables`, `Exportable Items`, `Daisy-Chain Mode`, `Copy`/`Paste`/`Delete`/`Import`/`Export` ([`/tmp/final_09a_proj_props.png`](file:///tmp/final_09a_proj_props.png)); verified Project Properties Copy/Paste duplicates `Program.ev3p` to `Program 2.ev3p` ([`/tmp/final_09c_props_copypaste.png`](file:///tmp/final_09c_props_copypaste.png)); verified List View popup lists `Project Properties`, `Program.ev3p`, `AutoProg.ev3p` ([`/tmp/final_09b_listview.png`](file:///tmp/final_09b_listview.png)). |
| 10 | P1 | Official English localization | **PASS** | Verified official English UI strings across Lobby, editor tabs, Project Properties, Hardware Page, dialogs, and block/parameter tooltips (`Rotations: 1`, zero `MISSING DISPLAYNAME`). |
| 11 | P2 | Compile / Download -> `.rbf` | **PASS** | Clicked Download with no brick connected: EV3 compiler ran in WASM and generated `Projects/Demo/AutoProg.rbf (58 bytes)` and `Projects/Demo/Program.rbf (342 bytes)` into `/LEGO/Projects/Compiled/` with summary dialog and 0 errors ([`/tmp/final_11_compile.png`](file:///tmp/final_11_compile.png)). |
| 12 | P2 | Hardware Page tabs & buttons | **PASS** | Verified Available Bricks (`No Brick Connected`), Port View ([`/tmp/final_12a_portview.png`](file:///tmp/final_12a_portview.png)), Brick Info ([`/tmp/final_12b_brickinfo.png`](file:///tmp/final_12b_brickinfo.png)), and Download button with 0 crashes. |
| 13 | P2 | Other editors (Content, Data Logging, Sound, Image) | **PARTIAL** | **Content Editor** opens with slide list, `+`/`-`/`↑`/`↓`, `View Mode` ([`/tmp/final_13a_content_editor.png`](file:///tmp/final_13a_content_editor.png)); **Data Logging Experiment** opens full Cartesian plot (`0..10 Seconds`), `Experiment Units Setup`, `Sensor Setup` with 0 errors ([`/tmp/final_13b_datalogging.png`](file:///tmp/final_13b_datalogging.png)). **Sound Editor** and **Image Editor** are separate Silverlight plugin DLLs not compiled into the WASM host (see below). |
| 14 | P2 | Zoom / Pan / Snapping / Comment / Toolbar | **PASS** | Verified Comment tool adds comment box ([`/tmp/final_14a_comment.png`](file:///tmp/final_14a_comment.png)), Zoom Out/In/1:1 scales diagram cleanly ([`/tmp/final_14b_zoomed_out.png`](file:///tmp/final_14b_zoomed_out.png)), Pan/Select tool toggles, and sequence snapping. |
| 15 | P2 | Lobby (New, Open, Templates, Recent) | **PASS** | Verified `New programming project`, `New datalogging project`, `Open project`, 4 installed `.ev3` templates ([`/tmp/final_15_lobby.png`](file:///tmp/final_15_lobby.png)), and `Open a recent project:` showing `/LEGO/Projects/Demo.ev3` ([`/tmp/final_15b_lobby_recent.png`](file:///tmp/final_15b_lobby_recent.png)). |

---

## Root Causes Fixed

### Host & Static Assets (`/home/user/Data/Dev/LEGO/ev3lab-host/Ev3LabHost.Browser/`)
- `Ev3LabHost.Browser.csproj` & `wwwroot/ev3res/`: Extracted 2,632 EV3 resource files (plus 29 official English XMLs) under `wwwroot/ev3res/` and disabled Blazor static compression (`<BlazorEnableCompression>false</BlazorEnableCompression>`) so block icons load directly over HTTP.
- `Pages/Index.cs`: Published `EV3_BASE_URI` from `NavigationManager.BaseUri` so `Client.GetUriForFileRead` resolves browser HTTP asset URLs.

### Core Platform & Silverlight -> OpenSilver Compatibility (`/home/user/Data/Dev/LEGO/ev3lab-re/decompiled/`)
- `NationalInstruments.Core/System.ComponentModel/PropertyChangedEventManager.cs`: Stored `PropertyChangedTarget` wrappers directly in `_sourceToTargets` instead of passing ephemeral wrappers to OpenSilver's `WeakEventManager.ProtectedAddListener` (which only held weak references, causing premature GC and silently killing all reactive `IWeakEventListener` updates such as parameter display updates, wire plugs, and port states).
- `NationalInstruments.Core/System.Windows/CommandExtensions.cs`: Delegated `GetCommandBindings`/`GetInputBindings` to OpenSilver's real `UIElement.CommandBindings`/`InputBindings` (replacing no-op stubs) and converted Silverlight numeric `ModifierKeys`/`Key` values in `CanProcessKeyEvent`.
- `NationalInstruments.Core/NationalInstruments.Core.Platform.Restricted/DragDropOverlay.cs`: Fixed `DragDrop_None.png` component URI to `NationalInstruments.SourceModel` to eliminate the last HTTP 404.
- `NationalInstruments.Core/NationalInstruments.Core.Restricted/PlatformClipboard.cs`: Enabled internal in-memory clipboard on `OperatingSystem.IsBrowser()`.
- `NationalInstruments.Controls/NationalInstruments.Controls.Internal/FreezableExtensions.cs`: Updated `SafeIsFrozen` to check `DependencyObject.IsSealed` so OpenSilver's frozen `Transform.Identity` is replaced instead of mutated by `RegionGeometryBase.UpdateElementTransform` (fixed Data Logging graph layout crash).
- **Keyboard enum conversion (67 `KeyGesture` calls + 57+ `(int)e.Key` checks across 22+ files)**: Converted Silverlight numeric `Key` and swapped `ModifierKeys` (`Alt=1, Control=2` vs OpenSilver `Control=1, Alt=2`) to OpenSilver enums across `NationalInstruments.X3*`, `NationalInstruments.Shell`, `NationalInstruments.LabVIEW*`, and `NationalInstruments.SourceModel`.

### Diagram Drag-Drop, Parameter Editing & Wiring
- `NationalInstruments.X3.X3VI.Design/.../X3DiagramPaletteDesign.cs` & `NationalInstruments.SourceModel/.../DesignerPalette.cs`: Ignored the same in-flight bubbling `MouseLeftButtonDown` event in `RegisterOnAnyMouseLeftButtonDown` so clicking a palette block does not immediately clear selection (`selected=0`).
- `NationalInstruments.SourceModel/.../DesignerUIHelpers.cs`: Implemented visual-tree rect intersection fallback `FindElementsInHostRect` because OpenSilver's `VisualTreeHelper.FindElementsInHostCoordinates(Rect, UIElement)` is `[NotImplemented]`.
- `NationalInstruments.SourceModel/.../FontFamilySerializer.cs`: Used `FirstOrDefault(...) ?? new FontFamily(input)` so `.vix` files referencing `"Segoe UI"` don't throw `InvalidOperationException` on Linux/WASM.
- `NationalInstruments.X3.X3VI.Design/.../TerminalTextBoxCore.cs`: Replaced `new Thread()` with `Dispatcher.BeginInvoke` on browser and fixed `(int)e.Key == 3` -> `Key.Enter` + `UpdateTextBoxValue()`.
- `NationalInstruments.X3.X3VI.Design/.../BlockTerminalDockView.cs` (+ 10 sibling block views): Replaced hard `(ViewModelType)DataContext` casts with safe `as` casts and guarded duplicate configurator setup when `DataContextChanged` fires transiently with parent `BlockNodeViewModel`.
- `NationalInstruments.Shell/.../DocumentNameEditorAdorner.cs`: Converted Silverlight numeric keys (`(int)key == 3` -> `Key.Enter`, `(int)key == 8` -> `Key.Escape`, `(int)key == 4` -> `Key.Shift`, `Home`/`End`/`Tab`) so inline tab rename commits and closes on `Enter` (unblocking subsequent `×` tab close).

### Shortcuts, Clipboard, Save/Open & Localization
- `NationalInstruments.X3.X3VI.Design/.../RootMenuRibbonProvider.cs` & `MenuRibbonProvider.cs`: Registered keyboard accelerators formerly provided by the native desktop menu (`Ctrl+C`, `Ctrl+X`, `Ctrl+V`, `Ctrl+S`, `Ctrl+Shift+S`, `Ctrl+O`, `Ctrl+N`, `Ctrl+E`, `Ctrl+W`, `Ctrl+Shift+W`), allowed diagram Cut/Copy/Paste when `FocusManager.GetFocusedElement()` is null, and used `PlatformClipboard`.
- `NationalInstruments.SourceModel/.../SourceFileDocument.cs`: Guarded `ApplicationCommands.Save`/`SaveAs` and `DocumentCommands.SaveDocument`/`SaveAs` `Ctrl+S` bindings on browser so `Ctrl+S` opens the project Save dialog instead of silently writing only the `.ev3p` to memory.
- `NationalInstruments.X3.LauncherClient/.../Client.cs`: Implemented browser HTTP URL mapping in `GetUriForFileRead` and an OpenSilver `ChildWindow` MEMFS Save/Open file dialog in `PromptForStorageName` (`/LEGO/Projects/*.ev3`), fixing filename filter parsing and callback ordering before `Close()`.
- `NationalInstruments.X3.Model/.../VILibService.cs`: Enabled MEMFS `_targetToDictionary` lookup on `OperatingSystem.IsBrowser()` (eliminating ghost unloaded non-persistent `.vix` references that caused `Unexpected error loading files to perform save.`).
- `NationalInstruments.SourceModel/.../FolderLoaderDefinitionService.cs`: Required `s != null && e == null` before adding a `SourceFileReference`.
- `NationalInstruments.X3.LauncherClient/.../LocalStorageManager.cs`: Normalized `\` -> `/` in `OpenReadStream` on browser.
- `NationalInstruments.X3.X3VI.Design/.../MultiProjectSupport.cs`: Guarded leak-checker `new Thread()` with `!OperatingSystem.IsBrowser()`.
- `NationalInstruments.X3.Localization/*.resx` (25 files) & `EditorStringsModel.cs`: Extracted and restored official English `.resx` resources and 29 XML string files from `EV3_EDU_English.msi`, and absolutized/slash-normalized paths in `EditorStringsModel.Add` so block/parameter tooltips resolve cleanly.

### Compiler, Data Logging & Lobby
- `NationalInstruments.X3.Model/.../DeviceModel.cs`, `X3Deployment.cs` & `DeviceViewModel.cs`: Enabled Download/Compile on browser with no brick connected (`ConnectedDevice?.RuntimeType ?? "EV3"`), saving compiled `.rbf`/`.rxe` binaries to `/LEGO/Projects/Compiled/` and displaying a clean compilation summary dialog.
- `NationalInstruments.X3.Base/.../ConfigTokens.cs`: Enabled `DataloggingVersion = true` on browser.
- `NationalInstruments.X3.DataLogExperiment.Views/dataloggingportal/dataloggingportal.xaml`: Inlined `<lvcontrols:DoubleAxis>` directly inside `<lvcontrols:Graph.Axes>` (OpenSilver adds `<StaticResource/>` elements literally into `IList` collections instead of resolving them).
- `NationalInstruments.X3.X3VI.Design/.../DefaultLobbyContent.cs`: Enabled installed template discovery on `OperatingSystem.IsBrowser()` with `Directory.Exists` guards.
- `NationalInstruments.X3.X3VI.Design/.../ProjectPropertiesControl.cs`: Switched Project Properties Copy/Paste to `PlatformClipboard`.

---

## Browser Limitations vs Not Done Yet

### Genuinely Impossible in Standard Browser WASM (without external bridge/hardware APIs)
- **Physical EV3 Brick USB / Bluetooth / Wi-Fi Transport (`No Brick Connected`):** Desktop EV3 Lab communicates with the brick via a native C++ SocketServer/USB HID/Bluetooth launcher process. Standard browser WASM cannot open raw USB/Bluetooth/local socket connections without implementing a custom WebUSB/WebBluetooth/WebSerial bridge. Compiling programs to `.rbf` bytecode works fully in-browser.
- **Native OS Top Menu Bar (`File / Edit / Tools / Help`):** Hosted by the desktop launcher shell outside Silverlight (`X3MenuDefinition` / `MenuManager`). Standard commands are now accessible via keyboard accelerators (`Ctrl+S`, `Ctrl+O`, `Ctrl+C/V/X`, `Ctrl+Z/Y`, `Ctrl+N`, `Ctrl+E`, `Ctrl+W`, `Ctrl+Shift+W`) and the in-app toolbar/Lobby.
- **Local OS Filesystem Persistence Across Reloads:** Browser MEMFS (`/LEGO/Projects/*.ev3`, `/LEGO/Projects/Compiled/*.rbf`) persists across Save/Close/Open within a browser session, but is wiped on hard page reload unless wired to IndexedDB/OPFS or browser file download/upload APIs.
- **Direct OS PDF Viewer (`Open PDF` button) & Printing (`PrintDiagramCommand`):** Desktop delegates PDF viewing and printing to native launcher requests.

### Not Done Yet (Feasible in Future Work)
- **Sound Editor & Image Editor plugins (#13):** `NationalInstruments.X3.Plugins.SoundEditor.dll` and `NationalInstruments.X3.Plugins.ImageEditor.dll` exist in `/home/user/Data/Dev/LEGO/ev3lab-re/x/app/EV3EDU1DIR/Silverlight/Tools/` as separate dynamically loaded Silverlight plugin assemblies (not decompiled/referenced in `Ev3LabHost.Browser`). Decompiling and compiling them into the host (plus adding in-app menu/button triggers since there is no desktop `Tools` menu) would enable them in browser.
- **Browser Download/Upload bridge for `.ev3` and `.rbf` files:** Adding JS interop to download saved `.ev3` projects / compiled `.rbf` binaries to the user's disk and upload `.ev3` files into MEMFS.
- **On-screen File/Edit/Tools Menu Bar:** Adding an optional thin HTML/OpenSilver menu bar wired to `MenuManager` commands for discoverability of commands that only existed in the Windows native menu (e.g., My Block Builder, Block Import/Export).
