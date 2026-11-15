using System;
using System.IO;

namespace FluentGit.Services;

public static class AppState
{
    public static string? CurrentRepoPath { get; private set; }
    public static string? GitPath { get; private set; }

    public static bool IsRepoOpen =>
        !string.IsNullOrEmpty(CurrentRepoPath) && Directory.Exists(CurrentRepoPath);

    public static bool IsGitReady =>
        !string.IsNullOrEmpty(GitPath) && File.Exists(GitPath);

    public static event Action? RepoChanged;

    public static void SetRepository(string? path)
    {
        CurrentRepoPath = path;
        RepoChanged?.Invoke();
    }

    // 【修复】删除了无用的 SetGitPath 和 LoadFromSettings
}