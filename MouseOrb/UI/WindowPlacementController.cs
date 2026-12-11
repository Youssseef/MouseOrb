using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MouseOrb.Services;

namespace MouseOrb.UI
{
    public sealed class WindowPlacementController
    {
        private readonly Window _window;
        private readonly Grid _outerGrid;
        private readonly Border _masterShell;
        private readonly Border? _modalBackdrop;
        private readonly Button? _maximizeBtn;
        private readonly ContentControl? _iconHost;

        private bool _isMaximized;
        private Rect _normalBounds = new(double.NaN, double.NaN, 1020, 700);

        public bool IsMaximized => _isMaximized;

        public WindowPlacementController(Window window, Grid outerGrid, Border masterShell, Border? modalBackdrop = null, Button? maximizeBtn = null, ContentControl? iconHost = null)
        {
            _window = window;
            _outerGrid = outerGrid;
            _masterShell = masterShell;
            _modalBackdrop = modalBackdrop;
            _maximizeBtn = maximizeBtn;
            _iconHost = iconHost;
        }

        public void ToggleMaximize()
        {
            AudioFeedbackService.PlayTick();
            if (_isMaximized)
            {
                _isMaximized = false;
                _outerGrid.Margin = new Thickness(12);
                _masterShell.CornerRadius = new CornerRadius(32);
                if (_modalBackdrop != null) _modalBackdrop.CornerRadius = new CornerRadius(32);
                _window.Width = _normalBounds.Width > 0 ? _normalBounds.Width : 1020;
                _window.Height = _normalBounds.Height > 0 ? _normalBounds.Height : 700;
                if (!double.IsNaN(_normalBounds.Left) && !double.IsNaN(_normalBounds.Top))
                {
                    _window.Left = _normalBounds.Left;
                    _window.Top = _normalBounds.Top;
                }
            }
            else
            {
                _normalBounds = new Rect(_window.Left, _window.Top, _window.ActualWidth > 0 ? _window.ActualWidth : _window.Width, _window.ActualHeight > 0 ? _window.ActualHeight : _window.Height);
                var wa = ScreenGeometryHelper.GetWorkAreaDip(_window);
                _isMaximized = true;
                _outerGrid.Margin = new Thickness(0);
                _masterShell.CornerRadius = new CornerRadius(0);
                if (_modalBackdrop != null) _modalBackdrop.CornerRadius = new CornerRadius(0);
                _window.Left = wa.Left;
                _window.Top = wa.Top;
                _window.Width = wa.Width;
                _window.Height = wa.Height;
            }
            UpdateVisuals();
        }

        public void UpdateVisuals()
        {
            if (_maximizeBtn == null || _iconHost == null) return;
            string key = _isMaximized ? "window_restore" : "window_maximize";
            _iconHost.Content = VectorIcons.CreateVectorPath(key, Brushes.White, 11);
            _maximizeBtn.ToolTip = LocalizationService.Get(_isMaximized ? "Restore" : "Maximize");
        }

        public void OnTitleBarMouseDown(MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (e.ClickCount == 2)
            {
                ToggleMaximize();
                return;
            }
            if (_isMaximized)
            {
                var pt = _window.PointToScreen(e.GetPosition(_window));
                ToggleMaximize();
                var dpi = VisualTreeHelper.GetDpi(_window);
                _window.Left = (pt.X / dpi.DpiScaleX) - (_window.Width / 2);
                _window.Top = (pt.Y / dpi.DpiScaleY) - 20;
            }
            _window.DragMove();
        }

        public void OnShellMouseDown(MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left && !_isMaximized)
                _window.DragMove();
        }
    }
}
