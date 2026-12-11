using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace MouseOrb.UI
{
    public sealed class OrbKeyboardNavigator
    {
        private readonly Func<List<PlanetSatelliteItem>> _getSatellites;
        private readonly Func<PlanetSatelliteItem?> _getHovered;
        private readonly Action<PlanetSatelliteItem> _onHover;
        private readonly Action<PlanetSatelliteItem> _onActivate;
        private readonly Action _onClose;

        public OrbKeyboardNavigator(
            Func<List<PlanetSatelliteItem>> getSatellites,
            Func<PlanetSatelliteItem?> getHovered,
            Action<PlanetSatelliteItem> onHover,
            Action<PlanetSatelliteItem> onActivate,
            Action onClose)
        {
            _getSatellites = getSatellites;
            _getHovered = getHovered;
            _onHover = onHover;
            _onActivate = onActivate;
            _onClose = onClose;
        }

        public bool HandleKeyDown(KeyEventArgs e)
        {
            var satellites = _getSatellites();
            if (satellites.Count == 0) return false;

            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                _onClose();
                return true;
            }

            if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                var current = _getHovered();
                if (current != null)
                {
                    e.Handled = true;
                    _onActivate(current);
                    return true;
                }
            }

            if (e.Key == Key.PageDown || e.Key == Key.PageUp)
            {
                var current = _getHovered();
                if (current != null)
                {
                    int targetTier = e.Key == Key.PageDown ? 1 : 0;
                    var candidates = satellites.FindAll(s => s.OrbitTier == targetTier);
                    if (candidates.Count > 0 && current.OrbitTier != targetTier)
                    {
                        e.Handled = true;
                        candidates.Sort((a, b) => Math.Abs(a.StartAngle - current.StartAngle).CompareTo(Math.Abs(b.StartAngle - current.StartAngle)));
                        _onHover(candidates[0]);
                        return true;
                    }
                }
            }

            int step = 0;
            if (e.Key == Key.Right || e.Key == Key.Down) step = 1;
            else if (e.Key == Key.Left || e.Key == Key.Up) step = -1;
            else if (e.Key == Key.Tab) step = (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)) ? -1 : 1;

            if (step != 0)
            {
                e.Handled = true;
                var current = _getHovered();
                int idx = current != null ? satellites.IndexOf(current) : -1;

                if (e.Key != Key.Tab && current != null && satellites.Exists(s => s.OrbitTier == 1))
                {
                    var tierItems = satellites.FindAll(s => s.OrbitTier == current.OrbitTier);
                    int tierIdx = tierItems.IndexOf(current);
                    int nextTierIdx = (tierIdx + step + tierItems.Count) % tierItems.Count;
                    _onHover(tierItems[nextTierIdx]);
                    return true;
                }

                int nextIdx = (idx + step + satellites.Count) % satellites.Count;
                _onHover(satellites[nextIdx]);
                return true;
            }

            return false;
        }
    }
}
