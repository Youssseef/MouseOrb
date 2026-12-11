using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using MouseOrb.Models;

namespace MouseOrb.UI
{
    public sealed class PlanetSatelliteItem
    {
        public OrbMenuItem Model { get; }
        public Border DiscBorder { get; }
        public FrameworkElement IconPath { get; }
        public TextBlock LabelText { get; }
        public Color AccentColor { get; }
        public Brush AccentBrush { get; }
        public double CenterX { get; }
        public double CenterY { get; }
        public double StartAngle { get; }
        public double EndAngle { get; }
        public int OrbitTier { get; }
        public double MinRadius { get; }
        public double MaxRadius { get; }

        public PlanetSatelliteItem(OrbMenuItem model, Border discBorder, FrameworkElement iconPath, TextBlock labelText, Color accentColor, Brush accentBrush, double cx, double cy, double startAngle, double endAngle, int orbitTier = 0, double minRadius = 52.0, double maxRadius = 260.0)
        {
            Model = model;
            DiscBorder = discBorder;
            IconPath = iconPath;
            LabelText = labelText;
            AccentColor = accentColor;
            AccentBrush = accentBrush;
            CenterX = cx;
            CenterY = cy;
            StartAngle = startAngle;
            EndAngle = endAngle;
            OrbitTier = orbitTier;
            MinRadius = minRadius;
            MaxRadius = maxRadius;
        }
    }
}
