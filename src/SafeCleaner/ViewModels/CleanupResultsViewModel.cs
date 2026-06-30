using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Collections.ObjectModel;

namespace SafeCleaner.ViewModels;

public partial class CleanupResultsViewModel : ObservableObject
{
    private readonly ICleanupService _cleanupService;
    private readonly ISettingsService _settingsService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private ObservableCollection<SelectableCategory> _categories = [];

    [ObservableProperty]
    private string _totalRecoverable = "0 B";

    [ObservableProperty]
    private long _totalRecoverableBytes;

    [ObservableProperty]
    private bool _isCleaning;

    private readonly CleaningViewModel _cleaningViewModel;

    // Stores the cleanup result for SuccessViewModel
    public CleanupResult? LastCleanupResult { get; private set; }

    public CleanupResultsViewModel(
        ICleanupService cleanupService,
        ISettingsService settingsService,
        INavigationService navigationService,
        CleaningViewModel cleaningViewModel)
    {
        _cleanupService = cleanupService;
        _settingsService = settingsService;
        _navigationService = navigationService;
        _cleaningViewModel = cleaningViewModel;
    }

    public void LoadFromScanResult(ScanResult scanResult)
    {
        Categories.Clear();
        foreach (var cat in scanResult.Categories.Where(c => c.Status == ScanStatus.Complete && c.SizeBytes > 0))
        {
            var selectable = new SelectableCategory(cat);
            selectable.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(SelectableCategory.IsSelected))
                    UpdateTotal();
            };
            Categories.Add(selectable);
        }
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        TotalRecoverableBytes = Categories.Where(c => c.IsSelected).Sum(c => c.SizeBytes);
        TotalRecoverable = FileSizeFormatter.Format(TotalRecoverableBytes);
    }

    [RelayCommand]
    private void Cancel()
    {
        _navigationService.NavigateToDashboard();
    }

    [RelayCommand]
    private void CleanNow()
    {
        var selected = Categories.Where(c => c.IsSelected).ToList();
        if (selected.Count == 0) return;

        var categoriesToClean = selected.Select(s => s.ToCleanupCategory()).ToList();

        // Pass to the Cleaning VM
        _cleaningViewModel.CategoriesToClean = categoriesToClean;

        // Navigate to the intermediate progress cleaning page
        _navigationService.Navigate(typeof(Views.Pages.CleaningPage));
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var cat in Categories)
            cat.IsSelected = true;
    }

    [RelayCommand]
    private void DeselectAll()
    {
        foreach (var cat in Categories)
            cat.IsSelected = false;
    }
}

public partial class SelectableCategory : ObservableObject
{
    public string Id { get; }
    public string Name { get; }
    public string IconGlyph { get; }
    public long SizeBytes { get; }
    public int FileCount { get; }
    public string SizeText { get; }

    [ObservableProperty]
    private bool _isSelected = true;

    private readonly CleanupCategory _source;

    public SelectableCategory(CleanupCategory category)
    {
        _source = category;
        Id = category.Id;
        Name = category.Name;
        IconGlyph = category.IconGlyph;
        SizeBytes = category.SizeBytes;
        FileCount = category.FileCount;
        SizeText = FileSizeFormatter.Format(category.SizeBytes);
    }

    public CleanupCategory ToCleanupCategory() => _source;
}
