using System;
using System.Threading.Tasks;
using Onova;
using Onova.Services;

namespace darker.Helpers;

public static class UpdateHelper
{
    private const string RepoOwner = "angelwzr";
    private const string RepoName = "darker";
    private const string VersionPattern = "darker-*.*.zip";

    /// <summary>
    /// Checks for updates asynchronously and applies them if available
    /// </summary>
    public static async Task CheckForUpdatesAsync()
    {
        try
        {
            using var updateManager = new UpdateManager(
                new GithubPackageResolver(RepoOwner, RepoName, VersionPattern),
                new ZipPackageExtractor()
            );

            await updateManager.CheckPerformUpdateAsync();
        }
        catch (Exception)
        {
            // Silently handle update failures - updates are not critical for app functionality
            // In a production app, you might want to log this or show a non-intrusive notification
        }
    }

    /// <summary>
    /// Fire-and-forget update check for startup scenarios
    /// </summary>
    public static void CheckForUpdates()
    {
        _ = Task.Run(CheckForUpdatesAsync);
    }
}
