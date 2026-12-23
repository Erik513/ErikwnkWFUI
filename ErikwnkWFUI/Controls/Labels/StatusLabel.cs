using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A colored dot and a text that show in which state something is, made by <c>UIStyles.Labels.CreateStatus</c>. The program says which
    /// states there are (<see cref="Add"/>: a value of its own, such as one of an enum or a text, with the text and the color to show) and
    /// then only sets <see cref="State"/>. A state without a color, and the label without a state, has a gray dot.
    /// </summary>
    /// <remarks>
    /// <see cref="State"/> and <see cref="Set"/> may be used from any thread: a status usually changes where work is done. A text that is
    /// too long ends in an ellipsis, and the whole of it shows in a tooltip.
    /// </remarks>
    public sealed class StatusLabel : Control
    {
        // Pixels at 96 DPI: the dot, the room before it and between it and the text.
        private const int DotSize = 8;
        private const int DotLeft = 3;
        private const int DotGap = 6;

        private const double TextContrast = 4.5;
        private const double DotContrast = 3.0;

        private const TextFormatFlags TextFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

        private readonly Dictionary<object, Entry> _states = new Dictionary<object, Entry>();
        private readonly object _lock = new object();
        private readonly string _textWithoutState;
        private readonly FullTextToolTip _fullTextToolTip;

        private object _state;

        // A text given with Set for the state as it is now; null for the one of the state.
        private string _ownText;

        // What the last StateChanged was raised for.
        private object _toldState;

        internal StatusLabel(string text)
        {
            _textWithoutState = text ?? "";
            _fullTextToolTip = new FullTextToolTip(this);

            SetStyle(
                ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor,
                true);
            SetStyle(ControlStyles.Selectable, false);

            BackColor = Color.Transparent;
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
            Size = new Size(Dpi.Scale(this, 100), Dpi.Scale(this, 23));
            Text = _textWithoutState;

            ThemeWatcher.Attach(this, Invalidate);
        }

        /// <summary>Raised when <see cref="State"/> has become another one, on the thread of the label.</summary>
        public event EventHandler StateChanged;

        /// <summary>
        /// The state that is shown; null for none (the text the label was made with, and a gray dot). Only a state that was made known with
        /// <see cref="Add"/> can be set. May be set from any thread.
        /// </summary>
        /// <exception cref="ArgumentException">The state is not known.</exception>
        public object State
        {
            get
            {
                lock (_lock)
                    return _state;
            }

            set { Show(value, null); }
        }

        /// <summary>
        /// Makes a state known: the text and the color the label shows while <see cref="State"/> is it. Adding a state again replaces it,
        /// for another language for example.
        /// </summary>
        /// <param name="state">A value of your own, for example of an enum, or a text such as "online".</param>
        /// <param name="text">The text shown in this state.</param>
        /// <param name="colors">The color of the dot: one of <c>UIStyles.Colors.Sets</c> or any <see cref="Color"/>; gray without one.</param>
        public void Add(object state, string text, UIColorSet colors = null)
        {
            if (state == null)
                throw new ArgumentNullException(nameof(state));

            lock (_lock)
                _states[state] = new Entry(text ?? "", colors);

            this.BeginInvokeIfRequired(ShowState);
        }

        /// <summary>Sets <see cref="State"/> and shows another text than the one of the state, until the state is set again. May be used from any thread.</summary>
        /// <param name="state">A state that was made known with <see cref="Add"/>.</param>
        /// <param name="text">The text to show.</param>
        public void Set(object state, string text)
        {
            Show(state, text);
        }

        private void Show(object state, string ownText)
        {
            lock (_lock)
            {
                if (state != null && !_states.ContainsKey(state))
                    throw new ArgumentException("This state was not added: " + state, nameof(state));

                _state = state;
                _ownText = ownText;
            }

            this.BeginInvokeIfRequired(ShowState);
        }

        private void ShowState()
        {
            object state;
            string text;

            lock (_lock)
            {
                state = _state;
                text = _ownText ?? (state == null ? _textWithoutState : _states[state].Text);
            }

            Text = text;
            Invalidate();

            if (!Equals(state, _toldState))
            {
                _toldState = state;
                StateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        // ---- the colors ----

        internal Color GetDotColor()
        {
            UIColorSet colors = null;

            lock (_lock)
            {
                if (_state != null)
                    colors = _states[_state].Colors;
            }

            if (!Enabled)
                return UIColors.EnsureContrast(UIColors.DisabledGray, GetBack(), DotContrast);

            return UIColors.EnsureContrast(colors == null ? UIColors.TextMuted : colors.Hover, GetBack(), DotContrast);
        }

        private Color GetTextColor()
        {
            return Enabled
                ? UIColors.EnsureContrast(UIColors.TextSecondary, GetBack(), TextContrast)
                : UIColors.EnsureContrast(UIColors.DisabledGray, GetBack(), DotContrast);
        }

        private Color GetBack()
        {
            for (Control control = this; control != null; control = control.Parent)
            {
                if (control.BackColor.A > 0)
                    return control.BackColor;
            }

            return UIColors.BackgroundMedium;
        }

        // ---- size and painting ----

        private int TextLeft
        {
            get { return Padding.Left + Dpi.Scale(this, DotLeft + DotSize + DotGap); }
        }

        /// <inheritdoc/>
        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFlags & ~TextFormatFlags.EndEllipsis);

            return new Size(
                TextLeft + text.Width + Dpi.Scale(this, DotLeft) + Padding.Right,
                Math.Max(text.Height, Dpi.Scale(this, DotSize)) + Padding.Vertical);
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            int dot = Dpi.Scale(this, DotSize);
            var place = new Rectangle(Padding.Left + Dpi.Scale(this, DotLeft), Padding.Top + (ClientSize.Height - Padding.Vertical - dot) / 2, dot, dot);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var brush = new SolidBrush(GetDotColor()))
                e.Graphics.FillEllipse(brush, place);

            var area = new Rectangle(TextLeft, Padding.Top, Math.Max(0, ClientSize.Width - TextLeft - Padding.Right), ClientSize.Height - Padding.Vertical);
            TextRenderer.DrawText(e.Graphics, Text, Font, area, GetTextColor(), TextFlags);
        }

        // As big as the text where AutoSize is on; else the tooltip has the whole of a text that does not fit.
        private void Fit()
        {
            if (_fullTextToolTip == null)
                return;

            if (AutoSize)
                Size = GetPreferredSize(Size.Empty);

            _fullTextToolTip.Update(Text, !AutoSize && GetPreferredSize(Size.Empty).Width - Dpi.Scale(this, DotLeft) > ClientSize.Width);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Fit();
        }

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Fit();
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Fit();
        }

        /// <inheritdoc/>
        protected override void OnAutoSizeChanged(EventArgs e)
        {
            base.OnAutoSizeChanged(e);
            Fit();
        }

        /// <inheritdoc/>
        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            Fit();
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override AccessibleObject CreateAccessibilityInstance()
        {
            return new StatusAccessibleObject(this);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _fullTextToolTip.Dispose();

            base.Dispose(disposing);
        }

        private sealed class StatusAccessibleObject : ControlAccessibleObject
        {
            private readonly StatusLabel _owner;

            public StatusAccessibleObject(StatusLabel owner) : base(owner)
            {
                _owner = owner;
            }

            public override string Name
            {
                get { return _owner.AccessibleName ?? _owner.Text; }
            }
        }

        private sealed class Entry
        {
            public Entry(string text, UIColorSet colors)
            {
                Text = text;
                Colors = colors;
            }

            public string Text { get; }

            public UIColorSet Colors { get; }
        }
    }
}
