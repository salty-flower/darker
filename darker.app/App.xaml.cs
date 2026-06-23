using System;
using System.Threading;
using System.Windows;

namespace darker;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private const string MutexName = "##||darker||##";
    private readonly Mutex _mutex;
    private readonly bool _createdNew;

    public App()
    {
        // Check if running on supported Windows version (Windows 10/11)
        CheckWindowsVersion();

        // Allow single instance of the app only
        _mutex = new Mutex(true, MutexName, out _createdNew);
        if (_createdNew)
            return;

        MessageBox.Show(
            darker.Properties.Resources.RunningAppMessage,
            darker.Properties.Resources.AppName
        );
        Current.Shutdown(0);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        if (!_createdNew)
            return;

        var mainWindow = new MainWindow();
        mainWindow.Hide();

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private static void CheckWindowsVersion()
    {
        // Modern Windows version check (Windows 10 version 1903+ or Windows 11)
        var version = Environment.OSVersion.Version;
        var isWindows10OrLater = version.Major >= 10;

        if (!isWindows10OrLater)
        {
            MessageBox.Show(
                darker.Properties.Resources.OSVersionMessage,
                darker.Properties.Resources.AppName
            );
            Current.Shutdown();
        }
    }
}
