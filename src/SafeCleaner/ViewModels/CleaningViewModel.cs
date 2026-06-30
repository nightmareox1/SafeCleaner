using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Diagnostics;

namespace SafeCleaner.ViewModels;

public partial class CleaningViewModel : ObservableObject
{
    private readonly ICleanupService _cleanupService;
    private readonly INavigationService _navigationService;
    private CancellationTokenSource? _cts;
    private readonly Stopwatch _stopwatch = new();

    [ObservableProperty]
    private string _currentOperation = "Preparing...";

    [ObservableProperty]
    private double _progressPercentage;

    [ObservableProperty]
    private int _filesRemoved;

    [ObservableProperty]
    private string _recoveredStorage = "0 B";

    [ObservableProperty]
    private string _elapsedTime = "0s";

    [ObservableProperty]
    private bool _isCleaning;

    public CleanupResult? Result { get; private set; }

    public List<CleanupCategory> CategoriesToClean { get; set; } = [];

    public CleaningViewModel(ICleanupService cleanupService, INavigationService navigationService)
    {
        _cleanupService = cleanupService;
        _navigationService = navigationService;
    }

    public async Task StartCleaningAsync(List<CleanupCategory> categories)
    {
        _cts = new CancellationTokenSource();
        IsCleaning = true;
        FilesRemoved = 0;
        RecoveredStorage = "0 B";
        ProgressPercentage = 0;
        _stopwatch.Restart();

        // Start elapsed time timer
        _ = UpdateElapsedTimeAsync(_cts.Token);

        var progress = new Progress<CleanProgress>(p =>
        {
            CurrentOperation = p.CurrentOperation;
            FilesRemoved = p.FilesRemoved;
            RecoveredStorage = FileSizeFormatter.Format(p.BytesRecovered);
            ProgressPercentage = p.Percentage;
        });

        try
        {
            Result = await _cleanupService.CleanAsync(categories, progress, _cts.Token);
            _stopwatch.Stop();
            _navigationService.Navigate(typeof(Views.Pages.SuccessPage));
        }
        catch (OperationCanceledException)
        {
            _stopwatch.Stop();
            CurrentOperation = "Cleanup cancelled";
        }
        finally
        {
            IsCleaning = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void CancelCleaning()
    {
        _cts?.Cancel();
    }

    private async Task UpdateElapsedTimeAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && IsCleaning)
        {
            ElapsedTime = FormatTimeSpan(_stopwatch.Elapsed);
            try { await Task.Delay(1000, ct); }
            catch (OperationCanceledException) { break; }
        }
        ElapsedTime = FormatTimeSpan(_stopwatch.Elapsed);
    }

    private static string FormatTimeSpan(TimeSpan ts)
    {
        if (ts.TotalMinutes >= 1)
            return $"{(int)ts.TotalMinutes}m {ts.Seconds}s";
        return $"{ts.Seconds}s";
    }
}
