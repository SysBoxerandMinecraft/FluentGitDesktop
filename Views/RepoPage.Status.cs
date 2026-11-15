using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentGit.Services;

namespace FluentGit.Views;

public sealed partial class RepoPage
{
    private async Task RefreshChangeStatusAsync()
    {
        var repoPath = AppState.CurrentRepoPath;
        if (string.IsNullOrEmpty(repoPath) || !Directory.Exists(repoPath))
        {
            ChangeStatusText.Text = App.Localizer.GetLocalizedString("RepoStatusUnopened");
            StatusListView.ItemsSource = null;
            return;
        }

        var settings = SettingsService.Load();
        string? gitPath = settings.GitPath;
        if (string.IsNullOrEmpty(gitPath) || !File.Exists(gitPath))
        {
            ChangeStatusText.Text = App.Localizer.GetLocalizedString("RepoErrGitPath");
            StatusListView.ItemsSource = null;
            return;
        }

        try
        {
            ChangeStatusText.Text = App.Localizer.GetLocalizedString("RepoStatusReading");

            var entries = await Task.Run(() => GitService.GetStatus(repoPath, gitPath));

            if (entries.Count == 0)
            {
                ChangeStatusText.Text = App.Localizer.GetLocalizedString("RepoClean");
                StatusListView.ItemsSource = null;
            }
            else
            {
                // 去除了硬编码，使用 App.Localizer 获取
                ChangeStatusText.Text = string.Format(App.Localizer.GetLocalizedString("RepoStatusChangedCount"), entries.Count);
                StatusListView.ItemsSource = entries;
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"RefreshChangeStatus 异常: {ex.Message}");
            ChangeStatusText.Text = App.Localizer.GetLocalizedString("RepoStatusReadFailed");
        }
    }

    private void UpdateCloneUI()
    {
        var repoPath = AppState.CurrentRepoPath;
        bool isRepoOpen = !string.IsNullOrEmpty(repoPath) && Directory.Exists(repoPath);
        if (isRepoOpen)
        {
            RepoOpsPanel.Visibility = Visibility.Visible;
            CommitPanel.Visibility = Visibility.Visible;
            _ = RefreshChangeStatusAsync();
        }
        else
        {
            RepoOpsPanel.Visibility = Visibility.Collapsed;
            CommitPanel.Visibility = Visibility.Collapsed;
        }
    }
}