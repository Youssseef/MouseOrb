using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using MouseOrb.UI;
using Xunit;
using Xunit.Abstractions;

namespace MouseOrb.Core.Tests
{
    public class ScreenGeometryTests
    {
        private readonly ITestOutputHelper _output;

        public ScreenGeometryTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDpiAwarenessContext(nint value);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(nint hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(nint hwnd);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [Fact]
        public void TestPositionOnCursorScreenBothMonitors()
        {
            try { SetProcessDpiAwarenessContext(-4); } catch { }

            var thread = new Thread(() =>
            {
                var canvas = new Canvas { Name = "RootCanvas", Width = 560, Height = 560 };
                var win = new Window
                {
                    Width = 560,
                    Height = 560,
                    WindowStyle = WindowStyle.None,
                    AllowsTransparency = true,
                    WindowStartupLocation = WindowStartupLocation.Manual,
                    Content = canvas
                };

                nint hwnd = new WindowInteropHelper(win).EnsureHandle();

                // Test 1: Secondary Monitor (4800, 1191)
                ScreenGeometryHelper.PositionOnCursorScreen(win, 4800, 1191, 280);
                win.Show();
                ScreenGeometryHelper.PositionOnCursorScreen(win, 4800, 1191, 280);
                GetWindowRect(hwnd, out RECT rc1);
                int w1 = rc1.Right - rc1.Left;
                int h1 = rc1.Bottom - rc1.Top;
                int c1X = rc1.Left + w1 / 2;
                int c1Y = rc1.Top + h1 / 2;
                _output.WriteLine($"[SECONDARY 1] Rect=({rc1.Left},{rc1.Top})->({rc1.Right},{rc1.Bottom}) Size=({w1}x{h1}) Center=({c1X},{c1Y})");
                win.Hide();

                // Test 2: Primary Monitor (1920, 1080)
                ScreenGeometryHelper.PositionOnCursorScreen(win, 1920, 1080, 280);
                win.Show();
                ScreenGeometryHelper.PositionOnCursorScreen(win, 1920, 1080, 280);
                GetWindowRect(hwnd, out RECT rc2);
                int w2 = rc2.Right - rc2.Left;
                int h2 = rc2.Bottom - rc2.Top;
                int c2X = rc2.Left + w2 / 2;
                int c2Y = rc2.Top + h2 / 2;
                _output.WriteLine($"[PRIMARY 1] Rect=({rc2.Left},{rc2.Top})->({rc2.Right},{rc2.Bottom}) Size=({w2}x{h2}) Center=({c2X},{c2Y})");
                win.Hide();

                // Test 3: Secondary Monitor Again (4800, 1191)
                ScreenGeometryHelper.PositionOnCursorScreen(win, 4800, 1191, 280);
                win.Show();
                ScreenGeometryHelper.PositionOnCursorScreen(win, 4800, 1191, 280);
                GetWindowRect(hwnd, out RECT rc3);
                int w3 = rc3.Right - rc3.Left;
                int h3 = rc3.Bottom - rc3.Top;
                int c3X = rc3.Left + w3 / 2;
                int c3Y = rc3.Top + h3 / 2;
                _output.WriteLine($"[SECONDARY 2] Rect=({rc3.Left},{rc3.Top})->({rc3.Right},{rc3.Bottom}) Size=({w3}x{h3}) Center=({c3X},{c3Y})");
                win.Hide();

                // Test 4: Primary Monitor Again (1920, 1080)
                ScreenGeometryHelper.PositionOnCursorScreen(win, 1920, 1080, 280);
                win.Show();
                ScreenGeometryHelper.PositionOnCursorScreen(win, 1920, 1080, 280);
                GetWindowRect(hwnd, out RECT rc4);
                int w4 = rc4.Right - rc4.Left;
                int h4 = rc4.Bottom - rc4.Top;
                int c4X = rc4.Left + w4 / 2;
                int c4Y = rc4.Top + h4 / 2;
                _output.WriteLine($"[PRIMARY 2] Rect=({rc4.Left},{rc4.Top})->({rc4.Right},{rc4.Bottom}) Size=({w4}x{h4}) Center=({c4X},{c4Y})");

                win.Close();
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }

        [Fact]
        public void PositionOnCursorScreen_ExecutesWithoutException()
        {
            var thread = new Thread(() =>
            {
                var canvas = new Canvas { Width = 560, Height = 560 };
                var win = new Window
                {
                    Width = 560,
                    Height = 560,
                    WindowStyle = WindowStyle.None,
                    Content = canvas
                };

                ScreenGeometryHelper.PositionOnCursorScreen(win, 500, 500, 280);
                ScreenGeometryHelper.PositionOnCursorScreen(win, 4200, 900, 280);
                ScreenGeometryHelper.PositionOnCursorScreen(win, -1200, 500, 280);
                win.Close();
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }

        [Fact]
        public void GetWorkAreaDip_ReturnsValidNonEmptyRect()
        {
            var thread = new Thread(() =>
            {
                var win = new Window
                {
                    Width = 1020,
                    Height = 700,
                    WindowStyle = WindowStyle.None
                };

                var wa = ScreenGeometryHelper.GetWorkAreaDip(win);
                Assert.True(wa.Width > 0, "Work area width must be greater than 0");
                Assert.True(wa.Height > 0, "Work area height must be greater than 0");

                win.Close();
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }
    }
}
