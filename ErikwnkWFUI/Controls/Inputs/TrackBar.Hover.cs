using System;

namespace ErikwnkWFUI.Controls
{
    // A control that has more than the slider (the volume control with its mute button) lets the slider be hovered while the mouse is
    // on any part of it.
    public partial class TrackBar
    {
        // Whether the mouse is still on that control; null for a slider on its own.
        internal Func<bool> HoverHeld;

        private bool IsHoverHeld
        {
            get { return HoverHeld != null && HoverHeld(); }
        }

        // The mouse came to or left another part of that control: the thumb and the popup as if it were on the slider.
        internal void HoverFromOutside()
        {
            bool over = Enabled && IsHoverHeld;

            if (!over && ClientRectangle.Contains(PointToClient(CursorPosition())))
                return;

            _hover = over;
            Invalidate();

            if (over)
                _valuePopup.MouseEnter(IsDragging);
            else
                _valuePopup.MouseLeave(IsDragging);
        }

        // The value was set from outside while the mouse is there (a click on the mute button): the popup shows the new one.
        internal void RefreshHoverPopup()
        {
            if (Enabled && !_dragging && IsHoverHeld)
                _valuePopup.MouseEnter(false);
        }
    }
}
