using System;
using System.Windows.Threading;

namespace MouseOrb.Core
{
    // ===========================================================
    //  LongPressDetector – must be created on the UI thread
    // ===========================================================
    public sealed class LongPressDetector : IDisposable
    {
        private readonly DispatcherTimer _timer;
        private int _downX, _downY;
        private bool _active;
        private const int DragThresholdPx = 5;

        public event EventHandler<MouseHookEventArgs>? LongPressDetected;
        public event EventHandler<MouseHookEventArgs>? ShortClickDetected;

        public int ThresholdMs { get; set; } = 400;

        public LongPressDetector()
        {
            _timer = new DispatcherTimer(DispatcherPriority.Input)
            {
                Interval = TimeSpan.FromMilliseconds(ThresholdMs)
            };
            _timer.Tick += (_, _) =>
            {
                _timer.Stop();
                if (_active)
                {
                    _active = false;
                    App.Log($"[DETECTOR] Long-press fired ({_downX},{_downY})");
                    LongPressDetected?.Invoke(this, new MouseHookEventArgs(_downX, _downY));
                }
            };
        }

        public void OnMouseDown(int x, int y)
        {
            _downX = x; _downY = y; _active = true;
            _timer.Interval = TimeSpan.FromMilliseconds(ThresholdMs);
            _timer.Start();
        }

        public void OnMouseMove(int x, int y)
        {
            if (!_active) return;
            int dx = x - _downX, dy = y - _downY;
            if (dx * dx + dy * dy >= DragThresholdPx * DragThresholdPx)
            {
                _active = false;
                _timer.Stop();
                App.Log($"[DETECTOR] Drag gesture ({x},{y})");
                LongPressDetected?.Invoke(this, new MouseHookEventArgs(_downX, _downY));
            }
        }

        public void OnMouseUp(int x, int y)
        {
            if (!_active) return;
            _active = false;
            _timer.Stop();
            ShortClickDetected?.Invoke(this, new MouseHookEventArgs(x, y));
        }

        public void Dispose() => _timer.Stop();
    }
}
