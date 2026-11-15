using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

namespace FluentGit.Services;

public class AppSettings
{
    public string? GitPath { get; set; }
    public string? GitHash { get; set; }
    public string? AppTheme { get; set; }
    public bool FilterBuildArtifacts { get; set; } = true;
    public string? BackdropType { get; set; }
    public string? Language { get; set; } = "zh-CN"; 
    public List<string> RecentRepos { get; set; } = new();
}

public static class SettingsService
{
    private const string TAG = "SettingsService";

    // 【修复】改用 LocalApplicationData
    private static readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FluentGit",
        "settings.json"
    );

    static SettingsService()
    {
        try
        {
            var dir = Path.GetDirectoryName(_settingsPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"创建设置目录失败: {ex.Message}");
        }
    }

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                string json = File.ReadAllText(_settingsPath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                if (settings != null)
                {
                    if (string.IsNullOrEmpty(settings.Language)) settings.Language = "zh-CN";
                    settings.RecentRepos = settings.RecentRepos.Where(Directory.Exists).ToList();
                    return settings;
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"读取设置失败: {ex.Message}");
        }
        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });

        for (int i = 0; i < 3; i++)
        {
            try
            {
                var dir = Path.GetDirectoryName(_settingsPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(_settingsPath, json);
                return; 
            }
            catch (Exception ex)
            {
                if (i == 2) AppLogger.Error(TAG, $"保存设置彻底失败: {ex.Message}");
                Thread.Sleep(100); 
            }
        }
    }

    public static void AddRecentRepo(string path)
    {
        if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return;
        
        var settings = Load();
        settings.RecentRepos.RemoveAll(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase));
        settings.RecentRepos.Insert(0, path);
        if (settings.RecentRepos.Count > 8)
            settings.RecentRepos = settings.RecentRepos.Take(8).ToList();
        Save(settings);
    }
}