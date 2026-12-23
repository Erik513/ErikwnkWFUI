using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // Windows 11 shows its menu of window arrangements over what a window calls its maximize button. For that the button, and the bar under
    // it, must not take the mouse: the window answers for that spot itself (AppForm), and hands back here what happens there.
    public partial class TitleBarControl
    {
        private const int WmNcHitTest = 0x0084;
        private const int HtTransparent = -1;

        private bool _systemMaximizeButton;
        private Color? _maximizeRestingColor;

        /// <summary>Whether the window answers for the mouse over the maximize button (the bar and the button let it through then).</summary>
        internal bool SystemMaximizeButton
        {
            get { return _systemMaximizeButton; }
            set
            {
                _systemMaximizeButton = value;

                if (_maximizeButton is Factories.CaptionButton caption)
                    caption.LetsTheMouseThrough = value;
            }
        }

        /// <summary>The maximize button on the screen; empty while there is none to click.</summary>
        internal Rectangle MaximizeButtonOnScreen
        {
            get
            {
                if (!_showMaximize || !IsHandleCreated || !Visible || !_maximizeButton.Enabled)
                    return Rectangle.Empty;

                return _maximizeButton.RectangleToScreen(_maximizeButton.ClientRectangle);
            }
        }

        // The look of the button under the mouse, which it cannot take by itself.
        internal void ShowMaximizeButtonState(bool hot, bool pressed)
        {
            if (!hot)
            {
                if (_maximizeRestingColor.HasValue)
                    _maximizeButton.BackColor = _maximizeRestingColor.Value;

                _maximizeRestingColor = null;

                return;
            }

            if (!_maximizeRestingColor.HasValue)
                _maximizeRestingColor = _maximizeButton.BackColor;

            _maximizeButton.BackColor = pressed ? _maximizeButton.FlatAppearance.MouseDownBackColor : _maximizeButton.FlatAppearance.MouseOverBackColor;
        }

        internal void ClickMaximizeButton()
        {
            ToggleMaximize();
        }

        /// <inheritdoc/>
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmNcHitTest && _systemMaximizeButton)
            {
                long packed = (long)m.LParam;
                Point point = new Point(unchecked((short)(packed & 0xFFFF)), unchecked((short)((packed >> 16) & 0xFFFF)));

                if (MaximizeButtonOnScreen.Contains(point))
                {
                    m.Result = (IntPtr)HtTransparent;

                    return;
                }
            }

            base.WndProc(ref m);
        }
    }
}
