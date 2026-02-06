// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Snap.Hutao.Remastered.Elevated.Launcher;

internal static class Program
{
    [DllImport("shell32.dll", SetLastError = true)]
    private static extern void SHChangeNotify(uint wEventId, uint uFlags, nint dwItem1, nint dwItem2);

    private static void Main()
    {
        try
        {
            string? currentProcessPath = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrEmpty(currentProcessPath))
            {
                return;
            }

            if (!IsRunningAsAdministrator())
            {
                RestartAsAdministrator(currentProcessPath);
                return;
            }

            LaunchMainApplication();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Elevated launcher failed: {ex}");
        }
    }

    private static bool IsRunningAsAdministrator()
    {
        using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
        var principal = new System.Security.Principal.WindowsPrincipal(identity);
        return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    }

    private static void RestartAsAdministrator(string currentProcessPath)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = currentProcessPath,
                UseShellExecute = true,
                Verb = "runas"
            });
        }
        catch
        {
            // 用户可能拒绝了UAC提示
        }
        
        Environment.Exit(0);
    }

    private static void LaunchMainApplication()
    {
        string protocolUrl = "hutao://";

        Process.Start(new ProcessStartInfo
        {
            FileName = protocolUrl,
            UseShellExecute = true
        });

        RefreshShellIconCache();
    }

    private static void RefreshShellIconCache()
    {
        try
        {
            const uint SHCNE_ASSOCCHANGED = 0x08000000;
            const uint SHCNF_IDLIST = 0x0000;
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }
        catch
        {

        }
    }
}
