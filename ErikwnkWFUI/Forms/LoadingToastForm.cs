using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Forms
{
    // The window of a LoadingToast. It has no controls: ring and texts are painted by the form itself, so that the picture of the
    // window (see PopupFormBase) is made again with every step of the ring. Three looks: the ring alone (no text), a low line with a
    // small ring (text), and as large as a toast (title).
    internal sealed class LoadingToastForm : PopupFormBase
    {
        // Measures at 96 dpi.
        private const int AloneSize = 56;
        private const int AloneRing = 30;
        private const int LineHeight = 44;
        private const int LineRing = 18;
        private const int Padding96 = 14;
        private const int Gap = 10;
        private const int FullWidth = 350;
        private const int FullHeight = 80;
        private const int FullRing = 28;
        private const int TitleGap = 2;
        private const int EdgeDistance = 20;
        private const int Stroke = 3;
        private const float ArcDegrees = 100f;
        private const float DegreesPerSecond = 300f;

        private const int WM_GETMINMAXINFO = 0x0024;
        private const int MinimumTrackSizeOffset = 24;   // MINMAXINFO.ptMinTrackSize

        private const TextFormatFlags LineFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        private const TextFormatFlags BlockFlags = TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis
            | TextFormatFlags.NoPrefix;

        private readonly UIColorSet _colors;
        private readonly int _dpi;
        private readonly int _aloneSize;
        private readonly FrameTicker _ticker;
        private string _text = "";
        private string _title = "";
        private float _angle;
        private Rectangle _ring;
        private Rectangle _titleArea;
        private Rectangle _textArea;
        private Form _owner;
        private ToastPosition _position;

        public LoadingToastForm(UIColorSet colors, int dpi, int size)
        {
            _aloneSize = size > 0 ? size : AloneSize;
            AutoScaleMode = AutoScaleMode.None;
            _colors = colors;
            _dpi = dpi;
            _ticker = new FrameTicker(this, Step);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            OnTransparencyChanged();
        }

        internal Rectangle RingBounds
        {
            get { return _ring; }
        }

        private UIColorSet ColorSet
        {
            get { return _colors ?? UIStyles.Colors.Sets.Gray; }
        }

        protected override void OnTransparencyChanged()
        {
            BackColor = PopupSupport.GetBackground(ColorSet, Opacity);
            Invalidate();
        }

        public void SetContent(string text, string title)
        {
            _text = text ?? "";
            _title = title ?? "";
            AccessibleName = (_title + " " + _text).Trim();
            Arrange();

            if (_owner != null && Visible)
                Place(_owner, _position);
        }

        private int Px(int value96)
        {
            return Dpi.Scale(value96, _dpi);
        }

        private void Arrange()
        {
            _titleArea = _textArea = Rectangle.Empty;
            int padding = Px(Padding96);

            if (_title.Length == 0 && _text.Length == 0)
            {
                // (The ring keeps its share of the square.)
                int ring = Px(_aloneSize * AloneRing / AloneSize);
                Size = new Size(Px(_aloneSize), Px(_aloneSize));
                _ring = new Rectangle((Width - ring) / 2, (Height - ring) / 2, ring, ring);
            }
            else if (_title.Length == 0)
            {
                int room = Px(FullWidth) - 2 * padding - Px(LineRing) - Px(Gap);
                int textWidth = Math.Min(room, TextRenderer.MeasureText(_text, UIFonts.Normal, Size.Empty, TextFormatFlags.NoPrefix).Width);

                Size = new Size(2 * padding + Px(LineRing) + Px(Gap) + textWidth, Px(LineHeight));
                _ring = new Rectangle(padding, (Height - Px(LineRing)) / 2, Px(LineRing), Px(LineRing));
                _textArea = new Rectangle(_ring.Right + Px(Gap), 0, textWidth, Height);
            }
            else
            {
                int left = padding + Px(FullRing) + Px(Gap) + padding / 2;
                int textWidth = Px(FullWidth) - left - padding;
                int titleHeight = TextRenderer.MeasureText("Ag", UIFonts.Title).Height;
                int lineHeight = TextRenderer.MeasureText("Ag", UIFonts.Normal).Height;
                int textHeight = _text.Length == 0 ? 0 : Math.Min(4 * lineHeight,
                    TextRenderer.MeasureText(_text, UIFonts.Normal, new Size(textWidth, int.MaxValue), BlockFlags).Height);
                int block = titleHeight + (textHeight == 0 ? 0 : Px(TitleGap) + textHeight);

                Size = new Size(Px(FullWidth), Math.Max(Px(FullHeight), block + 2 * padding));
                _ring = new Rectangle(padding, (Height - Px(FullRing)) / 2, Px(FullRing), Px(FullRing));
                _titleArea = new Rectangle(left, (Height - block) / 2, textWidth, titleHeight);

                if (textHeight > 0)
                    _textArea = new Rectangle(left, _titleArea.Bottom + Px(TitleGap), textWidth, textHeight);
            }

            Invalidate();
        }

        // Where a toast of this position would be; shown (again) without taking the focus.
        public void Place(Form owner, ToastPosition position)
        {
            _owner = owner;
            _position = position;

            Location = PopupSupport.KeepInside(
                ToastForm.GetToastLocation(ToastForm.GetClientArea(owner), Size, position, Px(EdgeDistance)),
                Size,
                PopupSupport.GetPlacementArea(owner),
                Screen.FromControl(owner).WorkingArea);

            if (!Visible)
                Show(owner);

            Follower.Attach(this, owner);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible && AnimationSettings.Enabled())
                _ticker.Start();
            else
                _ticker.Stop();
        }

        private void Step(double milliseconds)
        {
            _angle = (float)((_angle + DegreesPerSecond * milliseconds / 1000.0) % 360.0);
            Invalidate();
        }

        // Windows gives a window a least width of its own (that of a title bar): the ring alone and a short line are narrower.
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_GETMINMAXINFO)
            {
                Marshal.WriteInt32(m.LParam, MinimumTrackSizeOffset, 1);
                Marshal.WriteInt32(m.LParam, MinimumTrackSizeOffset + 4, 1);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Color text = PopupSupport.GetTextColor(ColorSet);
            // (A large ring alone is drawn with a heavier line.)
            float stroke = Math.Max(2, _title.Length == 0 && _text.Length == 0 ? _ring.Width / (float)AloneRing * Stroke : Px(Stroke));
            RectangleF ring = RectangleF.Inflate(_ring, -stroke / 2, -stroke / 2);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var track = new Pen(UIColors.BlendToward(BackColor, text, 0.25), stroke))
                e.Graphics.DrawEllipse(track, ring);

            using (var arc = new Pen(text, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                e.Graphics.DrawArc(arc, ring, _angle - 90, ArcDegrees);

            if (!_titleArea.IsEmpty)
                TextRenderer.DrawText(e.Graphics, _title, UIFonts.Title, _titleArea, text, LineFlags);

            if (!_textArea.IsEmpty)
                TextRenderer.DrawText(e.Graphics, _text, UIFonts.Normal, _textArea, text, _titleArea.IsEmpty ? LineFlags : BlockFlags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _ticker.Dispose();

            base.Dispose(disposing);
        }
    }
}
