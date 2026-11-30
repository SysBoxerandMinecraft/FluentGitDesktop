using Microsoft.UI.Xaml;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentGit.Services;
using Windows.Globalization;
using Windows.System.UserProfile;
using WinUI3Localizer;

namespace FluentGit;

public partial class App : Application
{
    private const string FallbackLanguage = "en-US";

    private static readonly string[] _supportedLanguages = GetSupportedLanguages();
    private static string _startupLanguage = FallbackLanguage;

    private Window? _window;
    public static MainWindow? MainWindow { get; private set; }

    /// <summary>
    /// WinUI3Localizer 的全局实例（未初始化时是 NullLocalizer，不会抛异常）。
    /// 属性名与 WinUI3Localizer.Localizer 静态类同名，本类内部必须用 global:: 全限定。
    /// </summary>
    public static ILocalizer Localizer => global::WinUI3Localizer.Localizer.Get();

    [SuppressMessage("Design", "CA1031", Justification = "启动语言初始化必须容错，任何 WinRT 异常都不能阻止应用启动。")]
    public App()
    {
        // 清空上次运行写入的语言覆盖，确保后续读到的是系统当前首选语言。
        // 必须在任何 settings 读取、InitializeComponent 和 Languages 访问之前执行。
        try
        {
            ApplicationLanguages.PrimaryLanguageOverride = "";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 清空语言覆盖失败: {ex.Message}");
        }

        _startupLanguage = ResolveStartupLanguage();
        ApplyStartupLanguage(_startupLanguage);

        // 必须在此之后初始化组件
        InitializeComponent();

        UnhandledException += OnUnhandledException;
    }

    [SuppressMessage("Design", "CA1031", Justification = "启动语言写回必须容错，任何 WinRT 异常都不能阻止应用启动。")]
    private static void ApplyStartupLanguage(string language)
    {
        // 写回覆盖值，让 DatePicker、文件对话框、右键菜单等系统内置控件跟随应用语言。
        try
        {
            ApplicationLanguages.PrimaryLanguageOverride = language;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 写回语言覆盖失败: {ex.Message}");
        }

        try
        {
            // 强制修改当前线程的语言区域（对付 WinUI 3 的 XAML 资源加载）
            var culture = new CultureInfo(language);
            Thread.CurrentThread.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;

            System.Diagnostics.Debug.WriteLine($"[FluentGit] 启动语言: {language}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 应用语言设置失败: {ex.Message}");
        }
    }

    private static string ResolveStartupLanguage()
    {
        string? sysLang = GetSystemPreferredLanguage();
        if (string.IsNullOrEmpty(sysLang))
            return FallbackLanguage;

        try
        {
            // 父级链从最具体到最宽泛，第一个命中的就是最优匹配。
            var culture = new CultureInfo(sysLang);
            while (!string.IsNullOrEmpty(culture.Name))
            {
                string? hit = _supportedLanguages.FirstOrDefault(
                    s => s.Equals(culture.Name, StringComparison.OrdinalIgnoreCase));
                if (hit != null)
                    return hit;

                // 系统标签可能比目录名更具体（如 zh-Hans-CN 对 zh-CN），
                // 再检查支持语言的父级链是否包含当前系统标签。
                hit = _supportedLanguages.FirstOrDefault(
                    s => IsLanguageInParentChain(s, culture.Name));
                if (hit != null)
                    return hit;

                culture = culture.Parent;
            }
        }
        catch (CultureNotFoundException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 无法解析系统语言 {sysLang}: {ex.Message}");
        }

        return FallbackLanguage;
    }

    private static bool IsLanguageInParentChain(string language, string tag)
    {
        try
        {
            var culture = new CultureInfo(language);
            while (!string.IsNullOrEmpty(culture.Name))
            {
                if (culture.Name.Equals(tag, StringComparison.OrdinalIgnoreCase))
                    return true;

                culture = culture.Parent;
            }
        }
        catch (CultureNotFoundException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 无法解析支持语言 {language}: {ex.Message}");
        }

        return false;
    }

    [SuppressMessage("Design", "CA1031", Justification = "系统语言 API 在受限环境下可能抛异常，必须回退到另一来源或默认语言。")]
    private static string? GetSystemPreferredLanguage()
    {
        try
        {
            if (ApplicationLanguages.Languages.Count > 0)
                return ApplicationLanguages.Languages[0];
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 读取 ApplicationLanguages 失败: {ex.Message}");
        }

        try
        {
            if (GlobalizationPreferences.Languages.Count > 0)
                return GlobalizationPreferences.Languages[0];
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 读取 GlobalizationPreferences 失败: {ex.Message}");
        }

        return null;
    }

    [SuppressMessage("Design", "CA1031", Justification = "语言目录枚举失败时必须回退到 en-US，不能因文件系统异常阻止启动。")]
    private static string[] GetSupportedLanguages()
    {
        try
        {
            string stringsFolderPath = Path.Combine(AppContext.BaseDirectory, "Strings");
            if (Directory.Exists(stringsFolderPath) is false)
                return new[] { FallbackLanguage };

            string[] languages = Directory.GetDirectories(stringsFolderPath)
                .Select(directory => Path.GetFileName(directory))
                .OfType<string>()
                .ToArray();

            return languages.Length > 0 ? languages : new[] { FallbackLanguage };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[FluentGit] 枚举支持语言失败: {ex.Message}");
            return new[] { FallbackLanguage };
        }
    }

    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        if (e.Exception is ArgumentException argEx && argEx.Message.Contains("FontFamily", StringComparison.OrdinalIgnoreCase))
        {
            e.Handled = true;
            return;
        }
        CrashLogger.Log("UI", e.Exception);
        AppLogger.Error("App", $"未处理异常: {e.Message}");
        e.Handled = true;
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        await InitializeLocalizerAsync();

        var window = new MainWindow();
        MainWindow = window;
        _window = window;
        window.Activate();
    }

    [SuppressMessage("Design", "CA1031", Justification = "本地化资源初始化失败时必须回退到默认语言，不能阻止应用启动。")]
    private static async Task InitializeLocalizerAsync()
    {
        try
        {
            // 非打包应用：使用 exe 旁边的 Strings 文件夹（csproj 已把 Strings\**\*.resw 复制到输出目录）
            string stringsFolderPath = Path.Combine(AppContext.BaseDirectory, "Strings");
            if (Directory.Exists(stringsFolderPath) is false)
            {
                AppLogger.Error("App", $"Localizer 初始化失败: 找不到语言资源目录 {stringsFolderPath}");
                return;
            }

            ILocalizer localizer = await new LocalizerBuilder()
                .AddStringResourcesFolderForLanguageDictionaries(stringsFolderPath)
                .SetOptions(options =>
                {
                    options.DefaultLanguage = FallbackLanguage;
                })
                .Build();

            // Build() 内部先把语言设为 DefaultLanguage，这里再切到启动时解析出的语言。
            await localizer.SetLanguage(_startupLanguage);
        }
        catch (Exception ex)
        {
            AppLogger.Error("App", $"Localizer 初始化失败: {ex.Message}");
        }
    }
}
