using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using MouseOrb.Services;

namespace MouseOrb.Core
{
    public static class ProcessExclusionService
    {
        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);

        public static bool IsForegroundAppBlacklisted()
        {
            var blacklist = SettingsService.Current.Blacklist;
            if (blacklist == null || blacklist.Count == 0) return false;

            try
            {
                var hwnd = GetForegroundWindow();
                if (hwnd == nint.Zero) return false;

                GetWindowThreadProcessId(hwnd, out uint pid);
                if (pid == 0) return false;

                using var proc = Process.GetProcessById((int)pid);
                string procName = (proc.ProcessName ?? "").ToLowerInvariant();
                string exeName = procName.EndsWith(".exe") ? procName : procName + ".exe";

                foreach (var item in blacklist)
                {
                    string target = item.Trim().ToLowerInvariant();
                    if (string.Equals(procName, target, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(exeName, target, StringComparison.OrdinalIgnoreCase))
                    {
                        App.Log($"[Blacklist] Suppressed MouseOrb in excluded process: {exeName}");
                        return true;
                    }
                }
            }
            catch { }

            return false;
        }
    }
}
