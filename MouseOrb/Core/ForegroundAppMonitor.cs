using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MouseOrb.Services;

namespace MouseOrb.Core
{
    public sealed class ForegroundAppMonitor : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern nint GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId);

        private readonly DispatcherTimer _timer;
        public event Action<int, string>? ProfileAutoSwitchRequested;

        public ForegroundAppMonitor()
        {
            _timer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };
            _timer.Tick += (_, _) => CheckForegroundProcess();
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();

        public static int? GetMatchedProfileIndex()
        {
            try
            {
                var hwnd = GetForegroundWindow();
                if (hwnd == nint.Zero) return null;

                GetWindowThreadProcessId(hwnd, out uint pid);
                if (pid == 0) return null;

                using var proc = Process.GetProcessById((int)pid);
                string procName = (proc.ProcessName ?? "").ToLowerInvariant();
                string exeName = procName.EndsWith(".exe") ? procName : procName + ".exe";

                var s = SettingsService.Current;
                for (int i = 0; i < s.Profiles.Count; i++)
                {
                    var p = s.Profiles[i];
                    if (p.TargetApps == null || p.TargetApps.Count == 0) continue;

                    foreach (var target in p.TargetApps)
                    {
                        var tClean = target.Trim().ToLowerInvariant();
                        if (string.Equals(procName, tClean, StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(exeName, tClean, StringComparison.OrdinalIgnoreCase))
                        {
                            return i;
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        private void CheckForegroundProcess()
        {
            try
            {
                int? match = GetMatchedProfileIndex();
                if (match.HasValue)
                {
                    var s = SettingsService.Current;
                    if (s.ActiveProfileIndex != match.Value && match.Value < s.Profiles.Count)
                    {
                        App.Log($"[AutoSwitch] Switching to profile '{s.Profiles[match.Value].Name}'");
                        ProfileAutoSwitchRequested?.Invoke(match.Value, s.Profiles[match.Value].Name);
                    }
                }
            }
            catch { }
        }

        public void Dispose() => _timer.Stop();
    }
}
