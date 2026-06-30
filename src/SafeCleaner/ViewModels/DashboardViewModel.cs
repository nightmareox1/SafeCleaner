using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;

namespace SafeCleaner.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IStorageService _storageService;
    private readonly IHistoryService _historyService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _totalStorage = "0 GB";

    [ObservableProperty]
    private string _usedStorage = "0 GB";

    [ObservableProperty]
    private string _freeStorage = "0 GB";

    [ObservableProperty]
    private double _usedPercentage;

    [ObservableProperty]
    private string _lastCleanupDate = "Never";

    [ObservableProperty]
    private string _estimatedRecoverable = "—";

    [ObservableProperty]
    private string _totalRecoveredAllTime = "0 GB";

    [ObservableProperty]
    private int _totalScans;

    public DashboardViewModel(
        IStorageService storageService,
        IHistoryService historyService,
        INavigationService navigationService)
    {
        _storageService = storageService;
        _historyService = historyService;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void NavigateToAnalyze()
    {
        _navigationService.NavigateToAnalyze();
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        // Storage info
        var storage = _storageService.GetPrimaryDriveInfo();
        TotalStorage = FileSizeFormatter.Format(storage.TotalBytes);
        UsedStorage = FileSizeFormatter.Format(storage.UsedBytes);
        FreeStorage = FileSizeFormatter.Format(storage.FreeBytes);
        UsedPercentage = storage.UsedPercentage;

        // History summary
        var (totalRecovered, totalScans) = await _historyService.GetSummaryAsync();
        TotalRecoveredAllTime = FileSizeFormatter.Format(totalRecovered);
        TotalScans = totalScans;

        var latest = await _historyService.GetLatestAsync();
        LastCleanupDate = latest?.Date.ToString("MMM dd, yyyy") ?? "Never";
    }
}
