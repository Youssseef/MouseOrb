using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace MouseOrb.UI
{
    public sealed class OrbProgressRingHelper
    {
        private readonly Canvas _canvas;
        private readonly Action _onCompleted;
        private readonly double _durationMs;
        private readonly double _cx, _cy, _radius;
        private readonly Brush _brush;

        private Path? _trackPath;
        private Path? _sweepPath;
        private ArcSegment? _arcSegment;
        private DispatcherTimer? _timer;
        private Stopwatch? _stopwatch;

        public OrbProgressRingHelper(Canvas canvas, double cx, double cy, double radius, double durationMs, Brush brush, Action onCompleted)
        {
            _canvas = canvas;
            _cx = cx;
            _cy = cy;
            _radius = radius;
            _durationMs = Math.Max(100, durationMs);
            _brush = brush;
            _onCompleted = onCompleted;
        }

        public void Start()
        {
            Stop();

            _trackPath = new Path
            {
                Data = new EllipseGeometry(new Point(_cx, _cy), _radius, _radius),
                Stroke = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                StrokeThickness = 2.0,
                IsHitTestVisible = false
            };
            _canvas.Children.Add(_trackPath);

            var figure = new PathFigure
            {
                StartPoint = new Point(_cx, _cy - _radius),
                IsClosed = false
            };
            _arcSegment = new ArcSegment
            {
                Point = new Point(_cx, _cy - _radius),
                Size = new Size(_radius, _radius),
                SweepDirection = SweepDirection.Clockwise,
                IsLargeArc = false
            };
            figure.Segments.Add(_arcSegment);

            var geom = new PathGeometry();
            geom.Figures.Add(figure);

            _sweepPath = new Path
            {
                Data = geom,
                Stroke = _brush,
                StrokeThickness = 2.6,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                IsHitTestVisible = false
            };
            _canvas.Children.Add(_sweepPath);

            _stopwatch = Stopwatch.StartNew();
            _timer = new DispatcherTimer(DispatcherPriority.Render)
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            _timer.Tick += OnTick;
            _timer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (_stopwatch == null || _arcSegment == null) return;
            double progress = Math.Clamp(_stopwatch.Elapsed.TotalMilliseconds / _durationMs, 0.0, 1.0);
            double angleRad = progress * 2.0 * Math.PI - (Math.PI / 2.0);

            _arcSegment.Point = new Point(_cx + _radius * Math.Cos(angleRad), _cy + _radius * Math.Sin(angleRad));
            _arcSegment.IsLargeArc = progress > 0.5;

            if (progress >= 1.0)
            {
                Stop();
                _onCompleted();
            }
        }

        public void Stop()
        {
            _timer?.Stop();
            _timer = null;
            _stopwatch?.Stop();
            _stopwatch = null;

            if (_trackPath != null) { _canvas.Children.Remove(_trackPath); _trackPath = null; }
            if (_sweepPath != null) { _canvas.Children.Remove(_sweepPath); _sweepPath = null; }
        }
    }
}
