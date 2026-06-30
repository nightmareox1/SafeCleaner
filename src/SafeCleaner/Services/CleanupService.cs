using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Scanners;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace SafeCleaner.Services;

public interface ICleanupService
{
    Task<CleanupResult> CleanAsync(
        List<CleanupCategory> selectedCategories,
        IProgress<CleanProgress>? progress = null,
        CancellationToken ct = default);
}

public class CleanupService : ICleanupService
{
    private readonly IEnumerable<IScannerTarget> _scanners;
    private readonly IHistoryService _historyService;
    private readonly ILogger<CleanupService> _logger;

    public CleanupService(
        IEnumerable<IScannerTarget> scanners,
        IHistoryService historyService,
        ILogger<CleanupService> logger)
    {
        _scanners = scanners;
        _historyService = historyService;
        _logger = logger;
    }

    public async Task<CleanupResult> CleanAsync(
        List<CleanupCategory> selectedCategories,
        IProgress<CleanProgress>? progress = null,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new CleanupResult();
        var scannerLookup = _scanners.ToDictionary(s => s.CategoryId);
        var hasErrors = false;

        _logger.LogInformation("Starting cleanup of {Count} categories", selectedCategories.Count);

        var totalFiles = selectedCategories.Sum(c => c.FileCount);
        var processedFiles = 0;

        foreach (var category in selectedCategories)
        {
            ct.ThrowIfCancellationRequested();

            if (!scannerLookup.TryGetValue(category.Id, out var scanner))
                continue;

            try
            {
                var cleanProgress = new Progress<CleanProgress>(p =>
                {
                    p.TotalFiles = totalFiles;
                    p.FilesRemoved = processedFiles + p.FilesRemoved;
                    progress?.Report(p);
                });

                var categoryResult = await scanner.CleanAsync(cleanProgress, ct);
                result.CategoryResults.Add(categoryResult);
                result.BytesRecovered += categoryResult.BytesRecovered;
                result.FilesRemoved += categoryResult.FilesRemoved;
                processedFiles += categoryResult.FilesRemoved + categoryResult.FilesSkipped;

                if (categoryResult.Errors.Count > 0)
                {
                    hasErrors = true;
                    result.Errors.AddRange(categoryResult.Errors);
                }

                _logger.LogInformation("Cleaned {Category}: {Bytes} bytes recovered, {Files} files removed",
                    category.Name, categoryResult.BytesRecovered, categoryResult.FilesRemoved);
            }
            catch (OperationCanceledException)
            {
                result.Status = CleanupStatus.Cancelled;
                _logger.LogInformation("Cleanup cancelled during {Category}", category.Name);
                break;
            }
            catch (Exception ex)
            {
                hasErrors = true;
                _logger.LogError(ex, "Error cleaning {Category}", category.Name);
                result.Errors.Add($"{category.Name}: {ex.Message}");
            }
        }

        stopwatch.Stop();
        result.Duration = stopwatch.Elapsed;
        result.CleanupDate = DateTime.Now;

        if (result.Status != CleanupStatus.Cancelled)
            result.Status = hasErrors ? CleanupStatus.Partial : CleanupStatus.Success;

        // Record in history
        await _historyService.AddEntryAsync(new CleanupHistoryEntry
        {
            Date = result.CleanupDate,
            CleanupType = result.CleanupType,
            BytesRecovered = result.BytesRecovered,
            FilesRemoved = result.FilesRemoved,
            Duration = result.Duration,
            Status = result.Status
        });

        _logger.LogInformation("Cleanup completed: {Bytes} bytes recovered, {Files} files removed in {Duration}",
            result.BytesRecovered, result.FilesRemoved, result.Duration);

        return result;
    }
}
