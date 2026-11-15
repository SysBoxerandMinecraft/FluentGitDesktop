using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace FluentGit.Services;

public static class AppLogger
{
    private const string Prefix = "[FluentGit]";

    // 【修复】改用 LocalApplicationData
    private static readonly string LogDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FluentGit", "logs");
    private static readonly string LogFile = Path.Combine(LogDir, "app.log");

    private static readonly object _lock = new();
    private static bool _fileLoggingEnabled = true;

    static AppLogger()
    {
        try { Directory.CreateDirectory(LogDir); }
        catch { _fileLoggingEnabled = false; }
    }

    public static void OK(string tag, string message)      => Write("OK     ", tag, message);
    public static void Warning(string tag, string message) => Write("Warning", tag, message);
    public static void Error(string tag, string message)   => Write("Error  ", tag, message);
    public static void Info(string tag, string message)    => Write("Info   ", tag, message);

    private static void Write(string level, string tag, string message)
    {
        string line = $"{Prefix} [{level}] [{tag}] {message}";
        Debug.WriteLine(line);
        Console.WriteLine(line);

        if (!_fileLoggingEnabled) return;

        try
        {
            string timestamped = $"[{DateTime.Now:HH:mm:ss.fff}] {line}\n";
            lock (_lock)
            {
                File.AppendAllText(LogFile, timestamped, Encoding.UTF8);
            }
        }
        catch { }
    }
}