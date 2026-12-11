using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using MouseOrb.Core;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.Settings;
using MouseOrb.UI;
using Application = System.Windows.Application;

namespace MouseOrb
{
    public partial class App : Application
    {
        private static App? _instance;
        private SingleInstanceCoordinator? _coordinator;
        public static void OpenSettings()
        {
            if (_instance == null) return;
            if (_instance.Dispatcher.CheckAccess()) _instance.ShowSettings();
            else _instance.Dispatcher.BeginInvoke(new Action(() => _instance.ShowSettings()));
        }

        public static void UpdateDetectorSensitivity(int ms) { if (_instance?._detector != null) { _instance._detector.ThresholdMs = ms; Log($"[APP] Detector sensitivity live updated to {ms} ms."); } }
        public static void UpdateTrigger(string trigger) { _instance?._trayService?.UpdateTooltip(); Log($"[APP] Trigger updated to {trigger}."); }

        private GlobalMouseHook? _hook;
        private LongPressDetector? _detector;
        private KeyboardShortcutService? _hotkeyService;
        private ForegroundAppMonitor? _appMonitor;
        private OrbWindow? _orbWindow;
        private SettingsWindow? _settingsWindow;
        private TrayIconService? _trayService;
        private Window? _anchorWindow;

        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");

        public static void Log(string msg)
        {
            try { File.AppendAllText(LogPath, $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\r\n"); } catch { }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool SetProcessDpiAwarenessContext(nint value);

        public App()
        {
            try { SetProcessDpiAwarenessContext(-4); } catch { }
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            Log("App constructor. ShutdownMode = OnExplicitShutdown.");
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Length > 0 && string.Equals(e.Args[0], "--gen-ico", StringComparison.OrdinalIgnoreCase))
            {
                string targetPath = e.Args.Length > 1 ? e.Args[1] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.ico");
                MouseOrbBrand.SaveBrandIconToDisk(targetPath);
                Shutdown(0);
                return;
            }

            _coordinator = new SingleInstanceCoordinator();
            if (!_coordinator.TryAcquire(() => Dispatcher.Invoke(ShowSettings))) { Shutdown(); return; }

            base.OnStartup(e);
            _instance = this;
            Log("OnStartup starting...");

            AppDomain.CurrentDomain.UnhandledException += (_, args) => Log($"Unhandled exception: {args.ExceptionObject}");
            DispatcherUnhandledException += (_, args) => { Log($"Dispatcher unhandled: {args.Exception}"); args.Handled = true; };

            try
            {
                _anchorWindow = new Window
                {
                    Width = 0, Height = 0, WindowStyle = WindowStyle.None,
                    ShowInTaskbar = false, ShowActivated = false, Opacity = 0,
                    Left = -10000, Top = -10000
                };
                _anchorWindow.Show();
                MainWindow = _anchorWindow;
                nint anchorHwnd = new WindowInteropHelper(_anchorWindow).Handle;

                _ = SettingsService.Current;
                AudioFeedbackService.Initialize();
                _orbWindow = new OrbWindow();

                _trayService = new TrayIconService();
                _trayService.Initialize(anchorHwnd);
                _trayService.OpenSettingsRequested += () => Dispatcher.Invoke(ShowSettings);
                _trayService.ProfileSwitched += idx => Dispatcher.Invoke(() => SetActiveProfile(idx));
                _trayService.ExitRequested += () => Dispatcher.Invoke(ExitApp);

                _hotkeyService = new KeyboardShortcutService();
                _hotkeyService.Initialize(anchorHwnd, SettingsService.Current.GlobalHotkey ?? "Alt+Q");
                _hotkeyService.Triggered += (x, y) => { if (!SettingsService.Current.IsPaused && !IsBlacklisted()) Dispatcher.Invoke(() => ShowOrb(x, y)); };

                _appMonitor = new ForegroundAppMonitor();
                _appMonitor.ProfileAutoSwitchRequested += (idx, _) => Dispatcher.Invoke(() => SetActiveProfile(idx));
                _appMonitor.Start();

                _hook = new GlobalMouseHook();
                _detector = new LongPressDetector { ThresholdMs = SettingsService.Current.LongPressDurationMs };

                void HandleDown(string btn, int x, int y)
                {
                    if (!SettingsService.Current.IsPaused && string.Equals(SettingsService.Current.TriggerButton ?? "Right", btn, StringComparison.OrdinalIgnoreCase) && !IsBlacklisted())
                        _detector.OnMouseDown(x, y);
                }

                void HandleUp(string btn, int x, int y)
                {
                    if (string.Equals(SettingsService.Current.TriggerButton ?? "Right", btn, StringComparison.OrdinalIgnoreCase))
                    {
                        _detector.OnMouseUp(x, y);
                        if (_orbWindow?.IsVisible == true) Dispatcher.Invoke(() => _orbWindow.OnTriggerReleased());
                    }
                }

                _hook.RightMouseDown += (_, ev) => HandleDown("Right", ev.X, ev.Y);
                _hook.RightMouseUp   += (_, ev) => HandleUp("Right", ev.X, ev.Y);
                _hook.MiddleMouseDown += (_, ev) => HandleDown("Middle", ev.X, ev.Y);
                _hook.MiddleMouseUp   += (_, ev) => HandleUp("Middle", ev.X, ev.Y);
                _hook.LeftMouseDown += (_, ev) => HandleDown("Left", ev.X, ev.Y);
                _hook.LeftMouseUp   += (_, ev) => HandleUp("Left", ev.X, ev.Y);
                _hook.MouseMoved += (_, ev) => _detector.OnMouseMove(ev.X, ev.Y);
                _hook.ExtraMouseDown += (_, ev) => { if (!SettingsService.Current.IsPaused && !IsBlacklisted()) Dispatcher.Invoke(() => ShowOrb(ev.X, ev.Y)); };
                _hook.MouseScrolled += (_, ev) => { if (_orbWindow?.IsVisible == true) Dispatcher.Invoke(() => CycleProfile(ev.Delta > 0 ? 1 : -1)); };
                _detector.LongPressDetected += (_, ev) => Dispatcher.Invoke(() => ShowOrb(ev.X, ev.Y));

                bool isSilent = e.Args.Any(a => a.Equals("--startup", StringComparison.OrdinalIgnoreCase) || a.Equals("--silent", StringComparison.OrdinalIgnoreCase));
                if (!isSilent)
                {
                    ShowSettings();
                }

                Log("MouseOrb initialization 100% complete. Running in background.");
            }
            catch (Exception ex)
            {
                Log($"Startup Error: {ex}");
            }
        }

        private void ShowOrb(int x, int y)
        {
            try
            {
                _orbWindow ??= new OrbWindow();
                var s = SettingsService.Current;
                int? autoMatched = ForegroundAppMonitor.GetMatchedProfileIndex();
                int targetIndex = autoMatched ?? (s.ActiveProfileIndex >= 0 && s.ActiveProfileIndex < s.Profiles.Count ? s.ActiveProfileIndex : (s.DefaultProfileIndex >= 0 && s.DefaultProfileIndex < s.Profiles.Count ? s.DefaultProfileIndex : 0));
                var profile = s.Profiles.ElementAtOrDefault(targetIndex) ?? s.Profiles.FirstOrDefault();
                if (profile == null) return;
                if (autoMatched == null) s.ActiveProfileIndex = targetIndex;
                _orbWindow.ShowAtCursor(x, y, profile);
            }
            catch (Exception ex)
            {
                Log($"[APP] ShowOrb Exception: {ex}");
            }
        }

        private void CycleProfile(int direction)
        {
            if (_orbWindow?.IsVisible == true) { _orbWindow.CycleWorkspace(direction); return; }
            var s = SettingsService.Current;
            if (s.Profiles.Count <= 1) return;
            SetActiveProfile((s.ActiveProfileIndex + direction + s.Profiles.Count) % s.Profiles.Count);
        }

        public void SetActiveProfile(int index)
        {
            var s = SettingsService.Current;
            if (index >= 0 && index < s.Profiles.Count && s.ActiveProfileIndex != index)
            {
                s.ActiveProfileIndex = index;
                SettingsService.Save();
                _trayService?.UpdateMenu();
            }
        }

        private static bool IsBlacklisted() => ProcessExclusionService.IsForegroundAppBlacklisted();

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(nint hWnd);

        public void ShowSettings()
        {
            if (!Dispatcher.CheckAccess()) { Dispatcher.Invoke(ShowSettings); return; }
            try
            {
                if (_settingsWindow == null)
                {
                    _settingsWindow = new SettingsWindow();
                    _settingsWindow.Closed += (_, _) => _settingsWindow = null;
                }

                if (_settingsWindow.WindowState == WindowState.Minimized)
                    _settingsWindow.WindowState = WindowState.Normal;

                _settingsWindow.Show();
                _settingsWindow.Activate();
                _settingsWindow.Focus();

                var hwnd = new WindowInteropHelper(_settingsWindow).Handle;
                if (hwnd != IntPtr.Zero) SetForegroundWindow(hwnd);
            }
            catch (Exception ex)
            {
                Log($"ShowSettings Exception: {ex}");
            }
        }

        private void Cleanup()
        {
            _coordinator?.Dispose();
            _hook?.Dispose();
            _hotkeyService?.Dispose();
            _appMonitor?.Dispose();
            _trayService?.Dispose();
        }

        public void ExitApp()
        {
            Log("ExitApp explicitly requested.");
            Cleanup();
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log($"OnExit executed. ApplicationExitCode = {e.ApplicationExitCode}");
            Cleanup();
            base.OnExit(e);
        }
    }
}
