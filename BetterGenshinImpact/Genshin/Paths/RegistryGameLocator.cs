using System;
using System.IO;
using BetterGenshinImpact.GameTask.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace BetterGenshinImpact.Genshin.Paths;

/// <summary>
/// https://github.com/Scighost/Starward/blob/main/src%2FStarward%2FServices%2FLauncher%2FGameLauncherService.cs#L112-L112
/// </summary>
public class RegistryGameLocator
{
    public static string? GetDefaultGameInstallPath()
    {
        try
        {
            var cn = Registry.GetValue($@"HKEY_CURRENT_USER\Software\miHoYo\HYP\1_1\hk4e_cn", "GameInstallPath", null) as string;
            var cnPath = FindGameExe(cn, "YuanShen.exe", "GenshinImpact.exe");
            if (!string.IsNullOrEmpty(cnPath))
            {
                return cnPath;
            }

            var global = Registry.GetValue($@"HKEY_CURRENT_USER\Software\Cognosphere\HYP\1_0\hk4e_global", "GameInstallPath", null) as string;
            var globalPath = FindGameExe(global, "GenshinImpact.exe", "YuanShen.exe");
            if (!string.IsNullOrEmpty(globalPath))
            {
                return globalPath;
            }

            var bilibili = Registry.GetValue($@"HKEY_CURRENT_USER\Software\miHoYo\HYP\standalone\14_0\hk4e_cn\umfgRO5gh5\hk4e_cn", "GameInstallPath", null) as string;
            var bilibiliPath = FindGameExe(bilibili, "YuanShen.exe", "GenshinImpact.exe");
            if (!string.IsNullOrEmpty(bilibiliPath))
            {
                return bilibiliPath;
            }
        }
        catch (Exception e)
        {
            TaskControl.Logger.LogDebug(e, "Failed to locate game path from HYP.");
        }

        return null;
    }

    private static string? FindGameExe(string? installPath, params string[] exeNames)
    {
        if (string.IsNullOrEmpty(installPath))
        {
            return null;
        }

        foreach (var exeName in exeNames)
        {
            var filePath = Path.Combine(installPath, exeName);
            if (File.Exists(filePath))
            {
                return filePath;
            }
        }

        return null;
    }
}
