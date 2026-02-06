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
        try
        {
            // 启动器和主程序在同一个目录，直接在当前目录查找主程序
            string currentDir = Path.GetDirectoryName(Environment.ProcessPath) ?? AppDomain.CurrentDomain.BaseDirectory;
            string mainExePath = Path.Combine(currentDir, "Snap.Hutao.Remastered.exe");
            
            if (File.Exists(mainExePath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = mainExePath,
                    UseShellExecute = true
                });
            }
            else
            {
                // 如果当前目录找不到，直接退出
                Debug.WriteLine($"Could not find main application: {mainExePath}");
            }
            
            RefreshShellIconCache();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to launch main application: {ex}");
        }
    }

    private static void RefreshShellIconCache()
    {
        try
        {
            // 通知系统图标缓存已更新
            const uint SHCNE_ASSOCCHANGED = 0x08000000;
            const uint SHCNF_IDLIST = 0x0000;
            SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
        }
        catch
        {
            // 忽略错误
        }
    }
}
