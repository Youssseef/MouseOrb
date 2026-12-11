using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace MouseOrb.Settings.Dialogs
{
    public record InstalledAppItem(string Name, string ExeName);

    public static class InstalledAppScanner
    {
        public static List<InstalledAppItem> ScanInstalledApps()
        {
            var list = new List<InstalledAppItem>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 1. Scan Start Menu Shortcuts (.lnk) via WScript.Shell
            try
            {
                dynamic? shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")!);
                if (shell != null)
                {
                    var dirs = new[]
                    {
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs"),
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"Microsoft\Windows\Start Menu\Programs")
                    };
                    foreach (var d in dirs)
                    {
                        if (!Directory.Exists(d)) continue;
                        foreach (var lnk in Directory.EnumerateFiles(d, "*.lnk", SearchOption.AllDirectories))
                        {
                            try
                            {
                                dynamic sc = shell.CreateShortcut(lnk);
                                string target = sc.TargetPath;
                                if (!string.IsNullOrEmpty(target) && target.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(target))
                                {
                                    string name = Path.GetFileNameWithoutExtension(lnk);
                                    string exe = Path.GetFileName(target).ToLowerInvariant();
                                    if (!IsIgnored(name, exe) && seen.Add(exe)) list.Add(new InstalledAppItem(name, exe));
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            catch { }

            // 2. Scan Registry App Paths
            foreach (var root in new[] { Registry.CurrentUser, Registry.LocalMachine })
            {
                try
                {
                    using var key = root.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths");
                    if (key != null)
                    {
                        foreach (var sub in key.GetSubKeyNames())
                        {
                            try
                            {
                                using var sk = key.OpenSubKey(sub);
                                string? val = (sk?.GetValue("") as string)?.Trim('\"');
                                if (!string.IsNullOrEmpty(val) && val.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(val))
                                {
                                    string exe = Path.GetFileName(val).ToLowerInvariant();
                                    string name = Path.GetFileNameWithoutExtension(sub);
                                    name = char.ToUpperInvariant(name[0]) + name[1..];
                                    if (!IsIgnored(name, exe) && seen.Add(exe)) list.Add(new InstalledAppItem(name, exe));
                                }
                            }
                            catch { }
                        }
                    }
                }
                catch { }
            }

            // 3. Supplement with Running Apps (FileDescription)
            var myPid = Process.GetCurrentProcess().Id;
            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    if (proc.MainWindowHandle == IntPtr.Zero || proc.Id == myPid) continue;
                    string raw = proc.ProcessName.ToLowerInvariant();
                    string exe = raw.EndsWith(".exe") ? raw : $"{raw}.exe";
                    if (seen.Add(exe))
                    {
                        string desc = proc.MainModule?.FileVersionInfo?.FileDescription ?? "";
                        string name = !string.IsNullOrWhiteSpace(desc) ? desc : char.ToUpperInvariant(raw[0]) + raw[1..];
                        if (!IsIgnored(name, exe)) list.Add(new InstalledAppItem(name, exe));
                    }
                }
                catch { }
            }

            return list.OrderBy(a => a.Name).ToList();
        }

        private static bool IsIgnored(string name, string exe)
        {
            string l = name.ToLowerInvariant(), e = exe.ToLowerInvariant();
            return l.Contains("unins") || l.Contains("uninstall") || l.Contains("installer") || l.Contains("readme") ||
                   l.Contains("documentation") || l.Contains("help") || e == "applicationframehost.exe" || e == "systemsettings.exe";
        }
    }
}
