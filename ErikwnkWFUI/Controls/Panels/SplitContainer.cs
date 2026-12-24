using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// The standard <see cref="System.Windows.Forms.SplitContainer"/> with a divider of the library: a thin line with a grip, in the color of
    /// the set while the mouse is on it, that moves with the mouse while it is dragged. With <see cref="RememberKey"/> its place is kept
    /// from one start of the program to the next. Made by <c>UIStyles.SplitContainers</c>.
    /// </summary>
    public class SplitContainer : System.Windows.Forms.SplitContainer
    {
        private const string Extension = ".split.txt";
        private const int Width96 = 7;

        private Func<UIColorSet> _colors;
        private string _rememberKey;
        private bool _hot;
        private bool _dragging;
        private int _grabbed;

        /// <summary>Makes a divided view in the neutral look; <c>UIStyles.SplitContainers</c> makes the usual ones.</summary>
        public SplitContainer()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SplitterWidth = Dpi.Scale(this, Width96);
            ThemeWatcher.Attach(this, Invalidate);
        }

        /// <summary>
        /// A name under which the place of the divider is kept (one per view). It is put back when the view is shown, and written when the
        /// user has moved it. With <see cref="System.Windows.Forms.SplitContainer.FixedPanel"/> the size of that part is kept, else the share
        /// of each. Null (the default) keeps nothing.
        /// </summary>
        [DefaultValue(null)]
        [Category("Behavior")]
        public string RememberKey
        {
            get { return _rememberKey; }
            set
            {
                _rememberKey = value;

                if (IsHandleCreated)
                    RestorePlace();
            }
        }

        internal void FollowColors(Func<UIColorSet> colors)
        {
            _colors = colors;
            Invalidate();
        }

        private bool SideBySide
        {
            get { return Orientation == Orientation.Vertical; }
        }

        private int Extent
        {
            get { return SideBySide ? Width : Height; }
        }

        // ---- dragging ----

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || IsSplitterFixed || !SplitterRectangle.Contains(e.Location))
            {
                base.OnMouseDown(e);

                return;
            }

            _dragging = true;
            _grabbed = (SideBySide ? e.X : e.Y) - SplitterDistance;

            // (Fixed while the standard control sees the press: it would drag a shadow of the divider and move it only on release.)
            IsSplitterFixed = true;
            base.OnMouseDown(e);
            Capture = true;
            Cursor = SideBySide ? Cursors.VSplit : Cursors.HSplit;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_dragging)
            {
                MoveDivider((SideBySide ? e.X : e.Y) - _grabbed);

                return;
            }

            SetHot(!IsSplitterFixed && SplitterRectangle.Contains(e.Location));
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            EndDrag();
            base.OnMouseUp(e);
        }

        /// <inheritdoc/>
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (!Capture)
                EndDrag();
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHot(false);
        }

        /// <inheritdoc/>
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                SavePlace();
        }

        private void EndDrag()
        {
            if (!_dragging)
                return;

            _dragging = false;
            IsSplitterFixed = false;
            Cursor = Cursors.Default;
            SavePlace();
            Invalidate();
        }

        // Within what the two parts allow.
        private void MoveDivider(int distance)
        {
            int most = Extent - Panel2MinSize - SplitterWidth;

            if (most < Panel1MinSize)
                return;

            distance = Math.Max(Panel1MinSize, Math.Min(most, distance));

            if (distance == SplitterDistance)
                return;

            SplitterDistance = distance;
            Invalidate();
            Update();
        }

        private void SetHot(bool hot)
        {
            if (hot == _hot)
                return;

            _hot = hot;
            Invalidate(SplitterRectangle);
        }

        // ---- the place that is remembered ----

        private void SavePlace()
        {
            if (string.IsNullOrEmpty(_rememberKey) || Extent <= 0)
                return;

            int second = Extent - SplitterDistance - SplitterWidth;
            string text = string.Format(
                CultureInfo.InvariantCulture,
                "{0}\t{1}\t{2}",
                SplitterDistance * 96 / DeviceDpi,
                second * 96 / DeviceDpi,
                SplitterDistance / (double)Extent);

            WindowPlacementStore.SaveText(_rememberKey, Extension, text);
        }

        private void RestorePlace()
        {
            if (string.IsNullOrEmpty(_rememberKey))
                return;

            string[] parts = WindowPlacementStore.LoadText(_rememberKey, Extension).Split('\t');
            int first, second;
            double share;

            if (parts.Length != 3
                || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out first)
                || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out second)
                || !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out share))
                return;

            if (FixedPanel == FixedPanel.Panel1)
                MoveDivider(Dpi.Scale(this, first));
            else if (FixedPanel == FixedPanel.Panel2)
                MoveDivider(Extent - SplitterWidth - Dpi.Scale(this, second));
            else
                MoveDivider((int)Math.Round(share * Extent));
        }

        /// <inheritdoc/>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // (After the window has been laid out: a docked view has its size only then.)
            if (!string.IsNullOrEmpty(_rememberKey))
                BeginInvoke(new MethodInvoker(RestorePlace));
        }

        // ---- the look ----

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Rectangle divider = SplitterRectangle;
            bool active = Enabled && !(_colors == null) && (_hot || _dragging);
            Color color = active
                ? UIColors.EnsureContrast(_colors().Hover, BackColor, 3.0)
                : (_hot || _dragging) && Enabled ? UIColors.GetOutlineColor(BackColor) : UIColors.GetQuietFrameColor(BackColor);

            int x = divider.X + divider.Width / 2;
            int y = divider.Y + divider.Height / 2;
            int dot = Dpi.Scale(this, 3);

            // (The grip a little stronger than the quiet line, so that one sees where to take hold.)
            Color grip = active || !Enabled ? color : UIColors.GetOutlineColor(BackColor);

            using (var brush = new SolidBrush(color))
            using (var gripBrush = new SolidBrush(grip))
            {
                if (SideBySide)
                    e.Graphics.FillRectangle(brush, x, divider.Y, 1, divider.Height);
                else
                    e.Graphics.FillRectangle(brush, divider.X, y, divider.Width, 1);

                for (int i = -1; i <= 1; i++)
                {
                    int shift = i * dot * 2;
                    e.Graphics.FillRectangle(gripBrush, x - dot / 2 + (SideBySide ? 0 : shift), y - dot / 2 + (SideBySide ? shift : 0), dot, dot);
                }
            }
        }
    }
}
