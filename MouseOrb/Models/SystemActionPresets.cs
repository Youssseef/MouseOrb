using System;

namespace MouseOrb.Models
{
    public sealed class SystemActionPreset
    {
        public string Id { get; }
        public string Label { get; }
        public string Category { get; }
        public string DefaultIcon { get; }

        public SystemActionPreset(string id, string label, string category = "System & Power", string defaultIcon = "zap")
        {
            Id = id;
            Label = label;
            Category = category;
            DefaultIcon = defaultIcon;
        }

        public override string ToString() => Label;
    }

    public static class SystemActionPresets
    {
        public static readonly string[] Categories = new[]
        {
            "All Categories",
            "Clipboard & Editing",
            "Browser & Navigation",
            "Media & Sound",
            "Window Management",
            "System & Power"
        };

        public static readonly SystemActionPreset[] All = new SystemActionPreset[]
        {
            // 1. Clipboard & Editing
            new("clipboard_copy", "Copy (Ctrl+C)", "Clipboard & Editing", "copy"),
            new("clipboard_cut", "Cut (Ctrl+X)", "Clipboard & Editing", "scissors"),
            new("clipboard_paste", "Paste (Ctrl+V)", "Clipboard & Editing", "paste"),
            new("clipboard_select_all", "Select All (Ctrl+A)", "Clipboard & Editing", "type"),
            new("clipboard_undo", "Undo (Ctrl+Z)", "Clipboard & Editing", "undo"),
            new("clipboard_redo", "Redo (Ctrl+Y)", "Clipboard & Editing", "refresh"),
            new("doc_save", "Save Document (Ctrl+S)", "Clipboard & Editing", "save"),
            new("doc_find", "Find in Page / Doc (Ctrl+F)", "Clipboard & Editing", "search"),
            new("clipboard_history", "Clipboard History (Win+V)", "Clipboard & Editing", "copy"),

            // 2. Browser & Navigation
            new("browser_back", "Browser Back (Alt+Left)", "Browser & Navigation", "arrow_left"),
            new("browser_forward", "Browser Forward (Alt+Right)", "Browser & Navigation", "arrow_right"),
            new("browser_refresh", "Refresh Page (F5)", "Browser & Navigation", "refresh"),
            new("browser_new_tab", "New Tab (Ctrl+T)", "Browser & Navigation", "plus"),
            new("browser_close_tab", "Close Tab (Ctrl+W)", "Browser & Navigation", "close"),
            new("browser_reopen_tab", "Reopen Closed Tab (Ctrl+Shift+T)", "Browser & Navigation", "undo"),

            // 3. Media & Sound
            new("audio_play_pause", "Play / Pause Media", "Media & Sound", "play_pause"),
            new("audio_next_track", "Next Track", "Media & Sound", "skip_forward"),
            new("audio_prev_track", "Previous Track", "Media & Sound", "skip_back"),
            new("audio_stop", "Stop Media", "Media & Sound", "stop"),
            new("audio_volume_up", "Volume Up", "Media & Sound", "volume_up"),
            new("audio_volume_down", "Volume Down", "Media & Sound", "volume_down"),
            new("audio_mute", "Toggle Audio Mute", "Media & Sound", "mute"),

            // 4. Window Management
            new("window_switch", "Switch Window (Alt+Tab)", "Window Management", "layers"),
            new("window_close", "Close Active Window (Alt+F4)", "Window Management", "close"),
            new("window_show_desktop", "Show Desktop (Win+D)", "Window Management", "desktop"),
            new("window_minimize_all", "Minimize All Windows (Win+M)", "Window Management", "minimize"),
            new("window_task_view", "Task View (Win+Tab)", "Window Management", "layers"),

            // 5. System Tools & Power
            new("screenshot_region", "Screenshot Region (Win+Shift+S)", "System & Power", "screenshot"),
            new("screenshot_full", "Full Screenshot (Win+PrtScn)", "System & Power", "camera"),
            new("launch_explorer", "Open File Explorer (Win+E)", "System & Power", "folder"),
            new("launch_task_manager", "Launch Task Manager (Ctrl+Shift+Esc)", "System & Power", "taskmgr"),
            new("launch_run_dialog", "Run Command Dialog (Win+R)", "System & Power", "zap"),
            new("launch_calculator", "Launch Calculator", "System & Power", "calc"),
            new("launch_settings", "Windows Settings (Win+I)", "System & Power", "settings"),
            new("power_lock", "Lock Workstation (Win+L)", "System & Power", "lock"),
            new("power_sleep", "Sleep Workstation", "System & Power", "sleep"),
            new("power_recycle_bin", "Empty Recycle Bin", "System & Power", "trash"),
            new("display_night_light", "Night Light Settings", "System & Power", "sleep"),
            new("display_brightness_up", "Brightness Up (+10%)", "System & Power", "settings"),
            new("display_brightness_down", "Brightness Down (-10%)", "System & Power", "sleep"),
            new("open_mouseorb_settings", "Open MouseOrb Studio", "System & Power", "settings")
        };

        public static readonly (string key, string label)[] PresetIcons = new[]
        {
            ("zap", "Quick Action"), ("copy", "Copy"), ("scissors", "Cut"), ("paste", "Paste"), ("undo", "Undo"),
            ("save", "Save"), ("search", "Search"), ("globe", "Web"), ("arrow_left", "Left"), ("arrow_right", "Right"),
            ("play_pause", "Media Play"), ("skip_forward", "Next"), ("skip_back", "Prev"), ("volume_up", "Vol Up"),
            ("volume_down", "Vol Down"), ("mute", "Mute"), ("music", "Music"), ("mic", "Microphone"),
            ("headphones", "Headphones"), ("video", "Video"), ("gamepad", "Gaming"), ("terminal", "Terminal"),
            ("code", "Code"), ("git_branch", "Git"), ("cpu", "Processor"), ("database", "Database"),
            ("desktop", "Desktop"), ("minimize", "Minimize"), ("maximize", "Maximize"), ("layout", "Layout"),
            ("grid", "Grid"), ("taskmgr", "Task Manager"), ("folder", "Folder"), ("settings", "Settings"),
            ("screenshot", "Screenshot"), ("camera", "Camera"), ("mail", "Mail"), ("calendar", "Calendar"),
            ("pin", "Pin"), ("bookmark", "Bookmark"), ("printer", "Print"), ("link", "Link"),
            ("lock", "Lock PC"), ("sleep", "Sleep PC"), ("power", "Power"), ("wrench", "Tools"),
            ("trash", "Trash"), ("wifi", "WiFi"), ("bluetooth", "Bluetooth"), ("battery", "Battery"),
            ("calc", "Calculator"), ("palette", "Palette"), ("heart", "Favorite"), ("star", "Star")
        };

        public static readonly string[] ColorSwatches = new[]
        {
            "#22D3EE", "#7C3AED", "#10B981", "#F59E0B", "#F43F5E", "#EC4899", "#6366F1", "#14B8A6"
        };
    }
}
