using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace FluentGit.Services;

public static partial class GitService
{
    private const string TAG = "GitService";

    // ========== 是否为 Git 仓库 ==========
    public static bool IsGitRepository(string directory)
    {
        try
        {
            return Directory.Exists(Path.Combine(directory, ".git"));
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"IsGitRepository 异常: {ex.Message}");
            return false;
        }
    }

    // ========== 是否配置了远程 ==========
    public static bool HasRemote(string gitExePath, string repoPath)
    {
        try
        {
            var (code, output, _) = RunGit(gitExePath, new[] { "remote" }, repoPath);
            bool hasRemote = code == 0 && !string.IsNullOrWhiteSpace(output);
            AppLogger.Info(TAG, $"HasRemote: {hasRemote} ({repoPath})");
            return hasRemote;
        }
        catch (Exception ex)
        {
            AppLogger.Error(TAG, $"HasRemote 异常: {ex.Message}");
            return false;
        }
    }

    // ========== 通用：执行 git 命令并返回结果 ==========
    private static (int ExitCode, string Output, string Error) RunGit(
        string gitExePath,
        IEnumerable<string> args,
        string workingDirectory)
    {
        var psi = new ProcessStartInfo(gitExePath)
        {
            WorkingDirectory = workingDirectory,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var a in args)
            psi.ArgumentList.Add(a);

        using var process = new Process { StartInfo = psi };
        process.Start();

        // 【修复死锁】异步读取输出和错误流
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        process.WaitForExit();

        return (process.ExitCode, outputTask.Result, errorTask.Result);
    }
}