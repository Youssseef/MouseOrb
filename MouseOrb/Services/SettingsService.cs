using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using MouseOrb.Models;

namespace MouseOrb.Services
{
    public static class SettingsService
    {
        private static readonly string DataDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MouseOrb");

        private static readonly string SettingsFile = Path.Combine(DataDir, "settings.json");

        private static AppSettings? _current;
        public static AppSettings Current => _current ??= Load();

        public static AppSettings Load()
        {
            Directory.CreateDirectory(DataDir);
            if (File.Exists(SettingsFile))
            {
                try
                {
                    var json = File.ReadAllText(SettingsFile);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOpts());
                    if (settings != null && settings.Profiles != null && settings.Profiles.Count > 0)
                    {
                        MigrateSettings(settings);
                        return settings;
                    }
                }
                catch { /* corrupt -> fallback to default */ }
            }
            var def = CreateDefault();
            SaveInternal(def);
            return def;
        }

        private static void MigrateSettings(AppSettings s)
        {
            bool modified = false;
            void FixItem(OrbMenuItem item)
            {
                if (item.Label == "Task Mgr" || item.Label == "Task Man" || (item.ActionData == "launch_task_manager" && (item.Label == "Task Mgr" || item.Label == "Task Man")))
                {
                    item.Label = "Task Manager";
                    modified = true;
                }
                if (item.Label == "Settings" && item.ActionData == "open_mouseorb_settings")
                {
                    item.ActionData = "launch_settings";
                    modified = true;
                }
                if (item.ActionType == ActionType.Folder || (item.Label == "Clipboard" && item.SubItems != null && item.SubItems.Count > 0))
                {
                    item.ActionType = ActionType.SystemAction;
                    item.ActionData = "clipboard_history";
                    item.Icon = "copy";
                    item.Label = "Clipboard";
                    item.SubItems = null;
                    modified = true;
                }
                if (item.SubItems != null)
                {
                    foreach (var sub in item.SubItems) FixItem(sub);
                }
            }
            foreach (var p in s.Profiles)
            {
                if (p.HoverTimerMs == 400 || p.HoverTimerMs <= 0)
                {
                    p.HoverTimerMs = 600;
                    modified = true;
                }
                foreach (var item in p.Items) FixItem(item);

                // EC-7: Normalize legacy OrbitTier orders so inner items are grouped first
                if (p.Items.Take(8).Any(it => it.OrbitTier == 1) && p.Items.Skip(8).Any(it => it.OrbitTier == 0))
                {
                    p.Items = p.Items.OrderBy(it => it.OrbitTier).ToList();
                    modified = true;
                }
                for (int i = 0; i < p.Items.Count; i++)
                {
                    int expTier = i >= 8 ? 1 : 0;
                    if (p.Items[i].OrbitTier != expTier) { p.Items[i].OrbitTier = expTier; modified = true; }
                }

                // EC-10: Prune unused placeholder overflow in single-orbit profiles
                if (!p.DualOrbitEnabled && p.Items.Count > 8 && p.Items.Skip(8).All(it => it.Label == "New Action"))
                {
                    p.Items = p.Items.Take(8).ToList();
                    modified = true;
                }
            }
            if (s.Profiles.Count > 0)
            {
                if (s.DefaultProfileIndex < 0 || s.DefaultProfileIndex >= s.Profiles.Count)
                {
                    s.DefaultProfileIndex = Math.Clamp(s.DefaultProfileIndex, 0, s.Profiles.Count - 1);
                    modified = true;
                }
                if (s.ActiveProfileIndex < 0 || s.ActiveProfileIndex >= s.Profiles.Count)
                {
                    s.ActiveProfileIndex = Math.Clamp(s.ActiveProfileIndex, 0, s.Profiles.Count - 1);
                    modified = true;
                }
            }
            if (modified) SaveInternal(s);
        }

        public static void Save()
        {
            SaveInternal(Current);
        }

        private static void SaveInternal(AppSettings settings)
        {
            try
            {
                Directory.CreateDirectory(DataDir);
                var json = JsonSerializer.Serialize(settings, JsonOpts());
                File.WriteAllText(SettingsFile, json);
            }
            catch { }
        }

        public static void ResetToDefaults()
        {
            _current = CreateDefault();
            Save();
        }

        public static void ExportProfile(Profile profile, string path) => BackupPackageService.ExportProfile(profile, path);
        public static void ExportAll(string path) => BackupPackageService.ExportAll(path);
        public static bool ImportPackage(string path, bool replace) => BackupPackageService.ImportPackage(path, replace);
        public static bool ImportPackageInteractive(string path) => BackupPackageService.ImportPackageInteractive(path);

        public static Profile? ImportProfile(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<Profile>(json, JsonOpts());
        }

        public static JsonSerializerOptions JsonOpts() => new()
        {
            WriteIndented = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        public static AppSettings CreateDefault() => new AppSettings
        {
            LongPressDurationMs = 380,
            ActiveProfileIndex = 0,
            StartWithWindows = true,
            Profiles = new List<Profile>
            {
                new Profile
                {
                    Name = "General",
                    Icon = "taskmgr",
                    ThemeColor = "#38BDF8",
                    Mode = InteractionMode.Click,
                    HoverTimerMs = 600,
                    Items = new List<OrbMenuItem>
                    {
                        // 1. Top (-90°) - Screenshot
                        new OrbMenuItem { Label = "Capture",    Icon = "screenshot", ActionType = ActionType.SystemAction,     ActionData = "screenshot_region",    AccentColor = "#10B981" },
                        // 2. Top-Right (-45°) - Clipboard History (Win+V)
                        new OrbMenuItem { Label = "Clipboard", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_history", AccentColor = "#38BDF8" },
                        // 3. Right (0°) - Audio Mute
                        new OrbMenuItem { Label = "Mute",       Icon = "mute",       ActionType = ActionType.SystemAction,     ActionData = "audio_mute",           AccentColor = "#F59E0B" },
                        // 4. Bottom-Right (45°) - Show Desktop
                        new OrbMenuItem { Label = "Desktop",    Icon = "desktop",    ActionType = ActionType.SystemAction,     ActionData = "window_show_desktop",  AccentColor = "#14B8A6" },
                        // 5. Bottom (90°) - Windows Settings
                        new OrbMenuItem { Label = "Settings",   Icon = "settings",   ActionType = ActionType.SystemAction,     ActionData = "launch_settings", AccentColor = "#8B5CF6" },
                        // 6. Bottom-Left (135°) - Task Manager
                        new OrbMenuItem { Label = "Task Manager", Icon = "taskmgr", ActionType = ActionType.SystemAction, ActionData = "launch_task_manager", AccentColor = "#F43F5E" },
                        // 7. Left (180°) - Paste
                        new OrbMenuItem { Label = "Paste",      Icon = "paste",      ActionType = ActionType.SystemAction,     ActionData = "clipboard_paste",      AccentColor = "#6366F1" },
                        // 8. Top-Left (225°) - Undo
                        new OrbMenuItem { Label = "Undo",       Icon = "undo",       ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+Z",               AccentColor = "#EC4899" },
                    }
                }
            }
        };
    }
}
