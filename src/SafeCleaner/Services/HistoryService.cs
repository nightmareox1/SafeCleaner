using System.Text.Json;
using SafeCleaner.Constants;
using SafeCleaner.Models;

namespace SafeCleaner.Services;

public interface IHistoryService
{
    Task<List<CleanupHistoryEntry>> GetAllAsync();
    Task AddEntryAsync(CleanupHistoryEntry entry);
    Task ClearAllAsync();
    Task<CleanupHistoryEntry?> GetLatestAsync();
    Task<(long TotalRecovered, int TotalScans)> GetSummaryAsync();
}

public class HistoryService : IHistoryService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private List<CleanupHistoryEntry>? _cache;

    public async Task<List<CleanupHistoryEntry>> GetAllAsync()
    {
        if (_cache != null) return _cache;

        try
        {
            if (File.Exists(AppConstants.HistoryFilePath))
            {
                var json = await File.ReadAllTextAsync(AppConstants.HistoryFilePath);
                _cache = JsonSerializer.Deserialize<List<CleanupHistoryEntry>>(json, JsonOptions) ?? [];
            }
            else
            {
                _cache = [];
            }
        }
        catch
        {
            _cache = [];
        }

        return _cache;
    }

    public async Task AddEntryAsync(CleanupHistoryEntry entry)
    {
        var entries = await GetAllAsync();
        entries.Insert(0, entry);
        await SaveAsync(entries);
    }

    public async Task ClearAllAsync()
    {
        _cache = [];
        await SaveAsync(_cache);
    }

    public async Task<CleanupHistoryEntry?> GetLatestAsync()
    {
        var entries = await GetAllAsync();
        return entries.FirstOrDefault();
    }

    public async Task<(long TotalRecovered, int TotalScans)> GetSummaryAsync()
    {
        var entries = await GetAllAsync();
        var totalRecovered = entries.Sum(e => e.BytesRecovered);
        return (totalRecovered, entries.Count);
    }

    private async Task SaveAsync(List<CleanupHistoryEntry> entries)
    {
        _cache = entries;
        Directory.CreateDirectory(Path.GetDirectoryName(AppConstants.HistoryFilePath)!);
        var json = JsonSerializer.Serialize(entries, JsonOptions);
        await File.WriteAllTextAsync(AppConstants.HistoryFilePath, json);
    }
}
