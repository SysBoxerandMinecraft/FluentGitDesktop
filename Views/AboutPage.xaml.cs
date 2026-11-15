using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Reflection;
using System.Threading.Tasks;
using FluentGit.Services;

namespace FluentGit.Views;

public sealed partial class AboutPage : Page
{
    public AboutPage()
    {
        InitializeComponent();
        LoadAppVersion();
    }

    private void LoadAppVersion()
    {
        try
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version != null)
            {
                AppVersionText.Text = $"v{version.Major}.{version.Minor}.{version.Build}";
            }
        }
        catch
        {
            AppVersionText.Text = "v0.0.1";
        }
    }

    private async void CheckUpdateBtn_Click(object sender, RoutedEventArgs e)
    {
        CheckUpdateBtn.IsEnabled = false;
        CheckUpdateBtn.Content = App.Localizer.GetLocalizedString("AboutChecking");

        try
        {
            var latestRelease = await UpdateService.CheckForUpdateAsync();

            if (latestRelease == null)
            {
                await ShowDialogAsync(App.Localizer.GetLocalizedString("CommonInfo"), App.Localizer.GetLocalizedString("AboutLatest"));
                return;
            }

            string content = string.Format(App.Localizer.GetLocalizedString("AboutNewVersionMsg"), latestRelease.TagName, UpdateService.CurrentVersion);
            
            var dialog = new ContentDialog
            {
                Title = App.Localizer.GetLocalizedString("AboutNewVersionTitle"),
                Content = content,
                PrimaryButtonText = App.Localizer.GetLocalizedString("AboutGoToDownload"),
                CloseButtonText = App.Localizer.GetLocalizedString("CommonCancel"),
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                await Windows.System.Launcher.LaunchUriAsync(new Uri(latestRelease.HtmlUrl));
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error("AboutPage", $"检查更新异常: {ex.Message}");
            await ShowDialogAsync(App.Localizer.GetLocalizedString("CommonError"), App.Localizer.GetLocalizedString("AboutUpdateFailed"));
        }
        finally
        {
            CheckUpdateBtn.IsEnabled = true;
            CheckUpdateBtn.Content = App.Localizer.GetLocalizedString("AboutCheckUpdate");
        }
    }

    private async Task ShowDialogAsync(string title, string message)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            CloseButtonText = App.Localizer.GetLocalizedString("CommonOK"),
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = this.XamlRoot
        };
        await dialog.ShowAsync();
    }
}