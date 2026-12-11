using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace MouseOrb.Core
{
    public static class SystemPowerDisplayHelper
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI   = 0x00000002;
        private const uint SHERB_NOSOUND        = 0x00000004;

        public static void EmptyRecycleBin()
        {
            try
            {
                SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[PowerHelper] EmptyRecycleBin failed: {ex.Message}");
            }
        }

        public static void OpenNightLightSettings()
        {
            try
            {
                Process.Start(new ProcessStartInfo("ms-settings:nightlight") { UseShellExecute = true });
            }
            catch { }
        }

        public static void AdjustBrightness(int deltaPercent)
        {
            try
            {
                string script = $"$m = Get-CimInstance -Namespace root/Wmi -ClassName WmiMonitorBrightness -ErrorAction SilentlyContinue; if ($null -ne $m) {{ $t = [Math]::Clamp($m.CurrentBrightness + ({deltaPercent}), 0, 100); (Get-CimInstance -Namespace root/Wmi -ClassName WmiMonitorBrightnessMethods).WmiSetBrightness(1, $t); }} else {{ Start-Process 'ms-settings:display'; }}";
                var psi = new ProcessStartInfo("powershell.exe", $"-NoProfile -Command \"{script}\"")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DisplayHelper] AdjustBrightness failed: {ex.Message}");
                try { Process.Start(new ProcessStartInfo("ms-settings:display") { UseShellExecute = true }); } catch { }
            }
        }

        public static void LaunchScript(string scriptPath, string? args = null)
        {
            if (string.IsNullOrWhiteSpace(scriptPath) || !File.Exists(scriptPath)) return;
            string ext = Path.GetExtension(scriptPath).ToLowerInvariant();

            try
            {
                if (ext == ".ps1")
                {
                    var psi = new ProcessStartInfo("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" {args ?? ""}")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    Process.Start(psi);
                }
                else
                {
                    var psi = new ProcessStartInfo(scriptPath, args ?? "") { UseShellExecute = true };
                    Process.Start(psi);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ScriptLauncher] Failed to launch script: {ex.Message}");
            }
        }
    }
}
