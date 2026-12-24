using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // What the switch does with the mouse, the keyboard and the focus.
    public partial class ToggleSwitch
    {
        /// <inheritdoc/>
        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;

            Invalidate();

            base.OnMouseEnter(e);
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            // (A knob that is being pulled stays held beyond the edge.)
            if (!_dragging)
                _isPressed = false;

            Invalidate();

            base.OnMouseLeave(e);
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                StartPress(e.Location);
                Invalidate();
            }

            base.OnMouseDown(e);
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_isPressed && e.Button == MouseButtons.Left)
                Drag(e.Location);
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                bool wasPressed = _isPressed;
                _isPressed = false;

                // As a standard check box: the press has to end over the switch (a press that is dragged away and let go elsewhere
                // does nothing), and a press that has been cancelled in the meantime (the capture was lost) does not count.
                // A knob that was pulled counts where it was let go, wherever the mouse is.
                if (_dragging)
                    EndDrag();
                else if (wasPressed && ClientRectangle.Contains(e.Location))
                    ToggleByUser();
                else
                    GlideBack();

                Invalidate();
            }

            base.OnMouseUp(e);
        }

        // The window that takes the mouse away (a dialog that opens on the press) means no release will come: nothing stays pressed.
        /// <inheritdoc/>
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (_isPressed && !Capture)
            {
                _isPressed = false;

                if (_dragging)
                    GlideBack();

                Invalidate();
            }
        }

        // The space bar works as on a standard check box: the switch looks pressed while it is down and toggles when it is let go.
        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Space && !e.Alt && !e.Control && !_isPressed && Enabled)
            {
                _isPressed = true;
                Invalidate();
                e.Handled = true;
            }
        }

        /// <inheritdoc/>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.KeyCode != Keys.Space)
                return;

            bool wasPressed = _isPressed;
            _isPressed = false;
            Invalidate();

            if (wasPressed && Enabled)
            {
                ToggleByUser();
                e.Handled = true;
            }
        }

        /// <inheritdoc/>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        // A press with the space bar that is interrupted by the focus going elsewhere is cancelled (its release would never come).
        /// <inheritdoc/>
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            _isPressed = false;
            Invalidate();
        }

        // A disabled control gets no MouseLeave: whether the mouse is over it is looked at again, and nothing stays pressed.
        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            _isPressed = false;

            // (A knob that is being pulled goes back: no release counts on a disabled switch.)
            if (_dragging)
                GlideBack();

            _isHovered = Enabled && IsHandleCreated && ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
        }

        // A control that is hidden under the mouse gets no MouseLeave either.
        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible)
            {
                _isHovered = false;
                _isPressed = false;

                if (_dragging)
                    GlideBack();
            }
        }
    }
}
