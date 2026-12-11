using System.Text.Json;
using System.Text.Json.Serialization;
using ChildLock.Models;

namespace ChildLock.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _settingsFilePath;

    public SettingsService()
    {
        string appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ChildLock");
        _settingsFilePath = Path.Combine(appDataDir, "settings.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                var defaults = AppSettings.Defaults;
                Save(defaults);
                return defaults;
            }

            string json = File.ReadAllText(_settingsFilePath);
            AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
            if (loaded is null)
            {
                return AppSettings.Defaults;
            }

            loaded.LockTrigger ??= AppSettings.CreateDefaultLockTrigger();
            loaded.UnlockTrigger ??= AppSettings.CreateDefaultUnlockTrigger();

            if (!loaded.UnlockTrigger.IsValid())
            {
                loaded.UnlockTrigger = AppSettings.CreateDefaultUnlockTrigger();
            }

            TriggerMode requiredFallbackMode = AppSettings.GetOppositeMode(loaded.UnlockTrigger.Mode);
            loaded.FallbackUnlockTrigger ??= AppSettings.CreateDefaultFallbackUnlockTrigger(loaded.UnlockTrigger.Mode);
            loaded.FallbackUnlockTrigger.Mode = requiredFallbackMode;

            if (loaded.EnableFallbackUnlockTrigger && !loaded.FallbackUnlockTrigger.IsValid())
            {
                loaded.FallbackUnlockTrigger = AppSettings.CreateDefaultFallbackUnlockTrigger(loaded.UnlockTrigger.Mode);
            }

            if (loaded.EnableLockTrigger && !loaded.LockTrigger.IsValid())
            {
                loaded.LockTrigger = AppSettings.CreateDefaultLockTrigger();
            }

            return loaded;
        }
        catch
        {
            return AppSettings.Defaults;
        }
    }

    public void Save(AppSettings settings)
    {
        string? directory = Path.GetDirectoryName(_settingsFilePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(_settingsFilePath, json);
    }
}