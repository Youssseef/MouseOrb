using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using MouseOrb.Models;

namespace MouseOrb.Services
{
    public static class BackupPackageService
    {
        public static void ExportProfile(Profile profile, string path)
        {
            var s = SettingsService.Current;
            var usedMacroIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in profile.Items)
            {
                if (it.ActionType == ActionType.MacroSimple && !string.IsNullOrEmpty(it.ActionData))
                    usedMacroIds.Add(it.ActionData);
                if (it.SubItems != null)
                {
                    foreach (var sub in it.SubItems)
                    {
                        if (sub.ActionType == ActionType.MacroSimple && !string.IsNullOrEmpty(sub.ActionData))
                            usedMacroIds.Add(sub.ActionData);
                    }
                }
            }

            var macros = s.Macros.Where(m => usedMacroIds.Contains(m.Id) || usedMacroIds.Contains(m.Name)).ToList();
            if (macros.Count == 0 && s.Macros.Count > 0) macros = s.Macros.ToList();

            var package = new MouseOrbBackupPackage
            {
                Version = "2.0",
                ExportedAt = DateTime.UtcNow,
                App = "MouseOrb",
                Profiles = new List<Profile> { profile },
                Macros = macros,
                LongPressDurationMs = s.LongPressDurationMs,
                TriggerButton = s.TriggerButton,
                GlobalHotkey = s.GlobalHotkey,
                SoundEffectsEnabled = s.SoundEffectsEnabled
            };
            var json = JsonSerializer.Serialize(package, SettingsService.JsonOpts());
            File.WriteAllText(path, json);
        }

        public static void ExportAll(string path)
        {
            var s = SettingsService.Current;
            var package = new MouseOrbBackupPackage
            {
                Version = "2.0",
                ExportedAt = DateTime.UtcNow,
                App = "MouseOrb",
                Profiles = s.Profiles,
                Macros = s.Macros,
                LongPressDurationMs = s.LongPressDurationMs,
                TriggerButton = s.TriggerButton,
                GlobalHotkey = s.GlobalHotkey,
                SoundEffectsEnabled = s.SoundEffectsEnabled
            };
            var json = JsonSerializer.Serialize(package, SettingsService.JsonOpts());
            File.WriteAllText(path, json);
        }

        public static bool ImportPackage(string path, bool replace)
        {
            try
            {
                var json = File.ReadAllText(path);
                List<Profile> targetProfiles = new();
                List<CustomMacroDefinition> targetMacros = new();
                int? lp = null; string? hotkey = null; string? trigger = null; bool? sound = null;

                using (var doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("Profiles", out _) || root.TryGetProperty("profiles", out _))
                    {
                        var pkg = JsonSerializer.Deserialize<MouseOrbBackupPackage>(json, SettingsService.JsonOpts());
                        if (pkg != null)
                        {
                            targetProfiles = pkg.Profiles ?? new();
                            targetMacros = pkg.Macros ?? new();
                            lp = pkg.LongPressDurationMs;
                            hotkey = pkg.GlobalHotkey;
                            trigger = pkg.TriggerButton;
                            sound = pkg.SoundEffectsEnabled;
                        }
                    }
                    else if (root.TryGetProperty("Items", out _) || root.TryGetProperty("items", out _))
                    {
                        var single = JsonSerializer.Deserialize<Profile>(json, SettingsService.JsonOpts());
                        if (single != null) targetProfiles.Add(single);
                    }
                }

                if (targetProfiles.Count == 0 && targetMacros.Count == 0) return false;

                foreach (var p in targetProfiles)
                {
                    if (p.Items.Take(8).Any(it => it.OrbitTier == 1) && p.Items.Skip(8).Any(it => it.OrbitTier == 0))
                        p.Items = p.Items.OrderBy(it => it.OrbitTier).ToList();
                    for (int i = 0; i < p.Items.Count; i++) p.Items[i].OrbitTier = i >= 8 ? 1 : 0;
                }

                if (replace)
                {
                    if (targetProfiles.Count > 0)
                    {
                        SettingsService.Current.Profiles = targetProfiles;
                        SettingsService.Current.ActiveProfileIndex = 0;
                    }
                    SettingsService.Current.Macros = targetMacros;
                    if (lp.HasValue) SettingsService.Current.LongPressDurationMs = lp.Value;
                    if (!string.IsNullOrEmpty(hotkey)) SettingsService.Current.GlobalHotkey = hotkey;
                    if (!string.IsNullOrEmpty(trigger)) SettingsService.Current.TriggerButton = trigger;
                    if (sound.HasValue) SettingsService.Current.SoundEffectsEnabled = sound.Value;
                }
                else
                {
                    foreach (var m in targetMacros)
                    {
                        if (!SettingsService.Current.Macros.Exists(x => x.Id == m.Id || string.Equals(x.Name, m.Name, StringComparison.OrdinalIgnoreCase)))
                            SettingsService.Current.Macros.Add(m);
                    }
                    foreach (var p in targetProfiles)
                    {
                        p.Id = Guid.NewGuid().ToString();
                        SettingsService.Current.Profiles.Add(p);
                    }
                }

                SettingsService.Save();
                return true;
            }
            catch { return false; }
        }

        public static bool ImportPackageInteractive(string path)
        {
            try
            {
                var json = File.ReadAllText(path);
                int pCount = 0; int mCount = 0; string singleName = "";
                using (var doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    if (root.TryGetProperty("Profiles", out var pArr) || root.TryGetProperty("profiles", out pArr))
                        pCount = pArr.GetArrayLength();
                    if (root.TryGetProperty("Macros", out var mArr) || root.TryGetProperty("macros", out mArr))
                        mCount = mArr.GetArrayLength();
                    if (pCount == 0 && (root.TryGetProperty("Items", out _) || root.TryGetProperty("items", out _)))
                    {
                        pCount = 1;
                        if (root.TryGetProperty("Name", out var n) || root.TryGetProperty("name", out n))
                            singleName = n.GetString() ?? "Workspace";
                    }
                }

                if (pCount == 0 && mCount == 0)
                {
                    MessageBox.Show("The selected file does not contain valid MouseOrb workspaces or macros.", "Invalid Backup", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (pCount == 1 && mCount == 0 && !string.IsNullOrEmpty(singleName))
                {
                    var res = MessageBox.Show($"Import workspace \"{singleName}\" into your workspace library?", "Import Workspace", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (res != MessageBoxResult.Yes) return false;
                    return ImportPackage(path, replace: false);
                }

                string msg = $"MouseOrb Backup Package:\n• Workspaces: {pCount}\n• Custom Macros: {mCount}\n\nWould you like to Merge with your existing workspaces or Replace current setup?\n\n• Yes: MERGE (Keep existing & add imported)\n• No: REPLACE (Overwrite current with backup)\n• Cancel: Abort";
                var choice = MessageBox.Show(msg, "Import Backup Package", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (choice == MessageBoxResult.Cancel) return false;

                bool ok = ImportPackage(path, replace: (choice == MessageBoxResult.No));
                if (ok) AudioFeedbackService.PlayConfirm();
                return ok;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to import package: {ex.Message}", "Import Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}
