using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // The compact form: "-" at the left, the number, "+" at the right. The two buttons of the standard control are hidden and the
    // two fields are painted and clicked on the control itself; what they do is what the arrows do.
    public partial class NumericUpDown
    {
        private const int RepeatAfter = 400;
        private const int RepeatEvery = 75;

        private bool _buttonsAtSides;
        private Timer _repeat;
        private bool _placing;

        /// <summary>Whether the field has a "-" at its left and a "+" at its right instead of the two arrows at one side. Off by default.</summary>
        [DefaultValue(false)]
        [Category("Appearance")]
        public bool ButtonsAtSides
        {
            get { return _buttonsAtSides; }
            set
            {
                if (value == _buttonsAtSides || _buttons == null || _edit == null)
                    return;

                _buttonsAtSides = value;
                _hotField = _pressedField = -1;
                _buttons.Visible = !value;

                if (value)
                {
                    CenterNumber();
                }
                else
                {
                    // The standard control places its parts again when the side of the arrows is set.
                    LeftRightAlignment side = UpDownAlign;
                    UpDownAlign = side == LeftRightAlignment.Left ? LeftRightAlignment.Right : LeftRightAlignment.Left;
                    UpDownAlign = side;
                }

                Invalidate();
            }
        }

        // The "+" (field 0, as the upper arrow) at the right, the "-" (field 1) at the left, both square.
        internal Rectangle GetSideField(int field)
        {
            int gap = Math.Max(1, Px(1));
            int side = Math.Max(0, ClientSize.Height - 2 * gap);

            return new Rectangle(field == 0 ? ClientSize.Width - gap - side : gap, gap, side, side);
        }

        private int GetSideFieldAt(Point location)
        {
            return GetSideField(0).Contains(location) ? 0 : GetSideField(1).Contains(location) ? 1 : -1;
        }

        // The text field between the two.
        private void PlaceBetweenSides()
        {
            if (!_buttonsAtSides)
                return;

            int left = GetSideField(1).Right + Math.Max(1, Px(1));
            int width = Math.Max(0, ClientSize.Width - 2 * left);

            if (_edit.Left == left && _edit.Width == width)
                return;

            // (A part that moves makes the standard control lay out again, which would put it back.)
            SuspendLayout();
            _placing = true;

            try
            {
                _edit.SetBounds(left, _edit.Top, width, _edit.Height);
            }
            finally
            {
                ResumeLayout(false);
                _placing = false;
            }
        }

        // The standard control also places its parts again whenever its text field changes its size. Between the sides that would
        // go on for ever (it widens the field, this narrows it): the field is only put back between them.
        /// <inheritdoc/>
        protected override void OnTextBoxResize(object source, EventArgs e)
        {
            if (!_buttonsAtSides)
                base.OnTextBoxResize(source, e);
            else if (!_placing)
                PlaceBetweenSides();

            ShapeTextField();
        }

        // The standard control places its parts when it is laid out and when its font changes; the text field is placed again after it.
        /// <inheritdoc/>
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            CenterNumber();
            PlaceBetweenSides();
            ShapeTextField();
        }

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            UndoCentering();
            base.OnFontChanged(e);
            CenterNumber();
            PlaceBetweenSides();
        }

        private void PaintSides(Graphics graphics)
        {
            if (!_buttonsAtSides)
                return;

            UIColorSet colors = Colors ?? GetNeutralSet();

            Rectangle minus = GetSideField(1);
            Rectangle plus = GetSideField(0);

            DrawSign(graphics, minus, PaintFieldBack(graphics, minus, colors, 1), false);
            DrawSign(graphics, plus, PaintFieldBack(graphics, plus, colors, 0), true);
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            int field = _buttonsAtSides && Enabled && e.Button == MouseButtons.Left ? GetSideFieldAt(e.Location) : -1;

            if (field < 0)
                return;

            Select();
            _hotField = _pressedField = field;
            StepField(field);

            // (A handler of the value may have disabled the control.)
            if (_pressedField != field)
                return;

            if (_repeat == null)
            {
                _repeat = new Timer();
                _repeat.Tick += OnRepeat;
            }

            _repeat.Interval = RepeatAfter;
            _repeat.Start();
            Invalidate();
        }

        private void StepField(int field)
        {
            if (field == 0)
                UpButton();
            else
                DownButton();
        }

        // Held, it goes on while the mouse stays on the field.
        private void OnRepeat(object sender, EventArgs e)
        {
            _repeat.Interval = RepeatEvery;

            if (_pressedField < 0 || !Enabled)
                StopRepeat();
            else if (_hotField == _pressedField)
                StepField(_pressedField);
        }

        private void StopRepeat()
        {
            _repeat?.Stop();

            if (!_buttonsAtSides || _pressedField == -1)
                return;

            _pressedField = -1;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            StopRepeat();
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // (The standard control passes on the moves over its text field with its own coordinates.)
            if (_buttonsAtSides && Enabled)
                SetHotField(GetSideFieldAt(e.Location));
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (_buttonsAtSides)
                SetHotField(-1);
        }
    }
}
