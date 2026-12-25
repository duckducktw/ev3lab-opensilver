# EV3 Lab (Silverlight) → OpenSilver/WASM 移植進度

目標：在瀏覽器完整執行 EV3 Lab 主視窗與編輯器（`NationalInstruments.X3.TestApp.App`）。

## 目前狀態（2026-12-26）：Round 3 完成

- **P1（Items 1–10）**：**10 / 10 PASS**
- **P2（Items 11–15）**：**4 / 5 PASS + 1 PARTIAL（#13：僅 Sound Editor 即時麥克風錄音不支援，其餘編輯器與內建資源皆正常）**
- **Round 3 新增（Items 16–20 / A–E）**：
  - **#16 (A) Sound Editor & Image Editor 外掛**：**PASS**（反編譯並編入 WASM host，可由 Tools 選單開啟、瀏覽內建 `.rsf` / `.rgf` 資源、Image Editor 成功載入 `Big smile.rgf`）
  - **#17 (B) 瀏覽器下載／上傳橋接**：**PASS**（`Save & Download` 匯出有效 `.ev3` ZIP、`Download .rbf` / `.zip` 匯出有效 `.rbf`（`LEGOS` header）、`Open from computer…` 上傳 `.ev3` 還原專案）
  - **#18 (C) 頂部 File / Edit / Tools / Help 選單列**：**PASS**（24px HTML bar，直連既有 `MenuManager` 指令，Lobby 與 Editor 皆可使用）
  - **#19 (D) IndexedDB 跨重整持久化**：**PASS**（`/LEGO/Projects` 與 `/LEGO/Projects/Compiled` 自動寫入 IndexedDB、`RecentFiles` 同步至 `localStorage`，硬重整後 Recent 清單與方塊／參數完整保留）
  - **#20 (E) 瀏覽器端磚塊連線（WebHID best-effort）**：**PARTIAL**（Hardware Page 加上 `Connect brick (USB)` 按鈕與 timeout/降級訊息；無實體 EV3 磚塊故未驗證完整 WebHID 封包通訊）
- **驗證報告**：詳見 [AGY_REPORT3.md](file:///home/user/Data/Dev/LEGO/ev3lab-host/AGY_REPORT3.md) 與 [PARITY_CHECKLIST.md](file:///home/user/Data/Dev/LEGO/ev3lab-host/PARITY_CHECKLIST.md)。

## 常用指令

- Publish：`cd ~/Data/Dev/LEGO/ev3lab-host && export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH && dotnet publish Ev3LabHost.Browser/Ev3LabHost.Browser.csproj -c Release -o /tmp/ev3pub -m:2`
- 伺服器：`python3 /tmp/nosrv_agy.py &` → `http://127.0.0.1:5210/?pw=N`
- 驗證腳本：`/tmp/verify_regression_r3.py`（15 項回歸，含 24px 選單列偏移）、`/tmp/verify_round3.py`（Round 3 A–E）

## 尚存瀏覽器限制

- **Sound Editor 即時麥克風錄音**：Silverlight `CaptureSource`/`AudioSink` 在 OpenSilver/WASM 不可用；按下錄音會顯示明確訊息而不當機。
- **實體 EV3 磚塊連線（USB / BT / Wi-Fi）**：瀏覽器無法透過桌面 launcher SocketServer/TCP 通訊；WebHID 僅實作偵測與安全降級提示，未對實體磚塊測試完整指令協定。
- **PDF 檢視／列印**：桌面依賴外部 launcher。
