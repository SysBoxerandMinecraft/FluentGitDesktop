# FluentGit

<div align="center">
  <img src="docs/img/Icon.png" width="128" height="128" alt="FluentGit Icon">
  <h3>一个基于 WinUI 3 / Windows App SDK 的轻量级 Git 图形客户端</h3>
  <p>追求 Fluent Design 的现代界面与流畅体验，专注日常仓库管理。</p>
  
  [🌐 访问官方网站](https://sysboxerandminecraft.github.io/FluentGit_Webpage/#/) | 
  [📥 下载最新版](https://github.com/SysBoxerandMinecraft/FluentGit-Desktop-Dev/releases)
  
  [English](README.EN.md) | [繁體中文](README.TW.md) | 简体中文
</div>

---

## ✨ 功能特性

| 模块 | 功能 |
|------|------|
| **仓库管理** | 初始化仓库（`git init`）、打开本地仓库、最近打开的仓库列表 |
| **远程同步** | 拉取更新（`git pull`）、获取远程信息（`git fetch`）、冲突基础提示 |
| **提交变更** | 单文件暂存/丢弃、全部暂存（`git add -A`）、提交（`git commit -m`） |
| **目录浏览** | 目录树懒加载、双击打开、右键菜单（打开 / 终端 / 资源管理器 / 复制路径） |
| **设置中心** | 多语言热切换、Git 路径自动查找、编译产物过滤开关、设置项搜索 |
| **主题** | 跟随系统 / 手动切换（Mica / 亚克力 / 纯色），设置持久化 |
| **提示反馈** | 所有操作结果通过 InfoBar 滑入提示，自动消失 |
| **版本更新** | 内置「关于」页面，支持一键检查 GitHub 最新 Release 版本 |

---

## 🖼️ 界面预览

<div align="center">
  <img src="docs/img/界面截图.png" alt="FluentGit 初始界面" width="800">
</div>

---

## 🧱 技术栈

- **UI**：WinUI 3 / Windows App SDK 2.4
- **语言**：C# / .NET 10
- **多语言**：WinUI3Localizer（支持运行时热切换）
- **打包**：MSIX（自签名） / 可执行安装包
- **平台**：Windows 10 22H2（19045）及以上、Windows 11

---

## 📁 项目结构

```text
FluentGit/
├── App.xaml / App.xaml.cs           # 应用入口，全局异常处理，多语言初始化
├── MainWindow.xaml / .cs            # 主窗口（Mica + 自定义 TitleBar + NavigationView）
├── FluentGit.csproj                 # 项目文件
├── app.manifest                     # 应用清单
├── Package.appxmanifest             # MSIX 清单
├── tools/Building.ps1               # 构建脚本
│
├── Views/                           # 页面层
│   ├── RepoPage.xaml / .cs          # 仓库主页（骨架 + 加载 + Git 检测）
│   ├── RepoPage.Status.cs           # 变更状态刷新
│   ├── RepoPage.InfoBar.cs          # InfoBar 滑入滑出动画
│   ├── RepoPage.Actions.cs          # Git 操作事件集中处理
│   ├── FilePage.xaml / .cs          # 目录树浏览 + 右键菜单
│   ├── HistoryPage.xaml / .cs       # 提交历史 + 详情对话框
│   ├── ClonePage.xaml / .cs         # 克隆页面（分支/深度探测）
│   ├── SettingsPage.xaml / .cs      # 设置中心
│   └── AboutPage.xaml / .cs         # 关于页面 + 版本更新检查
│
├── Services/                        # 服务层
│   ├── AppState.cs                  # 全局状态
│   ├── AppLogger.cs / CrashLogger.cs # 日志与崩溃落盘
│   ├── SettingsService.cs           # JSON 配置持久化
│   ├── GitPathHelper.cs             # Git 路径自动查找与验证
│   ├── UpdateService.cs             # GitHub Release 版本检测
│   ├── Loc.cs                       # 多语言快捷入口
│   │
│   ├── GitServer/                   # Git 命令模块化封装
│   │   ├── GitService.cs            # 主入口 + RunGit
│   │   ├── GitService.Repository.cs # init / clone
│   │   ├── GitService.Remote.cs     # pull / fetch / push
│   │   ├── GitService.Commit.cs     # add / commit
│   │   ├── GitService.Status.cs     # status / stage / discard
│   │   ├── GitService.Log.cs        # git log
│   │   ├── GitService.Branches.cs   # branch 列表
│   │   └── GitService.Models.cs     # GitStatusEntry / GitCommit
│   │
│   └── Search/                      # 设置项搜索模块
│       ├── SearchEntry.cs
│       └── SearchService.cs
│
├── Strings/                         # 多语言资源 (.resw)
├── Assets/                          # 图标与截图资源
├── Easteregg/                       # 开发者彩蛋（自己去看）
└── .vscode/                         # VS Code 调试与构建配置
```

---

## 🚀 构建与运行

### 环境要求
- Windows 10 22H2 (10.0.19045) 或更高
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Git for Windows](https://git-scm.com/install/windows)

### 命令行构建
```powershell
# Debug
dotnet build FluentGit.csproj -c Debug -p:Platform=x64

# Release
dotnet build FluentGit.csproj -c Release -p:Platform=x64
```

### 使用构建脚本
仓库附带 `tools/Building.ps1`，封装了「杀进程 → clean → build → run」的流程。
```powershell
./tools/Building.ps1 -Run
```
> 若提示脚本被禁止运行，请先执行：`Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`

---

## 📦 安装与部署

由于当前为自签名测试包，首次安装需要信任本地证书：

1. 前往 Releases 页面下载最新的 `.zip` 压缩包并解压。
2. **右键**点击 `Install-FluentGit.ps1` 文件，选择 **“使用 PowerShell 运行”**。
3. 在弹出的 UAC 提示中点击“是”，脚本会自动为你信任证书并静默部署 MSIX。
4. 在开始菜单搜索 `FluentGit` 即可启动。

*(备用手动安装：双击包内 `.cer` 安装到“受信任的根证书颁发机构”，再双击 `.msix` 安装)*

---

## 🔐 安全说明

- **Git 路径安全校验**：通过执行 `git version --build-options` 做特征校验，确保是真实的 Git 可执行文件。
- **签名记录**：若存在 Authenticode 数字签名，将在底层日志中记录签名者信息（不拦截非官方签名版本，方便开发调试）。
- **不联网校验**：签名验证使用 `WTD_CACHE_ONLY_URL_RETRIEVAL`，不依赖网络。

---

## 🧘 开发者彩蛋

`MainWindow.xaml.cs` 的构造函数顶部供奉了一尊 **电子佛祖**，用于保佑代码无 BUG。
> **请勿移除**。实测移除后 BUG 率上升 100%。（开玩笑的……大概）

更多彩蛋见 [`Easteregg/README.md`](./Easteregg/README.md)。

---

## 📄 开源协议

MIT License

---

## 🙏 鸣谢

- [Git for Windows](https://gitforwindows.org/)
- [Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
- 所有贡献者与用户