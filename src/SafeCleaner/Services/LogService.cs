using SafeCleaner.Constants;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Services;

public interface ILogService
{
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? ex = null);
    Task<string> ExportLogsAsync(string destinationPath);
    string GetLogsDirectory();
}

public class LogService : ILogService
{
    private readonly ILogger<LogService> _logger;

    public LogService(ILogger<LogService> logger)
    {
        _logger = logger;
    }

    public void LogInfo(string message) => _logger.LogInformation("{Message}", message);

    public void LogWarning(string message) => _logger.LogWarning("{Message}", message);

    public void LogError(string message, Exception? ex = null)
    {
        if (ex != null)
            _logger.LogError(ex, "{Message}", message);
        else
            _logger.LogError("{Message}", message);
    }

    public async Task<string> ExportLogsAsync(string destinationPath)
    {
        var logsDir = AppConstants.LogsDirectory;
        if (!Directory.Exists(logsDir))
            return string.Empty;

        var exportDir = Path.Combine(destinationPath, $"SafeCleaner_Logs_{DateTime.Now:yyyyMMdd_HHmmss}");
        Directory.CreateDirectory(exportDir);

        foreach (var logFile in Directory.GetFiles(logsDir, "*.log"))
        {
            var destFile = Path.Combine(exportDir, Path.GetFileName(logFile));
            await Task.Run(() => File.Copy(logFile, destFile, true));
        }

        return exportDir;
    }

    public string GetLogsDirectory() => AppConstants.LogsDirectory;
}
