using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Models;
using SafeCleaner.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;

namespace SafeCleaner.ViewModels;

public partial class StartupManagerViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;
    
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusText = "Loading startup items...";

    [ObservableProperty]
    private ObservableCollection<StartupAppItem> _startupApps = [];

    private const string UserRunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string MachineRunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public StartupManagerViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    public async Task LoadStartupAppsAsync()
    {
        IsLoading = true;
        StatusText = "Scanning startup configurations...";
        StartupApps.Clear();

        await _settingsService.LoadAsync();
        var backupRegistry = _settingsService.CurrentSettings.BackupDisabledStartupRegistry;

        await Task.Run(() =>
        {
            // 1. HKCU Registry (User)
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(UserRunKeyPath, writable: false);
                if (key != null)
                {
                    foreach (var valueName in key.GetValueNames())
                    {
                        var command = key.GetValue(valueName)?.ToString() ?? string.Empty;
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            StartupApps.Add(new StartupAppItem
                            {
                                Name = valueName,
                                Command = command,
                                LocationText = "Registry (User)",
                                IsEnabled = true,
                                IsRegistry = true
                            });
                        });
                    }
                }
            }
            catch { /* Handle registry read errors */ }

            // 2. Disabled HKCU Registry Backup Items
            foreach (var kvp in backupRegistry)
            {
                App.Current.Dispatcher.Invoke(() =>
                {
                    StartupApps.Add(new StartupAppItem
                    {
                        Name = kvp.Key,
                        Command = kvp.Value,
                        LocationText = "Registry (User)",
                        IsEnabled = false,
                        IsRegistry = true
                    });
                });
            }

            // 3. HKLM Registry (Machine)
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(MachineRunKeyPath, writable: false);
                if (key != null)
                {
                    foreach (var valueName in key.GetValueNames())
                    {
                        var command = key.GetValue(valueName)?.ToString() ?? string.Empty;
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            StartupApps.Add(new StartupAppItem
                            {
                                Name = valueName,
                                Command = command,
                                LocationText = "Registry (Machine)",
                                IsEnabled = true,
                                IsRegistry = true
                            });
                        });
                    }
                }
            }
            catch { /* Handle registry read errors */ }

            // 4. User Startup Folder
            try
            {
                var userStartupPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                if (Directory.Exists(userStartupPath))
                {
                    // Enabled shortcuts
                    foreach (var file in Directory.GetFiles(userStartupPath, "*.lnk"))
                    {
                        var target = ResolveShortcutTarget(file);
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            StartupApps.Add(new StartupAppItem
                            {
                                Name = Path.GetFileNameWithoutExtension(file),
                                Command = string.IsNullOrEmpty(target) ? file : target,
                                LocationText = "Startup Folder",
                                IsEnabled = true,
                                IsRegistry = false,
                                FilePath = file
                            });
                        });
                    }

                    // Disabled shortcuts
                    foreach (var file in Directory.GetFiles(userStartupPath, "*.disabled"))
                    {
                        if (!file.EndsWith(".lnk.disabled", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var target = ResolveShortcutTarget(file);
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            StartupApps.Add(new StartupAppItem
                            {
                                Name = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(file)),
                                Command = string.IsNullOrEmpty(target) ? file : target,
                                LocationText = "Startup Folder",
                                IsEnabled = false,
                                IsRegistry = false,
                                FilePath = file
                            });
                        });
                    }
                }
            }
            catch { /* Handle folder access errors */ }
        });

        IsLoading = false;
        StatusText = $"{StartupApps.Count} startup items found";
    }

    [RelayCommand]
    private async Task ToggleAppAsync(StartupAppItem item)
    {
        if (item == null) return;

        StatusText = $"Modifying startup item '{item.Name}'...";

        await Task.Run(async () =>
        {
            if (item.IsRegistry)
            {
                // Registry toggle
                if (item.LocationText.Contains("Machine"))
                {
                    // HKLM Registry items require administrator rights
                    try
                    {
                        using var key = Registry.LocalMachine.OpenSubKey(MachineRunKeyPath, writable: true);
                        if (key == null) throw new UnauthorizedAccessException();

                        if (item.IsEnabled)
                        {
                            // Enable: Write value
                            key.SetValue(item.Name, item.Command);
                        }
                        else
                        {
                            // Disable: Delete value
                            key.DeleteValue(item.Name, throwOnMissingValue: false);
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        App.Current.Dispatcher.Invoke(() =>
                        {
                            // Revert checkbox state
                            item.IsEnabled = !item.IsEnabled;
                        });
                        StatusText = "Error: Administrator privileges required for machine startup apps";
                        return;
                    }
                }
                else
                {
                    // HKCU Registry (User) items
                    try
                    {
                        using var key = Registry.CurrentUser.OpenSubKey(UserRunKeyPath, writable: true);
                        if (key != null)
                        {
                            var settings = _settingsService.CurrentSettings;
                            if (item.IsEnabled)
                            {
                                // Enable: Write registry key, remove from backup dictionary
                                key.SetValue(item.Name, item.Command);
                                if (settings.BackupDisabledStartupRegistry.ContainsKey(item.Name))
                                {
                                    settings.BackupDisabledStartupRegistry.Remove(item.Name);
                                    await _settingsService.SaveAsync(settings);
                                }
                            }
                            else
                            {
                                // Disable: Delete registry key, add to backup dictionary
                                key.DeleteValue(item.Name, throwOnMissingValue: false);
                                settings.BackupDisabledStartupRegistry[item.Name] = item.Command;
                                await _settingsService.SaveAsync(settings);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        StatusText = $"Error: {ex.Message}";
                    }
                }
            }
            else
            {
                // Startup folder shortcut toggle
                try
                {
                    if (item.IsEnabled)
                    {
                        // Enable: Rename back to .lnk
                        if (item.FilePath.EndsWith(".lnk.disabled", StringComparison.OrdinalIgnoreCase))
                        {
                            var newPath = item.FilePath.Substring(0, item.FilePath.Length - ".disabled".Length);
                            if (File.Exists(item.FilePath))
                            {
                                File.Move(item.FilePath, newPath, overwrite: true);
                                item.FilePath = newPath;
                            }
                        }
                    }
                    else
                    {
                        // Disable: Rename to .lnk.disabled
                        if (item.FilePath.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                        {
                            var newPath = item.FilePath + ".disabled";
                            if (File.Exists(item.FilePath))
                            {
                                File.Move(item.FilePath, newPath, overwrite: true);
                                item.FilePath = newPath;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    StatusText = $"Error: {ex.Message}";
                }
            }

            StatusText = "Startup configuration updated";
        });
    }

    private static string ResolveShortcutTarget(string shortcutPath)
    {
        try
        {
            var shellType = Type.GetTypeFromProgID("Wscript.Shell");
            if (shellType == null) return string.Empty;

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            return shortcut.TargetPath;
        }
        catch
        {
            return string.Empty;
        }
    }
}
