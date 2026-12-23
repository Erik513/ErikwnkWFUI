using System;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // A label that is a link (UIStyles.Labels.CreateLink): clicked with the mouse, or reached with Tab and
    // followed with Enter or Space.
    public sealed partial class ScrollingLabel
    {
        private Action _linkAction;

        internal bool IsLink
        {
            get { return _linkAction != null; }
        }

        private bool IsLinkUnderlined
        {
            get { return IsLink && (_hovered || (Focused && ShowFocusCues)); }
        }

        internal void MakeLink(Action action)
        {
            _linkAction = action;
            SetStyle(ControlStyles.Selectable | ControlStyles.StandardClick, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.Link;
        }

        /// <inheritdoc/>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (e.Button == MouseButtons.Left)
                _linkAction?.Invoke();
        }

        /// <inheritdoc/>
        protected override bool IsInputKey(Keys keyData)
        {
            // Enter follows the link, not the default button of the window.
            return (IsLink && keyData == Keys.Enter) || base.IsInputKey(keyData);
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (IsLink && !e.Handled && e.Modifiers == Keys.None && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _linkAction();
            }
        }

        /// <inheritdoc/>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            if (IsLink)
                Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            if (IsLink)
                Invalidate();
        }
    }
}
