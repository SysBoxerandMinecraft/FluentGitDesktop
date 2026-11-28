# FluentGit

<div align="center">
  <img src="docs/img/Icon.png" width="128" height="128" alt="FluentGit Icon">
  <h3>A lightweight Git GUI client built on WinUI 3 / Windows App SDK</h3>
  <p>Pursuing a modern Fluent Design interface and smooth experience, focusing on daily repository management.</p>
  
  [🌐 Official Website](https://sysboxerandminecraft.github.io/FluentGit_Webpage/#/) | 
  [📥 Download Latest](https://github.com/SysBoxerandMinecraft/FluentGit-Desktop-Dev/releases)
  
  English | [简体中文](README.md) | [繁體中文](README.TW.md)
</div>

---

## ✨ Features

| Module | Feature |
|--------|---------|
| **Repository Management** | Initialize repository (`git init`), open local repository, recent repositories list |
| **Remote Sync** | Pull updates (`git pull`), fetch remote info (`git fetch`), basic conflict detection |
| **Commit Changes** | Stage/Discard individual files, stage all (`git add -A`), commit (`git commit -m`) |
| **Directory Browsing** | Lazy-loaded directory tree, double-click to open, context menu (Open / Terminal / Explorer / Copy Path) |
| **Settings Center** | Hot-switch languages, auto-find Git path, build artifact filter toggle, settings search |
| **Theme** | Follows system or manual toggle (Mica / Acrylic / Solid color), persisted in settings |
| **Notifications** | All operation results shown via InfoBar sliding notification, auto-dismiss |
| **Update Check** | Built-in "About" page, supports one-click check for latest GitHub Release |

---

## 🖼️ Screenshots

<div align="center">
  <img src="docs/img/界面截图.png" alt="FluentGit Home Screen" width="800">
</div>

---

## 🧱 Tech Stack

- **UI**: WinUI 3 / Windows App SDK 2.4
- **Language**: C# / .NET 10
- **Localization**: WinUI3Localizer (Supports runtime hot-switching)
- **Packaging**: MSIX (Self-signed) / Executable installer
- **Platform**: Windows 10 22H2 (19045) and above, Windows 11

---

## 📁 Project Structure

```text
FluentGit/
├── App.xaml / App.xaml.cs           # Application entry, global exception handling, localization init
├── MainWindow.xaml / .cs            # Main window (Mica + custom TitleBar + NavigationView)
├── FluentGit.csproj                 # Project file
├── app.manifest                     # App manifest
├── Package.appxmanifest             # MSIX manifest
├── tools/Building.ps1               # Build script
│
├── Views/                           # Pages
│   ├── RepoPage.xaml / .cs          # Repository home (Skeleton + loading + Git detection)
│   ├── RepoPage.Status.cs           # Change status refresh
│   ├── RepoPage.InfoBar.cs          # InfoBar slide-in/out animations
│   ├── RepoPage.Actions.cs          # Git operation events centralized
│   ├── FilePage.xaml / .cs          # Directory tree browsing + context menu
│   ├── HistoryPage.xaml / .cs       # Commit history + detail dialog
│   ├── ClonePage.xaml / .cs         # Clone page (branch/depth detection)
│   ├── SettingsPage.xaml / .cs      # Settings center
│   └── AboutPage.xaml / .cs         # About page + update check
│
├── Services/                        # Services
│   ├── AppState.cs                  # Global state
│   ├── AppLogger.cs / CrashLogger.cs # Logging & crash dump
│   ├── SettingsService.cs           # JSON config persistence
│   ├── GitPathHelper.cs             # Git path auto-discovery & validation
│   ├── UpdateService.cs             # GitHub Release version check
│   ├── Loc.cs                       # Localization shortcut
│   │
│   ├── GitServer/                   # Modular Git command wrapper
│   │   ├── GitService.cs            # Main entry + RunGit
│   │   ├── GitService.Repository.cs # init / clone
│   │   ├── GitService.Remote.cs     # pull / fetch / push
│   │   ├── GitService.Commit.cs     # add / commit
│   │   ├── GitService.Status.cs     # status / stage / discard
│   │   ├── GitService.Log.cs        # git log
│   │   ├── GitService.Branches.cs   # branch list
│   │   └── GitService.Models.cs     # GitStatusEntry / GitCommit
│   │
│   └── Search/                      # Settings search module
│       ├── SearchEntry.cs
│       └── SearchService.cs
│
├── Strings/                         # Localization resources (.resw)
├── Assets/                          # Icons & screenshots
├── Easteregg/                       # Developer easter eggs (go see for yourself)
└── .vscode/                         # VS Code debug & build configuration
```

---

## 🚀 Build & Run

### Requirements
- Windows 10 22H2 (10.0.19045) or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git for Windows](https://git-scm.com/install/windows)

### Command Line Build
```powershell
# Debug
dotnet build FluentGit.csproj -c Debug -p:Platform=x64

# Release
dotnet build FluentGit.csproj -c Release -p:Platform=x64
```

### Using Build Script
Includes `tools/Building.ps1` which wraps the common flow: kill process → clean → build → run.
```powershell
./tools/Building.ps1 -Run
```
> If you see "cannot be loaded because running scripts is disabled", run: `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`

---

## 📦 Installation & Deployment

Since this is a self-signed package, you need to trust the local certificate for the first installation:

1. Go to Releases and download the latest `.zip` package, then extract it.
2. **Right-click** the `Install-FluentGit.ps1` file and select **"Run with PowerShell"**.
3. Click "Yes" on the UAC prompt, and the script will automatically trust the certificate and silently deploy the MSIX.
4. Search for `FluentGit` in the Start menu to launch.

*(Manual fallback: Double-click the `.cer` file to install into "Trusted Root Certification Authorities", then double-click the `.msix`)*

---

## 🔐 Security

- **Git Path Validation**: Validates real Git executable by running `git version --build-options` and checking output signatures.
- **Signature Logging**: If an Authenticode signature exists, the signer info is logged (does not block non-official signed versions for easier debugging).
- **Offline Validation**: Uses `WTD_CACHE_ONLY_URL_RETRIEVAL`, no network dependency.

---

## 🧘 Developer Easter Egg

A **digital Buddha** is enshrined at the top of the `MainWindow.xaml.cs` constructor to bless the code with no BUGs.
> **Do NOT remove.** Tested: removing it increases BUG rate by 100%. (Just kidding... probably.)

See [`Easteregg/README.en.md`](./Easteregg/README.en.md) for more.

---

## 📄 License

MIT License

---

## 🙏 Credits

- [Git for Windows](https://gitforwindows.org/)
- [Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
- All contributors and users