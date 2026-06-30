using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Collections.ObjectModel;

namespace SafeCleaner.ViewModels;

public partial class AnalyzeViewModel : ObservableObject
{
    private readonly IScannerService _scannerService;
    private readonly INavigationService _navigationService;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private bool _isScanning;

    [ObservableProperty]
    private string _currentScanPath = string.Empty;

    [ObservableProperty]
    private double _progressPercentage;

    [ObservableProperty]
    private string _estimatedRecovery = "0 B";

    [ObservableProperty]
    private int _filesFound;

    [ObservableProperty]
    private string _statusText = "Ready to scan";

    [ObservableProperty]
    private ObservableCollection<CategoryStatusItem> _categoryStatuses = [];

    // Shared scan result accessible by CleanupResultsViewModel
    public ScanResult? LastScanResult { get; private set; }

    public AnalyzeViewModel(IScannerService scannerService, INavigationService navigationService)
    {
        _scannerService = scannerService;
        _navigationService = navigationService;
        InitializeCategoryStatuses();
    }

    private void InitializeCategoryStatuses()
    {
        CategoryStatuses =
        [
            new("user_temp", "Temporary Files", "\uE74D"),
            new("windows_temp", "Windows Temp", "\uE770"),
            new("recycle_bin", "Recycle Bin", "\uE74D"),
            new("thumbnail_cache", "Thumbnail Cache", "\uEB9F"),
            new("windows_update", "Update Cache", "\uE895"),
            new("delivery_optimization", "Delivery Optimization", "\uE896"),
            new("directx_shader", "DirectX Shader Cache", "\uE7F8"),
            new("nvidia_shader", "NVIDIA Shader Cache", "\uE7F8"),
            new("browser_cache", "Browser Cache", "\uE774"),
            new("temp_logs", "Temporary Logs", "\uE7C3"),
            new("crash_dumps", "Crash Dumps", "\uE783"),
        ];
    }

    [RelayCommand]
    private async Task StartScanAsync()
    {
        if (IsScanning) return;

        _cts = new CancellationTokenSource();
        IsScanning = true;
        FilesFound = 0;
        EstimatedRecovery = "0 B";
        StatusText = "System Analysis in Progress";
        ProgressPercentage = 0;

        // Reset all category statuses
        foreach (var cat in CategoryStatuses)
        {
            cat.Status = ScanStatus.Pending;
            cat.SizeText = "—";
        }

        var progress = new Progress<ScanProgress>(p =>
        {
            CurrentScanPath = p.CurrentPath;
            FilesFound += p.FileCount > FilesFound ? p.FileCount - FilesFound : 0;

            // Update category status
            var cat = CategoryStatuses.FirstOrDefault(c => c.Id == p.CategoryId);
            if (cat != null)
            {
                cat.Status = p.Status;
                if (p.Status == ScanStatus.Complete)
                    cat.SizeText = FileSizeFormatter.Format(p.TotalSizeBytes);
            }

            // Update progress (based on completed categories)
            var completed = CategoryStatuses.Count(c => c.Status == ScanStatus.Complete);
            ProgressPercentage = (double)completed / CategoryStatuses.Count * 100;
        });

        try
        {
            LastScanResult = await _scannerService.ScanAllAsync(progress, _cts.Token);
            EstimatedRecovery = FileSizeFormatter.Format(LastScanResult.TotalRecoverableBytes);
            FilesFound = LastScanResult.TotalFileCount;
            StatusText = "Analysis Complete";
            ProgressPercentage = 100;

            // Navigate to results
            _navigationService.NavigateToResults();
        }
        catch (OperationCanceledException)
        {
            StatusText = "Scan Cancelled";
        }
        catch (Exception ex)
        {
            StatusText = $"Error: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void CancelScan()
    {
        _cts?.Cancel();
    }
}

/// <summary>
/// Represents the status of a single category during scanning.
/// </summary>
public partial class CategoryStatusItem : ObservableObject
{
    public string Id { get; }
    public string Name { get; }
    public string IconGlyph { get; }

    [ObservableProperty]
    private ScanStatus _status = ScanStatus.Pending;

    [ObservableProperty]
    private string _sizeText = "—";

    public CategoryStatusItem(string id, string name, string iconGlyph)
    {
        Id = id;
        Name = name;
        IconGlyph = iconGlyph;
    }
}
