using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Threading;

namespace MouseOrb.Core
{
    public class MouseHookEventArgs : EventArgs
    {
        public int X { get; }
        public int Y { get; }
        public MouseHookEventArgs(int x, int y) { X = x; Y = y; }
    }

    public class MouseScrollEventArgs : EventArgs
    {
        public int Delta { get; }
        public MouseScrollEventArgs(int delta) { Delta = delta; }
    }

    // ===========================================================
    //  GlobalMouseHook  –  low-level WH_MOUSE_LL hook
    //  The callback fires on THE THREAD THAT CALLED SetWindowsHookEx.
    //  We therefore install the hook on a dedicated STA thread that
    //  runs its own message-pump, so we can call Dispatcher.Invoke
    //  into the UI thread safely.
    // ===========================================================
    public sealed class GlobalMouseHook : IDisposable
    {
        private const int WH_MOUSE_LL = 14;
        private const int WM_MOUSEMOVE   = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP   = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP   = 0x0205;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MBUTTONUP   = 0x0208;
        private const int WM_MOUSEWHEEL  = 0x020A;
        private const int WM_XBUTTONDOWN = 0x020B;

        public event EventHandler<MouseHookEventArgs>? RightMouseDown;
        public event EventHandler<MouseHookEventArgs>? RightMouseUp;
        public event EventHandler<MouseHookEventArgs>? LeftMouseDown;
        public event EventHandler<MouseHookEventArgs>? LeftMouseUp;
        public event EventHandler<MouseHookEventArgs>? MiddleMouseDown;
        public event EventHandler<MouseHookEventArgs>? MiddleMouseUp;
        public event EventHandler<MouseHookEventArgs>? MouseMoved;
        public event EventHandler<MouseHookEventArgs>? ExtraMouseDown;
        public event EventHandler<MouseScrollEventArgs>? MouseScrolled;

        private nint _hookId = nint.Zero;
        public nint HookId => _hookId;

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate nint LowLevelMouseProc(int nCode, nint wParam, nint lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x, y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData, flags, time;
            public nint dwExtraInfo;
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern nint SetWindowsHookEx(int id, LowLevelMouseProc cb, nint hMod, uint threadId);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UnhookWindowsHookEx(nint hhk);

        [DllImport("user32.dll")]
        static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

        [DllImport("user32.dll")]
        static extern bool GetMessage(out MSG lpMsg, nint hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        static extern nint DispatchMessage(ref MSG lpMsg);

        [StructLayout(LayoutKind.Sequential)]
        struct MSG
        {
            public nint hwnd;
            public uint message;
            public nint wParam, lParam;
            public uint time;
            public POINT pt;
        }

        // Delegate kept alive via field (GC-safe)
        private LowLevelMouseProc? _proc;
        private Thread? _hookThread;
        private volatile bool _disposed;
        private volatile bool _isAnyButtonDown;

        // UI dispatcher to marshal events back
        private readonly Dispatcher _uiDispatcher;

        public GlobalMouseHook()
        {
            _uiDispatcher = Dispatcher.CurrentDispatcher;

            _hookThread = new Thread(HookThreadProc)
            {
                IsBackground = true,
                Name = "MouseOrb-HookThread"
            };
            _hookThread.SetApartmentState(ApartmentState.STA);
            _hookThread.Start();
        }

        private void HookThreadProc()
        {
            // Install hook on THIS thread — callback fires here, no UIPI issues
            _proc = HookCallback;

            _hookId = SetWindowsHookEx(WH_MOUSE_LL, _proc, nint.Zero, 0);
            int err = Marshal.GetLastWin32Error();
            App.Log($"[HookThread] SetWindowsHookEx -> HookId:{_hookId} Win32Error:{err}");

            // Pump messages so Windows can deliver hook callbacks
            while (!_disposed && GetMessage(out var msg, nint.Zero, 0, 0))
            {
                TranslateMessage(ref msg);
                DispatchMessage(ref msg);
            }

            if (_hookId != nint.Zero)
            {
                UnhookWindowsHookEx(_hookId);
                _hookId = nint.Zero;
            }
        }

        private nint HookCallback(int nCode, nint wParam, nint lParam)
        {
            try
            {
                if (nCode >= 0 && lParam != nint.Zero)
                {
                    var s = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                    int msg = (int)wParam;
                    int x = s.pt.x, y = s.pt.y;

                    if (msg == WM_RBUTTONDOWN)
                    {
                        _isAnyButtonDown = true;
                        _uiDispatcher.BeginInvoke(() => RightMouseDown?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_RBUTTONUP)
                    {
                        _isAnyButtonDown = false;
                        _uiDispatcher.BeginInvoke(() => RightMouseUp?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_LBUTTONDOWN)
                    {
                        _isAnyButtonDown = true;
                        _uiDispatcher.BeginInvoke(() => LeftMouseDown?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_LBUTTONUP)
                    {
                        _isAnyButtonDown = false;
                        _uiDispatcher.BeginInvoke(() => LeftMouseUp?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_MBUTTONDOWN)
                    {
                        _isAnyButtonDown = true;
                        _uiDispatcher.BeginInvoke(() => MiddleMouseDown?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_MBUTTONUP)
                    {
                        _isAnyButtonDown = false;
                        _uiDispatcher.BeginInvoke(() => MiddleMouseUp?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_MOUSEMOVE)
                    {
                        if (_isAnyButtonDown)
                        {
                            _uiDispatcher.BeginInvoke(() => MouseMoved?.Invoke(this, new MouseHookEventArgs(x, y)));
                        }
                    }
                    else if (msg == WM_XBUTTONDOWN)
                    {
                        _isAnyButtonDown = true;
                        _uiDispatcher.BeginInvoke(() => ExtraMouseDown?.Invoke(this, new MouseHookEventArgs(x, y)));
                    }
                    else if (msg == WM_MOUSEWHEEL)
                    {
                        int delta = (int)(s.mouseData >> 16);
                        if (delta > 32767) delta -= 65536;
                        _uiDispatcher.BeginInvoke(() => MouseScrolled?.Invoke(this, new MouseScrollEventArgs(delta)));
                    }
                }
            }
            catch (Exception ex)
            {
                App.Log($"[HOOK] Exception: {ex.Message}");
            }

            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        // Post WM_QUIT to the hook thread's message pump so it exits cleanly
        [DllImport("user32.dll")] static extern bool PostThreadMessage(uint idThread, uint Msg, nint wParam, nint lParam);
        private const uint WM_QUIT = 0x0012;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (_hookThread?.IsAlive == true && _hookThread.ManagedThreadId is int tid and > 0)
            {
                PostThreadMessage((uint)tid, WM_QUIT, nint.Zero, nint.Zero);
            }
        }
    }
}
