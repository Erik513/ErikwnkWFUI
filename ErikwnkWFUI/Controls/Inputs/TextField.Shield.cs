using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // The frame and the button in the box are painted by a window of their own on top of the box. The system paints the line (the selection,
    // the background) straight onto the box at a click, a key, a drag of the mouse - over the frame and over a symbol that the box painted
    // itself - and they were painted again only afterwards: a flicker. A window above the box is left out of what the box paints (the box
    // clips its child windows), so nothing is ever painted over it. The window is as big as the client area, its region is only the lines of
    // the frame, the edge at the right that no letter reaches and the button, and it is invisible to the mouse: every mouse message goes to the
    // box as before.
    public partial class TextField
    {
        private Shield _shield;

        // Makes, fits or takes away the window.
        private void UpdateShield()
        {
            if (BorderStyle != BorderStyle.FixedSingle && _innerGlyph == null)
            {
                if (_shield != null)
                {
                    Controls.Remove(_shield);
                    _shield.Dispose();
                    _shield = null;
                }

                return;
            }

            if (_shield == null)
            {
                _shield = new Shield(this);
                Controls.Add(_shield);
            }

            _shield.Fit();
        }

        /// <inheritdoc/>
        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);

            // (The state of the button - hot, pressed, switched on - and the colors change with an Invalidate of the box.)
            if (_shield != null)
                _shield.Invalidate();
        }

        private sealed class Shield : Control
        {
            private const int WM_NCHITTEST = 0x0084;
            private static readonly IntPtr HtTransparent = (IntPtr)(-1);

            private readonly TextField _owner;

            public Shield(TextField owner)
            {
                _owner = owner;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
            }

            // The frame lines in the client area of the box: left, right and bottom, and the top where the box has no strip of its own there.
            private Rectangle[] GetLines()
            {
                int w = _owner.ClientSize.Width;
                int h = _owner.ClientSize.Height;

                if (_owner.BorderStyle != BorderStyle.FixedSingle)
                    return new Rectangle[0];

                return InputField.GetTextTopInset(_owner) == 0
                    ? new[] { new Rectangle(0, 0, 1, h), new Rectangle(w - 1, 0, 1, h), new Rectangle(0, h - 1, w, 1), new Rectangle(0, 0, w, 1) }
                    : new[] { new Rectangle(0, 0, 1, h), new Rectangle(w - 1, 0, 1, h), new Rectangle(0, h - 1, w, 1) };
            }

            // The room at the right that no letter reaches (inside the last column of the frame), empty where there is none.
            private Rectangle GetEdge()
            {
                int width = _owner.GetRightEdge() - 1;

                return width > 0 ? new Rectangle(_owner.ClientSize.Width - 1 - width, 0, width, _owner.ClientSize.Height) : Rectangle.Empty;
            }

            public void Fit()
            {
                Rectangle client = _owner.ClientRectangle;

                if (Bounds != client)
                    Bounds = client;

                Region region = new Region(Rectangle.Empty);

                foreach (Rectangle line in GetLines())
                    region.Union(line);

                region.Union(GetEdge());

                if (_owner._innerGlyph != null)
                    region.Union(_owner.InnerBounds);

                Region = region;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                using (SolidBrush back = new SolidBrush(_owner.BackColor))
                {
                    e.Graphics.FillRectangle(back, GetEdge());

                    if (_owner._innerGlyph != null)
                        e.Graphics.FillRectangle(back, _owner.InnerBounds);
                }

                _owner.PaintInnerButton(e.Graphics, Point.Empty);

                using (SolidBrush line = new SolidBrush(_owner.GetFrameColorNow()))
                {
                    foreach (Rectangle rectangle in GetLines())
                        e.Graphics.FillRectangle(line, rectangle);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_NCHITTEST)
                {
                    m.Result = HtTransparent;

                    return;
                }

                base.WndProc(ref m);
            }
        }
    }
}
