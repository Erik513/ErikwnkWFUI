using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // The knob can be pulled to the other end with the mouse, as on the switch of Windows 11: the end it is nearer to when the
    // button is let go counts. A press that hardly moves is a click.
    public partial class ToggleSwitch
    {
        private int _pressX;
        private double _pressPosition;
        private bool _dragging;

        private void StartPress(Point location)
        {
            _ticker.Stop();
            _pressX = location.X;
            _pressPosition = _position;
            _dragging = false;
        }

        private void Drag(Point location)
        {
            int moved = location.X - _pressX;

            if (!_dragging && Math.Abs(moved) <= SystemInformation.DragSize.Width / 2)
                return;

            _dragging = true;
            Rectangle track = GetToggleRectangle();
            int travel = track.Width - GetKnobRectangle(track).Width - 2 * Px(KnobMargin);
            _position = Math.Max(0, Math.Min(1, _pressPosition + (double)moved / Math.Max(1, travel)));
            Invalidate();
        }

        private void EndDrag()
        {
            _dragging = false;
            bool wanted = _position >= 0.5;

            if (wanted == _checked)
            {
                GlideBack();

                return;
            }

            ToggleByUser();
        }

        // The knob returns to the end that belongs to the state.
        private void GlideBack()
        {
            _dragging = false;

            if (IsHandleCreated && Visible && AnimationSettings.Enabled())
                _ticker.Start();
            else
                Settle();
        }
    }
}
