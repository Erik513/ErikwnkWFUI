using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // Fixed steps: what the user sets is one of them.
    public partial class TrackBar
    {
        private double _step;
        private int _wheelRest;

        /// <summary>
        /// The steps of the value, 5 say: what the user sets (drag, click, keys, wheel) is <see cref="Minimum"/> plus a whole number of steps, or
        /// <see cref="Maximum"/>. A key or a notch of the wheel moves at least one step. 0 (the default) means no steps; a value set from code
        /// stays as it is given.
        /// </summary>
        [DefaultValue(0.0)]
        public double Step
        {
            get { return _step; }
            set
            {
                if (value >= 0 && !double.IsInfinity(value))
                    _step = value;
            }
        }

        // The step nearest to the value (the top counts as one).
        private double Snap(double value)
        {
            if (_step <= 0)
                return value;

            double snapped = _minimum + Math.Round((value - _minimum) / _step, MidpointRounding.AwayFromZero) * _step;

            // (5 * 0.1 is not quite 0.5: the noise of the multiplication is taken off.)
            snapped = Math.Round(snapped, 10);

            return snapped > _maximum || Math.Abs(_maximum - value) < Math.Abs(snapped - value) ? _maximum : snapped;
        }

        // By the change of a key: at least one step where there are steps.
        private void MoveByUser(double change)
        {
            if (_step > 0)
                change = Math.Sign(change) * Math.Max(Math.Abs(change), _step);

            SetValueFromUser(_value + change);
        }

        // By the wheel: a part of a notch (a touchpad) moves a part of the change; with steps the parts are collected to whole notches.
        private void MoveByWheel(int delta)
        {
            if (_step <= 0)
            {
                MoveByUser(delta / (double)SystemInformation.MouseWheelScrollDelta * SmallChange);

                return;
            }

            _wheelRest += delta;
            int notches = _wheelRest / SystemInformation.MouseWheelScrollDelta;
            _wheelRest -= notches * SystemInformation.MouseWheelScrollDelta;

            if (notches != 0)
                MoveByUser(notches * SmallChange);
        }
    }
}
