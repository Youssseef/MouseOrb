using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using MouseOrb.Models;
using MouseOrb.UI;

namespace MouseOrb.Settings.Controllers
{
    public sealed class SpatialOrbitRenderer
    {
        private readonly Canvas _canvas;
        private readonly Action<OrbMenuItem> _onItemSelected;
        private readonly Action<bool, int> _onAddAction;
        private readonly Action<OrbMenuItem> _onDeleteItem;
        private bool _isAddExpanded;
        private int _expandedAddTier = 0;
        private readonly SpatialOrbitDragController _dragController;

        public SpatialOrbitRenderer(Canvas canvas, Action<OrbMenuItem> onItemSelected, Action<bool, int> onAddAction, Action<OrbMenuItem> onDeleteItem)
        {
            _canvas = canvas;
            _onItemSelected = onItemSelected;
            _onAddAction = onAddAction;
            _onDeleteItem = onDeleteItem;
            _dragController = new SpatialOrbitDragController(canvas, onItemSelected, onItemSelected);
            _canvas.MouseLeftButtonDown += (_, _) => { if (_isAddExpanded) _isAddExpanded = false; };
        }

        public void CollapseAdd() => _isAddExpanded = false;

        public void Render(Profile? profile, OrbMenuItem? selectedItem)
        {
            _canvas.Children.Clear();
            if (profile == null) return;
            if (selectedItem != null) _isAddExpanded = false;

            const double cx = DualOrbitGeometryCalculator.CenterX;
            const double cy = DualOrbitGeometryCalculator.CenterY;

            if (profile.DualOrbitEnabled) RenderDualOrbitStage(profile, selectedItem, cx, cy);
            else RenderSingleOrbitStage(profile, selectedItem, cx, cy);
        }

        private void RenderSingleOrbitStage(Profile profile, OrbMenuItem? selectedItem, double cx, double cy)
        {
            const double r = DualOrbitGeometryCalculator.SingleOrbitRadius;
            var guide = DualOrbitGeometryCalculator.CreateOrbitGuide(cx, cy, r, Color.FromArgb(35, 255, 255, 255));
            Canvas.SetLeft(guide, cx - r); Canvas.SetTop(guide, cy - r);
            _canvas.Children.Add(guide);

            var items = profile.Items.Take(8).ToList();
            var occupied = new HashSet<int>();

            for (int i = 0; i < items.Count; i++)
            {
                int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(items[i], i);
                occupied.Add(spoke);
                double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                var (nx, ny) = DualOrbitGeometryCalculator.ComputePosition(cx, cy, r, angle);
                RenderNodeDisc(profile, items[i], nx, ny, items[i] == selectedItem, items.Count, false);
            }

            int addSpoke = items.Count < 8 ? DualOrbitGeometryCalculator.GetFirstFreeSpoke(occupied) : -1;
            RenderAddSlotAtSpoke(cx, cy, r, addSpoke, profile, 0);
            DualOrbitGeometryCalculator.RenderUnoccupiedGhostSlots(_canvas, cx, cy, r, occupied, addSpoke, 40.0, Color.FromArgb(28, 255, 255, 255));
        }

        private void RenderDualOrbitStage(Profile profile, OrbMenuItem? selectedItem, double cx, double cy)
        {
            const double rIn = DualOrbitGeometryCalculator.InnerOrbitRadius;
            const double rOut = DualOrbitGeometryCalculator.OuterOrbitRadius;

            var gIn = DualOrbitGeometryCalculator.CreateOrbitGuide(cx, cy, rIn, Color.FromArgb(45, 34, 211, 238));
            Canvas.SetLeft(gIn, cx - rIn); Canvas.SetTop(gIn, cy - rIn);
            _canvas.Children.Add(gIn);

            var gOut = DualOrbitGeometryCalculator.CreateOrbitGuide(cx, cy, rOut, Color.FromArgb(50, 168, 85, 247));
            Canvas.SetLeft(gOut, cx - rOut); Canvas.SetTop(gOut, cy - rOut);
            _canvas.Children.Add(gOut);

            var (inner, outer) = DualOrbitGeometryCalculator.PartitionItems(profile.Items, true);
            var occupiedIn = new HashSet<int>();
            var occupiedOut = new HashSet<int>();

            for (int i = 0; i < inner.Count; i++)
            {
                int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(inner[i], i);
                occupiedIn.Add(spoke);
                double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                var (nx, ny) = DualOrbitGeometryCalculator.ComputePosition(cx, cy, rIn, angle);
                RenderNodeDisc(profile, inner[i], nx, ny, inner[i] == selectedItem, profile.Items.Count, false);
            }

            for (int k = 0; k < outer.Count; k++)
            {
                int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(outer[k], k);
                occupiedOut.Add(spoke);
                double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                var (nx, ny) = DualOrbitGeometryCalculator.ComputePosition(cx, cy, rOut, angle);
                RenderNodeDisc(profile, outer[k], nx, ny, outer[k] == selectedItem, profile.Items.Count, true);
            }

            int addIn = inner.Count < 8 ? DualOrbitGeometryCalculator.GetFirstFreeSpoke(occupiedIn) : -1;
            int addOut = (inner.Count >= 8 && outer.Count < 8) ? DualOrbitGeometryCalculator.GetFirstFreeSpoke(occupiedOut) : -1;
            RenderAddSlotAtSpoke(cx, cy, rIn, addIn, profile, 0);
            RenderAddSlotAtSpoke(cx, cy, rOut, addOut, profile, 1);

            DualOrbitGeometryCalculator.RenderUnoccupiedGhostSlots(_canvas, cx, cy, rIn, occupiedIn, addIn, 40.0, Color.FromArgb(28, 34, 211, 238));
            DualOrbitGeometryCalculator.RenderUnoccupiedGhostSlots(_canvas, cx, cy, rOut, occupiedOut, addOut, 38.0, Color.FromArgb(45, 168, 85, 247));
        }

        private void RenderAddSlotAtSpoke(double cx, double cy, double r, int spoke, Profile profile, int tier)
        {
            if (spoke < 0) return;
            double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
            var (ax, ay) = DualOrbitGeometryCalculator.ComputePosition(cx, cy, r, angle);
            RenderAddSlot(ax, ay, angle, profile, tier);
        }

        private void RenderNodeDisc(Profile profile, OrbMenuItem item, double cx, double cy, bool isSelected, int totalCount, bool isOuter)
        {
            var accent = ParseColor(item.AccentColor) ?? (isOuter ? Color.FromRgb(168, 85, 247) : Color.FromRgb(34, 211, 238));
            double size = isSelected ? (isOuter ? 50.0 : 54.0) : (isOuter ? 40.0 : 44.0);

            var disc = new Border
            {
                Width = size, Height = size, CornerRadius = new CornerRadius(size / 2.0),
                Cursor = Cursors.Hand,
                Background = new SolidColorBrush(Color.FromArgb((byte)(isSelected ? 245 : 210), 16, 22, 34)),
                BorderBrush = new SolidColorBrush(isSelected ? Colors.White : Color.FromArgb((byte)(isOuter ? 60 : 45), 255, 255, 255)),
                BorderThickness = new Thickness(isSelected ? 1.8 : 1.0),
                Effect = new DropShadowEffect { Color = isSelected ? accent : Colors.Black, BlurRadius = isSelected ? 18 : 8, ShadowDepth = 1, Opacity = isSelected ? 0.55 : 0.4 }
            };

            disc.Child = new ContentControl
            {
                Content = VectorIcons.CreateItemVisual(item, isSelected ? new SolidColorBrush(accent) : Brushes.White, isOuter ? 15 : 17),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false
            };

            var captured = item;
            _dragController.Attach(disc, captured, profile, cx, cy, size, CollapseAdd);
            Canvas.SetLeft(disc, cx - (size / 2.0)); Canvas.SetTop(disc, cy - (size / 2.0));
            _canvas.Children.Add(disc);

            if (isSelected && totalCount > 1)
            {
                var (bx, by) = DualOrbitGeometryCalculator.GetDiagonalBadgePosition(cx, cy, size / 2.0);
                var delBadge = new Border
                {
                    Width = 20, Height = 20, CornerRadius = new CornerRadius(10),
                    Background = new SolidColorBrush(Color.FromArgb(215, 15, 23, 42)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(90, 148, 163, 184)),
                    BorderThickness = new Thickness(1.2), Cursor = Cursors.Hand, ToolTip = Services.LocalizationService.Get("RemoveFromOrbit"),
                    Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 10, Opacity = 0.50, ShadowDepth = 0 }
                };
                var closeIcon = VectorIcons.CreateVectorPath("close", new SolidColorBrush(Color.FromRgb(148, 163, 184)), 9);
                delBadge.Child = new ContentControl { Content = closeIcon, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
                delBadge.MouseEnter += (_, _) => { delBadge.Background = new SolidColorBrush(Color.FromArgb(240, 51, 65, 85)); delBadge.BorderBrush = Brushes.White; if (closeIcon is System.Windows.Shapes.Shape s) s.Stroke = Brushes.White; };
                delBadge.MouseLeave += (_, _) => { delBadge.Background = new SolidColorBrush(Color.FromArgb(215, 15, 23, 42)); delBadge.BorderBrush = new SolidColorBrush(Color.FromArgb(90, 148, 163, 184)); if (closeIcon is System.Windows.Shapes.Shape s) s.Stroke = new SolidColorBrush(Color.FromRgb(148, 163, 184)); };
                delBadge.MouseLeftButtonDown += (_, e) => { e.Handled = true; Services.AudioFeedbackService.PlayTick(); _onDeleteItem(captured); };
                Canvas.SetLeft(delBadge, bx - 10.0); Canvas.SetTop(delBadge, by - 10.0);
                _canvas.Children.Add(delBadge);
            }

            var labelTb = new TextBlock
            {
                Text = item.Label, FontSize = isSelected ? 10.0 : 9.0,
                FontWeight = isSelected ? FontWeights.Bold : FontWeights.SemiBold,
                Foreground = isSelected ? Brushes.White : new SolidColorBrush(Color.FromRgb(203, 213, 225)),
                TextAlignment = TextAlignment.Center, Width = 84, IsHitTestVisible = false
            };
            Canvas.SetLeft(labelTb, cx - 42); Canvas.SetTop(labelTb, cy + (size / 2.0) + 6);
            _canvas.Children.Add(labelTb);
        }

        private void RenderAddSlot(double cx, double cy, double angleDeg, Profile profile, int tier)
        {
            double size = tier == 1 ? 38.0 : 42.0;
            var addColor = tier == 1 ? Color.FromRgb(168, 85, 247) : Color.FromRgb(34, 211, 238);
            var addDisc = new Border
            {
                Width = size, Height = size, CornerRadius = new CornerRadius(size / 2.0),
                Background = new SolidColorBrush(Color.FromArgb(28, addColor.R, addColor.G, addColor.B)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(140, addColor.R, addColor.G, addColor.B)),
                BorderThickness = new Thickness(1.4), Cursor = Cursors.Hand, ToolTip = tier == 1 ? Services.LocalizationService.Get("AddOuterAction") : Services.LocalizationService.Get("AddInnerAction")
            };

            addDisc.Child = new ContentControl { Content = VectorIcons.CreateVectorPath("plus", new SolidColorBrush(addColor), 14), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
            addDisc.MouseLeftButtonDown += (_, e) =>
            {
                e.Handled = true; Services.AudioFeedbackService.PlayTick();
                _isAddExpanded = !_isAddExpanded;
                _expandedAddTier = tier;
                Render(profile, null);
            };

            Canvas.SetLeft(addDisc, cx - (size / 2.0)); Canvas.SetTop(addDisc, cy - (size / 2.0));
            _canvas.Children.Add(addDisc);

            if (_isAddExpanded && _expandedAddTier == tier)
            {
                double rAction = (angleDeg * Math.PI / 180.0) - 0.65;
                RenderBloomMoon(cx, cy, cx + 60.0 * Math.Cos(rAction), cy + 60.0 * Math.Sin(rAction), "Action", tier == 1 ? "#C084FC" : "#22D3EE", "plus", () => { _isAddExpanded = false; _onAddAction(false, tier); });

                double rMacro = (angleDeg * Math.PI / 180.0) + 0.65;
                RenderBloomMoon(cx, cy, cx + 60.0 * Math.Cos(rMacro), cy + 60.0 * Math.Sin(rMacro), "Macro", "#F59E0B", "zap", () => { _isAddExpanded = false; _onAddAction(true, tier); });
            }
        }

        private void RenderBloomMoon(double originX, double originY, double x, double y, string title, string colorHex, string iconKey, Action onClick)
        {
            const double moonSize = 34.0;
            double cx = Math.Clamp(x, 42.0, 638.0), cy = Math.Clamp(y, 35.0, 445.0);
            var color = (Color)ColorConverter.ConvertFromString(colorHex);
            var moonDisc = new Border
            {
                Width = moonSize, Height = moonSize, CornerRadius = new CornerRadius(moonSize / 2.0),
                Background = new SolidColorBrush(Color.FromArgb(240, 16, 22, 34)),
                BorderBrush = new SolidColorBrush(color), BorderThickness = new Thickness(1.6),
                Cursor = Cursors.Hand, ToolTip = $"Add new {title}",
                Effect = new DropShadowEffect { Color = color, BlurRadius = 12, Opacity = 0.55, ShadowDepth = 0 },
                Child = new ContentControl { Content = VectorIcons.CreateVectorPath(iconKey, new SolidColorBrush(color), 13), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false }
            };
            moonDisc.MouseLeftButtonDown += (_, e) => { e.Handled = true; Services.AudioFeedbackService.PlayConfirm(); onClick(); };
            _canvas.Children.Add(moonDisc);

            var moonLabel = new TextBlock { Text = title, FontSize = 9.0, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(color), TextAlignment = TextAlignment.Center, Width = 60, IsHitTestVisible = false };
            _canvas.Children.Add(moonLabel);

            OrbAnimationHelper.AnimateSprout(moonDisc, moonLabel, originX - (moonSize / 2.0), originY - (moonSize / 2.0), cx - (moonSize / 2.0), cy - (moonSize / 2.0));
        }

        public static Color? ParseColor(string? hex)
        {
            try { return string.IsNullOrEmpty(hex) ? null : (Color?)ColorConverter.ConvertFromString(hex); }
            catch { return null; }
        }
    }
}
