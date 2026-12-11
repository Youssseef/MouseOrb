using System;
using System.Windows;
using System.Windows.Media;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace MouseOrb.UI
{
    public static class PieGeometryHelper
    {
        // Creates a clean, precision-calculated Annular Wedge (Pie Sector) Geometry
        public static PathGeometry CreatePieSector(
            Point center,
            double innerRadius,
            double outerRadius,
            double startAngleDeg,
            double endAngleDeg,
            double cornerRadius = 0)
        {
            var geom = new PathGeometry();
            var figure = new PathFigure { IsClosed = true, IsFilled = true };

            double startRad = startAngleDeg * Math.PI / 180.0;
            double endRad = endAngleDeg * Math.PI / 180.0;

            Point pOuterStart = new Point(center.X + outerRadius * Math.Cos(startRad), center.Y + outerRadius * Math.Sin(startRad));
            Point pOuterEnd   = new Point(center.X + outerRadius * Math.Cos(endRad),   center.Y + outerRadius * Math.Sin(endRad));
            Point pInnerEnd   = new Point(center.X + innerRadius * Math.Cos(endRad),   center.Y + innerRadius * Math.Sin(endRad));
            Point pInnerStart = new Point(center.X + innerRadius * Math.Cos(startRad), center.Y + innerRadius * Math.Sin(startRad));

            bool isLargeArc = (endAngleDeg - startAngleDeg) > 180.0;

            figure.StartPoint = pInnerStart;
            figure.Segments.Add(new LineSegment(pOuterStart, true));
            figure.Segments.Add(new ArcSegment(pOuterEnd, new Size(outerRadius, outerRadius), 0, isLargeArc, SweepDirection.Clockwise, true));
            figure.Segments.Add(new LineSegment(pInnerEnd, true));
            figure.Segments.Add(new ArcSegment(pInnerStart, new Size(innerRadius, innerRadius), 0, isLargeArc, SweepDirection.Counterclockwise, true));

            geom.Figures.Add(figure);
            return geom;
        }

        // Computes the center centroid point of a sector for placing icons and labels
        public static Point GetSectorCentroid(Point center, double innerRadius, double outerRadius, double startAngleDeg, double endAngleDeg)
        {
            double midAngleRad = ((startAngleDeg + endAngleDeg) / 2.0) * Math.PI / 180.0;
            double midRadius = (innerRadius + outerRadius) / 2.0;

            return new Point(center.X + midRadius * Math.Cos(midAngleRad), center.Y + midRadius * Math.Sin(midAngleRad));
        }
    }
}
