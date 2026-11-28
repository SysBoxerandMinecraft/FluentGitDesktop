# FluentGit

<div align="center">
  <img src="docs/img/Icon.png" width="128" height="128" alt="FluentGit Icon">
  <h3>一款基於 WinUI 3 / Windows App SDK 的輕量級 Git GUI 客戶端</h3>
  <p>追求現代 Fluent Design 介面與流暢體驗，專注於日常儲存庫管理。</p>
  
  [🌐 官方網站](https://sysboxerandminecraft.github.io/FluentGit_Webpage/#/) | 
  [📥 下載最新版](https://github.com/SysBoxerandMinecraft/FluentGit-Desktop-Dev/releases)
  
  [简体中文](README.md) | 繁體中文 | [English](README.EN.md)
</div>

---

## ✨ 功能特色

| 模組 | 功能 |
|------|------|
| **儲存庫管理** | 初始化儲存庫（`git init`）、開啟本機儲存庫、最近開啟的儲存庫列表 |
| **遠端同步** | 拉取更新（`git pull`）、擷取遠端資訊（`git fetch`）、衝突基礎提示 |
| **提交變更** | 單檔案暫存/丟棄、暫存全部（`git add -A`）、提交（`git commit -m`） |
| **目錄瀏覽** | 目錄樹懶載入、雙擊開啟檔案、右鍵選單（開啟 / 終端機 / 檔案總管 / 複製路徑） |
| **設定中心** | 多語言熱切換、Git 路徑自動尋找、建置產物篩選開關、設定搜尋 |
| **主題** | 跟隨系統 / 手動切換（Mica / 亞克力 / 純色），設定持久化 |
| **通知** | 所有操作結果透過 InfoBar 滑動通知顯示，自動關閉 |
| **版本更新** | 內建「關於」頁面，支援一鍵檢查 GitHub 最新 Release 版本 |

---

## 🖼️ 螢幕截圖

<div align="center">
  <img src="docs/img/界面截图.png" alt="FluentGit 主畫面" width="800">
</div>

---

## 🧱 技術堆疊

- **UI**：WinUI 3 / Windows App SDK 2.4
- **語言**：C# / .NET 10
- **多語言**：WinUI3Localizer（支援執行階段熱切換）
- **封裝**：MSIX（自簽章） / 可執行安裝程式
- **平台**：Windows 10 22H2（19045）及以上、Windows 11

---

## 📁 專案結構

```text
FluentGit/
├── App.xaml / App.xaml.cs           # 應用程式進入點、全域例外處理、多語言初始化
├── MainWindow.xaml / .cs            # 主視窗（Mica + 自訂 TitleBar + NavigationView）
├── FluentGit.csproj                 # 專案檔
├── app.manifest                     # 應用程式資訊清單
├── Package.appxmanifest             # MSIX 資訊清單
├── tools/Building.ps1               # 建置腳本
│
├── Views/                           # 頁面
│   ├── RepoPage.xaml / .cs          # 儲存庫首頁（骨架 + 載入 + Git 偵測）
│   ├── RepoPage.Status.cs           # 變更狀態重新整理
│   ├── RepoPage.InfoBar.cs          # InfoBar 滑入滑出動畫
│   ├── RepoPage.Actions.cs          # Git 操作事件集中處理
│   ├── FilePage.xaml / .cs          # 目錄樹瀏覽 + 右鍵選單
│   ├── HistoryPage.xaml / .cs       # 提交歷史 + 詳細資料對話框
│   ├── ClonePage.xaml / .cs         # 複製頁面（分支/深度偵測）
│   ├── SettingsPage.xaml / .cs      # 設定中心
│   └── AboutPage.xaml / .cs         # 關於頁面 + 版本更新檢查
│
├── Services/                        # 服務
│   ├── AppState.cs                  # 全域狀態
│   ├── AppLogger.cs / CrashLogger.cs # 記錄與崩潰寫入磁碟
│   ├── SettingsService.cs           # JSON 設定持久化
│   ├── GitPathHelper.cs             # Git 路徑自動探索與驗證
│   ├── UpdateService.cs             # GitHub Release 版本偵測
│   ├── Loc.cs                       # 多語言捷徑
│   │
│   ├── GitServer/                   # 模組化 Git 命令封裝
│   │   ├── GitService.cs            # 主進入點 + RunGit
│   │   ├── GitService.Repository.cs # init / clone
│   │   ├── GitService.Remote.cs     # pull / fetch / push
│   │   ├── GitService.Commit.cs     # add / commit
│   │   ├── GitService.Status.cs     # status / stage / discard
│   │   ├── GitService.Log.cs        # git log
│   │   ├── GitService.Branches.cs   # branch 列表
│   │   └── GitService.Models.cs     # GitStatusEntry / GitCommit
│   │
│   └── Search/                      # 設定項搜尋模組
│       ├── SearchEntry.cs
│       └── SearchService.cs
│
├── Strings/                         # 多語言資源 (.resw)
├── Assets/                          # 圖示與截圖資源
├── Easteregg/                       # 開發者彩蛋（你應該自己去看看）
└── .vscode/                         # VS Code 偵錯與建置設定
```

---

## 🚀 建置與執行

### 需求
- Windows 10 22H2（10.0.19045）或更新版本
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git for Windows](https://git-scm.com/install/windows)

### 命令列建置
```powershell
# Debug
dotnet build FluentGit.csproj -c Debug -p:Platform=x64

# Release
dotnet build FluentGit.csproj -c Release -p:Platform=x64
```

### 使用建置腳本
儲存庫附帶 `tools/Building.ps1`，封裝了「終止程序 → 清理 → 建置 → 執行」的流程。
```powershell
./tools/Building.ps1 -Run
```
> 若提示腳本被禁止執行，請先執行：`Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`

---

## 📦 安裝與部署

由於目前為自簽章測試包，首次安裝需要信任本機憑證：

1. 前往 Releases 頁面下載最新的 `.zip` 壓縮檔並解壓縮。
2. **右鍵**點擊 `Install-FluentGit.ps1` 檔案，選擇 **「使用 PowerShell 執行」**。
3. 在彈出的 UAC 提示中點擊「是」，腳本會自動為你信任憑證並靜默部署 MSIX。
4. 在開始功能表搜尋 `FluentGit` 即可啟動。

*(備用手動安裝：雙擊包內 `.cer` 安裝到「受信任的根憑證授權單位」，再雙擊 `.msix` 安裝)*

---

## 🔐 安全性

- **Git 路徑安全驗證**：透過執行 `git version --build-options` 做特徵驗證，確保是真實的 Git 執行檔。
- **簽章記錄**：若存在 Authenticode 數位簽章，將在底層記錄檔中記錄簽署者資訊（不攔截非官方簽章版本，方便開發偵錯）。
- **不連網驗證**：使用 `WTD_CACHE_ONLY_URL_RETRIEVAL`，不依賴網路。

---

## 🧘 開發者彩蛋

在 `MainWindow.xaml.cs` 的建構函式頂部供奉了一尊 **數位佛像**，用於保佑程式碼無 BUG。
> **請勿移除**。實測移除後 BUG 率上升 100%。（開玩笑的……大概吧）

更多彩蛋請參閱 [`Easteregg/README.en.md`](./Easteregg/README.en.md)。

---

## 📄 授權

MIT License

---

## 🙏 致謝

- [Git for Windows](https://gitforwindows.org/)
- [Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
- 所有貢獻者與使用者
