using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A ready-made position control for players: a <see cref="TrackBar"/> that runs over the length of a track, with the time written beside
    /// it ("0:00 / 3:07"). <see cref="Duration"/> is the length (zero while it is not known: the bar is disabled and the time reads
    /// "-:- / -:-"), <see cref="Position"/> where the player is. A position set from code moves the bar (not while the user drags it, so a timer can
    /// feed it all the time) and raises nothing; <see cref="PositionChanged"/> comes only when the user seeks (drag, click on the bar, the arrow keys
    /// by <see cref="SeekStep"/>, Page Up and Down by three steps, the mouse wheel). While the user drags, a popup above the thumb shows
    /// the time that a release would seek to. Make one with <c>UIStyles.SeekBars</c>. It makes no sound itself: a player that implements
    /// <see cref="IAudioPosition"/> (of ErikwnkCore) is coupled with <see cref="Target"/> - the control seeks it, and follows it when it moves
    /// by itself. <see cref="Slider"/> is reachable for what is not offered here; right-to-left layouts are not supported.
    /// </summary>
    public class SeekBar : Panel
    {
        private const int Width96 = 300;
        private const int Height96 = 24;
        private const int Gap96 = 6;

        private readonly TrackBar _slider;
        private readonly Label _time;
        private TimeSpan _position;
        private TimeSpan _duration;
        private TimeSpan _seekStep = TimeSpan.FromSeconds(10);
        private bool _showTime = true;
        private IAudioPosition _target;
        private bool _pushing;

        /// <summary>Makes a bar 300 x 24 pixels at 0:00 of an unknown length; <c>UIStyles.SeekBars</c> makes the usual ones.</summary>
        public SeekBar()
        {
            BackColor = Color.Transparent;
            Size = new Size(Dpi.Scale(this, Width96), Dpi.Scale(this, Height96));

            _slider = new TrackBar { Maximum = 1.0, ShowValuePopup = true, Enabled = false, FormatValue = value => UIStyles.FormatTime(TimeSpan.FromSeconds(value)) };
            _slider.ValueChanged += OnSliderChanged;
            Controls.Add(_slider);

            _time = UIStyles.Labels.CreateStandard();
            _time.AutoSize = false;
            _time.TextAlign = ContentAlignment.MiddleRight;
            _time.TabStop = false;
            Controls.Add(_time);

            UpdateParts();
        }

        /// <summary>Raised when the user seeks (drag, click on the bar, keys, wheel), once for each other position; not when code sets <see cref="Position"/>.</summary>
        public event EventHandler PositionChanged;

        /// <summary>The length of the track; zero (the default) while it is not known. Setting it keeps the position inside.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeSpan Duration
        {
            get { return _duration; }
            set
            {
                TimeSpan duration = value < TimeSpan.Zero ? TimeSpan.Zero : value;

                if (duration == _duration)
                    return;

                _duration = duration;

                if (_duration > TimeSpan.Zero && _position > _duration)
                    _position = _duration;

                UpdateParts();
                PerformLayout();
            }
        }

        /// <summary>
        /// Where the player is. Limited to 0 and <see cref="Duration"/>; setting it moves the bar and the time without raising
        /// <see cref="PositionChanged"/>, and is ignored while the user drags the bar.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeSpan Position
        {
            get { return _position; }
            set
            {
                if (_slider.IsDragging)
                    return;

                TimeSpan position = Limit(value);

                if (position == _position)
                    return;

                _position = position;
                UpdateParts();
            }
        }

        /// <summary>True while the user drags the bar; code that feeds <see cref="Position"/> from a timer can pause meanwhile (setting it is ignored anyway).</summary>
        [Browsable(false)]
        public bool IsDragging
        {
            get { return _slider.IsDragging; }
        }

        /// <summary>How far the arrow keys seek (10 seconds by default); Page Up and Down seek three times as far.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeSpan SeekStep
        {
            get { return _seekStep; }
            set
            {
                if (value <= TimeSpan.Zero)
                    return;

                _seekStep = value;
                UpdateParts();
            }
        }

        /// <summary>Whether the time ("0:00 / 3:07") is written beside the bar. On by default.</summary>
        [DefaultValue(true)]
        public bool ShowTime
        {
            get { return _showTime; }
            set
            {
                if (value == _showTime)
                    return;

                _showTime = value;
                _time.Visible = value;
                PerformLayout();
            }
        }

        /// <summary>The colors of the bar and its popup (a color set, or simply a color). Null (the default) is gray; <c>UIStyles.SeekBars.CreatePrimary</c> follows the accent.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UIColorSet Colors
        {
            get { return _slider.Colors; }
            set { _slider.Colors = value; }
        }

        internal void FollowColors(Func<UIColorSet> source)
        {
            _slider.FollowColors(source);
        }

        /// <summary>The bar, for what the control does not offer by itself (the colors of the popup ...). Do not change its range or value.</summary>
        [Browsable(false)]
        public TrackBar Slider
        {
            get { return _slider; }
        }

        /// <summary>The label with the time.</summary>
        [Browsable(false)]
        public Label TimeLabel
        {
            get { return _time; }
        }

        /// <summary>
        /// The player this control is coupled to; null (the default) is none. On assigning, the control takes over its length and position; from then
        /// on every seek by the user is passed on to it and the control follows <see cref="IAudioPosition.PositionChanged"/> of the player (also when
        /// it is raised on another thread). The control lets go of it when it is disposed.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IAudioPosition Target
        {
            get { return _target; }
            set
            {
                if (ReferenceEquals(value, _target))
                    return;

                if (_target != null)
                    _target.PositionChanged -= OnTargetChanged;

                _target = IsDisposed ? null : value;

                if (_target == null)
                    return;

                _target.PositionChanged += OnTargetChanged;
                SyncFromTarget();
            }
        }

        private TimeSpan Limit(TimeSpan value)
        {
            if (value < TimeSpan.Zero)
                return TimeSpan.Zero;

            return _duration > TimeSpan.Zero && value > _duration ? _duration : value;
        }

        private void OnSliderChanged(object sender, EventArgs e)
        {
            _position = Limit(TimeSpan.FromSeconds(_slider.Value));
            UpdateTime();

            if (_target != null)
            {
                _pushing = true;

                try
                {
                    _target.Position = _position;
                }
                finally
                {
                    _pushing = false;
                }
            }

            PositionChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnTargetChanged(object sender, EventArgs e)
        {
            if (_pushing || IsDisposed)
                return;

            if (IsHandleCreated && InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(SyncFromTarget));
                }
                catch (InvalidOperationException)
                {
                    // the window has gone since: nothing is shown any more
                }

                return;
            }

            SyncFromTarget();
        }

        private void SyncFromTarget()
        {
            IAudioPosition target = _target;

            if (target == null || IsDisposed)
                return;

            Duration = target.Duration;
            Position = target.Position;
        }

        // The bar, the steps of the keys and the time show what the state is.
        private void UpdateParts()
        {
            bool known = _duration > TimeSpan.Zero;
            double seconds = known ? _duration.TotalSeconds : 1.0;

            _slider.Maximum = seconds;
            _slider.SmallChange = Math.Min(_seekStep.TotalSeconds, seconds);
            _slider.LargeChange = Math.Min(_seekStep.TotalSeconds * 3, seconds);
            _slider.Value = known ? _position.TotalSeconds : 0;
            _slider.Enabled = known;
            UpdateTime();
        }

        private void UpdateTime()
        {
            _time.Text = _duration > TimeSpan.Zero
                ? UIStyles.FormatTime(_position) + " / " + UIStyles.FormatTime(_duration)
                : "-:- / -:-";
        }

        /// <inheritdoc/>
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            if (_slider == null || _time == null)
                return;

            int height = Math.Max(1, ClientSize.Height);
            int gap = Dpi.Scale(this, Gap96);
            int timeWidth = 0;

            if (_showTime)
            {
                // The room for the widest text it can have: the length written twice (and the text of an unknown one).
                string widest = UIStyles.FormatTime(_duration) + " / " + UIStyles.FormatTime(_duration);
                Size unlimited = new Size(short.MaxValue, short.MaxValue);
                // (With the padding of the text renderer: the label measures with it, and cut the last digit off where the room was measured without.)
                TextFormatFlags flags = TextFormatFlags.SingleLine;
                timeWidth = Math.Max(TextRenderer.MeasureText("-:- / -:-", _time.Font, unlimited, flags).Width, TextRenderer.MeasureText(widest, _time.Font, unlimited, flags).Width) + gap;
                timeWidth = Math.Min(timeWidth, Math.Max(1, ClientSize.Width / 2));
                _time.SetBounds(ClientSize.Width - timeWidth, 0, timeWidth, height);
            }

            int sliderHeight = Math.Min(height, Dpi.Scale(this, 20));
            _slider.SetBounds(0, (height - sliderHeight) / 2, Math.Max(1, ClientSize.Width - timeWidth), sliderHeight);
        }

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            PerformLayout();
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing && _target != null)
            {
                _target.PositionChanged -= OnTargetChanged;
                _target = null;
            }

            base.Dispose(disposing);
        }
    }
}
