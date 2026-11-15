using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;
using System.Threading.Tasks;
using FluentGit.Services;

namespace FluentGit.Views;

public sealed partial class RepoPage
{
    // ========== 通用 Git 操作执行器 ==========
    private async Task ExecuteGitOperationAsync(
        string operationName,
        Func<string, string, Task<(bool Success, string Message)>> action,
        Action? onSuccess = null,
        string? startMessage = null)
    {
        if (_isBusy) return;

        var repoPath = AppState.CurrentRepoPath;
        if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(repoPath))
        {
            ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoErrNoRepo"), InfoBarSeverity.Error);
            return;
        }

        var settings = SettingsService.Load();
        string? gitPath = settings.GitPath;
        if (string.IsNullOrEmpty(gitPath) || !File.Exists(gitPath))
        {
            ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoErrGitPath"), InfoBarSeverity.Error);
            return;
        }

        try
        {
            _isBusy = true;
            if (!string.IsNullOrEmpty(startMessage))
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonInfo"), startMessage, InfoBarSeverity.Informational);

            var result = await action(gitPath, repoPath);

            if (result.Success)
            {
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonSuccess"), result.Message, InfoBarSeverity.Success);
                onSuccess?.Invoke();
            }
            else
            {
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), result.Message, InfoBarSeverity.Error);
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"{operationName} 异常: {ex.Message}");
            ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), string.Format(App.Localizer.GetLocalizedString("RepoErrActionFailed"), ex.Message), InfoBarSeverity.Error);
        }
        finally
        {
            _isBusy = false;
        }
    }

    // ========== 初始化仓库 ==========
    private void OnInitRepository(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        string path = RepoPathTextBox.Text.Trim();
        if (string.IsNullOrEmpty(path)) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonWarning"), App.Localizer.GetLocalizedString("RepoErrInitPath"), InfoBarSeverity.Warning); return; }
        if (!Directory.Exists(path)) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoErrInitNotExist"), InfoBarSeverity.Error); return; }
        if (GitService.IsGitRepository(path)) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonInfo"), App.Localizer.GetLocalizedString("RepoErrInitAlready"), InfoBarSeverity.Informational); return; }

        var settings = SettingsService.Load();
        string? gitPath = settings.GitPath;
        if (string.IsNullOrEmpty(gitPath) || !File.Exists(gitPath)) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoErrGitPath"), InfoBarSeverity.Error); return; }

        try
        {
            _isBusy = true;
            bool success = GitService.InitRepository(gitPath, path);
            if (success) ShowInfoBar(App.Localizer.GetLocalizedString("CommonSuccess"), string.Format(App.Localizer.GetLocalizedString("RepoInitSuccess"), path), InfoBarSeverity.Success);
            else ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoInitFailed"), InfoBarSeverity.Error);
        }
        catch (Exception ex) { AppLogger.Error(TAG, $"git init 异常: {ex.Message}"); ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), ex.Message, InfoBarSeverity.Error); }
        finally { _isBusy = false; }
    }

    // ========== 打开仓库 ==========
    private async void OnOpenRepo(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        try
        {
            _isBusy = true;
            var folderPicker = new Windows.Storage.Pickers.FolderPicker();
            folderPicker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.ComputerFolder;
            folderPicker.FileTypeFilter.Add("*");
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);
            var folder = await folderPicker.PickSingleFolderAsync();
            if (folder == null) return;

            string repoPath = folder.Path;
            if (GitService.IsGitRepository(repoPath))
            {
                AppState.SetRepository(repoPath);
                SettingsService.AddRecentRepo(repoPath);
                RepoActionsPanel.Visibility = Visibility.Collapsed;
                RepoNameDisplay.Text = Path.GetFileName(repoPath);
                RepoNameDisplay.Visibility = Visibility.Visible;
                UpdateCloneUI();
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonSuccess"), string.Format(App.Localizer.GetLocalizedString("RepoOpenSuccess"), Path.GetFileName(repoPath)), InfoBarSeverity.Success);
            }
            else
            {
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("RepoOpenNotGit"), InfoBarSeverity.Error);
            }
        }
        catch (Exception ex) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), ex.Message, InfoBarSeverity.Error); }
        finally { _isBusy = false; }
    }

    // ========== 拉取更新 ==========
    private async void OnPullRepository(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        var repoPath = AppState.CurrentRepoPath;
        if (string.IsNullOrEmpty(repoPath)) return;
        var settings = SettingsService.Load();
        string? gitPath = settings.GitPath;
        if (string.IsNullOrEmpty(gitPath)) return;

        try
        {
            _isBusy = true;
            ShowInfoBar(App.Localizer.GetLocalizedString("CommonInfo"), App.Localizer.GetLocalizedString("RepoStatusPulling"), InfoBarSeverity.Informational);
            var result = await Task.Run(() => GitService.PullRepository(gitPath, repoPath));

            if (result.Success)
            {
                ShowInfoBar(App.Localizer.GetLocalizedString("CommonSuccess"), result.Message, InfoBarSeverity.Success);
                _ = RefreshChangeStatusAsync();
            }
            else
            {
                var conflicts = await Task.Run(() => GitService.GetConflictedFiles(gitPath, repoPath));
                if (conflicts.Count > 0) await ShowConflictDialogAsync(repoPath, conflicts);
                else ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), result.Message, InfoBarSeverity.Error);
            }
        }
        catch (Exception ex) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonError"), string.Format(App.Localizer.GetLocalizedString("RepoErrActionFailed"), ex.Message), InfoBarSeverity.Error); }
        finally { _isBusy = false; }
    }

    // ========== 获取远程信息 ==========
    private async void OnFetchRepository(object sender, RoutedEventArgs e)
    {
        await ExecuteGitOperationAsync("OnFetchRepository", async (git, repo) => { var r = await Task.Run(() => GitService.FetchRepository(git, repo)); return (r.Success, r.Message); }, startMessage: App.Localizer.GetLocalizedString("RepoStatusFetching"));
    }

    // ========== 全部暂存 ==========
    private async void OnAddAll(object sender, RoutedEventArgs e)
    {
        await ExecuteGitOperationAsync("OnAddAll", async (git, repo) => { var r = await Task.Run(() => GitService.AddAll(git, repo)); return (r.Success, r.Message); }, onSuccess: () => _ = RefreshChangeStatusAsync());
    }

    // ========== 提交 ==========
    private async void OnCommit(object sender, RoutedEventArgs e)
    {
        string message = CommitMessageTextBox.Text.Trim();
        if (string.IsNullOrEmpty(message)) { ShowInfoBar(App.Localizer.GetLocalizedString("CommonWarning"), App.Localizer.GetLocalizedString("RepoErrNoCommitMsg"), InfoBarSeverity.Warning); return; }
        await ExecuteGitOperationAsync("OnCommit", async (git, repo) => { var r = await Task.Run(() => GitService.Commit(git, repo, message)); return (r.Success, r.Message); }, onSuccess: () => { CommitMessageTextBox.Text = ""; _ = RefreshChangeStatusAsync(); });
    }

    private void OnRefreshChangeStatus(object sender, RoutedEventArgs e) => _ = RefreshChangeStatusAsync();

    // ========== 推送 ==========
    private async void OnPushRepository(object sender, RoutedEventArgs e)
    {
        await ExecuteGitOperationAsync("OnPushRepository", async (git, repo) => { var r = await Task.Run(() => GitService.PushRepository(git, repo)); return (r.Success, r.Message); }, startMessage: App.Localizer.GetLocalizedString("RepoStatusPushing"));
    }

    // ========== 暂存单个文件 ==========
    private async void OnStageSingleFileClick(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        if (sender is Button btn && btn.Tag is string filePath)
        {
            var gitPath = SettingsService.Load().GitPath;
            var repoPath = AppState.CurrentRepoPath;
            if (string.IsNullOrEmpty(gitPath) || string.IsNullOrEmpty(repoPath)) return;

            _isBusy = true;
            await Task.Run(() => GitService.StageFile(gitPath, repoPath, filePath));
            _isBusy = false;
            _ = RefreshChangeStatusAsync();
        }
    }

    // ========== 放弃单个文件的修改 ==========
    private async void OnDiscardSingleFileClick(object sender, RoutedEventArgs e)
    {
        if (_isBusy) return;
        if (sender is Button btn && btn.Tag is string filePath)
        {
            var dialog = new ContentDialog
            {
                Title = App.Localizer.GetLocalizedString("RepoDiscardConfirmTitle"),
                Content = string.Format(App.Localizer.GetLocalizedString("RepoDiscardConfirmDesc"), filePath),
                PrimaryButtonText = App.Localizer.GetLocalizedString("RepoDiscardBtnYes"),
                CloseButtonText = App.Localizer.GetLocalizedString("RepoDiscardBtnNo"),
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                var gitPath = SettingsService.Load().GitPath;
                var repoPath = AppState.CurrentRepoPath;
                if (string.IsNullOrEmpty(gitPath) || string.IsNullOrEmpty(repoPath)) return;

                _isBusy = true;
                await Task.Run(() => GitService.DiscardChanges(gitPath, repoPath, filePath));
                _isBusy = false;
                _ = RefreshChangeStatusAsync();
            }
        }
    }
}