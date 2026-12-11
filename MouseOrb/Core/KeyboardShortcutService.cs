using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MouseOrb.Core
{
    public sealed class KeyboardShortcutService : IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private const int HotkeyId = 0x9001;

        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint MOD_NOREPEAT = 0x4000;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(nint hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(nint hWnd, int id);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x; public int y; }

        private nint _hwnd;
        private HwndSource? _source;
        private bool _isRegistered;

        public event Action<int, int>? Triggered;

        public void Initialize(nint hwnd, string combo)
        {
            _hwnd = hwnd;
            _source = HwndSource.FromHwnd(hwnd);
            _source?.AddHook(HwndHook);
            Register(combo);
        }

        public void Register(string combo)
        {
            if (_hwnd == nint.Zero) return;
            if (_isRegistered)
            {
                UnregisterHotKey(_hwnd, HotkeyId);
                _isRegistered = false;
            }

            ParseCombo(combo, out uint mods, out uint vk);
            if (vk != 0)
            {
                _isRegistered = RegisterHotKey(_hwnd, HotkeyId, mods | MOD_NOREPEAT, vk);
                App.Log($"[Hotkey] Registered '{combo}' -> Success: {_isRegistered}");
            }
        }

        private nint HwndHook(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && (int)wParam == HotkeyId)
            {
                handled = true;
                if (GetCursorPos(out POINT pt))
                {
                    App.Log($"[Hotkey] Triggered at ({pt.x}, {pt.y})");
                    Triggered?.Invoke(pt.x, pt.y);
                }
            }
            return nint.Zero;
        }

        private static void ParseCombo(string combo, out uint mods, out uint vk)
        {
            mods = 0;
            vk = 0x51; // Default 'Q'
            if (string.IsNullOrWhiteSpace(combo)) { mods = MOD_ALT; return; }

            var parts = combo.Split('+');
            foreach (var raw in parts)
            {
                string p = raw.Trim().ToLowerInvariant();
                if (p is "alt") mods |= MOD_ALT;
                else if (p is "ctrl" or "control") mods |= MOD_CONTROL;
                else if (p is "shift") mods |= MOD_SHIFT;
                else if (p is "win" or "windows") mods |= MOD_WIN;
                else if (p is "space") vk = 0x20;
                else if (p.Length == 1) vk = (uint)char.ToUpperInvariant(p[0]);
                else if (p.StartsWith("f") && int.TryParse(p.Substring(1), out int fNum) && fNum is >= 1 and <= 12)
                    vk = (uint)(0x6F + fNum);
            }

            if (mods == 0) mods = MOD_ALT;
        }

        public void Dispose()
        {
            if (_isRegistered && _hwnd != nint.Zero)
            {
                UnregisterHotKey(_hwnd, HotkeyId);
                _isRegistered = false;
            }
            _source?.RemoveHook(HwndHook);
        }
    }
}
