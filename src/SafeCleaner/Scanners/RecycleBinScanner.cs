using System.Runtime.InteropServices;
using SafeCleaner.Models;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class RecycleBinScanner : IScannerTarget
{
    private readonly ILogger<RecycleBinScanner> _logger;

    public RecycleBinScanner(ILogger<RecycleBinScanner> logger) => _logger = logger;

    public string CategoryId => "recycle_bin";
    public string CategoryName => "Recycle Bin";
    public string IconGlyph => "\uE74D";

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHQUERYRBINFO
    {
        public int cbSize;
        public long i64Size;
        public long i64NumItems;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHQueryRecycleBin(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

    private const uint SHERB_NOCONFIRMATION = 0x00000001;
    private const uint SHERB_NOPROGRESSUI = 0x00000002;
    private const uint SHERB_NOSOUND = 0x00000004;

    public Task<CleanupCategory> ScanAsync(IProgress<ScanProgress>? progress, CancellationToken ct)
    {
        var category = new CleanupCategory
        {
            Id = CategoryId,
            Name = CategoryName,
            IconGlyph = IconGlyph,
            Status = ScanStatus.Scanning
        };

        try
        {
            var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
            int hr = SHQueryRecycleBin(null, ref info);

            if (hr == 0)
            {
                category.SizeBytes = info.i64Size;
                category.FileCount = (int)info.i64NumItems;
            }

            category.Status = ScanStatus.Complete;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error querying Recycle Bin");
            category.Status = ScanStatus.Error;
        }

        progress?.Report(new ScanProgress
        {
            CategoryId = CategoryId,
            TotalSizeBytes = category.SizeBytes,
            FileCount = category.FileCount,
            Status = category.Status
        });

        return Task.FromResult(category);
    }

    public Task<CleanupCategoryResult> CleanAsync(IProgress<CleanProgress>? progress, CancellationToken ct)
    {
        var result = new CleanupCategoryResult
        {
            CategoryId = CategoryId,
            CategoryName = CategoryName
        };

        try
        {
            // Get size before emptying
            var info = new SHQUERYRBINFO { cbSize = Marshal.SizeOf<SHQUERYRBINFO>() };
            SHQueryRecycleBin(null, ref info);
            result.BytesRecovered = info.i64Size;
            result.FilesRemoved = (int)info.i64NumItems;

            progress?.Report(new CleanProgress
            {
                CategoryId = CategoryId,
                CurrentOperation = "Emptying Recycle Bin...",
                FilesRemoved = 0,
                BytesRecovered = 0
            });

            int hr = SHEmptyRecycleBin(IntPtr.Zero, null,
                SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);

            if (hr != 0 && hr != -2147418113) // Ignore "already empty" error
            {
                result.Errors.Add($"SHEmptyRecycleBin returned HRESULT: 0x{hr:X8}");
                _logger.LogWarning("SHEmptyRecycleBin returned HRESULT: 0x{HR:X8}", hr);
            }

            _logger.LogInformation("Recycle Bin emptied: {Bytes} bytes, {Files} items",
                result.BytesRecovered, result.FilesRemoved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error emptying Recycle Bin");
            result.Errors.Add(ex.Message);
        }

        return Task.FromResult(result);
    }
}
