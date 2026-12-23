
using System;
using System.IO;
using System.Text;

namespace LearningHub.Services;

public static class AppLogger
{
    private static readonly object LockObject = new();

    public static string LogDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LearningHub",
        "Logs");

    public static string LogFilePath => Path.Combine(
        LogDirectory,
        $"learninghub-{DateTime.Now:yyyy-MM-dd}.log");

    public static void Initialize()
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            LogInformation("========== Learning Hub started ==========");
        }
        catch
        {
            // Logging must not prevent application startup.
        }
    }

    public static void LogInformation(string message)
    {
        Write("INFO", message);
    }

    public static void LogWarning(string message)
    {
        Write("WARNING", message);
    }

    public static void LogError(string message, Exception? exception = null)
    {
        var details = exception is null
            ? message
            : $"{message}{Environment.NewLine}{exception}";

        Write("ERROR", details);
    }

    private static void Write(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);

            var entry =
                $"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss.fff zzz}] " +
                $"[{level}] {message}{Environment.NewLine}";

            lock (LockObject)
            {
                File.AppendAllText(
                    LogFilePath,
                    entry,
                    new UTF8Encoding(false));
            }
        }
        catch
        {
            // Never crash the application because logging failed.
        }
    }
}
