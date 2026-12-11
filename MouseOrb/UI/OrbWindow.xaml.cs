using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MouseOrb.Core;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.Settings.Controllers;
using MouseEventArgs = System.Windows.Input.MouseEventArgs;

namespace MouseOrb.UI
{
    public partial class OrbWindow : Window
    {
        private const double Center = DualOrbitGeometryCalculator.HudCenter;
        private const double OrbitRadius = DualOrbitGeometryCalculator.HudSingleRadius;
        private const double DeadzoneRadius = DualOrbitGeometryCalculator.HudDeadzoneRadius;

        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern nint GetForegroundWindow(); [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetForegroundWindow(nint hWnd);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetWindowRect(nint hWnd, out RECT lpRect);
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)] private struct RECT { public int Left, Top, Right, Bottom; }

        private Profile? _profile;
        private readonly List<PlanetSatelliteItem> _satellites = new();
        private PlanetSatelliteItem? _hoveredSatellite;
        private OrbProgressRingHelper? _progressRing;
        private readonly OrbKeyboardNavigator _keyboardNav;
        private nint _targetHwnd;
        private long _lastCycleTicks;

        public OrbWindow()
        {
            InitializeComponent();
            WindowStartupLocation = WindowStartupLocation.Manual;
            Deactivated += (_, _) => CloseOrb();
            MouseLeave += (_, _) => OnMouseLeavesOrb();
            MouseMove += OrbWindow_MouseMove;
            _keyboardNav = new OrbKeyboardNavigator(() => _satellites, () => _hoveredSatellite, OnSatelliteHovered, ActivateSatellite, CloseOrb);
            KeyDown += (_, e) => _keyboardNav.HandleKeyDown(e);
            CenterHub.MouseLeftButtonDown += (_, _) => CloseOrb();
            PreviewMouseWheel += (_, e) => { e.Handled = true; CycleWorkspace(e.Delta > 0 ? -1 : 1); };

            PrevWorkspaceBtn.MouseLeftButtonDown += (_, e) => { e.Handled = true; CycleWorkspace(-1); };
            NextWorkspaceBtn.MouseLeftButtonDown += (_, e) => { e.Handled = true; CycleWorkspace(1); };
            void WireChevron(Border b, ContentControl h, string key) {
                h.Content = VectorIcons.CreateVectorPath(key, new SolidColorBrush(Color.FromArgb(170, 255, 255, 255)), 10);
                b.MouseEnter += (_, _) => { if (h.Content is System.Windows.Shapes.Path p) p.Stroke = Brushes.White; };
                b.MouseLeave += (_, _) => { if (h.Content is System.Windows.Shapes.Path p) p.Stroke = new SolidColorBrush(Color.FromArgb(170, 255, 255, 255)); };
            }
            WireChevron(PrevWorkspaceBtn, PrevChevronHost, "chevron_left");
            WireChevron(NextWorkspaceBtn, NextChevronHost, "chevron_right");
            WheelCanvas.MouseLeftButtonDown += RootCanvas_MouseLeftButtonDown;
            Focusable = true;
        }

        private void RootCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_hoveredSatellite != null) ActivateSatellite(_hoveredSatellite);
            else CloseOrb();
        }

        public void OnTriggerReleased()
        {
            if (IsVisible && _hoveredSatellite != null) ActivateSatellite(_hoveredSatellite);
        }

        public void CycleWorkspace(int direction)
        {
            long now = Environment.TickCount64;
            if (now - _lastCycleTicks < 180) return;
            _lastCycleTicks = now;

            var s = SettingsService.Current;
            if (s.Profiles.Count <= 1) return;

            s.ActiveProfileIndex = (s.ActiveProfileIndex + direction + s.Profiles.Count) % s.Profiles.Count;
            var profile = s.Profiles[s.ActiveProfileIndex];
            _profile = profile;

            AudioFeedbackService.PlayTick();
            ResetCenterSun(profile);
            WheelCanvas.Children.Clear();
            _satellites.Clear();
            _hoveredSatellite = null;
            BuildSolarSystem(profile.Items);
            PlayBloomOpen();
            SettingsService.Save();
        }

        private void OrbWindow_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(RootCanvas);
            double dx = pos.X - Center, dy = pos.Y - Center;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist <= DeadzoneRadius || dist > DualOrbitGeometryCalculator.HudMaxRadius)
            {
                if (_hoveredSatellite != null) OnSatelliteUnhovered(_hoveredSatellite);
                return;
            }

            double angleDeg = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            if (angleDeg < 0) angleDeg += 360.0;

            var matched = MatchSatellite(dist, angleDeg);
            if (matched != null)
            {
                if (_hoveredSatellite != matched) OnSatelliteHovered(matched);
            }
            else if (_hoveredSatellite != null)
            {
                OnSatelliteUnhovered(_hoveredSatellite);
            }
        }

        private PlanetSatelliteItem? MatchSatellite(double dist, double angleDeg)
        {
            foreach (var sat in _satellites)
                if (dist >= sat.MinRadius && dist <= sat.MaxRadius && IsAngleInSector(angleDeg, sat.StartAngle, sat.EndAngle)) return sat;
            if (dist > DualOrbitGeometryCalculator.HudPartitionRadius)
                foreach (var sat in _satellites)
                    if (sat.OrbitTier == 0 && IsAngleInSector(angleDeg, sat.StartAngle, sat.EndAngle)) return sat;
            return null;
        }

        private static bool IsAngleInSector(double angle, double start, double end)
        {
            double nStart = (start % 360 + 360) % 360, nEnd = (end % 360 + 360) % 360;
            return nStart < nEnd ? (angle >= nStart && angle <= nEnd) : (angle >= nStart || angle <= nEnd);
        }

        public void ShowAtCursor(int screenX, int screenY, Profile profile)
        {
            nint fg = GetForegroundWindow();
            nint ownHwnd = new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle();
            if (fg != IntPtr.Zero && fg != ownHwnd) _targetHwnd = fg;

            FlowDirection = LocalizationService.CurrentFlowDirection;
            _profile = profile;
            ResetCenterSun(profile);
            WheelCanvas.Children.Clear();
            _satellites.Clear();
            _hoveredSatellite = null;
            BuildSolarSystem(profile.Items);
            PositionWindow(screenX, screenY);
            Show();
            Activate();
            Focus();
            PositionWindow(screenX, screenY);
            GetWindowRect(ownHwnd, out var r);
            App.Log($"[OrbWindow] Rect after Show(): ({r.Left},{r.Top})->({r.Right},{r.Bottom})");
            PlayBloomOpen();
        }

        private void ResetCenterSun(Profile profile)
        {
            CenterIconHost.Content = MouseOrbBrand.CreateBrandEmblem(22);
            CenterTitle.Text = profile.Name ?? LocalizationService.Get("Workspace");
            int count = profile.DualOrbitEnabled ? profile.Items.Count : Math.Min(profile.Items.Count, 8);
            CenterSub.Text = LocalizationService.Get("ActionsCount", count);
            CenterSub.Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
            HubShadow.Color = Color.FromRgb(0, 0, 0);

            var s = SettingsService.Current;
            var chevronVis = s.Profiles.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
            PrevWorkspaceBtn.Visibility = chevronVis;
            NextWorkspaceBtn.Visibility = chevronVis;
        }

        public void CloseOrb()
        {
            _progressRing?.Stop();
            _progressRing = null;
            PlayBloomClose(() => { Hide(); WheelCanvas.Children.Clear(); _satellites.Clear(); _hoveredSatellite = null; });
        }

        private void BuildSolarSystem(List<OrbMenuItem> items)
        {
            _satellites.Clear();
            bool isDual = _profile?.DualOrbitEnabled ?? false;
            _satellites.AddRange(RadialMenuBuilder.BuildSolarSystem(WheelCanvas, items, isDual, captured =>
            {
                if (_profile?.Mode == InteractionMode.Click) ActivateSatellite(captured);
            }, Center));
        }

        private void OnSatelliteHovered(PlanetSatelliteItem sat)
        {
            if (_hoveredSatellite == sat) return;
            if (_hoveredSatellite != null) OnSatelliteUnhovered(_hoveredSatellite);
            _hoveredSatellite = sat;

            AudioFeedbackService.PlayTick();
            RadialMenuBuilder.SetHoverAppearance(sat, true);
            PrevWorkspaceBtn.Visibility = Visibility.Collapsed;
            NextWorkspaceBtn.Visibility = Visibility.Collapsed;
            CenterTitle.MaxWidth = 88;

            CenterIconHost.Content = VectorIcons.CreateItemVisual(sat.Model, sat.AccentBrush, 22);
            CenterTitle.Text = sat.Model.Label;
            CenterSub.Text = RadialMenuBuilder.FormatActionShortcut(sat.Model);
            CenterSub.Foreground = sat.AccentBrush;
            HubShadow.Color = Color.FromRgb(0, 0, 0);

            if (_profile?.Mode == InteractionMode.Hover)
            {
                _progressRing?.Stop();
                double ringRadius = (sat.DiscBorder.Width * 1.15 / 2.0) + 2.0;
                _progressRing = new OrbProgressRingHelper(WheelCanvas, sat.CenterX, sat.CenterY, ringRadius, _profile.HoverTimerMs, sat.AccentBrush, () => ActivateSatellite(sat));
                _progressRing.Start();
            }
        }

        private void OnSatelliteUnhovered(PlanetSatelliteItem sat)
        {
            _progressRing?.Stop();
            _progressRing = null;
            if (_hoveredSatellite == sat) _hoveredSatellite = null;
            RadialMenuBuilder.SetHoverAppearance(sat, false);
            if (_hoveredSatellite == null && _profile != null) ResetCenterSun(_profile);
        }

        private void ActivateSatellite(PlanetSatelliteItem sat)
        {
            AudioFeedbackService.PlayConfirm();
            App.Log($"[OrbWindow] ActivateSatellite: '{sat.Model.Label}' (ActionData: '{sat.Model.ActionData}')");
            _progressRing?.Stop();
            _progressRing = null;
            nint target = _targetHwnd;
            var model = sat.Model;
            Hide();
            WheelCanvas.Children.Clear(); _satellites.Clear(); _hoveredSatellite = null;
            if (target != IntPtr.Zero) SetForegroundWindow(target);
            System.Threading.Tasks.Task.Run(async () => { await System.Threading.Tasks.Task.Delay(35); ActionExecutor.Execute(model); });
        }

        private void OnMouseLeavesOrb() { var pos = Mouse.GetPosition(RootCanvas); if (pos.X < -50 || pos.Y < -50 || pos.X > RootCanvas.Width + 50 || pos.Y > RootCanvas.Height + 50) CloseOrb(); }
        private void PlayBloomOpen() { VolumetricBackdrop.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200))); OrbAnimationHelper.PlayBloomOpen(CenterScale, WheelScale, WheelCanvas); }
        private void PlayBloomClose(Action? onComplete = null) { VolumetricBackdrop.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(90))); OrbAnimationHelper.PlayBloomClose(CenterScale, WheelCanvas, onComplete); }
        private void PositionWindow(int screenX, int screenY) => ScreenGeometryHelper.PositionOnCursorScreen(this, screenX, screenY, Center);
    }
}
