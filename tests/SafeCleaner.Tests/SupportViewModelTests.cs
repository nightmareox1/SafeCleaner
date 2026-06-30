using Xunit;
using SafeCleaner.ViewModels;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Threading.Tasks;

namespace SafeCleaner.Tests;

public class SupportViewModelTests
{
    private class MockSettingsService : ISettingsService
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
    public async Task InitializeAsync_LoadsUrlsFromSettings()
    {
        var settingsService = new MockSettingsService();
        settingsService.CurrentSettings.PaypalDonationUrl = "https://paypal.me/test";
        settingsService.CurrentSettings.GithubUrl = "https://github.com/test";
        settingsService.CurrentSettings.BugReportUrl = "https://github.com/test/issues";
        settingsService.CurrentSettings.FeatureSuggestUrl = "https://github.com/test/discussions";

        var viewModel = new SupportViewModel(settingsService);
        await viewModel.InitializeCommand.ExecuteAsync(null);

        Assert.Equal("https://paypal.me/test", viewModel.PaypalUrl);
        Assert.Equal("https://github.com/test", viewModel.GithubUrl);
        Assert.Equal("https://github.com/test/issues", viewModel.BugReportUrl);
        Assert.Equal("https://github.com/test/discussions", viewModel.FeatureSuggestUrl);

        Assert.True(viewModel.IsGithubEnabled);
        Assert.True(viewModel.IsBugReportEnabled);
        Assert.True(viewModel.IsFeatureSuggestEnabled);
    }

    [Fact]
    public async Task InitializeAsync_WithMissingUrls_DisablesButtons()
    {
        var settingsService = new MockSettingsService();
        settingsService.CurrentSettings.PaypalDonationUrl = "https://paypal.me/test";
        settingsService.CurrentSettings.GithubUrl = ""; // Disabled
        settingsService.CurrentSettings.BugReportUrl = "   "; // Disabled
        settingsService.CurrentSettings.FeatureSuggestUrl = null!; // Disabled

        var viewModel = new SupportViewModel(settingsService);
        await viewModel.InitializeCommand.ExecuteAsync(null);

        Assert.False(viewModel.IsGithubEnabled);
        Assert.False(viewModel.IsBugReportEnabled);
        Assert.False(viewModel.IsFeatureSuggestEnabled);
    }
}
