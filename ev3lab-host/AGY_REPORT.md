# EV3 Lab OpenSilver/WASM Port Report

## 1. Root cause of the `VINameMappingProvider` `CompositionException`

- **Root cause:** `VINameMappingProvider`'s static constructor (`NationalInstruments.LabVIEW.VI.SourceModel/NationalInstruments.LabVIEW.VI.SourceModel/VINameMappingProvider.cs`) calls `Assembly.GetManifestResourceStream("NationalInstruments.LabVIEW.VI.SourceModel.Resources.NameMappingRules.xml")` and passes the result to `XmlReader.Create(...)`. When the decompiled `.csproj` files were regenerated from `.csproj.orig`, `<Resource>` items had been restored, but all 19 `<EmbeddedResource>` items across 7 projects were omitted. Consequently `GetManifestResourceStream(...)` returned `null`, throwing `ArgumentNullException` inside the static type initializer and surfacing as a MEF `CompositionException`.
- **Fix:** Restored all 19 `<EmbeddedResource>` items (with their original `LogicalName`s and matching `<None Remove=... />`) from `.csproj.orig` in the 7 affected project files:
  - `ev3lab-re/decompiled/NationalInstruments.LabVIEW.VI.SourceModel/NationalInstruments.LabVIEW.VI.SourceModel.csproj` (`NameMappingRules.xml`)
  - `ev3lab-re/decompiled/NationalInstruments.LabVIEW.VI.Design/NationalInstruments.LabVIEW.VI.Design.csproj` (`SystemPropertyMetadataSL.xml`, `DiagramPaletteControls.xml`, `IconPaletteControls.xml`)
  - `ev3lab-re/decompiled/NationalInstruments.Controls.LabVIEW.Design/NationalInstruments.Controls.LabVIEW.Design.csproj` (`ControlsPropertyEditorMetadataSL.xml`, `PropertyEditorIcons.xml`, `PanelPaletteControls.xml`)
  - `ev3lab-re/decompiled/NationalInstruments.SourceModel/NationalInstruments.SourceModel.csproj` (`PropertyEditorIcons.xsd`)
  - `ev3lab-re/decompiled/NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations/NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.csproj` (`DataLogger.rxe`, `FourMathFunctions.rxe`)
  - `ev3lab-re/decompiled/Divelements.SandDock/Divelements.SandDock.csproj` (`DockSite.icon.png`)
  - `ev3lab-re/decompiled/Divelements.SandRibbon/Divelements.SandRibbon.csproj` (8 `*.icon.png` icons)

## 2. Subsequent issues fixed

- **Empty `ReflectionHelpers.AvailableAssemblies` causing `FrontPanelCanvas` type resolution failure (`TopLevelProxy, FrontPanelCanvas, does not match ... FrontPanelCanvas`):** `CacheXAPAssemblies()` only iterated Silverlight's `Deployment.Current.Parts` (empty on OpenSilver/WASM); updated `NationalInstruments.Core/NationalInstruments.Core/ReflectionHelpers.cs` to fall back to `AppDomain.CurrentDomain.GetAssemblies()`, map `typeof(Canvas).Assembly` (OpenSilver) to the XAML presentation xmlns in `LookupXmlnsFromType`, and guard `LoadXmlnsMappingsForAssembly`. Also guarded `Assembly.GetTypes()` against `ReflectionTypeLoadException` in `NationalInstruments.SourceModel/NationalInstruments.SourceModel.Modeling.Proxy/XamlHelpers.cs` and added an `AppDomain` fallback in `NationalInstruments.Core/NationalInstruments.Core.Localization.Restricted/LocalizationHelpers.cs` (`LoadAssemblyByName`).
- **Invalid bare alphanumeric `KeyGesture` throwing `NotSupportedException` and terminating Mono WASM (`'None+F' key and modifier combination is not supported`):** Silverlight `(Key)63` (`Key.F8`) had been mapped to `Key.F` in `NationalInstruments.Shell/NationalInstruments.Shell/DocumentEditor.cs:183` and `(Key)57` (Silverlight `Key.F2`, OpenSilver `Key.D9`) remained in `NationalInstruments.ProjectExplorer/NationalInstruments.ProjectExplorer.Presentation/ProjectExplorerWindowControl.cs:383`; mapped them to `Key.F8` and `Key.F2` respectively (scanned all `new KeyGesture(...)` calls in the repo; no other violations remain).
- **`UIElement.RaiseEvent` throwing `NullReferenceException` in `BuildRouteHelper` (`DataflowDiagramCanvas..ctor` → `DesignerSurfaceProperties.SetShowGridlines`):** NI's Silverlight shim `NationalInstruments.Core/System.Windows/RoutedUIEventArgs.cs` called `base()` instead of `: base(routedEvent, source)`, leaving OpenSilver's `RoutedEventArgs.RoutedEvent == null`; updated `RoutedUIEventArgs` to chain `: base(routedEvent, source)` and back `Event`/`Handled` with `base.RoutedEvent`/`base.Handled`, and updated `NationalInstruments.Core/System.Windows/RoutedEventArgsHelpers.cs` (`SetHandled`) to set `args.Handled` directly.
- **Premature `ApplyTemplate()` in `VIDiagramControl` base ctor causing `NullReferenceException` in `X3VIDiagramControl.OnApplyTemplate`:** Calling `ApplyTemplate()` inside `VIDiagramControl..ctor()` was a no-op in Silverlight before entering the visual tree, but in OpenSilver it applied `VIDiagramControl`'s template before `X3VIDiagramControl..ctor()` set `DefaultStyleKey = typeof(X3VIDiagramControl)` and before `EditorInfo` was attached; guarded ctor `ApplyTemplate()` to `GetType() == typeof(VIDiagramControl)` and null-guarded `VIDocument`/`Designer?.EditPanel` in `NationalInstruments.LabVIEW.VI.Design/NationalInstruments.LabVIEW.VI.Design/VIDiagramControl.cs`, and null-guarded `IsGraphProgrammingDocument` and arrow template parts in `NationalInstruments.X3.X3VI.Design/NationalInstruments.X3.X3VI.Design/X3VIDiagramControl.cs`.
- **Unsafe casts from `RoutedEventArgs` to `RoutedUIEventArgs` (`InvalidCastException` in `StudioWindow.RouteToSelection` during `CommandManager.RequerySuggested`):** In OpenSilver, `CanExecuteRoutedEventArgs`/`ExecutedRoutedEventArgs` inherit `RoutedEventArgs` directly (not `RoutedUIEventArgs`); removed all 3 `(RoutedUIEventArgs)(object)` casts in `NationalInstruments.Shell/NationalInstruments.Shell/StudioWindow.cs:1848`, `NationalInstruments.SourceModel/NationalInstruments.SourceModel.Shell/DocumentEditControl.cs:194`, and `NationalInstruments.SourceModel/NationalInstruments.SourceModel.Designer/DesignerNodeWrapperControl.cs:20`.
- **Blank block diagram canvas (Start Block and diagram nodes not rendering):** `NationalInstruments.SourceModel/NationalInstruments.SourceModel.Shell/PresentationResourceProvider.cs` (and `NationalInstruments.LabVIEW.VI.Design/NationalInstruments.LabVIEW.VI.Design/VIDocument.cs:770`) created `new ResourceDictionary { Source = resourceUri }`, but `ResourceDictionary.Source` is a no-op auto-property in OpenSilver so `X3VIDiagramNodeTemplates.xaml` was never loaded; switched both to `ResourceHelpers.LoadDictionary(...)` (compiled XAML factory loader) while preserving `.Source`.
- **`NullReferenceException` in `X3VIDiagramControl.UpdateArrows()` when adding a second program tab (`+`):** Added null guards in `SetupDiagramArrowBindings()` and `UpdateArrows()` in `NationalInstruments.X3.X3VI.Design/NationalInstruments.X3.X3VI.Design/X3VIDiagramControl.cs` for when bindings fire before template parts resolve.

## 3. Final verification

### Commands run

```bash
# Publish
cd /home/user/Data/Dev/LEGO/ev3lab-host
export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH
dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o /tmp/ev3pub -m:2

# No-store static server (port 5210, leaving 5199 untouched)
python3 /tmp/nosrv_agy.py &

# Headless Chromium verification (Playwright + /usr/bin/google-chrome)
python3 /tmp/verify_ev3_final.py
```

### Screenshots & observed UI

- **`/tmp/ev3_final_editor.png`** — After clicking **New programming project** from the lobby (lobby loaded in 3.5s), the full EV3 Lab programming editor renders with zero error dialogs, zero page errors, and zero non-404 console errors:
  - Top project tab (`Project`), `Program` document tab, `+` button, and full editor toolbar (Select, Pan, Comment, Save, Undo/Redo, Zoom controls, Content Editor).
  - Block diagram canvas displaying the LEGO MINDSTORMS EV3 **Start Block** (orange top bar, green play triangle, sequence plug).
  - Bottom-left 6-category LEGO programming palette (Green Action, Orange Flow Control, Yellow Sensor, Red Data Operations, Blue Advanced, Teal My Blocks) showing the 7 Action block tiles.
  - Bottom-right EV3 Hardware Page (Available Bricks / Port View / Brick Info tabs, USB/Bluetooth/Wi-Fi columns, Download / Download & Run / Run Selected buttons).
- **`/tmp/ev3_final_selected.png`** — Clicking the Start Block highlights it with the blue selection glow.
- **`/tmp/ev3_final_flow_palette.png`** — Clicking the Orange palette tab switches to the Flow Control blocks.
- **`/tmp/ev3_final_program2.png`** — Clicking `+` creates and opens `Program 2` (with its own Start Block and `Project*` dirty indicator) with zero errors.
- **`/tmp/ev3_final_project_props.png`** — Clicking the Project Properties wrench icon displays the project properties view listing both `Program.ev3p` and `Program 2.ev3p`.

## 4. What still doesn't work / next steps

- **Palette/block icon images (404s):** `Client.GetUriForFileRead(path)` (`NationalInstruments.X3.LauncherClient/Client.cs`) returns `file:///LEGO/MINDSTORMS EV3/Resources/Blocks/...` URIs. OpenSilver's `INTERNAL_UriHelper.ConvertToHtml5Path` treats `file://` as a relative HTTP path, producing 404s so block tiles render their shell without the inner PNG pictogram. Next step: either serve the extracted `ev3res.zip` `Resources/` folder over HTTP and have `GetUriForFileRead` return an `http://` URL (or intercept via a Service Worker / load MEMFS bytes into `BitmapImage.SetSource`).
- **Palette drag-and-drop block placement:** Clicking the Start Block selects it and switching palette tabs works, but dragging/clicking a block from the palette onto the canvas did not drop a new block yet; `NationalInstruments.Core/NationalInstruments.Core.Platform.Restricted/DragDrop.cs` / `PaletteElementView` mouse capture & drag-drop handling should be checked next.
- **Silverlight → OpenSilver numeric `(Key)N` shortcuts:** Other `new KeyGesture((Key)N, ...)` bindings (with Ctrl/Alt modifiers) do not throw, but still carry Silverlight `Key` integer values rather than OpenSilver/VK values (so keyboard shortcuts like Ctrl+Z/S/C/V are mapped to wrong keys until converted to named `Key.*` values).
- **Localized strings & desktop server features:** Still as noted in `STATUS.md` — `NationalInstruments.X3.Localization` `.resx` values are empty (no language pack DLL), and lobby templates/recent projects/brick communication require the desktop `IClient`/web server.
