using System;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // The part that is filled as it is painted, when it glides to a new value. It is asked at each paint for the part to show; a
    // greater part than before starts the glide, a smaller one (a reset) is shown at once. So is everything while the control is
    // not to be animated, is hidden or disabled, or Windows has the animations switched off.
    internal sealed class ValueGlide : IDisposable
    {
        internal const double Milliseconds = 200;

        private readonly Control _owner;
        // Made when the first glide starts: most bars never glide, and a clock of their own for each would be a waste.
        private FrameTicker _ticker;
        private double _shown = -1;
        private double _from;
        private double _to;
        private double _passed;

        public ValueGlide(Control owner)
        {
            _owner = owner;
        }

        public bool IsGliding
        {
            get { return _ticker != null && _ticker.IsRunning; }
        }

        public double Show(double fraction, bool animated)
        {
            if (!animated || _shown < 0 || fraction < _shown || !_owner.Visible || !_owner.Enabled || !AnimationSettings.Enabled())
            {
                _ticker?.Stop();
                _shown = _to = fraction;
            }
            else if (fraction != _to)
            {
                _from = _shown;
                _to = fraction;
                _passed = 0;
                if (_ticker == null)
                    _ticker = new FrameTicker(_owner, Advance);

                _ticker.Start();
            }

            return _shown;
        }

        // The next value is shown at once (the control was hidden: it must not glide from what was seen long ago).
        public void Reset()
        {
            _ticker?.Stop();
            _shown = -1;
        }

        // A step of the glide: fast at first, slow at the end.
        internal void Advance(double milliseconds)
        {
            _passed += milliseconds;
            double left = 1 - Math.Min(1, _passed / Milliseconds);
            _shown = _from + (_to - _from) * (1 - left * left * left);

            if (left <= 0)
                _ticker?.Stop();

            _owner.Invalidate();
        }

        public void Dispose()
        {
            _ticker?.Dispose();
        }
    }
}
