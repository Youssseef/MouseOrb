using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using MouseOrb.Models;
using MouseOrb.Services;
using MouseOrb.UI;
using Point = System.Windows.Point;

namespace MouseOrb.Settings.Controllers
{
    public sealed class SpatialOrbitDragController
    {
        private readonly Canvas _canvas;
        private readonly Action<OrbMenuItem> _onSelect;
        private readonly Action<OrbMenuItem> _onReordered;

        private Border? _draggedDisc;
        private OrbMenuItem? _draggedItem;
        private Profile? _activeProfile;
        private Point _startMouse;
        private double _origLeft;
        private double _origTop;
        private bool _isDragging;
        private int _sourceSpoke = -1;
        private int _sourceTier = 0;
        private int _targetSpoke = -1;
        private int _targetTier = 0;
        private Border? _dropIndicator;

        public SpatialOrbitDragController(Canvas canvas, Action<OrbMenuItem> onSelect, Action<OrbMenuItem> onReordered)
        {
            _canvas = canvas;
            _onSelect = onSelect;
            _onReordered = onReordered;
        }

        public void Attach(Border disc, OrbMenuItem item, Profile profile, double cx, double cy, double size, Action onCollapseAdd)
        {
            disc.MouseLeftButtonDown += (s, e) =>
            {
                e.Handled = true;
                onCollapseAdd();
                _draggedDisc = disc;
                _draggedItem = item;
                _activeProfile = profile;
                _sourceSpoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(item, profile.Items.IndexOf(item));
                _sourceTier = item.OrbitTier;
                _targetSpoke = _sourceSpoke;
                _targetTier = _sourceTier;
                _origLeft = Canvas.GetLeft(disc);
                _origTop = Canvas.GetTop(disc);
                _startMouse = e.GetPosition(_canvas);
                _isDragging = false;
                disc.CaptureMouse();
            };

            disc.MouseMove += (s, e) =>
            {
                if (_draggedDisc != disc || !disc.IsMouseCaptured || _activeProfile == null || _draggedItem == null) return;
                var cur = e.GetPosition(_canvas);
                double dx = cur.X - _startMouse.X;
                double dy = cur.Y - _startMouse.Y;

                if (!_isDragging && (dx * dx + dy * dy >= 36.0))
                {
                    _isDragging = true;
                    Panel.SetZIndex(disc, 1000);
                    disc.Opacity = 0.90;
                    disc.Cursor = Cursors.SizeAll;
                }

                if (_isDragging)
                {
                    Canvas.SetLeft(disc, _origLeft + dx);
                    Canvas.SetTop(disc, _origTop + dy);
                    UpdateDropTarget(cur);
                }
            };

            disc.MouseLeftButtonUp += (s, e) =>
            {
                if (_draggedDisc != disc) return;
                bool wasDragging = _isDragging;
                var draggedItem = _draggedItem;

                _isDragging = false;
                _draggedDisc = null;
                _draggedItem = null;

                if (disc.IsMouseCaptured) disc.ReleaseMouseCapture();

                HideDropIndicator();
                Panel.SetZIndex(disc, 0);
                disc.Opacity = 1.0;
                disc.Cursor = Cursors.Hand;

                if (!wasDragging)
                {
                    AudioFeedbackService.PlayTick();
                    _onSelect(item);
                }
                else
                {
                    CommitDrop(draggedItem, disc);
                }
            };

            disc.LostMouseCapture += (s, e) =>
            {
                if (_draggedDisc == disc && _isDragging)
                {
                    HideDropIndicator();
                    Panel.SetZIndex(disc, 0);
                    disc.Opacity = 1.0;
                    disc.Cursor = Cursors.Hand;
                    OrbAnimationHelper.AnimateReturnToOrigin(disc, _origLeft, _origTop);
                    _draggedDisc = null;
                    _draggedItem = null;
                    _isDragging = false;
                }
            };
        }

        private void CommitDrop(OrbMenuItem? draggedItem, Border disc)
        {
            if (_activeProfile != null && draggedItem != null && _targetSpoke >= 0 && _targetSpoke < 8)
            {
                if (_targetSpoke == _sourceSpoke && _targetTier == _sourceTier)
                {
                    OrbAnimationHelper.AnimateReturnToOrigin(disc, _origLeft, _origTop); return;
                }

                var occupant = _activeProfile.Items.FirstOrDefault(it =>
                    it != draggedItem &&
                    (it.OrbitTier == _targetTier || (!_activeProfile.DualOrbitEnabled && _targetTier == 0)) &&
                    DualOrbitGeometryCalculator.GetEffectiveSpoke(it, _activeProfile.Items.IndexOf(it)) == _targetSpoke);

                if (occupant != null)
                {
                    occupant.SpokeIndex = _sourceSpoke;
                    occupant.OrbitTier = _sourceTier;
                }

                draggedItem.SpokeIndex = _targetSpoke;
                draggedItem.OrbitTier = _activeProfile.DualOrbitEnabled ? _targetTier : 0;

                SettingsService.Save();
                AudioFeedbackService.PlayTick();
                _onReordered(draggedItem);
            }
            else
            {
                OrbAnimationHelper.AnimateReturnToOrigin(disc, _origLeft, _origTop);
            }
        }

        private void UpdateDropTarget(Point cur)
        {
            if (_activeProfile == null) return;
            double dx = cur.X - DualOrbitGeometryCalculator.CenterX, dy = cur.Y - DualOrbitGeometryCalculator.CenterY;
            double dist = Math.Sqrt(dx * dx + dy * dy);

            if (dist < 85.0 || dist > 330.0) { _targetSpoke = -1; HideDropIndicator(); return; }

            double deg = Math.Atan2(dy, dx) * 180.0 / Math.PI;
            double normDeg = (deg - (-90.0) + 360.0) % 360.0;
            int spoke = (int)Math.Round(normDeg / DualOrbitGeometryCalculator.CompassStep) % 8;

            bool isDual = _activeProfile.DualOrbitEnabled;
            bool isOuter = isDual && dist >= (DualOrbitGeometryCalculator.InnerOrbitRadius + DualOrbitGeometryCalculator.OuterOrbitRadius) / 2.0;
            double orbitR = isDual ? (isOuter ? DualOrbitGeometryCalculator.OuterOrbitRadius : DualOrbitGeometryCalculator.InnerOrbitRadius) : DualOrbitGeometryCalculator.SingleOrbitRadius;

            _targetSpoke = spoke;
            _targetTier = isOuter ? 1 : 0;

            if (_targetSpoke >= 0 && (_targetSpoke != _sourceSpoke || _targetTier != _sourceTier))
            {
                double targetAngle = DualOrbitGeometryCalculator.GetSpokeAngle(_targetSpoke);
                var (tx, ty) = DualOrbitGeometryCalculator.ComputePosition(DualOrbitGeometryCalculator.CenterX, DualOrbitGeometryCalculator.CenterY, orbitR, targetAngle);
                var ind = EnsureDropIndicator();
                Canvas.SetLeft(ind, tx - (ind.Width / 2.0));
                Canvas.SetTop(ind, ty - (ind.Height / 2.0));
                ind.Visibility = Visibility.Visible;
            }
            else HideDropIndicator();
        }

        private Border EnsureDropIndicator()
        {
            if (_dropIndicator == null)
            {
                _dropIndicator = new Border
                {
                    Width = 48.0, Height = 48.0, CornerRadius = new CornerRadius(24.0),
                    Background = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(170, 255, 255, 255)),
                    BorderThickness = new Thickness(1.8), IsHitTestVisible = false,
                    Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 14, ShadowDepth = 0, Opacity = 0.45 }
                };
            }
            if (!_canvas.Children.Contains(_dropIndicator))
            {
                Panel.SetZIndex(_dropIndicator, 990);
                _canvas.Children.Add(_dropIndicator);
            }
            return _dropIndicator;
        }

        private void HideDropIndicator()
        {
            if (_dropIndicator != null && _canvas.Children.Contains(_dropIndicator))
            {
                _canvas.Children.Remove(_dropIndicator);
                _dropIndicator = null;
            }
        }
    }
}
