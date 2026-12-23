using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // A field without a number, and the steps of ten with Shift.
    public partial class NumericUpDown
    {
        private const int HintPaint = 0x000F;
        private const int HintPrintClient = 0x0318;

        private bool _allowEmpty;
        private bool _isEmpty;
        private string _emptyText = "";
        private decimal? _reported;
        private HintPainter _hint;
        private int _wheel;

        // A seam for the tests: which keys are held.
        internal Func<Keys> HeldKeys = () => ModifierKeys;

        /// <summary>
        /// Whether the field may be left without a number, for "any" or "automatic": read and set it with <see cref="NullableValue"/>.
        /// An arrow on an empty field brings back the number it had. Off by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool AllowEmpty
        {
            get { return _allowEmpty; }
            set
            {
                _allowEmpty = value;

                if (!value && _isEmpty)
                    NullableValue = base.Value;
            }
        }

        /// <summary>A hint in an empty field that has not the focus ("any"). It is not a value. Empty by default.</summary>
        [DefaultValue("")]
        [Category("Appearance")]
        public string EmptyText
        {
            get { return _emptyText; }
            set
            {
                _emptyText = value ?? "";
                AttachHint();
                _edit?.Invalidate();
            }
        }

        /// <summary>
        /// The number, or null while the field is empty (see <see cref="AllowEmpty"/>). <see cref="System.Windows.Forms.NumericUpDown.Value"/>
        /// keeps the last number while the field is empty.
        /// </summary>
        /// <exception cref="InvalidOperationException">null while <see cref="AllowEmpty"/> is off.</exception>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal? NullableValue
        {
            get
            {
                if (!_allowEmpty)
                    return Value;

                if (UserEdit ? RemoveAffixes(Text).Length == 0 : _isEmpty)
                    return null;

                return Value;
            }

            set
            {
                if (value == null && !_allowEmpty)
                    throw new InvalidOperationException("Set AllowEmpty before the value is taken away.");

                if (value != null)
                {
                    Value = value.Value;
                }

                _isEmpty = value == null;
                UserEdit = false;

                if (_isEmpty)
                    UpdateEditText();
                else
                    ShowNumber();

                ReportValue(value);
                _edit?.Invalidate();
            }
        }

        /// <summary>Raised when <see cref="NullableValue"/> has become another one, also when the field was emptied.</summary>
        public event EventHandler NullableValueChanged;

        /// <inheritdoc/>
        protected override void OnValueChanged(EventArgs e)
        {
            _isEmpty = false;
            base.OnValueChanged(e);
            ReportValue(base.Value);
        }

        // The standard control writes the number into an empty field only when the number is another one than before: it is
        // given a text to replace.
        private void ShowNumber()
        {
            ChangingText = true;

            try
            {
                Text = "0";
            }
            finally
            {
                ChangingText = false;
            }

            UpdateEditText();
        }

        private void ReportValue(decimal? value)
        {
            if (value == _reported)
                return;

            _reported = value;
            NullableValueChanged?.Invoke(this, EventArgs.Empty);
        }

        // The field was left, or is about to be stepped, with nothing in it.
        private bool BecomesEmpty()
        {
            if (!_allowEmpty || Text.Trim().Length > 0)
            {
                _isEmpty = false;

                return false;
            }

            _isEmpty = true;
            UserEdit = false;
            ReportValue(null);
            _edit?.Invalidate();

            return true;
        }

        // An arrow on an empty field shows the number again instead of stepping from a number nobody sees.
        private bool FillsEmptyField()
        {
            if (!_allowEmpty || NullableValue != null)
                return false;

            NullableValue = base.Value;

            return true;
        }

        // Shift makes the step ten times as large. (Not with Accelerations: they set the step themselves.)
        private void Step(Action step)
        {
            decimal increment = Increment;

            if ((HeldKeys() & Keys.Modifiers) != Keys.Shift || Accelerations.Count > 0 || increment > decimal.MaxValue / 10)
            {
                step();

                return;
            }

            Increment = increment * 10;

            try
            {
                step();
            }
            finally
            {
                Increment = increment;
            }
        }

        // The standard control does nothing with the wheel or an arrow key while Shift is held.
        /// <inheritdoc/>
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((HeldKeys() & Keys.Modifiers) != Keys.Shift)
            {
                base.OnMouseWheel(e);

                return;
            }

            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;

            _wheel += e.Delta;

            for (; _wheel >= SystemInformation.MouseWheelScrollDelta; _wheel -= SystemInformation.MouseWheelScrollDelta)
                UpButton();

            for (; _wheel <= -SystemInformation.MouseWheelScrollDelta; _wheel += SystemInformation.MouseWheelScrollDelta)
                DownButton();
        }

        /// <inheritdoc/>
        protected override void OnTextBoxKeyDown(object source, KeyEventArgs e)
        {
            base.OnTextBoxKeyDown(source, e);

            if (!InterceptArrowKeys || (e.KeyData != (Keys.Shift | Keys.Up) && e.KeyData != (Keys.Shift | Keys.Down)))
                return;

            e.Handled = true;

            if (e.KeyCode == Keys.Up)
                UpButton();
            else
                DownButton();
        }

        // ---- the hint ----

        private void AttachHint()
        {
            if (_hint != null || _edit == null || _emptyText.Length == 0)
                return;

            _hint = new HintPainter(this);
            _edit.HandleCreated += (sender, e) => _hint.AssignHandle(_edit.Handle);
            _edit.HandleDestroyed += (sender, e) => _hint.ReleaseHandle();
            _edit.GotFocus += (sender, e) => _edit.Invalidate();
            _edit.LostFocus += (sender, e) => _edit.Invalidate();

            if (_edit.IsHandleCreated)
                _hint.AssignHandle(_edit.Handle);
        }

        private void PaintHint(Graphics graphics)
        {
            if (_emptyText.Length == 0 || !_allowEmpty || !_isEmpty || _edit.Focused || _edit.Text.Length > 0)
                return;

            TextFormatFlags side = TextAlign == HorizontalAlignment.Center ? TextFormatFlags.HorizontalCenter
                : TextAlign == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.Left;
            Color color = UIColors.EnsureContrast(Enabled ? UIColors.TextMuted : UIColors.DisabledGray, BackColor, Enabled ? 4.5 : 3.0);

            TextRenderer.DrawText(graphics, _emptyText, Font, _edit.ClientRectangle, color,
                side | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private sealed class HintPainter : NativeWindow
        {
            private readonly NumericUpDown _owner;

            public HintPainter(NumericUpDown owner)
            {
                _owner = owner;
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == HintPaint)
                {
                    using (Graphics graphics = Graphics.FromHwnd(Handle))
                        _owner.PaintHint(graphics);
                }
                else if (m.Msg == HintPrintClient)
                {
                    using (Graphics graphics = Graphics.FromHdc(m.WParam))
                        _owner.PaintHint(graphics);
                }
            }
        }
    }
}
