# EV3 Lab (EV3-G) 逆向筆記

## 0. 題目來源
- https://education.lego.com/en-us/downloads/retiredproducts/mindstorms-ev3-lab/software/
- 該頁只提供 **Windows (7/8.1/10) `LME-EV3_Full-setup_1.4.5_en-US_WIN32.exe`** 與 **Mac OS `…1.4.3_en-US_OSX.dmg`**，沒有 Linux 版。
- 內容就是經典 EV3-G（Teacher Edition，LabVIEW 風圖示積木、序列線左右排），與使用者截圖一致。

## 1. 安裝包結構（Windows 1.4.5，解開自 7z SFX）
- `dist/` = 7z SFX 自解後的 `LEGO MINDSTORMS Education EV3/`：NI 安裝器（`setup.exe` + `setup.ini` + `nidist.id`），Products 底下是各 MSI。
- 主程式 MSI：`Products/LEGO_EV3_EDU_145/LEGO_00/LEGO_EV3_EDU.msi` + `LEGO_00.cab`
  - 無 wine 解出法：`~/bin/cabextract -d cab_edu LEGO_00.cab` 得 2658 個 hashed 檔名，再用
    `msiinfo export <msi> File|Component|Directory` 三張表還原路徑（腳本邏輯見本目錄筆記/x 目錄）。
  - 內容在 `x/app/EV3EDU1DIR/`：`MindstormsEV3.exe`(1.2MB, .NET 4.0 launcher)、
    `NationalInstruments.X3.*.dll`（brick server / web server / launcher）、`Resources/`（33MB）、
    `Silverlight/`（14MB）。
- 其他 MSI：`LEGO_EV3_EDU_145_English`(語系)、`LEGO_EV3_EDU_Content_145`(446MB 教材/範例)、`LEGO_EV3_EDU_Mode_145`。

## 2. 架構（重點）
- **全部 managed .NET**（`file` 顯示 Mono/.NET assembly，i386）。
- 整個編輯器 UI 是 **Silverlight 桌面 (OOB) app**：`Silverlight/OOBResources/application.xap`（361 顆 dll）。
  - EntryPoint：`NationalInstruments.X3.TestApp.App`。
  - 主要組件：`NationalInstruments.X3.X3VI.Design.dll`(4.5MB)、`SourceModel.dll`、`LabVIEW.VI.Design.dll`、
    `ActivityEditor.Design.dll`、`Shell.dll`、`VirtualMachine.Runtime.Core.dll`。
  - 插件（Education）：`Silverlight/Plugins/Education/Lego.Rudolf.Prototypes.SL.*.dll`。
- **積木→EV3 bytecode 編譯器也是 managed**：`NationalInstruments.LabVIEW.ILBackEndCompiler.dll`、
  `LabVIEW.Compiler.dll`、`LabVIEW.VI.VirtualMachine.Compiler.dll`、`LabVIEW.SemanticAnalysis.dll`。
  （不是黑箱 LabVIEW 執行檔，是可反編譯的 .NET。）
- 又有 `.vix` VI（`Resources/Blocks/LEGO/VIs/*.vix`，37+ 個）供「積木數值/條件子語意」用。
- 資產：
  - `Resources/Blocks/LEGO/blocks.xml` + `blocksmutation.xml`：所有積木家族、參數、預設值、EV3AutoID、圖示檔名。
  - `Resources/Blocks/LEGO/images/*.png`（積木圖/滑桿圖）、`Resources/MyBlocks/images`、`Resources/Icons`。
  - `Resources/Firmware/Education/EV3 Firmware V1.09E.bin`。
  - `Resources/InternalContentPacks/nonlocalized/Internal/*.ev3`（4 個內建 .ev3 範例可直接測試解析器）。
- 工具：`ilspycmd` 已裝在 `~/.dotnet/tools`，跑法：
  `DOTNET_ROOT=~/.dotnet DOTNET_ROLL_FORWARD=LatestMajor ~/.dotnet/tools/ilspycmd ...`

## 3. 可行路線（待 prior-art 回報後定案）
1. 反編譯 `application.xap` 內 C# → 以 .NET 8 + Avalonia 重寫 UI，重用模型/編譯器邏輯。
2. 最小可用 MVP：Python/PySide6 原生 app，讀寫 `.ev3`、以官方積木圖＋blocks.xml 畫左右序列畫布，
   再接編譯器（EV3 VM bytecode）與 USB HID 下載。
3. 先做 read/parse + canvas viewer，再做編輯，再做編譯/上傳。

## 4. 清理狀態
- wine 的 EV3Lab bottle 已刪除、背景 wine session 已關（皆已確認無殘留程序）。
