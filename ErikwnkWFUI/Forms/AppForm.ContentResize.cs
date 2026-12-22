using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        private readonly List<Control> _hiddenContent = new List<Control>();
        private bool _dragging;
        private Control _focusBeforeHiding;
        private AutoValidate _validationBeforeHiding;

        /// <summary>
        /// True hides what is in the <see cref="ContentPanel"/> while the user drags an edge of the window, and shows it again when the mouse is
        /// let go: the controls are laid out once instead of at every step, so a window full of them follows the mouse smoothly. The title bar and
        /// the version strip stay; moving the window hides nothing. The controls get their <c>VisibleChanged</c> (and the focused one
        /// <c>Leave</c> / <c>Enter</c>) as for any hiding; nothing is validated by it. False by default.
        /// </summary>
        [DefaultValue(false)]
        public bool HideContentWhileResizing { get; set; }

        /// <inheritdoc/>
        protected override void OnResizeBegin(EventArgs e)
        {
            // (Moving the window begins the same way: the content is only hidden when the size changes.)
            _dragging = true;
            base.OnResizeBegin(e);
        }

        /// <inheritdoc/>
        protected override void OnResizeEnd(EventArgs e)
        {
            _dragging = false;
            ShowHiddenContent();
            base.OnResizeEnd(e);
        }

        // Called for every new size, before anything is laid out for it.
        private void HideContentForResize()
        {
            if (!HideContentWhileResizing || !_dragging || _hiddenContent.Count > 0 || _contentPanel == null)
                return;

            _focusBeforeHiding = _contentPanel.ContainsFocus ? ActiveControl : null;
            _validationBeforeHiding = AutoValidate;
            AutoValidate = AutoValidate.Disable;

            foreach (Control child in _contentPanel.Controls)
            {
                // (Visible is the control's own setting here: the window and the panel are shown.)
                if (child.Visible)
                    _hiddenContent.Add(child);
            }

            foreach (Control child in _hiddenContent)
                child.Visible = false;
        }

        private void ShowHiddenContent()
        {
            if (_hiddenContent.Count == 0)
                return;

            _contentPanel.SuspendLayout();

            foreach (Control child in _hiddenContent)
            {
                if (!child.IsDisposed)
                    child.Visible = true;
            }

            _hiddenContent.Clear();
            _contentPanel.ResumeLayout(true);

            if (_focusBeforeHiding != null && !_focusBeforeHiding.IsDisposed && _focusBeforeHiding.CanFocus)
                ActiveControl = _focusBeforeHiding;

            _focusBeforeHiding = null;
            AutoValidate = _validationBeforeHiding;
        }
    }
}
