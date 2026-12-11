using System.Security.Principal;
using ChildLock.Services;
using ChildLock.Utils;

namespace ChildLock;

internal static class Program
{
    private const string SingleInstanceMutexName = @"Global\ChildLockTrayApp_SingleInstance_Mutex";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.Dark);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        using var mutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out bool createdNew);
        if (!createdNew)
        {
            DarkMessageBox.Show(
                    "Child Lock is already running in the system tray.",
                    "Child Lock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            return;
        }

        if (!IsRunningAsAdministrator())
        {
            DarkMessageBox.Show(
                "Child Lock requires Administrator privileges to block system-wide input across elevated windows.",
                "Administrator Privileges Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        using var trayContext = new TrayApplicationContext();
        Application.Run(trayContext);
    }

    private static bool IsRunningAsAdministrator()
    {
        using WindowsIdentity identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }
}