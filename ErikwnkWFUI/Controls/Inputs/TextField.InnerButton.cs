using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    // A button in the box, at its right end, inside the frame (the pencil of a box that can be unlocked, the eye of a password box): a
    // margin of the text keeps the text away from it, it is painted over what the system painted, and the mouse messages over it are
    // taken before the box sees them (so a click on it does not set the caret).
    public partial class TextField
    {
        private const int EM_SETMARGINS = 0x00D3;
        private const int EC_LEFTMARGIN = 0x0001;
        private const int EC_RIGHTMARGIN = 0x0002;
        private const int EC_USEFONTINFO = 0xFFFF;
        private const int LeftMargin96 = 3;
        // (The frame is painted over the last column of the window, and the text runs up to the margin: five at the right leave as much room
        // between the text and the frame as four do at the left, where the frame is the first column and the letters have a little room of their own.)
        private const int RightMargin96 = 4;

        // The width of the edge at the right that no letter reaches (the frame is painted over its last column).
        private const int RightEdge96 = 6;
        private const int WM_LBUTTONDBLCLK = 0x0203;
        private const int InnerWidth96 = 24;
        private const float InnerFontSize96 = 10f;

        private string _innerGlyph;
        private string _innerToolTip = "";
        private bool _innerActive;
        // Which button the mouse is over / presses: none, the one at the right end (the main one) or the one left of it.
        private const int NoButton = 0;
        private const int MainButton = 1;
        private const int ExtraButton = 2;
        // The x that empties the box: left of the others, there only while there is something to empty.
        private const int ClearButton = 3;
        private const string ClearGlyph = "\u2715";
        private bool _showClearButton;

        private int _hotButton;
        private int _pressedButton;
        private string _extraGlyph;
        private string _extraToolTip = "";
        private bool _extraActive;

        private bool _innerHot
        {
            get { return _hotButton != NoButton; }
        }
        private Font _innerFont;
        private int _innerFontDpi;

        /// <summary>Raised when the button in the box has been clicked.</summary>
        internal event EventHandler InnerClick;

        /// <summary>The symbol of the button in the box; null (the default) is none.</summary>
        internal string InnerGlyph
        {
            get { return _innerGlyph; }
            set
            {
                _innerGlyph = value;
                ApplyInnerMargin();
                Invalidate();
            }
        }

        /// <summary>What the tooltip says while the mouse is over the button.</summary>
        internal string InnerToolTip
        {
            get { return _innerToolTip; }
            set
            {
                _innerToolTip = value ?? "";
                UpdateToolTip(_innerHot);
            }
        }

        /// <summary>Whether the button is switched on (the eye of a password that is shown): it is painted in the color of the frame.</summary>
        internal bool InnerActive
        {
            get { return _innerActive; }
            set
            {
                _innerActive = value;
                Invalidate();
            }
        }

        /// <summary>The symbol of a second button, left of the first one (the eye of a password box that can be locked); null (the default) is none.</summary>
        internal string ExtraGlyph
        {
            get { return _extraGlyph; }
            set
            {
                _extraGlyph = value;
                ApplyInnerMargin();
                Invalidate();
            }
        }

        /// <summary>What the tooltip says while the mouse is over the second button.</summary>
        internal string ExtraToolTip
        {
            get { return _extraToolTip; }
            set
            {
                _extraToolTip = value ?? "";
                UpdateToolTip(_innerHot);
            }
        }

        /// <summary>Whether the second button is switched on.</summary>
        internal bool ExtraActive
        {
            get { return _extraActive; }
            set
            {
                _extraActive = value;
                Invalidate();
            }
        }

        private bool HasButtons
        {
            get { return _innerGlyph != null || _extraGlyph != null || _showClearButton; }
        }

        /// <summary>The width that the buttons take, 0 without one.</summary>
        internal int InnerWidth
        {
            get { return (_innerGlyph == null ? 0 : ButtonWidth) + (_extraGlyph == null ? 0 : ButtonWidth) + (_showClearButton ? ButtonWidth : 0); }
        }

        private int ButtonWidth
        {
            get { return Dpi.Scale(this, InnerWidth96); }
        }

        // Where the main button is, in the client area of the box (at its right end).
        internal Rectangle InnerBounds
        {
            get { return GetButtonBounds(_innerGlyph == null ? 0 : ButtonWidth, 0); }
        }

        // Where the second button is: left of the main one, at the right end when there is none.
        internal Rectangle ExtraBounds
        {
            get { return GetButtonBounds(_extraGlyph == null ? 0 : ButtonWidth, _innerGlyph == null ? 0 : ButtonWidth); }
        }

        private Rectangle GetButtonBounds(int width, int fromRight)
        {
            Rectangle client = ClientRectangle;

            // (A box of several lines has its buttons at the top, as high as one line, not as high as the whole box.)
            int height = Multiline ? Math.Min(client.Height, ButtonWidth) : client.Height;

            return new Rectangle(client.Right - fromRight - width, client.Top, width, height);
        }

        // Where the x is: left of the other buttons.
        internal Rectangle ClearBounds
        {
            get
            {
                int others = (_innerGlyph == null ? 0 : ButtonWidth) + (_extraGlyph == null ? 0 : ButtonWidth);

                return GetButtonBounds(_showClearButton ? ButtonWidth : 0, others);
            }
        }

        // The x is there: asked for, something to empty, and a box that may be written in.
        internal bool IsClearButtonVisible
        {
            get { return _showClearButton && !ReadOnly && IsHandleCreated && TextLength > 0; }
        }

        /// <summary>
        /// Shows a small x at the right end of the box that empties it. It is there only while the box has a text and is not read-only;
        /// its room is kept all the time, so that nothing moves while typing.
        /// </summary>
        [System.ComponentModel.Category("Behavior")]
        [System.ComponentModel.DefaultValue(false)]
        public bool ShowClearButton
        {
            get { return _showClearButton; }
            set
            {
                if (_showClearButton == value)
                    return;

                _showClearButton = value;
                ApplyInnerMargin();
                Invalidate();
            }
        }

        // The room of the buttons together.
        private Rectangle ButtonsBounds
        {
            get { return GetButtonBounds(InnerWidth, 0); }
        }

        // The text keeps away from the button: the right margin of the box (without a button a little room, so that the text does not touch
        // the frame at the right either). And a box with a frame has room between the frame and the text at the left (the system leaves one
        // or two pixels, which looked as if the text touched the frame); one without a frame keeps the narrow margin of the font.
        private void ApplyInnerMargin()
        {
            if (!IsHandleCreated)
            {
                UpdateShield();

                return;
            }

            bool framed = BorderStyle != BorderStyle.None;
            int left = framed ? Dpi.Scale(this, LeftMargin96) : EC_USEFONTINFO;
            int right = InnerWidth > 0 ? InnerWidth : framed ? Dpi.Scale(this, RightMargin96) : EC_USEFONTINFO;

            SendMessage(Handle, EM_SETMARGINS, (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN), (IntPtr)((right << 16) | left));

            // (After the margins: the window above the box measures where the hint stands from the formatting rectangle, which the margins decide.)
            UpdateShield();
        }

        /// <inheritdoc/>
        protected override void OnBorderStyleChanged(EventArgs e)
        {
            base.OnBorderStyleChanged(e);
            ApplyInnerMargin();
        }

        private static Point GetPoint(IntPtr lParam)
        {
            long value = (long)lParam;

            return new Point((short)(value & 0xFFFF), (short)((value >> 16) & 0xFFFF));
        }

        private int GetButtonAt(Point point)
        {
            if (_innerGlyph != null && InnerBounds.Contains(point))
                return MainButton;

            if (_extraGlyph != null && ExtraBounds.Contains(point))
                return ExtraButton;

            return IsClearButtonVisible && ClearBounds.Contains(point) ? ClearButton : NoButton;
        }

        // The mouse over the button: the press and the release are the button's, nothing else sees them.
        private bool HandleInnerButtonMessage(ref Message m)
        {
            if (!HasButtons || !Enabled)
                return false;

            if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK)
            {
                int button = GetButtonAt(GetPoint(m.LParam));

                if (button == NoButton)
                    return false;

                _pressedButton = button;
                Capture = true;
                Invalidate();

                return true;
            }

            if (m.Msg == WM_LBUTTONUP && _pressedButton != NoButton)
            {
                int pressed = _pressedButton;
                bool inside = GetButtonAt(GetPoint(m.LParam)) == pressed;
                _pressedButton = NoButton;
                Capture = false;
                Invalidate();

                if (inside && pressed == MainButton)
                    OnInnerClick();
                else if (inside && pressed == ExtraButton)
                    OnExtraClick();
                else if (inside && !ReadOnly)
                {
                    Clear();
                    Focus();
                }

                return true;
            }

            if (m.Msg == WM_SETCURSOR && _innerHot)
            {
                Cursor.Current = Cursors.Hand;

                return true;
            }

            return false;
        }

        private void UpdateInnerHot(Point point)
        {
            int hot = Enabled ? GetButtonAt(point) : NoButton;

            if (hot == _hotButton)
                return;

            _hotButton = hot;
            Invalidate();
            UpdateToolTip(_innerHot);
        }

        // Where the mouse is (the tests put it elsewhere).
        internal Func<Point> CursorPosition = () => Cursor.Position;

        // A box that was disabled or hidden got no MouseLeave, and one that is enabled or shown again no MouseEnter: whether the mouse is over the
        // button is looked at again, so that it does not look hot with the mouse elsewhere, nor cold with the mouse on it.
        internal void RefreshInnerHot()
        {
            if (IsHandleCreated && HasButtons)
                UpdateInnerHot(PointToClient(CursorPosition()));
        }

        // A disabled box gets no MouseLeave, and a window that takes the mouse away no release: nothing stays hot or pressed
        // (see also OnEnabledChanged of the box).
        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible)
                ResetInnerState();
            else
                RefreshInnerHot();
        }

        /// <inheritdoc/>
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (_pressedButton != NoButton && !Capture)
                ResetInnerState();
        }

        internal void ResetInnerState()
        {
            if (!_innerHot && _pressedButton == NoButton)
                return;

            _hotButton = NoButton;
            _pressedButton = NoButton;
            Invalidate();
            UpdateToolTip(false);
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (_innerHot || _pressedButton != NoButton)
            {
                _hotButton = NoButton;
                Invalidate();
                UpdateToolTip(false);
            }
        }

        /// <summary>Raises <see cref="InnerClick"/>; a box with a button in it (the pencil, the eye) does what the button does here.</summary>
        protected virtual void OnInnerClick()
        {
            InnerClick?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>A click on the second button.</summary>
        protected virtual void OnExtraClick()
        {
        }

        // The symbol in the font of the symbols, at the size of the screen.
        private Font GetInnerFont()
        {
            int dpi = DeviceDpi;

            if (_innerFont == null || _innerFontDpi != dpi)
            {
                if (_innerFont != null)
                    _innerFont.Dispose();

                _innerFont = new Font("Segoe UI Symbol", InnerFontSize96 * dpi / 96f, FontStyle.Regular);
                _innerFontDpi = dpi;
            }

            return _innerFont;
        }

        private void PaintInnerButton(Graphics graphics, Point offset)
        {
            if (!IsHandleCreated)
                return;

            if (_innerGlyph != null)
                PaintButton(graphics, offset, InnerBounds, _innerGlyph, _innerActive, MainButton);

            if (_extraGlyph != null)
                PaintButton(graphics, offset, ExtraBounds, _extraGlyph, _extraActive, ExtraButton);

            if (IsClearButtonVisible)
                PaintButton(graphics, offset, ClearBounds, ClearGlyph, false, ClearButton);
        }

        private void PaintButton(Graphics graphics, Point offset, Rectangle bounds, string symbol, bool active, int button)
        {
            bounds.Offset(offset);
            Color back = BackColor;
            Color fore = Enabled ? ForeColor : UIColors.GetDisabledText(back);
            bool hot = _hotButton == button;
            bool pressed = _pressedButton == button;

            // The state: a soft field behind the symbol while the mouse is over it or it is pressed.
            if (Enabled && (hot || pressed))
            {
                Rectangle field = Rectangle.Inflate(bounds, -Dpi.Scale(this, 2), -Dpi.Scale(this, 3));

                using (SolidBrush brush = new SolidBrush(UIColors.BlendToward(back, fore, pressed ? 0.22 : 0.12)))
                    graphics.FillRectangle(brush, field);
            }

            // The symbol is never colored - not by a color set either: gray at rest, and the text color (the lightest gray, white in the dark theme)
            // where it matters: while the mouse is over it, and while it is switched on (the check mark of a box that is being edited, the
            // eye of a password that is shown). (Disabled: fainter than at rest, 2:1 and a little more.)
            Color glyph = !Enabled ? UIColors.BlendToward(UIColors.GetBestTextColor(back), back, 0.65)
                : active || hot || pressed ? UIColors.EnsureContrast(fore, back, 4.5)
                : UIColors.GetMutedText(back, 0.45, 3.5);

            TextRenderer.DrawText(graphics, symbol, GetInnerFont(), bounds, glyph,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
