using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using MouseOrb.Models;

namespace MouseOrb.Core
{
    public static class MacroExecutor
    {
        private const uint INPUT_KEYBOARD = 1;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_UNICODE = 0x0004;

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT { public ushort wVk, wScan; public uint dwFlags, time; public nint dwExtraInfo; }

        [StructLayout(LayoutKind.Explicit)]
        private struct INPUT { [FieldOffset(0)] public uint type; [FieldOffset(8)] public KEYBDINPUT ki; }

        [DllImport("user32.dll")] static extern uint SendInput(uint n, INPUT[] inputs, int size);

        public static void ExecuteMacroAsync(string? actionData)
        {
            if (string.IsNullOrWhiteSpace(actionData)) return;

            Task.Run(async () =>
            {
                try
                {
                    var steps = ParseSteps(actionData);
                    foreach (var step in steps)
                    {
                        switch (step.Type)
                        {
                            case MacroStepType.Key:
                                if (!string.IsNullOrWhiteSpace(step.Value))
                                    ActionExecutor.SendShortcut(step.Value.Trim());
                                break;

                            case MacroStepType.Delay:
                                if (int.TryParse(step.Value, out int ms))
                                {
                                    int safeDelay = Math.Clamp(ms, 10, 5000);
                                    await Task.Delay(safeDelay);
                                }
                                else
                                {
                                    await Task.Delay(100);
                                }
                                break;

                            case MacroStepType.Text:
                                if (!string.IsNullOrEmpty(step.Value))
                                    SendText(step.Value);
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    App.Log($"[MacroExecutor] Error: {ex.Message}");
                }
            });
        }

        public static List<MacroStep> ParseSteps(string actionData)
        {
            var list = new List<MacroStep>();
            if (string.IsNullOrWhiteSpace(actionData)) return list;

            // Try JSON deserialization first
            if (actionData.TrimStart().StartsWith("["))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<List<MacroStep>>(actionData, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    });
                    if (parsed != null && parsed.Count > 0) return parsed;
                }
                catch { }
            }

            // Fallback: Semicolon separated list of shortcuts (legacy)
            foreach (var part in actionData.Split(';'))
            {
                var trimmed = part.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (trimmed.StartsWith("delay:", StringComparison.OrdinalIgnoreCase))
                {
                    list.Add(new MacroStep { Type = MacroStepType.Delay, Value = trimmed[6..].Trim() });
                }
                else if (trimmed.StartsWith("text:", StringComparison.OrdinalIgnoreCase))
                {
                    list.Add(new MacroStep { Type = MacroStepType.Text, Value = trimmed[5..] });
                }
                else
                {
                    list.Add(new MacroStep { Type = MacroStepType.Key, Value = trimmed });
                }
            }

            return list;
        }

        public static string SerializeSteps(List<MacroStep> steps)
        {
            return JsonSerializer.Serialize(steps, new JsonSerializerOptions
            {
                WriteIndented = false,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
            });
        }

        public static void SendText(string text)
        {
            foreach (char c in text)
            {
                var down = new INPUT
                {
                    type = INPUT_KEYBOARD,
                    ki = new KEYBDINPUT { wVk = 0, wScan = c, dwFlags = KEYEVENTF_UNICODE, time = 0, dwExtraInfo = 0 }
                };
                var up = new INPUT
                {
                    type = INPUT_KEYBOARD,
                    ki = new KEYBDINPUT { wVk = 0, wScan = c, dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP, time = 0, dwExtraInfo = 0 }
                };
                SendInput(2, new[] { down, up }, Marshal.SizeOf<INPUT>());
            }
        }
    }
}
