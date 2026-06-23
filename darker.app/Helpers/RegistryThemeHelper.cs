using darker.Models;
using Microsoft.Win32;

namespace darker.Helpers;

public static class RegistryThemeHelper
{
    private const string ThemeRegistryPath =
        @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string SystemThemeKey = "SystemUsesLightTheme";
    private const string AppThemeKey = "AppsUseLightTheme";
    private const string ColorPrevalenceKey = "ColorPrevalence";

    /// <summary>
    /// Gets the current Windows system theme
    /// </summary>
    public static UITheme GetWindowsTheme() => GetThemeFromRegistry(SystemThemeKey);

    /// <summary>
    /// Sets the Windows system theme
    /// </summary>
    public static void SetWindowsTheme(UITheme theme)
    {
        using var key = Registry.CurrentUser.CreateSubKey(ThemeRegistryPath);

        var lightValue = theme == UITheme.Light ? 1 : 0;
        key.SetValue(SystemThemeKey, lightValue, RegistryValueKind.DWord);

        if (theme == UITheme.Light)
        {
            key.SetValue(ColorPrevalenceKey, 0, RegistryValueKind.DWord);
        }
    }

    /// <summary>
    /// Gets the current apps theme
    /// </summary>
    public static UITheme GetAppsTheme() => GetThemeFromRegistry(AppThemeKey);

    /// <summary>
    /// Sets the apps theme
    /// </summary>
    public static void SetAppsTheme(UITheme theme)
    {
        using var key = Registry.CurrentUser.CreateSubKey(ThemeRegistryPath);
        var lightValue = theme == UITheme.Light ? 1 : 0;
        key.SetValue(AppThemeKey, lightValue, RegistryValueKind.DWord);
    }

    /// <summary>
    /// Resets theme settings to default (light theme)
    /// </summary>
    public static void ResetTheme()
    {
        using var key = Registry.CurrentUser.CreateSubKey(ThemeRegistryPath);
        key.SetValue(SystemThemeKey, 1, RegistryValueKind.DWord);
        key.SetValue(AppThemeKey, 1, RegistryValueKind.DWord);
        key.SetValue(ColorPrevalenceKey, 0, RegistryValueKind.DWord);
    }

    private static UITheme GetThemeFromRegistry(string keyName)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(ThemeRegistryPath);
            var value = key?.GetValue(keyName);

            return value switch
            {
                int intValue => intValue != 0 ? UITheme.Light : UITheme.Dark,
                _ => UITheme.Light, // Default to light theme if key doesn't exist
            };
        }
        catch
        {
            return UITheme.Light; // Default fallback
        }
    }
}
