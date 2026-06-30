using Xunit;
using SafeCleaner.ViewModels;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SafeCleaner.Tests;

public class StartupManagerTests
{
    private class DummySettingsService : ISettingsService
    {
        public AppSettings CurrentSettings { get; set; } = new AppSettings();

        public Task LoadAsync() => Task.CompletedTask;
        public Task SaveAsync(AppSettings settings)
        {
            CurrentSettings = settings;
            return Task.CompletedTask;
        }
        public Task ResetToDefaultsAsync()
        {
            CurrentSettings = AppSettings.Default;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void StartupAppItem_RendersCorrectProperties()
    {
        var item = new StartupAppItem
        {
            Name = "Steam",
            Command = "C:\\Program Files\\Steam\\steam.exe",
            LocationText = "Registry (User)",
            IsEnabled = true,
            IsRegistry = true
        };

        Assert.Equal("Steam", item.Name);
        Assert.Equal("C:\\Program Files\\Steam\\steam.exe", item.Command);
        Assert.True(item.IsEnabled);
        Assert.True(item.IsRegistry);
    }

    [Fact]
    public void AppSettings_BackupDisabledStartupRegistry_StoresValuesCorrectly()
    {
        var settings = new AppSettings();
        settings.BackupDisabledStartupRegistry["Discord"] = "C:\\Users\\Davi\\AppData\\Local\\Discord\\Update.exe";

        var cloned = settings.Clone();

        Assert.Single(cloned.BackupDisabledStartupRegistry);
        Assert.True(cloned.BackupDisabledStartupRegistry.ContainsKey("Discord"));
        Assert.Equal("C:\\Users\\Davi\\AppData\\Local\\Discord\\Update.exe", cloned.BackupDisabledStartupRegistry["Discord"]);
    }
}
