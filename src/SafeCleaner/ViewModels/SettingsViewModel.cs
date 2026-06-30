using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Models;
using SafeCleaner.Services;

namespace SafeCleaner.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private bool _confirmBeforeCleaning = true;

    [ObservableProperty]
    private bool _createRestorePoint;

    [ObservableProperty]
    private bool _autoCheckUpdates = true;

    [ObservableProperty]
    private bool _cleanupNotifications = true;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    private async Task LoadSettingsAsync()
    {
        await _settingsService.LoadAsync();
        var s = _settingsService.CurrentSettings;
        ConfirmBeforeCleaning = s.ConfirmBeforeCleaning;
        CreateRestorePoint = s.CreateRestorePoint;
        AutoCheckUpdates = s.AutoCheckUpdates;
        CleanupNotifications = s.CleanupNotifications;
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        var settings = new AppSettings
        {
            ConfirmBeforeCleaning = ConfirmBeforeCleaning,
            CreateRestorePoint = CreateRestorePoint,
            AutoCheckUpdates = AutoCheckUpdates,
            CleanupNotifications = CleanupNotifications
        };
        await _settingsService.SaveAsync(settings);
    }

    [RelayCommand]
    private async Task ResetDefaultsAsync()
    {
        await _settingsService.ResetToDefaultsAsync();
        var s = _settingsService.CurrentSettings;
        ConfirmBeforeCleaning = s.ConfirmBeforeCleaning;
        CreateRestorePoint = s.CreateRestorePoint;
        AutoCheckUpdates = s.AutoCheckUpdates;
        CleanupNotifications = s.CleanupNotifications;
    }

    // Auto-save when toggles change
    partial void OnConfirmBeforeCleaningChanged(bool value) => _ = SaveSettingsAsync();
    partial void OnCreateRestorePointChanged(bool value) => _ = SaveSettingsAsync();
    partial void OnAutoCheckUpdatesChanged(bool value) => _ = SaveSettingsAsync();
    partial void OnCleanupNotificationsChanged(bool value) => _ = SaveSettingsAsync();
}
