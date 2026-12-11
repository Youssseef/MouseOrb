using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using MouseOrb.Models;
using MouseOrb.Settings.Controllers;

namespace MouseOrb.UI
{
    public static class RadialMenuBuilder
    {
        public const double Center = DualOrbitGeometryCalculator.HudCenter;
        public const double OrbitRadius = DualOrbitGeometryCalculator.HudSingleRadius;
        public const double InnerOrbitRadius = DualOrbitGeometryCalculator.HudInnerRadius;
        public const double OuterOrbitRadius = DualOrbitGeometryCalculator.HudOuterRadius;
        public const double PartitionRadius = DualOrbitGeometryCalculator.HudPartitionRadius;
        public const double DeadzoneRadius = DualOrbitGeometryCalculator.HudDeadzoneRadius;

        public static List<PlanetSatelliteItem> BuildSolarSystem(Canvas wheelCanvas, List<OrbMenuItem> items, Action<PlanetSatelliteItem> onActivate)
            => BuildSolarSystem(wheelCanvas, items, false, onActivate, Center);

        public static List<PlanetSatelliteItem> BuildSolarSystem(Canvas wheelCanvas, List<OrbMenuItem> items, bool dualOrbit, Action<PlanetSatelliteItem> onActivate, double center = Center)
        {
            var list = new List<PlanetSatelliteItem>();
            wheelCanvas.Children.Clear();
            if (items == null || items.Count == 0) return list;

            if (dualOrbit)
            {
                var (inner, outer) = DualOrbitGeometryCalculator.PartitionItems(items, true);

                for (int i = 0; i < inner.Count; i++)
                {
                    int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(inner[i], i);
                    double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                    list.Add(CreateSatelliteNode(wheelCanvas, inner[i], angle, 22.5, InnerOrbitRadius, 0, DeadzoneRadius, PartitionRadius, 42.0, center, onActivate));
                }

                for (int k = 0; k < outer.Count; k++)
                {
                    int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(outer[k], k);
                    double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                    list.Add(CreateSatelliteNode(wheelCanvas, outer[k], angle, 22.5, OuterOrbitRadius, 1, PartitionRadius, 275.0, 38.0, center, onActivate));
                }
            }
            else
            {
                var singleItems = items.Take(8).ToList();
                for (int i = 0; i < singleItems.Count; i++)
                {
                    int spoke = DualOrbitGeometryCalculator.GetEffectiveSpoke(singleItems[i], i);
                    double angle = DualOrbitGeometryCalculator.GetSpokeAngle(spoke);
                    list.Add(CreateSatelliteNode(wheelCanvas, singleItems[i], angle, 22.5, OrbitRadius, 0, DeadzoneRadius, 260.0, 42.0, center, onActivate));
                }
            }

            return list;
        }

        private static PlanetSatelliteItem CreateSatelliteNode(
            Canvas wheelCanvas, OrbMenuItem item, double angleDeg, double halfStep,
            double radius, int tier, double minR, double maxR, double size, double center,
            Action<PlanetSatelliteItem> onActivate)
        {
            double rad = angleDeg * Math.PI / 180.0;
            double cx = center + radius * Math.Cos(rad);
            double cy = center + radius * Math.Sin(rad);

            var accentColor = TryParseColor(item.AccentColor) ?? (tier == 1 ? Color.FromRgb(168, 85, 247) : Color.FromRgb(34, 211, 238));
            var accentBrush = new SolidColorBrush(accentColor);

            var disc = new Border
            {
                Width = size, Height = size,
                CornerRadius = new CornerRadius(size / 2.0),
                Background = new SolidColorBrush(Color.FromArgb(145, 12, 16, 26)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(tier == 1 ? (byte)90 : (byte)75, 255, 255, 255)),
                BorderThickness = new Thickness(1.2),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new System.Windows.Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(1.0, 1.0),
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 14, ShadowDepth = 2, Opacity = 0.50 }
            };

            var iconPath = VectorIcons.CreateItemVisual(item, Brushes.White, tier == 1 ? 14 : 16);
            disc.Child = iconPath;

            Canvas.SetLeft(disc, cx - (size / 2.0));
            Canvas.SetTop(disc, cy - (size / 2.0));
            wheelCanvas.Children.Add(disc);

            string displayLabel = (item.ActionData == "launch_task_manager" && (item.Label == "Task Mgr" || item.Label == "Task Man"))
                ? "Task Manager" : item.Label;

            var labelTb = new TextBlock
            {
                Text = displayLabel,
                FontSize = tier == 1 ? 8.5 : 9.0,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
                TextAlignment = TextAlignment.Center,
                Width = 84,
                IsHitTestVisible = false
            };

            Canvas.SetLeft(labelTb, cx - 42);
            Canvas.SetTop(labelTb, cy + (size / 2.0) + (tier == 1 ? 10.0 : 11.0));
            wheelCanvas.Children.Add(labelTb);

            var satItem = new PlanetSatelliteItem(item, disc, iconPath, labelTb, accentColor, accentBrush, cx, cy, angleDeg - halfStep, angleDeg + halfStep, tier, minR, maxR);
            disc.MouseLeftButtonDown += (_, _) => onActivate(satItem);
            return satItem;
        }

        public static void SetHoverAppearance(PlanetSatelliteItem sat, bool isHovered)
        {
            OrbAnimationHelper.AnimateHoverScale(sat.DiscBorder, isHovered);

            if (isHovered)
            {
                sat.DiscBorder.Background = new SolidColorBrush(Color.FromArgb(195, 18, 24, 38));
                sat.DiscBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(235, 255, 255, 255));
                sat.DiscBorder.BorderThickness = new Thickness(1.6);
                sat.DiscBorder.Effect = new DropShadowEffect { Color = sat.AccentColor, BlurRadius = 20, ShadowDepth = 0, Opacity = 0.55 };
                if (sat.IconPath is Shape s1)
                {
                    if (s1.Stroke != null && s1.Stroke != Brushes.Transparent) s1.Stroke = sat.AccentBrush;
                    if (s1.Fill != null && s1.Fill != Brushes.Transparent) s1.Fill = sat.AccentBrush;
                }
                else if (sat.IconPath is Border b1)
                {
                    b1.BorderBrush = sat.AccentBrush;
                    if (b1.Child is TextBlock tb1) tb1.Foreground = sat.AccentBrush;
                }
                sat.LabelText.Foreground = Brushes.White;
                sat.LabelText.FontWeight = FontWeights.Bold;
            }
            else
            {
                sat.DiscBorder.Background = new SolidColorBrush(Color.FromArgb(145, 12, 16, 26));
                sat.DiscBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(sat.OrbitTier == 1 ? (byte)90 : (byte)75, 255, 255, 255));
                sat.DiscBorder.BorderThickness = new Thickness(1.2);
                sat.DiscBorder.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 14, ShadowDepth = 2, Opacity = 0.50 };
                if (sat.IconPath is Shape s2)
                {
                    if (s2.Stroke != null && s2.Stroke != Brushes.Transparent) s2.Stroke = Brushes.White;
                    if (s2.Fill != null && s2.Fill != Brushes.Transparent) s2.Fill = Brushes.White;
                }
                else if (sat.IconPath is Border b2)
                {
                    b2.BorderBrush = Brushes.White;
                    if (b2.Child is TextBlock tb2) tb2.Foreground = Brushes.White;
                }
                sat.LabelText.Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
                sat.LabelText.FontWeight = FontWeights.SemiBold;
            }
        }

        public static string FormatActionShortcut(OrbMenuItem item)
        {
            if (item.ActionType == ActionType.SystemAction)
            {
                return item.ActionData switch
                {
                    "screenshot_region" => "Win+Shift+S",
                    "screenshot_full" => "Win+PrtScn",
                    "audio_mute" => "Mute Audio",
                    "audio_volume_up" => "Volume Up",
                    "audio_volume_down" => "Volume Down",
                    "audio_play_pause" => "Play / Pause",
                    "window_show_desktop" => "Win + D",
                    "window_minimize_all" => "Win + M",
                    "launch_task_manager" => "Task Manager",
                    "clipboard_copy" => "Ctrl + C",
                    "clipboard_paste" => "Ctrl + V",
                    "clipboard_history" => "Win + V",
                    "launch_calculator" => "Calculator",
                    "launch_explorer" => "Explorer",
                    "launch_settings" => "Settings",
                    "power_lock" => "Lock PC",
                    "power_sleep" => "Sleep PC",
                    "power_recycle_bin" => "Empty Trash",
                    "display_night_light" => "Night Light",
                    "display_brightness_up" => "Brightness +10%",
                    "display_brightness_down" => "Brightness -10%",
                    "launch_run_dialog" => "Win + R",
                    "open_mouseorb_settings" => "MouseOrb Studio",
                    _ => System.Linq.Enumerable.FirstOrDefault(SystemActionPresets.All, p => p.Id == item.ActionData)?.Label.Split('(')[0].Trim() ?? "System"
                };
            }
            if (item.ActionType == ActionType.KeyboardShortcut) return item.ActionData ?? "Shortcut";
            if (item.ActionType == ActionType.Folder) return "Folder";
            if (item.ActionType == ActionType.MacroSimple) return "Custom Macro";
            return item.ActionType.ToString();
        }

        private static Color? TryParseColor(string? hex)
        {
            try { return string.IsNullOrEmpty(hex) ? null : (Color?)ColorConverter.ConvertFromString(hex); }
            catch { return null; }
        }
    }
}
