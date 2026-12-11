using System.Collections.Generic;
using MouseOrb.Models;

namespace MouseOrb.Models
{
    public static class WorkspaceTemplatePresets
    {
        public static readonly List<TemplateDescriptor> AllTemplates = new()
        {
            new("Dev Hub", "Shortcuts for coding, debugging & terminals", "zap", "#38BDF8", "Coding & Terminal Fleet", CreateDeveloperHub),
            new("Web Browser", "High-speed tab navigation & bookmarks", "globe", "#06B6D4", "Web & Browsing Fleet", CreateWebBrowserHub),
            new("Design Studio", "Vector transforms, color sampling & zoom", "desktop", "#A855F7", "Creative & Design Fleet", CreateDesignerHub),
            new("Media & Utility", "Desktop playback, audio, clipboard & tasks", "mute", "#F59E0B", "Media & Audio Fleet", CreateMediaHub)
        };

        public static Profile CreateDeveloperHub()
        {
            var p = new Profile { Name = "Dev Hub", Icon = "zap", ThemeColor = "#38BDF8", TargetApps = new List<string>() };
            p.Items.Add(new OrbMenuItem { Label = "Copy", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_copy", AccentColor = "#38BDF8" });
            p.Items.Add(new OrbMenuItem { Label = "Paste", Icon = "paste", ActionType = ActionType.SystemAction, ActionData = "clipboard_paste", AccentColor = "#818CF8" });
            p.Items.Add(new OrbMenuItem { Label = "Format", Icon = "zap", ActionType = ActionType.KeyboardShortcut, ActionData = "Shift+Alt+F", AccentColor = "#F59E0B" });
            p.Items.Add(new OrbMenuItem { Label = "Terminal", Icon = "desktop", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+Oemtilde", AccentColor = "#22D3EE" });
            p.Items.Add(new OrbMenuItem { Label = "Task Manager", Icon = "taskmgr", ActionType = ActionType.SystemAction, ActionData = "launch_task_manager", AccentColor = "#F43F5E" });
            p.Items.Add(new OrbMenuItem { Label = "Snip", Icon = "screenshot", ActionType = ActionType.SystemAction, ActionData = "screenshot_region", AccentColor = "#10B981" });
            p.Items.Add(new OrbMenuItem { Label = "Save All", Icon = "copy", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+S", AccentColor = "#A855F7" });
            p.Items.Add(new OrbMenuItem { Label = "Undo", Icon = "undo", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+Z", AccentColor = "#EC4899" });
            return p;
        }

        public static Profile CreateDesignerHub()
        {
            var p = new Profile { Name = "Design", Icon = "desktop", ThemeColor = "#A855F7", TargetApps = new List<string>() };
            p.Items.Add(new OrbMenuItem { Label = "Snip", Icon = "screenshot", ActionType = ActionType.SystemAction, ActionData = "screenshot_region", AccentColor = "#10B981" });
            p.Items.Add(new OrbMenuItem { Label = "Color Pick", Icon = "zap", ActionType = ActionType.KeyboardShortcut, ActionData = "Win+Shift+C", AccentColor = "#A855F7" });
            p.Items.Add(new OrbMenuItem { Label = "Duplicate", Icon = "copy", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+D", AccentColor = "#38BDF8" });
            p.Items.Add(new OrbMenuItem { Label = "Group", Icon = "zap", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+G", AccentColor = "#F43F5E" });
            p.Items.Add(new OrbMenuItem { Label = "Copy", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_copy", AccentColor = "#22D3EE" });
            p.Items.Add(new OrbMenuItem { Label = "Paste", Icon = "paste", ActionType = ActionType.SystemAction, ActionData = "clipboard_paste", AccentColor = "#818CF8" });
            p.Items.Add(new OrbMenuItem { Label = "Zoom 100%", Icon = "desktop", ActionType = ActionType.KeyboardShortcut, ActionData = "Shift+0", AccentColor = "#F59E0B" });
            p.Items.Add(new OrbMenuItem { Label = "Undo", Icon = "undo", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+Z", AccentColor = "#EC4899" });
            return p;
        }

        public static Profile CreateMediaHub()
        {
            var p = new Profile { Name = "Media", Icon = "mute", ThemeColor = "#F59E0B", TargetApps = new List<string>() };
            p.Items.Add(new OrbMenuItem { Label = "Play/Pause", Icon = "zap", ActionType = ActionType.SystemAction, ActionData = "audio_play_pause", AccentColor = "#10B981" });
            p.Items.Add(new OrbMenuItem { Label = "Mute", Icon = "mute", ActionType = ActionType.SystemAction, ActionData = "audio_mute", AccentColor = "#F59E0B" });
            p.Items.Add(new OrbMenuItem { Label = "Vol Up", Icon = "zap", ActionType = ActionType.SystemAction, ActionData = "audio_volume_up", AccentColor = "#38BDF8" });
            p.Items.Add(new OrbMenuItem { Label = "Vol Down", Icon = "zap", ActionType = ActionType.SystemAction, ActionData = "audio_volume_down", AccentColor = "#6366F1" });
            p.Items.Add(new OrbMenuItem { Label = "Next Track", Icon = "skip_forward", ActionType = ActionType.SystemAction, ActionData = "audio_next_track", AccentColor = "#A855F7" });
            p.Items.Add(new OrbMenuItem { Label = "Prev Track", Icon = "skip_back", ActionType = ActionType.SystemAction, ActionData = "audio_prev_track", AccentColor = "#EC4899" });
            p.Items.Add(new OrbMenuItem { Label = "Clipboard", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_history", AccentColor = "#22D3EE" });
            p.Items.Add(new OrbMenuItem { Label = "Task Manager", Icon = "taskmgr", ActionType = ActionType.SystemAction, ActionData = "launch_task_manager", AccentColor = "#F43F5E" });
            return p;
        }

        public static Profile CreateWebBrowserHub()
        {
            var p = new Profile { Name = "Web", Icon = "globe", ThemeColor = "#06B6D4", TargetApps = new List<string>() };
            p.Items.Add(new OrbMenuItem { Label = "Back", Icon = "arrow_left", ActionType = ActionType.SystemAction, ActionData = "browser_back", AccentColor = "#38BDF8" });
            p.Items.Add(new OrbMenuItem { Label = "Forward", Icon = "arrow_right", ActionType = ActionType.SystemAction, ActionData = "browser_forward", AccentColor = "#818CF8" });
            p.Items.Add(new OrbMenuItem { Label = "Refresh", Icon = "refresh", ActionType = ActionType.SystemAction, ActionData = "browser_refresh", AccentColor = "#10B981" });
            p.Items.Add(new OrbMenuItem { Label = "New Tab", Icon = "plus", ActionType = ActionType.SystemAction, ActionData = "browser_new_tab", AccentColor = "#F59E0B" });
            p.Items.Add(new OrbMenuItem { Label = "Close Tab", Icon = "close", ActionType = ActionType.SystemAction, ActionData = "browser_close_tab", AccentColor = "#F43F5E" });
            p.Items.Add(new OrbMenuItem { Label = "Reopen Tab", Icon = "undo", ActionType = ActionType.SystemAction, ActionData = "browser_reopen_tab", AccentColor = "#EC4899" });
            p.Items.Add(new OrbMenuItem { Label = "Find in Page", Icon = "search", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+F", AccentColor = "#A855F7" });
            p.Items.Add(new OrbMenuItem { Label = "Bookmark", Icon = "zap", ActionType = ActionType.KeyboardShortcut, ActionData = "Ctrl+D", AccentColor = "#10B981" });
            return p;
        }
        public static Profile CreateBlankWorkspace()
        {
            var p = new Profile { Name = "Workspace", Icon = "desktop", ThemeColor = "#22D3EE" };
            p.Items.Add(new OrbMenuItem { Label = "Copy", Icon = "copy", ActionType = ActionType.SystemAction, ActionData = "clipboard_copy", AccentColor = "#22D3EE" });
            p.Items.Add(new OrbMenuItem { Label = "Paste", Icon = "paste", ActionType = ActionType.SystemAction, ActionData = "clipboard_paste", AccentColor = "#6366F1" });
            return p;
        }
    }

    public record TemplateDescriptor(string Name, string Description, string Icon, string ThemeColor, string TargetAppsPreview, System.Func<Profile> Factory);
}
