using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Native;

namespace ErikwnkWFUI.Controls
{
    public partial class ComboBox
    {
        private bool _wheelChangesSelection = true;
        private bool _autoDropDownWidth;
        private bool _showClippedTooltip;
        private ToolTip _clippedToolTip;
        private bool _clippedToolTipShown;

        /// <summary>
        /// Whether the mouse wheel over the closed box changes its entry (true by default, as in every combo box). False: the wheel goes on to the window
        /// behind the box - a page that scrolls - and a list that is open scrolls as usual; in a settings page the entries then do not change while the
        /// page is scrolled. For the box of the drop-down list style (the usual one).
        /// </summary>
        [DefaultValue(true)]
        [Category("Behavior")]
        public bool WheelChangesSelection
        {
            get { return _wheelChangesSelection; }
            set { _wheelChangesSelection = value; }
        }

        /// <summary>
        /// Whether the list is as wide as its widest entry (at least as wide as the box, at most as wide as the screen) instead of cutting the text at the
        /// width of the box. False by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool AutoDropDownWidth
        {
            get { return _autoDropDownWidth; }
            set { _autoDropDownWidth = value; }
        }

        /// <summary>
        /// Whether a tooltip with the whole text shows when the closed box cuts its text ("…") and the mouse rests on it. False by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool ShowClippedTooltip
        {
            get { return _showClippedTooltip; }
            set
            {
                _showClippedTooltip = value;

                if (!value)
                    HideClippedToolTip();
            }
        }

        // A wheel turn over the closed box goes to the window behind it instead of changing the entry.
        private bool ForwardWheel(ref Message m)
        {
            if (m.Msg != NativeMethods.WM_MOUSEWHEEL || _wheelChangesSelection || DroppedDown || Parent == null || !Parent.IsHandleCreated)
                return false;

            NativeMethods.SendMessage(Parent.Handle, m.Msg, m.WParam, m.LParam);

            return true;
        }

        // The width of the list that fits its widest entry: the text, the room at the sides and a scroll bar where the list has one.
        internal int GetFittingDropDownWidth()
        {
            int widest = 0;

            foreach (object item in Items)
            {
                string text = GetItemText(item);

                if (!string.IsNullOrEmpty(text))
                    widest = Math.Max(widest, TextRenderer.MeasureText(text, Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width);
            }

            int width = widest + Scale(TextPadding96) * 2 + Scale(4);

            if (Items.Count > MaxDropDownItems)
                width += SystemInformation.VerticalScrollBarWidth;

            int most = Screen.FromControl(this).WorkingArea.Width;

            return Math.Max(Width, Math.Min(width, most));
        }

        private void ApplyAutoDropDownWidth()
        {
            if (_autoDropDownWidth)
                DropDownWidth = GetFittingDropDownWidth();
        }

        // The width of the text area of the closed box (the same layout as its painting).
        private int GetClosedTextWidth()
        {
            return ClientRectangle.Width - Scale(ArrowWidth96) - Scale(2) * 2 - Scale(TextPadding96);
        }

        /// <summary>Whether the closed box cuts its text at the moment.</summary>
        internal bool IsTextClipped()
        {
            if (SelectedIndex < 0)
                return false;

            string text = GetItemText(SelectedItem);

            return !string.IsNullOrEmpty(text)
                && TextRenderer.MeasureText(text, Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width > GetClosedTextWidth();
        }

        /// <inheritdoc/>
        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);

            if (!_showClippedTooltip || DroppedDown || !IsTextClipped())
                return;

            if (_clippedToolTip == null)
                _clippedToolTip = new ToolTip { ShowAlways = true };

            _clippedToolTip.Show(GetItemText(SelectedItem), this, 0, Height + Scale(2), 5000);
            _clippedToolTipShown = true;
        }

        private void HideClippedToolTip()
        {
            if (_clippedToolTip != null && _clippedToolTipShown)
                _clippedToolTip.Hide(this);

            _clippedToolTipShown = false;
        }
    }
}
