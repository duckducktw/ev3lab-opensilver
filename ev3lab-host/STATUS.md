# EV3 Lab (Silverlight) → OpenSilver/WASM 移植進度

目標：在瀏覽器打開 EV3 Lab 主視窗（`NationalInstruments.X3.TestApp.App`）。

## 目前狀態（2026-12-20）：app 已在瀏覽器開啟成功

- 建置：`cd ~/Data/Dev/LEGO/ev3lab-host && dotnet build Ev3LabHost.Browser -c Debug` → **0 errors**
- Publish：`dotnet publish Ev3LabHost.Browser -c Release -o /tmp/ev3pub`
- 服務：`python3 -m http.server 5199 --bind 127.0.0.1 --directory /tmp/ev3pub/wwwroot`
- 開 `http://127.0.0.1:5199/?pw=N`（`?pw` 只是避快取）
- 結果：NI LabVIEW 風格的 lobby 畫面正常渲染（New programming project / Open project 兩欄、
  左上工具列、LabVIEW logo，無錯誤對話框）。模板與最近專案清單空白是因為要跟 desktop server 拿資料。

## 關鍵修正（累積）

1. **反編譯的 Silverlight toolkit 專案移到 `/tmp/unused_decompiled/`**
   OpenSilver 3.4.2 套件本身已附 `OpenSilver.Controls.Toolkit.Data.dll`、`OpenSilver.Controls.DataVisualization.dll`、
   `OpenSilver.Interactivity.dll`、`OpenSilver.Expression.Interactions.dll`、`OpenSilver.Expression.Drawing.dll` 等，
   會自動被參考；自編的反編譯版（`System.Windows.Controls.*`、`Microsoft.Expression.*`、`System.Windows.Interactivity`、
   `System.Windows.Data` 共 11 個）拿掉後少 250+ 錯誤。
   `Expression.Samples.Interactivity` 保留（ClippingBehavior 在那），EventTrigger 加 alias 指到
   `System.Windows.Interactivity.EventTrigger`。
2. **XAML 成員對應修正**
   - `NullableNumericTextBox<TData>` 的 20 個具體子類別補 `new Interval / Value / Range` 非泛型屬性。
   - `(Visibility)(bool)` → 三元式；`switch (enum - N)` → `(int)enum - N`；裸 `Nullable` → 具體型別
     （Size?/Visibility?/FontStyle?/FontWeight?/Point?/Rect?/Orientation?/SortResult?）。
   - KeyGesture 的 `(Key)14/15/16/17/10/11`（Silverlight Key 值）→ `Key.Left/Up/Right/Down/PageUp/PageDown`。
     （OpenSilver 的 KeyGesture 會驗 Enum.IsDefined，這些值在 OpenSilver 的 Key 是未定義 → InvalidEnumArgumentException）
3. **資源嵌入**：從 `.csproj.orig` 補回所有 `<Resource Include=...>`（含 LogicalName），
   OpenSilver XAML 編譯器（IntelliSense build）才把 xaml/resx 編進 `<Assy>.g.resources`。
4. **RootNamespace 清空**：convert.py 用的下劃線 root namespace 讓 resx manifest 名稱多前綴
   （MissingManifestResourceException）→ 全域 `<RootNamespace></RootNamespace>`。
5. **`Core/ResourceHelpers.cs::LoadDictionary(Uri)`**：改走 OpenSilver XAML 編譯器生成的 factory 類別
   （`MakeTitleCase` + `\W`→`ǀǀ` + 結尾 `ǀǀFactory`，uri 要含開頭 `/`，如
   `ǀǀNationalinstrumentsǀǀX3ǀǀX3ViǀǀDesignǀǀComponentǀǀViewǀǀThemesǀǀShellchromeǀǀXamlǀǀFactory`），
   失敗才退回 `XamlReader`。
6. **WASM runtime shims**
   - `ConfigTokens`：`CrashReportPath=""`（非空會跳「上次當機」對話框）、`SocketServerPort/WebServerPort="0"`、
     `RootDirectoryAbsolutePath="/LEGO/MINDSTORMS EV3"`、`DefaultBrickType="EV3"`、`AnimationTimeInMS=200f`。
   - `SocketClientBase.IssueRequest`：browser early return（沒 server，否則 NRE）。
   - `MenuManager.OnImportsSatisfied`：browser early return（new Thread 在 WASM 不會跑）。
   - `TestApp/App.cs`：AssemblyCatalog 改列舉 `AppDomain.CurrentDomain.GetAssemblies()`（WASM 沒目錄）；
     DLL 掃描迴圈跳過；`DumpException` 展開 CompositionException 內層。
   - `Index.cs`：解 `wwwroot/ev3res.zip` 到 MEMFS `/LEGO/MINDSTORMS EV3`，並
     `Directory.CreateDirectory(".../Silverlight/Languages/en-US")`（否則跳 NoLanguagesInstalled 對話框並自關）。
7. **XAML 全面納入編譯**：`decompiled/Directory.Build.props` 全域 `<Page Include="**/*.xaml" Exclude="obj/**;bin/**;NationalInstruments.X3.TestApp/App.xaml" />`；
   `TestApp.csproj` 補 `<ApplicationDefinition>`；557 個 code-behind 加 partial、補具名欄位（腳本 `/tmp/xclassmap_*.json`）；
   `CrossAssemblyFactoryStub.cs` 解跨組件循環 factory 參考。

## 剩下的洞（非本輪目標）

- Lobby 模板/最近專案清單空白：`ConfigItemsManager.InitializeConfig` 走 WebRequest，WASM PlatformNotSupported
  （被 catch 印 console）。
- 建立新專案、開檔、brick 通訊全部要 `IClient` 請求 → 現在被丟掉。
- 語言只有空目錄 en-US，沒有真正的語言 DLL（介面字串用內嵌英文 resx）。
- `DumpException` 與 `Application_UnhandledException` 的 RootVisual 診斷還留在 `TestApp/App.cs`。

## 有用的路徑

- `/tmp/origcs/<Assy>/`：ilspy 原始反編譯（未改動）
- `/tmp/unused_decompiled/`：被移出的 toolkit 反編譯專案
- `/tmp/ev3pub/wwwroot`：publish 產物
- 建置伺服器：`python3 -m http.server 5199 --directory /tmp/ev3pub/wwwroot`
