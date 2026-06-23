using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using darker.Models;

namespace darker;

/// <summary>
/// Application settings with modern JSON serialization
/// </summary>
public sealed class AppSettings
{
    private static readonly string SettingsPath = Path.Combine(
        Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location)
            ?? Environment.CurrentDirectory,
        "appsettings.json"
    );

    private static AppSettings? _instance;
    private static readonly object Lock = new();

    private AppSettings() { }

    [JsonConverter(typeof(JsonStringEnumConverter<SettingsThemeMode>))]
    public SettingsThemeMode ThemeMode { get; set; } = SettingsThemeMode.Both;

    public bool IsAutoUpdateEnabled { get; set; } = true;

    public static AppSettings Default
    {
        get
        {
            if (_instance is not null)
                return _instance;

            lock (Lock)
            {
                if (_instance is not null)
                    return _instance;

                _instance = LoadSettings();
                return _instance;
            }
        }
    }

    private static AppSettings LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            var json = File.ReadAllText(SettingsPath);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch
        {
            // If settings are corrupted, return defaults
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(this, JsonOptions);
            File.WriteAllText(SettingsPath, json);
        }
        catch
        {
            // Silently fail - settings are not critical
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
    };
}
