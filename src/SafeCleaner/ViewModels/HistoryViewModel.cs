using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Collections.ObjectModel;

namespace SafeCleaner.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly IHistoryService _historyService;

    [ObservableProperty]
    private ObservableCollection<CleanupHistoryEntry> _entries = [];

    [ObservableProperty]
    private string _totalRecovered = "0 B";

    [ObservableProperty]
    private int _totalScans;

    [ObservableProperty]
    private string _lastScanDate = "—";

    [ObservableProperty]
    private bool _hasEntries;

    private int _displayCount = 10;

    public HistoryViewModel(IHistoryService historyService)
    {
        _historyService = historyService;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        var allEntries = await _historyService.GetAllAsync();
        var (totalRecovered, totalScans) = await _historyService.GetSummaryAsync();

        TotalRecovered = FileSizeFormatter.Format(totalRecovered);
        TotalScans = totalScans;

        var latest = allEntries.FirstOrDefault();
        LastScanDate = latest?.Date.ToString("MMM dd, yyyy") ?? "—";

        Entries.Clear();
        foreach (var entry in allEntries.Take(_displayCount))
            Entries.Add(entry);

        HasEntries = Entries.Count > 0;
    }

    [RelayCommand]
    private async Task LoadOlderEntriesAsync()
    {
        _displayCount += 10;
        var allEntries = await _historyService.GetAllAsync();

        Entries.Clear();
        foreach (var entry in allEntries.Take(_displayCount))
            Entries.Add(entry);
    }

    [RelayCommand]
    private async Task ClearHistoryAsync()
    {
        await _historyService.ClearAllAsync();
        Entries.Clear();
        TotalRecovered = "0 B";
        TotalScans = 0;
        LastScanDate = "—";
        HasEntries = false;
    }
}
