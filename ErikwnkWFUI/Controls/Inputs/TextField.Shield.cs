using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // The line that the standard box paints at the edge of its client area, the edge at the right that no letter reaches and the button in the
    // box are painted by a window of their own on top of the box. The system paints the line (the selection, the background) straight onto the
    // box at a click, a key, a drag of the mouse - over a symbol that the box painted itself - and it was painted again only afterwards: a
    // flicker. A window above the box is left out of what the box paints (the box clips its child windows), so nothing is ever painted over it.
    // The window is as big as the client area, its region is only those parts, and it is invisible to the mouse: every mouse message goes to
    // the box as before. The frame itself is the border of the window, painted by InputField.AttachFrame (on pixels that no scroll bar uses).
    public partial class TextField
    {
        private Shield _shield;

        // Makes, fits or takes away the window.
        private void UpdateShield()
        {
            if (BorderStyle != BorderStyle.FixedSingle && !HasButtons && !ShowsPlaceholder)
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

        // The corners the window above the box was fitted to.
        private int _shieldRadius;

        // The rounded corners of the frame, as far as they reach into the client area.
        private void PaintCorners(Graphics graphics)
        {
            if (BorderStyle == BorderStyle.FixedSingle)
                FieldCorners.PaintPart(graphics, this, this, BackColor, GetFrameColorNow());
        }

        /// <inheritdoc/>
        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);

            if (_shield != null && _shieldRadius != FieldCorners.Radius(this))
                _shield.Fit();

            // (The state of the button - hot, pressed, switched on - and the colors change with an Invalidate of the box.)
            if (_shield != null)
                _shield.Invalidate();
        }

        private sealed class Shield : Control
        {
            private const int WM_NCHITTEST = 0x0084;
            private static readonly IntPtr HtTransparent = (IntPtr)(-1);

            private const int WM_PRINT = 0x0317;
            private const int WM_PRINTCLIENT = 0x0318;

            private readonly TextField _owner;
            private bool _printing;

            public Shield(TextField owner)
            {
                _owner = owner;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
            }

            // The line of the standard box at the edge of the client area (one pixel on every side), covered in the color of the field.
            private Rectangle[] GetLines()
            {
                int w = _owner.ClientSize.Width;
                int h = _owner.ClientSize.Height;

                if (_owner.BorderStyle != BorderStyle.FixedSingle)
                    return new Rectangle[0];

                return new[] { new Rectangle(0, 0, 1, h), new Rectangle(w - 1, 0, 1, h), new Rectangle(0, h - 1, w, 1), new Rectangle(0, 0, w, 1) };
            }

            // The room at the right that no letter reaches, empty where there is none.
            private Rectangle GetEdge()
            {
                int width = _owner.GetRightEdge();

                return width > 0 ? new Rectangle(_owner.ClientSize.Width - width, 0, width, _owner.ClientSize.Height) : Rectangle.Empty;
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

                if (_owner.HasButtons)
                    region.Union(_owner.ButtonsBounds);

                if (_owner.ShowsPlaceholder)
                    region.Union(_owner.GetPlaceholderArea());

                _owner._shieldRadius = FieldCorners.Radius(_owner);

                if (_owner._shieldRadius > 0 && _owner.BorderStyle == BorderStyle.FixedSingle && _owner.IsHandleCreated)
                {
                    Point offset = FieldCorners.OffsetIn(_owner, _owner);

                    using (Region band = FieldCorners.GetBand(_owner.Size, _owner._shieldRadius))
                    {
                        band.Translate(-offset.X, -offset.Y);
                        region.Union(band);
                    }
                }

                Region = region;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                // In a print (DrawToBitmap, UITesting.Render) the box has painted the hint and the button itself: painted here as well, they stood
                // twice in the picture, a few pixels apart. Only the edges are covered.
                if (_printing)
                {
                    using (SolidBrush edge = new SolidBrush(_owner.BackColor))
                        e.Graphics.FillRectangle(edge, GetEdge());

                    PaintLines(e.Graphics);

                    return;
                }

                using (SolidBrush back = new SolidBrush(_owner.BackColor))
                {
                    e.Graphics.FillRectangle(back, GetEdge());

                    if (_owner.HasButtons)
                        e.Graphics.FillRectangle(back, _owner.ButtonsBounds);

                    if (_owner.ShowsPlaceholder)
                        e.Graphics.FillRectangle(back, _owner.GetPlaceholderArea());
                }

                if (_owner.ShowsPlaceholder)
                    _owner.DrawPlaceholder(e.Graphics);

                _owner.PaintInnerButton(e.Graphics, Point.Empty);

                PaintLines(e.Graphics);
                _owner.PaintCorners(e.Graphics);
            }

            private void PaintLines(Graphics graphics)
            {
                using (SolidBrush line = new SolidBrush(_owner.BackColor))
                {
                    foreach (Rectangle rectangle in GetLines())
                        graphics.FillRectangle(line, rectangle);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_NCHITTEST)
                {
                    m.Result = HtTransparent;

                    return;
                }

                bool wasPrinting = _printing;
                _printing = wasPrinting || m.Msg == WM_PRINT || m.Msg == WM_PRINTCLIENT;

                try
                {
                    base.WndProc(ref m);
                }
                finally
                {
                    _printing = wasPrinting;
                }
            }
        }
    }
}
