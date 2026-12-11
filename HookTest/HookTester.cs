// Minimal standalone hook tester - drop to Desktop and run
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

class HookTester
{
    const int WH_MOUSE_LL = 14;
    const int WM_RBUTTONDOWN = 0x0204;
    
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    delegate nint LowLevelProc(int nCode, nint wParam, nint lParam);
    
    [StructLayout(LayoutKind.Sequential)]
    struct POINT { public int x, y; }
    [StructLayout(LayoutKind.Sequential)]
    struct MSLL { public POINT pt; public uint md, f, t; public nint extra; }
    [StructLayout(LayoutKind.Sequential)]
    struct MSG { public nint h; public uint m; public nint w, l, t; public POINT p; }
    
    [DllImport("user32.dll", SetLastError = true)] static extern nint SetWindowsHookEx(int id, LowLevelProc cb, nint hMod, uint tid);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(nint h);
    [DllImport("user32.dll")] static extern nint CallNextHookEx(nint h, int n, nint w, nint l);
    [DllImport("user32.dll")] static extern bool GetMessage(out MSG m, nint h, uint a, uint b);
    [DllImport("user32.dll")] static extern bool TranslateMessage(ref MSG m);
    [DllImport("user32.dll")] static extern nint DispatchMessage(ref MSG m);

    static readonly string LogFile = Path.Combine(AppContext.BaseDirectory, "hooktest.log");
    static nint _hook;
    static LowLevelProc? _proc;

    static void Log(string msg) => File.AppendAllText(LogFile, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\r\n");

    static nint Callback(int n, nint w, nint l)
    {
        if (n >= 0)
        {
            var s = Marshal.PtrToStructure<MSLL>(l);
            if ((int)w == WM_RBUTTONDOWN)
                Log($"*** RIGHT CLICK DETECTED at ({s.pt.x},{s.pt.y}) ***");
        }
        return CallNextHookEx(_hook, n, w, l);
    }

    [STAThread]
    static void Main()
    {
        Log("HookTester starting...");
        _proc = Callback;
        _hook = SetWindowsHookEx(WH_MOUSE_LL, _proc, nint.Zero, 0);
        Log($"Hook installed: {_hook}, Error: {Marshal.GetLastWin32Error()}");
        Log("RIGHT-CLICK ANYWHERE NOW to test...");
        
        while (GetMessage(out var msg, nint.Zero, 0, 0))
        {
            TranslateMessage(ref msg);
            DispatchMessage(ref msg);
        }
        
        UnhookWindowsHookEx(_hook);
        Log("Done.");
    }
}
