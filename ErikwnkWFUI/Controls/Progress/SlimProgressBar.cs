using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>Where the text of a <see cref="SlimProgressBar"/> is placed in relation to the bar.</summary>
    public enum SlimProgressBarTextPosition
    {
        /// <summary>Above the bar (the default).</summary>
        Above,

        /// <summary>Below the bar.</summary>
        Below,

        /// <summary>To the left of the bar.</summary>
        Left,

        /// <summary>To the right of the bar.</summary>
        Right
    }

    /// <summary>
    /// A thin, fully custom-drawn progress bar for slim status-strip-style indicators (a background task's progress as a thin
    /// strip under a status label), see <c>UIStyles.SlimProgressBars</c>; <c>UIStyles.ProgressBars</c> is the prominent, full-size one.
    /// It is a plain control, with no native progress bar underneath. Every color can be chosen on its own: the fill
    /// (<see cref="ForeColor"/>), the track (<see cref="BackColor"/>) and the text (<see cref="TextColor"/>).
    /// It offers what the standard <see cref="ProgressBar"/> does: <see cref="Minimum"/>, <see cref="Maximum"/>, <see cref="Value"/>,
    /// <see cref="Step"/>, <see cref="PerformStep"/>, <see cref="Increment"/> and the <see cref="Style"/>s Blocks, Continuous (the default)
    /// and Marquee with its <see cref="MarqueeAnimationSpeed"/>. One difference: a <see cref="Value"/> outside the range is limited to
    /// it instead of throwing, and a range may contain negative numbers (the standard control refuses a negative <see cref="Minimum"/>).
    /// Right-to-left layouts are not supported (<c>RightToLeft</c> is ignored).
    /// A <see cref="Text"/> (a message about the state) and the <see cref="ShowPercentage"/> are written next to the strip, at the
    /// <see cref="TextPosition"/>; the strip itself stays as thin as it is. A text that is too long is cut with an ellipsis or moves
    /// (<see cref="TextScroll"/>), and a tooltip shows it whole (<see cref="ShowFullTextToolTip"/>).
    /// </summary>
    // In files by task: this one (the range, the value, the styles, the clock, the painting of the strip), SlimProgressBar.Colors.cs
    // (track, fill and text colors), SlimProgressBar.Text.cs (the text and the percentage next to the strip: settings, layout, painting)
    // and SlimProgressBar.Accessibility.cs (what a screen reader is told).
    public partial class SlimProgressBar : Control
    {
        private const int DefaultHeight = 4;

        // The strip keeps this height when there is a text next to it; the rest of the control is the text.
        private int StripHeight => Dpi.Scale(this, DefaultHeight);
        private const int TextGap = 2;
        private const int SideGap = 8;
        private const int MinimumSideStripWidth = 40;

        // The track follows the panel the bar lies on (see BackColor), the fill the factory's color (see ForeColor) until one is set.
        private readonly ThemeColor _trackColor;
        private readonly ThemeColor _fillColor;
        private Color _textColor = Color.Empty;

        private readonly MarqueeAnimator _marquee;
        private readonly ProgressTextScroller _textScroller;
        private readonly FullTextToolTip _fullTextToolTip;

        private int _minimum;
        private int _maximum = 100;
        private int _value;
        private int _step = 10;
        private int _marqueeAnimationSpeed = 100;
        private bool _useStatusGradient;
        private bool _showPercentage;
        private readonly ValueGlide _glide;
        private bool _animated;
        private ProgressFillState _state;
        private HorizontalAlignment _textAlign = HorizontalAlignment.Left;
        private HorizontalAlignment _percentageAlign = HorizontalAlignment.Right;
        private SlimProgressBarTextPosition _textPosition = SlimProgressBarTextPosition.Above;
        private ProgressBarStyle _style = ProgressBarStyle.Continuous;

        /// <summary>Whether the Tab key stops on the bar. By default not: a bar only shows something and cannot be used.</summary>
        [System.ComponentModel.DefaultValue(false)]
        public new bool TabStop
        {
            get { return base.TabStop; }
            set { base.TabStop = value; }
        }

        /// <summary>Makes a bar 4 pixels high in the default range 0 to 100, at 0, with the colors of the theme; the factories (<c>UIStyles.SlimProgressBars</c>) make the usual ones.</summary>        public SlimProgressBar()
        public SlimProgressBar()
        {
            SetStyle(ControlStyleSets.OwnerDrawn, true);

            // A bar only shows something: the Tab key does not stop on it.
            TabStop = false;

            Height = StripHeight;

            _trackColor = new ThemeColor(() => UIColors.GetLineColor(GetSurface()));
            _fillColor = new ThemeColor(() => base.ForeColor);
            _glide = new ValueGlide(this);
            _textScroller = new ProgressTextScroller(this);
            UIStrings.LanguageChanged += OnLanguageChanged;
            _fullTextToolTip = new FullTextToolTip(this);
            _marquee = new MarqueeAnimator(this, () => _style == ProgressBarStyle.Marquee, () => _marqueeAnimationSpeed);

            // The disabled gray and the status colors are read while painting.
            ThemeWatcher.Attach(this, Invalidate);
        }

        /// <summary>The lower end of the range (0 by default); it may be negative. A <see cref="Value"/> below it is raised to it.</summary>
        [DefaultValue(0)]
        public int Minimum
        {
            get { return _minimum; }
            set
            {
                _minimum = value;
                ClampValue();
                Invalidate();
            }
        }

        /// <summary>The upper end of the range (100 by default). A <see cref="Value"/> above it is lowered to it.</summary>
        [DefaultValue(100)]
        public int Maximum
        {
            get { return _maximum; }
            set
            {
                _maximum = value;
                ClampValue();
                Invalidate();
            }
        }

        /// <summary>The current value. One outside the range is limited to it instead of throwing (the standard control throws).</summary>
        [DefaultValue(0)]
        public int Value
        {
            get { return _value; }
            set
            {
                int clamped = Clamp(value, _minimum, _maximum);

                if (clamped == _value)
                    return;

                _value = clamped;
                Invalidate();
            }
        }

        /// <summary>How much <see cref="PerformStep"/> adds to <see cref="Value"/> (10 by default, as in the standard control).</summary>
        [DefaultValue(10)]
        public int Step
        {
            get { return _step; }
            set { _step = value; }
        }

        /// <summary>
        /// Adds <see cref="Step"/> to <see cref="Value"/>, limited to <see cref="Minimum"/> and <see cref="Maximum"/>. Like the
        /// standard control, it throws while the <see cref="Style"/> is Marquee (there is no value then).
        /// </summary>
        public void PerformStep()
        {
            Increment(_step);
        }

        /// <summary>
        /// Adds <paramref name="value"/> (it can be negative) to <see cref="Value"/>, limited to <see cref="Minimum"/> and
        /// <see cref="Maximum"/>. Like the standard control, it throws while the <see cref="Style"/> is Marquee.
        /// </summary>
        public void Increment(int value)
        {
            if (_style == ProgressBarStyle.Marquee)
                throw new InvalidOperationException("The value of a progress bar in the Marquee style cannot be changed by steps.");

            // (In a long: a step of int.MaxValue must reach the maximum, not wrap around to a negative number.)
            Value = (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, (long)_value + value));
        }

        /// <summary>
        /// How the fill looks: <see cref="ProgressBarStyle.Continuous"/> (the default), <see cref="ProgressBarStyle.Blocks"/>, or
        /// <see cref="ProgressBarStyle.Marquee"/> - a block that runs through the bar again and again, for an action whose duration
        /// is not known (<see cref="Value"/> does not matter then).
        /// </summary>
        [DefaultValue(ProgressBarStyle.Continuous)]
        public ProgressBarStyle Style
        {
            get { return _style; }
            set
            {
                if (value == _style)
                    return;

                _style = value;
                _marquee.Update();
                Relayout();
            }
        }

        /// <summary>The time in milliseconds between two steps of the marquee (100 by default); 0 stops it.</summary>
        [DefaultValue(100)]
        public int MarqueeAnimationSpeed
        {
            get { return _marqueeAnimationSpeed; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value));

                _marqueeAnimationSpeed = value;
            }
        }

        /// <summary>
        /// When true, the fill color follows <see cref="Value"/> instead of
        /// <see cref="Control.ForeColor"/> - red at <see cref="Minimum"/>,
        /// yellow at the midpoint, green at <see cref="Maximum"/>, blending
        /// smoothly between them. For a "status/health" bar where the color
        /// itself communicates good/bad, not just the fill amount.
        /// </summary>
        [DefaultValue(false)]
        public bool UseStatusGradient
        {
            get { return _useStatusGradient; }
            set
            {
                if (value == _useStatusGradient)
                    return;

                _useStatusGradient = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Whether the fill glides to a greater <c>Value</c> in a fifth of a second instead of jumping there (off by default). A smaller
        /// value is shown at once, as is every value while Windows has the animations switched off. A percentage that is written
        /// says the real value from the first moment.
        /// </summary>
        [DefaultValue(false)]
        public bool Animated
        {
            get { return _animated; }
            set
            {
                if (value == _animated)
                    return;

                _animated = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Says that the task went wrong (red) or waits (yellow), whatever color the fill has; back to
        /// <see cref="ProgressFillState.Normal"/> (the default) it is as before. A disabled one stays gray.
        /// </summary>
        [DefaultValue(ProgressFillState.Normal)]
        public ProgressFillState State
        {
            get { return _state; }
            set
            {
                if (value == _state)
                    return;

                _state = value;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            // (A bar that is disabled gets no MouseLeave, and one that is enabled no MouseEnter: the mouse is looked at.)
            _textScroller.RefreshHovered();
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnParentBackColorChanged(EventArgs e)
        {
            base.OnParentBackColorChanged(e);
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _marquee.Update();
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            // (A bar that is hidden gets no MouseLeave either.)
            _textScroller.RefreshHovered();
            _marquee.Update();

            if (!Visible)
                _glide.Reset();
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            Rectangle strip;
            Rectangle textArea;
            GetLayout(out strip, out textArea);

            // With a text the strip does not fill the control: the rest is the surface the control lies on.
            if (HasText)
            {
                using (SolidBrush surfaceBrush = new SolidBrush(GetSurface()))
                    g.FillRectangle(surfaceBrush, ClientRectangle);
            }

            Color track = BackColor;

            using (SolidBrush trackBrush = new SolidBrush(track))
                g.FillRectangle(trackBrush, strip);

            Color fillColor = GetFillColor(track);

            ProgressBarPainting.PaintFill(
                g,
                strip,
                _style,
                _glide.Show(ProgressBarPainting.GetFraction(_minimum, _maximum, _value), _animated && _style != ProgressBarStyle.Marquee),
                fillColor,
                _marquee.Offset);

            bool cut = false;

            if (HasText)
                cut = PaintText(g, textArea);
            else
                _textScroller.Configure(0, 0, Font);

            _fullTextToolTip.Update(Text, cut);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UIStrings.LanguageChanged -= OnLanguageChanged;
                _glide.Dispose();
                _marquee.Dispose();
                _textScroller.Dispose();
                _fullTextToolTip.Dispose();
            }

            base.Dispose(disposing);
        }

        private void ClampValue()
        {
            _value = Clamp(_value, _minimum, _maximum);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (max < min)
                max = min;

            return Math.Max(min, Math.Min(max, value));
        }
    }
}

