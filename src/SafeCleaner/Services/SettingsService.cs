using System.Text.Json;
using SafeCleaner.Constants;
using SafeCleaner.Models;

namespace SafeCleaner.Services;

public interface ISettingsService
{
    AppSettings CurrentSettings { get; }
    Task LoadAsync();
    Task SaveAsync(AppSettings settings);
    Task ResetToDefaultsAsync();
}

public class SettingsService : ISettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AppSettings CurrentSettings { get; private set; } = AppSettings.Default;

    public async Task LoadAsync()
    {
        try
        {
            if (File.Exists(AppConstants.SettingsFilePath))
            {
                var json = await File.ReadAllTextAsync(AppConstants.SettingsFilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (settings != null)
                    CurrentSettings = settings;
            }
        }
        catch
        {
            CurrentSettings = AppSettings.Default;
        }
    }

    public async Task SaveAsync(AppSettings settings)
    {
        CurrentSettings = settings;
        Directory.CreateDirectory(Path.GetDirectoryName(AppConstants.SettingsFilePath)!);
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        await File.WriteAllTextAsync(AppConstants.SettingsFilePath, json);
    }

    public async Task ResetToDefaultsAsync()
    {
        await SaveAsync(AppSettings.Default);
    }
}
