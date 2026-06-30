using SafeCleaner.Models;
using SafeCleaner.Scanners;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace SafeCleaner.Services;

public interface IScannerService
{
    Task<ScanResult> ScanAllAsync(
        IProgress<ScanProgress>? progress = null,
        CancellationToken ct = default);
}

public class ScannerService : IScannerService
{
    private readonly IEnumerable<IScannerTarget> _scanners;
    private readonly ILogger<ScannerService> _logger;

    public ScannerService(IEnumerable<IScannerTarget> scanners, ILogger<ScannerService> logger)
    {
        _scanners = scanners;
        _logger = logger;
    }

    public async Task<ScanResult> ScanAllAsync(
        IProgress<ScanProgress>? progress = null,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new ScanResult();
        var scannerList = _scanners.ToList();

        _logger.LogInformation("Starting scan of {Count} categories", scannerList.Count);

        // Run scanners sequentially to avoid disk contention and provide clear progress
        foreach (var scanner in scannerList)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                progress?.Report(new ScanProgress
                {
                    CategoryId = scanner.CategoryId,
                    Status = ScanStatus.Scanning,
                    CurrentPath = $"Scanning {scanner.CategoryName}..."
                });

                var category = await scanner.ScanAsync(progress, ct);
                result.Categories.Add(category);

                _logger.LogInformation("Scanned {Category}: {Size} bytes in {Files} files",
                    scanner.CategoryName, category.SizeBytes, category.FileCount);
            }
            catch (OperationCanceledException)
            {
                result.WasCancelled = true;
                _logger.LogInformation("Scan cancelled during {Category}", scanner.CategoryName);
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scanning {Category}", scanner.CategoryName);
                result.Categories.Add(new CleanupCategory
                {
                    Id = scanner.CategoryId,
                    Name = scanner.CategoryName,
                    IconGlyph = scanner.IconGlyph,
                    Status = ScanStatus.Error
                });
            }
        }

        stopwatch.Stop();
        result.Duration = stopwatch.Elapsed;

        _logger.LogInformation("Scan completed in {Duration}. Total recoverable: {Size} bytes",
            result.Duration, result.TotalRecoverableBytes);

        return result;
    }
}
