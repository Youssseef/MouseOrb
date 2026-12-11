using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using MouseOrb.Models;

namespace MouseOrb.Core
{
    public static class ActionExecutor
    {
        // ── P/Invoke for SendInput ──────────────────────────────────────────
        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public nint dwExtraInfo; }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUT { [FieldOffset(0)] public uint type; [FieldOffset(8)] public KEYBDINPUT ki; }

        [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] inputs, int size);
        [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        [DllImport("user32.dll")] static extern bool LockWorkStation();

        // Virtual key constants
        private static readonly Dictionary<string, ushort> VkMap = new(StringComparer.OrdinalIgnoreCase)
        {
            {"VK_VOLUME_MUTE", 0xAD}, {"VK_VOLUME_DOWN", 0xAE}, {"VK_VOLUME_UP", 0xAF},
            {"VK_MEDIA_NEXT_TRACK", 0xB0}, {"VK_MEDIA_PREV_TRACK", 0xB1},
            {"VK_MEDIA_STOP", 0xB2}, {"VK_MEDIA_PLAY_PAUSE", 0xB3},
        };

        public static void Execute(OrbMenuItem item, bool suppressClose = false)
        {
            App.Log($"[ActionExecutor] Execute: '{item.Label}' (Type: {item.ActionType}, Data: '{item.ActionData}')");
            try
            {
                switch (item.ActionType)
                {
                    case ActionType.OpenApp:
                    case ActionType.OpenFolder:
                        if (!string.IsNullOrWhiteSpace(item.ActionData))
                            Process.Start(new ProcessStartInfo(item.ActionData) { UseShellExecute = true });
                        break;

                    case ActionType.OpenFile:
                        if (!string.IsNullOrWhiteSpace(item.ActionData))
                            SystemPowerDisplayHelper.LaunchScript(item.ActionData);
                        break;

                    case ActionType.KeyboardShortcut:
                        SendShortcut(item.ActionData ?? "");
                        break;

                    case ActionType.SystemAction:
                        ExecuteSystemAction(item.ActionData ?? "");
                        break;

                    case ActionType.MacroSimple:
                        MacroExecutor.ExecuteMacroAsync(item.ActionData);
                        break;
                }
                App.Log($"[ActionExecutor] Completed '{item.Label}' successfully.");
            }
            catch (Exception ex)
            {
                App.Log($"[ActionExecutor] ERROR executing '{item.Label}': {ex.Message}");
            }
        }

        // Send a keyboard shortcut like "Ctrl+C", "Win+D", "Win+Shift+S"
        public static void SendShortcut(string shortcut)
        {
            var parts = shortcut.Split('+');
            var keyCodes = new List<ushort>();

            foreach (var part in parts)
            {
                var vk = ResolveVk(part.Trim());
                if (vk != 0) keyCodes.Add(vk);
            }
            if (keyCodes.Count == 0) return;

            App.Log($"[ActionExecutor] SendShortcut: '{shortcut}' (VKs: {string.Join(", ", keyCodes)})");

            // 1. Modifiers & Primary Key Down sequentially with micro-dwell
            for (int i = 0; i < keyCodes.Count; i++)
            {
                ushort vk = keyCodes[i];
                uint extFlag = IsExtended(vk) ? KEYEVENTF_EXTENDEDKEY : 0u;
                if (SendInput(1, new[] { MakeKeyInput(vk, false) }, Marshal.SizeOf<INPUT>()) == 0)
                    keybd_event((byte)vk, 0, extFlag, UIntPtr.Zero);
                if (i < keyCodes.Count - 1) System.Threading.Thread.Sleep(12);
            }

            // 2. Hardware hold dwell
            System.Threading.Thread.Sleep(25);

            // 3. Release up in reverse order
            for (int i = keyCodes.Count - 1; i >= 0; i--)
            {
                ushort vk = keyCodes[i];
                uint extFlag = IsExtended(vk) ? KEYEVENTF_EXTENDEDKEY : 0u;
                if (SendInput(1, new[] { MakeKeyInput(vk, true) }, Marshal.SizeOf<INPUT>()) == 0)
                    keybd_event((byte)vk, 0, KEYEVENTF_KEYUP | extFlag, UIntPtr.Zero);
                if (i > 0) System.Threading.Thread.Sleep(10);
            }
        }

        private static void SendVk(ushort vk)
        {
            uint extFlag = IsExtended(vk) ? KEYEVENTF_EXTENDEDKEY : 0u;
            var down = new[] { MakeKeyInput(vk, false) };
            if (SendInput(1, down, Marshal.SizeOf<INPUT>()) == 0)
                keybd_event((byte)vk, 0, extFlag, UIntPtr.Zero);
            System.Threading.Thread.Sleep(30);
            var up = new[] { MakeKeyInput(vk, true) };
            if (SendInput(1, up, Marshal.SizeOf<INPUT>()) == 0)
                keybd_event((byte)vk, 0, KEYEVENTF_KEYUP | extFlag, UIntPtr.Zero);
        }

        private static INPUT MakeKeyInput(ushort vk, bool keyUp) => new INPUT
        {
            type = INPUT_KEYBOARD,
            ki = new KEYBDINPUT
            {
                wVk = vk,
                dwFlags = (keyUp ? KEYEVENTF_KEYUP : 0u) | (IsExtended(vk) ? KEYEVENTF_EXTENDEDKEY : 0u)
            }
        };

        public static bool IsExtended(ushort vk) =>
            vk is 0x21 or 0x22 or 0x23 or 0x24 or 0x25 or 0x26 or 0x27 or 0x28   // page/arrows
            or 0x2D or 0x2E or 0x5B or 0x5C                                      // insert/del/win
            or >= 0xA6 and <= 0xB7 or 0x2C;                                      // browser, media, volume, printscreen

        private static ushort ResolveVk(string key) => key.ToLowerInvariant() switch
        {
            "ctrl" or "control" => 0x11,
            "shift"             => 0x10,
            "alt"               => 0x12,
            "win" or "windows"  => 0x5B,
            "enter"             => 0x0D,
            "esc" or "escape"   => 0x1B,
            "tab"               => 0x09,
            "space"             => 0x20,
            "back" or "backspace" => 0x08,
            "delete" or "del"   => 0x2E,
            "left"              => 0x25,
            "up"                => 0x26,
            "right"             => 0x27,
            "down"              => 0x28,
            "printscreen"       => 0x2C,
            "f1"  => 0x70, "f2"  => 0x71, "f3"  => 0x72, "f4"  => 0x73,
            "f5"  => 0x74, "f6"  => 0x75, "f7"  => 0x76, "f8"  => 0x77,
            "f9"  => 0x79, "f10" => 0x7A, "f11" => 0x7B, "f12" => 0x7C,
            _ => key.Length == 1 ? (ushort)char.ToUpper(key[0]) : (ushort)0
        };

        private static void ExecuteSystemAction(string actionId) 
        {
            switch (actionId)
            {
                case "screenshot_full":     SendShortcut("Win+PrintScreen"); break;
                case "screenshot_region":   SendShortcut("Win+Shift+S"); break;
                case "screen_record":       SendShortcut("Win+Alt+R"); break;

                case "audio_mute":          SendVk(0xAD); break;
                case "audio_volume_up":     SendVk(0xAF); break;
                case "audio_volume_down":   SendVk(0xAE); break;
                case "audio_next_track":    SendVk(0xB0); break;
                case "audio_prev_track":    SendVk(0xB1); break;
                case "audio_play_pause":    SendVk(0xB3); break;

                case "audio_stop":          SendVk(0xB2); break;

                case "browser_back":        SendShortcut("Alt+Left"); break;
                case "browser_forward":     SendShortcut("Alt+Right"); break;
                case "browser_refresh":     SendShortcut("F5"); break;
                case "browser_new_tab":     SendShortcut("Ctrl+T"); break;
                case "browser_close_tab":   SendShortcut("Ctrl+W"); break;
                case "browser_reopen_tab":  SendShortcut("Ctrl+Shift+T"); break;

                case "window_switch":       SendShortcut("Alt+Tab"); break;
                case "window_close":        SendShortcut("Alt+F4"); break;
                case "window_show_desktop": SendShortcut("Win+D"); break;
                case "window_minimize_all": SendShortcut("Win+M"); break;
                case "window_snap_left":    SendShortcut("Win+Left"); break;
                case "window_snap_right":   SendShortcut("Win+Right"); break;
                case "window_maximize":     SendShortcut("Win+Up"); break;
                case "window_task_view":    SendShortcut("Win+Tab"); break;
                case "window_vdesktop_next":SendShortcut("Win+Ctrl+Right"); break;
                case "window_vdesktop_prev":SendShortcut("Win+Ctrl+Left"); break;

                case "launch_task_manager":
                case "task_manager":        Process.Start(new ProcessStartInfo("taskmgr") { UseShellExecute = true }); break;
                case "launch_explorer":
                case "explorer":            Process.Start(new ProcessStartInfo("explorer") { UseShellExecute = true }); break;
                case "launch_calculator":
                case "calc":                Process.Start(new ProcessStartInfo("calc") { UseShellExecute = true }); break;
                case "launch_settings":
                case "settings":            Process.Start(new ProcessStartInfo("ms-settings:") { UseShellExecute = true }); break;
                case "launch_clipboard_history":
                case "clipboard_history":   SendShortcut("Win+V"); break;
                case "launch_run_dialog":
                case "run_dialog":          SendShortcut("Win+R"); break;

                case "power_lock":          LockWorkStation(); break;
                case "power_sleep":         Process.Start(new ProcessStartInfo("rundll32.exe", "powrprof.dll,SetSuspendState 0,1,0") { UseShellExecute = true }); break;
                case "power_shutdown":      Process.Start("shutdown", "/s /t 0"); break;
                case "power_restart":       Process.Start("shutdown", "/r /t 0"); break;
                case "power_signout":       Process.Start("shutdown", "/l"); break;
                case "power_recycle_bin":       SystemPowerDisplayHelper.EmptyRecycleBin(); break;
                case "display_night_light":     SystemPowerDisplayHelper.OpenNightLightSettings(); break;
                case "display_brightness_up":   SystemPowerDisplayHelper.AdjustBrightness(10); break;
                case "display_brightness_down": SystemPowerDisplayHelper.AdjustBrightness(-10); break;

                case "clipboard_copy":       SendShortcut("Ctrl+C"); break;
                case "clipboard_cut":        SendShortcut("Ctrl+X"); break;
                case "clipboard_paste":      SendShortcut("Ctrl+V"); break;
                case "clipboard_select_all": SendShortcut("Ctrl+A"); break;
                case "clipboard_undo":       SendShortcut("Ctrl+Z"); break;
                case "clipboard_redo":       SendShortcut("Ctrl+Y"); break;
                case "doc_save":             SendShortcut("Ctrl+S"); break;
                case "doc_find":             SendShortcut("Ctrl+F"); break;
                case "clipboard_clear":
                    if (System.Windows.Application.Current != null)
                        System.Windows.Application.Current.Dispatcher.Invoke(System.Windows.Clipboard.Clear);
                    else
                        System.Windows.Clipboard.Clear();
                    break;

                case "open_mouseorb_settings":
                    App.OpenSettings();
                    break;
            }
        }
    }
}
