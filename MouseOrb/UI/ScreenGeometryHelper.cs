using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace MouseOrb.UI
{
    public static class ScreenGeometryHelper
    {
        private const uint MONITOR_DEFAULTTONEAREST = 2;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        [DllImport("user32.dll")]
        private static extern nint MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern nint MonitorFromWindow(nint hwnd, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(nint hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(nint hmonitor, int dpiType, out uint dpiX, out uint dpiY);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForSystem();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        public static double GetPrimaryScale()
        {
            try
            {
                uint dpi = GetDpiForSystem();
                if (dpi > 0) return dpi / 96.0;
            }
            catch { }
            return 1.0;
        }

        public static double GetMonitorScale(nint hMon, Window? window = null)
        {
            try
            {
                if (hMon != IntPtr.Zero && GetDpiForMonitor(hMon, 0, out uint dpiX, out _) == 0 && dpiX > 0)
                    return dpiX / 96.0;
            }
            catch { }

            if (window != null)
            {
                var dpi = VisualTreeHelper.GetDpi(window);
                if (dpi.DpiScaleX > 0) return dpi.DpiScaleX;
            }

            return GetPrimaryScale();
        }

        public static void PositionOnCursorScreen(Window window, int screenX, int screenY, double centerOffset)
        {
            App.Log($"[GEOM] PositionOnCursorScreen start: cursor=({screenX},{screenY}) centerOffset={centerOffset}");
            try
            {
                var helper = new WindowInteropHelper(window);
                nint hwnd = helper.EnsureHandle();

                POINT pt = new POINT { x = screenX, y = screenY };
                nint hMon = MonitorFromPoint(pt, MONITOR_DEFAULTTONEAREST);

                var info = new MONITORINFOEX();
                info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (hMon != IntPtr.Zero && GetMonitorInfo(hMon, ref info))
                {
                    double targetScale = GetMonitorScale(hMon, window);

                    const double designSize = 560.0;
                    window.Width = designSize;
                    window.Height = designSize;

                    var content = (window.Content as FrameworkElement) ?? (window.FindName("RootCanvas") as FrameworkElement);
                    if (content != null && content.LayoutTransform != Transform.Identity)
                        content.LayoutTransform = Transform.Identity;

                    int physWidth = (int)Math.Round(designSize * targetScale);
                    int physHeight = physWidth;
                    int physOffset = physWidth / 2;

                    int targetX = screenX - physOffset;
                    int targetY = screenY - physOffset;

                    int maxX = Math.Max(info.rcWork.Left, info.rcWork.Right - physWidth);
                    int maxY = Math.Max(info.rcWork.Top, info.rcWork.Bottom - physHeight);
                    int clampedX = Math.Clamp(targetX, info.rcWork.Left, maxX);
                    int clampedY = Math.Clamp(targetY, info.rcWork.Top, maxY);

                    App.Log($"[GEOM] Mon:{info.szDevice} targetScale:{targetScale:F2} physSize:({physWidth}x{physHeight}) physPos:({clampedX},{clampedY})");

                    SetWindowPos(hwnd, IntPtr.Zero, clampedX, clampedY, physWidth, physHeight, SWP_NOZORDER | SWP_NOACTIVATE);
                    return;
                }
            }
            catch (Exception ex)
            {
                App.Log($"[ScreenGeometryHelper] PositionOnCursorScreen error: {ex}");
            }

            try
            {
                App.Log($"[GEOM] FALLBACK executed! wa={SystemParameters.WorkArea}");
                var wa = SystemParameters.WorkArea;
                window.Left = Math.Clamp(screenX - centerOffset, wa.Left, Math.Max(wa.Left, wa.Right - 560));
                window.Top = Math.Clamp(screenY - centerOffset, wa.Top, Math.Max(wa.Top, wa.Bottom - 560));
            }
            catch { }
        }

        public static Rect GetWorkAreaDip(Window window)
        {
            try
            {
                var helper = new WindowInteropHelper(window);
                nint hwnd = helper.EnsureHandle();
                nint hMon = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);

                var info = new MONITORINFOEX();
                info.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                if (hMon != IntPtr.Zero && GetMonitorInfo(hMon, ref info))
                {
                    double primaryScale = GetPrimaryScale();
                    double left = info.rcWork.Left / primaryScale;
                    double top = info.rcWork.Top / primaryScale;
                    double width = (info.rcWork.Right - info.rcWork.Left) / primaryScale;
                    double height = (info.rcWork.Bottom - info.rcWork.Top) / primaryScale;
                    return new Rect(left, top, width, height);
                }
            }
            catch { }

            return SystemParameters.WorkArea;
        }
    }
}
