using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SafeCleaner.Services;
using SafeCleaner.Scanners;
using SafeCleaner.ViewModels;
using SafeCleaner.Views;
using SafeCleaner.Views.Pages;
using Serilog;
using System.IO;
using System.Windows;
using Wpf.Ui;
using Wpf.Ui.DependencyInjection;

namespace SafeCleaner;

public partial class App : Application
{
    private readonly IHost _host;

    public App()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SafeCleaner");
        Directory.CreateDirectory(appDataPath);

        _host = Host.CreateDefaultBuilder()
            .UseSerilog((context, config) =>
            {
                config
                    .MinimumLevel.Information()
                    .WriteTo.File(
                        Path.Combine(appDataPath, "logs", "safecleaner-.log"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}");
            })
            .ConfigureServices((context, services) =>
            {
                // Services
                services.AddSingleton<ISettingsService, SettingsService>();
                services.AddSingleton<IHistoryService, HistoryService>();
                services.AddSingleton<IStorageService, StorageService>();
                services.AddSingleton<ILogService, LogService>();
                services.AddSingleton<IScannerService, ScannerService>();
                services.AddSingleton<ICleanupService, CleanupService>();
                services.AddSingleton<SafeCleaner.Services.INavigationService, SafeCleaner.Services.NavigationService>();

                // Scanners
                services.AddSingleton<IScannerTarget, UserTempScanner>();
                services.AddSingleton<IScannerTarget, WindowsTempScanner>();
                services.AddSingleton<IScannerTarget, RecycleBinScanner>();
                services.AddSingleton<IScannerTarget, ThumbnailCacheScanner>();
                services.AddSingleton<IScannerTarget, WindowsUpdateScanner>();
                services.AddSingleton<IScannerTarget, DeliveryOptimizationScanner>();
                services.AddSingleton<IScannerTarget, DirectXShaderScanner>();
                services.AddSingleton<IScannerTarget, NvidiaShaderScanner>();
                services.AddSingleton<IScannerTarget, BrowserCacheScanner>();
                services.AddSingleton<IScannerTarget, TempLogScanner>();
                services.AddSingleton<IScannerTarget, CrashDumpScanner>();

                // Navigation — WPF-UI DependencyInjection integration
                services.AddSingleton<IPageService, PageService>();
                services.AddNavigationViewPageProvider();

                // ViewModels — Singleton for shared state, Transient for stateless
                services.AddTransient<DashboardViewModel>();
                services.AddSingleton<AnalyzeViewModel>();
                services.AddSingleton<CleanupResultsViewModel>();
                services.AddSingleton<CleaningViewModel>();
                services.AddSingleton<SuccessViewModel>();
                services.AddTransient<HistoryViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<AboutViewModel>();
                services.AddTransient<SupportViewModel>();
                services.AddSingleton<DiskAnalyzerViewModel>();
                services.AddSingleton<StartupManagerViewModel>();

                // Pages
                services.AddTransient<DashboardPage>();
                services.AddTransient<AnalyzePage>();
                services.AddTransient<CleanupResultsPage>();
                services.AddTransient<CleaningPage>();
                services.AddTransient<SuccessPage>();
                services.AddTransient<HistoryPage>();
                services.AddTransient<SettingsPage>();
                services.AddTransient<AboutPage>();
                services.AddTransient<SupportPage>();
                services.AddTransient<DiskAnalyzerPage>();
                services.AddTransient<StartupManagerPage>();

                // Main Window
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await Log.CloseAndFlushAsync();
        using (_host)
        {
            await _host.StopAsync();
        }
        base.OnExit(e);
    }

    public static T GetService<T>() where T : class
    {
        var app = (App)Current;
        return app._host.Services.GetRequiredService<T>();
    }
}
