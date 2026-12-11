using System;
using System.Collections.Generic;

namespace MouseOrb.Models
{
    public enum ActionType
    {
        OpenApp,
        OpenFile,
        OpenFolder,
        KeyboardShortcut,
        SystemAction,
        Clipboard,
        MacroSimple,
        Folder
    }

    public enum MacroStepType
    {
        Key,    // e.g. "Ctrl+C", "Enter"
        Delay,  // e.g. "100" (ms)
        Text    // e.g. "snippet text"
    }

    public class MacroStep
    {
        public MacroStepType Type { get; set; } = MacroStepType.Key;
        public string Value { get; set; } = "";
    }

    public class CustomMacroDefinition
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "New Macro";
        public string Description { get; set; } = "";
        public List<MacroStep> Steps { get; set; } = new();
    }

    public enum IconType
    {
        Vector,
        TwoChar,
        ImagePath
    }

    public enum InteractionMode
    {
        Hover,
        Click
    }

    public class OrbMenuItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Label { get; set; } = "Action";
        public string Icon { get; set; } = "zap";
        public IconType IconType { get; set; } = IconType.Vector;
        public ActionType ActionType { get; set; } = ActionType.SystemAction;
        public string? ActionData { get; set; }
        public string? Category { get; set; }
        public string AccentColor { get; set; } = "#7C3AED";
        public int OrbitTier { get; set; } = 0; // 0 = Inner Ring / Single, 1 = Outer Ring
        public int SpokeIndex { get; set; } = -1; // -1 = auto-assigned sequential spoke, 0-7 = explicit spoke
        public List<OrbMenuItem>? SubItems { get; set; }
    }

    public class Profile
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Default";
        public string Icon { get; set; } = "zap";
        public string ThemeColor { get; set; } = "#7C3AED";
        public InteractionMode Mode { get; set; } = InteractionMode.Click;
        public int HoverTimerMs { get; set; } = 600;
        public bool DualOrbitEnabled { get; set; } = false;
        public List<string> TargetApps { get; set; } = new();
        public List<OrbMenuItem> Items { get; set; } = new();
    }

    public class AppSettings
    {
        public int LongPressDurationMs { get; set; } = 400;
        public string TriggerButton { get; set; } = "Right";
        public int ActiveProfileIndex { get; set; } = 0;
        public int DefaultProfileIndex { get; set; } = 0;
        public string Language { get; set; } = "en";
        public bool StartWithWindows { get; set; } = false;
        public bool SoundEffectsEnabled { get; set; } = true;
        public string GlobalHotkey { get; set; } = "Alt+Q";
        public bool IsPaused { get; set; } = false;
        public bool HasCompletedOnboarding { get; set; } = false;
        public bool AutoCheckUpdates { get; set; } = true;
        public DateTime? LastUpdateCheckUtc { get; set; }
        public List<string> Blacklist { get; set; } = new();
        public List<CustomMacroDefinition> Macros { get; set; } = new();
        public List<Profile> Profiles { get; set; } = new();
    }

    public class MouseOrbBackupPackage
    {
        public string Version { get; set; } = "2.0";
        public DateTime ExportedAt { get; set; } = DateTime.UtcNow;
        public string App { get; set; } = "MouseOrb";
        public List<Profile> Profiles { get; set; } = new();
        public List<CustomMacroDefinition> Macros { get; set; } = new();
        public int? LongPressDurationMs { get; set; }
        public string? TriggerButton { get; set; }
        public string? GlobalHotkey { get; set; }
        public bool? SoundEffectsEnabled { get; set; }
    }
}
