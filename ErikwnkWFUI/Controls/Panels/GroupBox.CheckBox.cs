using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // The check box in the title: it locks the contents of the group or frees them.
    public partial class GroupBox
    {
        private const int CheckGap96 = 6;

        // The controls this check box has locked: only they are freed again, one that was disabled before stays so.
        private readonly HashSet<Control> _locked = new HashSet<Control>();
        private bool _showCheckBox;
        private bool _checked = true;
        private bool _isTitlePressed;

        /// <summary>
        /// A check box before the title that locks the contents of the group or frees them (<see cref="Checked"/>): a click on it or on the
        /// title, Space while it has the focus, or the title's access key. A control that was disabled before stays disabled.
        /// </summary>
        [DefaultValue(false)]
        public bool ShowCheckBox
        {
            get { return _showCheckBox; }
            set
            {
                if (_showCheckBox == value)
                    return;

                _showCheckBox = value;
                SetStyle(ControlStyles.Selectable, value);
                TabStop = value;
                AccessibleRole = value ? AccessibleRole.CheckButton : AccessibleRole.Default;
                ApplyLock();
                Invalidate();
            }
        }

        /// <summary>Whether the check box in the title is checked, and with it the contents are usable (<see cref="ShowCheckBox"/>).</summary>
        [DefaultValue(true)]
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value)
                    return;

                _checked = value;
                ApplyLock();
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Raised when <see cref="Checked"/> changes.</summary>
        public event EventHandler CheckedChanged;

        private bool IsLocking
        {
            get { return _showCheckBox && !_checked; }
        }

        private void ApplyLock()
        {
            if (IsLocking)
            {
                foreach (Control control in Controls)
                    Lock(control);

                return;
            }

            foreach (Control control in _locked)
                control.Enabled = true;

            _locked.Clear();
        }

        private void Lock(Control control)
        {
            // (Enabled also says no when the group or the window is disabled; this asks the control's own setting.)
            if (TypeDescriptor.GetProperties(control)["Enabled"].ShouldSerializeValue(control))
                return;

            control.Enabled = false;
            _locked.Add(control);
        }

        /// <inheritdoc/>
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (IsLocking)
                Lock(e.Control);
        }

        /// <inheritdoc/>
        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);

            if (_locked.Remove(e.Control))
                e.Control.Enabled = true;
        }

        // The check box and the title: what a click toggles. Measured when asked for, a box that was never painted has it too.
        private Rectangle TitleArea
        {
            get
            {
                if (!_showCheckBox)
                    return Rectangle.Empty;

                int box = BoxSize;
                int inset = Helpers.Dpi.Scale(TitleInset96, DeviceDpi);
                int height = Math.Max(Font.Height, box);
                int width = box;

                if (!string.IsNullOrEmpty(Text))
                {
                    int room = Math.Max(0, Width - inset * 2 - box - Helpers.Dpi.Scale(CheckGap96, DeviceDpi));
                    int text = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, height), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                    width += Helpers.Dpi.Scale(CheckGap96, DeviceDpi) + Math.Min(room, text);
                }

                return new Rectangle(inset, 0, width, height);
            }
        }

        private void Toggle()
        {
            Checked = !Checked;
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _isTitlePressed = e.Button == MouseButtons.Left && TitleArea.Contains(e.Location);
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            bool clicked = _isTitlePressed && TitleArea.Contains(e.Location);
            _isTitlePressed = false;

            if (clicked)
                Toggle();
        }

        /// <inheritdoc/>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (_showCheckBox && e.KeyCode == Keys.Space)
                Toggle();
        }

        /// <inheritdoc/>
        protected override bool ProcessMnemonic(char charCode)
        {
            if (_showCheckBox && Enabled && Visible && IsMnemonic(charCode, Text))
            {
                Focus();
                Toggle();

                return true;
            }

            return base.ProcessMnemonic(charCode);
        }

        /// <inheritdoc/>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new CheckTitle(this);
        }

        private sealed class CheckTitle : ControlAccessibleObject
        {
            private readonly GroupBox _group;

            public CheckTitle(GroupBox group) : base(group)
            {
                _group = group;
            }

            public override AccessibleStates State
            {
                get { return _group.ShowCheckBox && _group.Checked ? base.State | AccessibleStates.Checked : base.State; }
            }
        }

        private int BoxSize
        {
            get { return _showCheckBox ? new CheckBox.Metrics(DeviceDpi).BoxSize : 0; }
        }

        private void PaintTitleCheckBox(Graphics g, Color surface, Rectangle box)
        {
            UIColorSet colors = _colorSet.Value ?? UIStyles.Colors.Sets.Gray;
            BoxLook.GetFill(colors, surface, Enabled, false, false, out Color fill, out Color mark);
            Color outline = BoxLook.GetBorderColor(colors, surface, Enabled, false, false, _checked);

            CheckGlyph.Draw(g, box, _checked ? CheckState.Checked : CheckState.Unchecked, outline, fill, mark, DeviceDpi, this.GetCorners());
        }
    }
}
