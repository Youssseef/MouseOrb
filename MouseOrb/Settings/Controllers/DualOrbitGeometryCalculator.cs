using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MouseOrb.Models;

namespace MouseOrb.Settings.Controllers
{
    public static class DualOrbitGeometryCalculator
    {
        // Studio Canvas Geometry (680x500 Stage)
        public const double CenterX = 340.0;
        public const double CenterY = 250.0;
        public const double SingleOrbitRadius = 195.0;
        public const double InnerOrbitRadius = 145.0;
        public const double OuterOrbitRadius = 225.0;

        // Runtime HUD Overlay Geometry (560x560 Stage)
        public const double HudCenter = 280.0;
        public const double HudDeadzoneRadius = 60.0; // 1:1 match with 120px hub diameter (EC-14)
        public const double HudSingleRadius = 120.0;
        public const double HudInnerRadius = 120.0;
        public const double HudOuterRadius = 210.0;
        public const double HudPartitionRadius = 165.0;
        public const double HudMaxRadius = 275.0;

        public const double CompassStep = 45.0; // 360 / 8 compass directions

        public static (List<OrbMenuItem> Inner, List<OrbMenuItem> Outer) PartitionItems(List<OrbMenuItem> items, bool isDual)
        {
            if (items == null) return (new List<OrbMenuItem>(), new List<OrbMenuItem>());
            if (!isDual) return (items.Take(8).ToList(), new List<OrbMenuItem>());
            var inner = items.Where(i => i.OrbitTier == 0).Take(8).ToList();
            var outer = items.Where(i => i.OrbitTier == 1).Take(8).ToList();
            if (outer.Count == 0 && items.Count > 8)
                return (items.Take(8).ToList(), items.Skip(8).Take(8).ToList());
            return (inner, outer);
        }

        public static int GetEffectiveSpoke(OrbMenuItem item, int fallbackIndex)
            => (item.SpokeIndex >= 0 && item.SpokeIndex < 8) ? item.SpokeIndex : (fallbackIndex % 8);

        public static int GetFirstFreeSpoke(HashSet<int> occupied)
        {
            for (int s = 0; s < 8; s++) { if (!occupied.Contains(s)) return s; }
            return -1;
        }

        public static double GetSpokeAngle(int spokeIndex) => -90.0 + (spokeIndex * CompassStep);

        public static Ellipse CreateOrbitGuide(double cx, double cy, double r, Color color, bool isDashed = true)
        {
            var ellipse = new Ellipse
            {
                Width = r * 2.0,
                Height = r * 2.0,
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 1.2,
                IsHitTestVisible = false
            };
            if (isDashed) ellipse.StrokeDashArray = new DoubleCollection { 4, 6 };
            return ellipse;
        }

        public static Ellipse CreateGhostSlot(double size, Color color)
        {
            return new Ellipse
            {
                Width = size,
                Height = size,
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 1.0,
                StrokeDashArray = new DoubleCollection { 3, 3 },
                Fill = new SolidColorBrush(Color.FromArgb((byte)(color.A / 3), color.R, color.G, color.B)),
                IsHitTestVisible = false
            };
        }

        public static void RenderGhostSlots(Canvas canvas, double cx, double cy, double radius, int startSpoke, double size, Color color)
        {
            for (int k = startSpoke; k < 8; k++)
            {
                double angle = GetSpokeAngle(k);
                var (gx, gy) = ComputePosition(cx, cy, radius, angle);
                var ghost = CreateGhostSlot(size, color);
                Canvas.SetLeft(ghost, gx - (size / 2.0));
                Canvas.SetTop(ghost, gy - (size / 2.0));
                canvas.Children.Add(ghost);
            }
        }

        public static void RenderUnoccupiedGhostSlots(Canvas canvas, double cx, double cy, double radius, HashSet<int> occupied, int addSpoke, double size, Color color)
        {
            for (int s = 0; s < 8; s++)
            {
                if (!occupied.Contains(s) && s != addSpoke)
                {
                    double angle = GetSpokeAngle(s);
                    var (gx, gy) = ComputePosition(cx, cy, radius, angle);
                    var ghost = CreateGhostSlot(size, color);
                    Canvas.SetLeft(ghost, gx - (size / 2.0));
                    Canvas.SetTop(ghost, gy - (size / 2.0));
                    canvas.Children.Add(ghost);
                }
            }
        }

        public static (double X, double Y) ComputePosition(double cx, double cy, double radius, double angleDeg)
        {
            double rad = angleDeg * Math.PI / 180.0;
            return (cx + radius * Math.Cos(rad), cy + radius * Math.Sin(rad));
        }

        public static (double X, double Y) GetDiagonalBadgePosition(double cx, double cy, double discRadius)
        {
            const double angleDiagonal = -Math.PI / 4.0;
            return (cx + (discRadius * Math.Cos(angleDiagonal)), cy + (discRadius * Math.Sin(angleDiagonal)));
        }
    }
}
