using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A button that shows a symbol, exactly in the middle of what is seen of it. Made by <c>UIStyles.Buttons.CreateSymbol</c>.
    /// </summary>
    // A button for symbols. The native button centers the text by its
    // advance width and line height, which for symbol glyphs is not where
    // the glyph actually sits - they come out a pixel or several off, and
    // the more so the larger the button. So this one draws itself: fill,
    // outline and the symbol, moved so that the visible part of the glyph
    // is centered. Colors come from the same places as on any button
    // (BackColor, ForeColor, FlatAppearance), so the state handling of the
    // factory works unchanged.
    public class SymbolButton : Button
    {
        private bool _isHot;
        private bool _isPressed;

        // Whether the last input on this button was a click with the mouse. A button that was clicked does not show the dotted focus rectangle
        // (as a button of a tool bar does not): once Windows has switched the keyboard cues on for a window - after a Tab, say - every focused
        // button shows it, also the one that was clicked and gets the focus back when the window that it opened is closed. The keyboard
        // (a key on the button, or the focus moving on to another control of the window) takes the mark away again.
        private bool _lastInputWasMouse;

        // Whether the focus rectangle is painted when the button has the focus.
        internal bool FocusRectangleWanted
        {
            get { return !_lastInputWasMouse; }
        }

        // Where the ink of the current text sits when the text is centered
        // by the framework - measured once per text, font and size.
        private Point _inkShift;
        private bool _isInkShiftKnown;

        /// <summary>A button without colors or a symbol of its own; the factories give it both.</summary>
        // Several symbols side by side (CreateSymbols); null for one symbol, which is the Text. Laid out once per size.
        private string[] _parts;
        private Glyph[] _glyphs;
        private Size _glyphsFor;

        private const float PointsPerPixel = 13f / 30f;
        private const int PartGap96 = 4;
        private const int PartsPadding96 = 8;

        private sealed class Glyph : IDisposable
        {
            public string Symbol;
            public Font Font;
            public Rectangle Ink;
            public Size Canvas;

            public void Dispose()
            {
                Font.Dispose();
            }
        }

        // The symbols are the text as well (a screen reader and the program see them); another text takes their place.
        internal void ShowSymbols(string[] symbols)
        {
            _parts = (string[])symbols.Clone();
            DropGlyphs();
            Text = string.Concat(_parts);
            Invalidate();
        }

        // How wide the button has to be for all of them.
        internal int GetSymbolsWidth()
        {
            Glyph[] glyphs = GetGlyphs();

            return SumOfWidths(glyphs) + Dpi.Scale(PartsPadding96 * 2, DeviceDpi);
        }

        private int SumOfWidths(Glyph[] glyphs)
        {
            int width = Dpi.Scale(PartGap96, DeviceDpi) * (glyphs.Length - 1);

            foreach (Glyph glyph in glyphs)
                width += glyph.Ink.Width;

            return width;
        }

        // Each symbol in the font it needs, measured by what is visible of it: so they stand evenly, whatever room their fonts leave around them.
        private Glyph[] GetGlyphs()
        {
            if (_glyphs != null && _glyphsFor.Height == Height)
                return _glyphs;

            DropGlyphs();

            float height96 = Height * 96f / DeviceDpi;
            _glyphs = new Glyph[_parts.Length];
            _glyphsFor = Size;

            for (int i = 0; i < _parts.Length; i++)
            {
                string symbol = _parts[i];
                Font font = new Font(UIStyles.Symbols.GetFontName(symbol), Math.Max(1f, height96 * PointsPerPixel * UIStyles.Symbols.GetSizeFactor(symbol)));
                int side = Math.Max(8, font.Height * 2);
                Size canvas = new Size(side * Math.Max(1, symbol.Length), side);
                Rectangle ink;

                if (DrawnSymbols.IsDrawn(symbol))
                {
                    // (A drawn symbol centers itself in its room.)
                    int room = (int)Math.Round(font.SizeInPoints * DeviceDpi / 72f);
                    canvas = new Size(room, room);
                    ink = new Rectangle(Point.Empty, canvas);
                }
                else
                {
                    ink = MeasureInk(symbol, font, canvas);
                }

                _glyphs[i] = new Glyph { Symbol = symbol, Font = font, Ink = ink, Canvas = canvas };
            }

            return _glyphs;
        }

        private void DropGlyphs()
        {
            if (_glyphs == null)
                return;

            foreach (Glyph glyph in _glyphs)
                glyph?.Dispose();

            _glyphs = null;
        }

        private void DrawSymbols(Graphics g)
        {
            Glyph[] glyphs = GetGlyphs();
            int gap = Dpi.Scale(PartGap96, DeviceDpi);
            int left = (Width - SumOfWidths(glyphs)) / 2;

            foreach (Glyph glyph in glyphs)
            {
                int top = (Height - glyph.Ink.Height) / 2;
                Rectangle canvas = new Rectangle(left - glyph.Ink.X, top - glyph.Ink.Y, glyph.Canvas.Width, glyph.Canvas.Height);

                if (DrawnSymbols.IsDrawn(glyph.Symbol))
                    DrawnSymbols.Draw(g, canvas, ForeColor, glyph.Font.SizeInPoints / DrawnSymbols.DesignPoints * DeviceDpi / 96f);
                else
                    TextRenderer.DrawText(g, glyph.Symbol, glyph.Font, canvas, ForeColor, SymbolFlags);

                left += glyph.Ink.Width + gap;
            }
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                DropGlyphs();

            base.Dispose(disposing);
        }

        /// <summary>An empty symbol button; <c>UIStyles.Buttons.CreateSymbol</c> makes a complete one.</summary>
        public SymbolButton()
        {
            // Every paint covers the whole button with an opaque fill, so
            // nothing of a neighbor can show through.
            SetStyle(ControlStyleSets.OwnerDrawn | ControlStyles.Opaque, true);
        }

        // A button like on a tool bar: a click does not take the focus (and the tab key skips it). For buttons that
        // work on something else, so that the focus stays where the user was - and does not jump on when the button
        // is disabled by its own click.
        internal void TakeNoFocus()
        {
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        /// <inheritdoc/>
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHot = true;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHot = false;
            _isPressed = false;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);

            _lastInputWasMouse = true;

            if (mevent.Button == MouseButtons.Left)
                _isPressed = true;

            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs kevent)
        {
            base.OnKeyDown(kevent);
            _lastInputWasMouse = false;

            if (kevent.KeyCode == Keys.Space)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        protected override void OnKeyUp(KeyEventArgs kevent)
        {
            base.OnKeyUp(kevent);

            if (kevent.KeyCode == Keys.Space)
            {
                _isPressed = false;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            // A disabled control gets no MouseUp, so a press that was still
            // going (a click handler that disables the button) would stay. Nor does it
            // get a MouseLeave: whether the mouse is over the button is looked at again
            // when it is enabled, so it does not look hovered with the mouse elsewhere.
            _isPressed = false;
            _isHot = Enabled && IsHandleCreated && ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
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
            _isPressed = false;

            // (The focus moved on inside the window the button is in: the next time it comes back by the keyboard. Not when the window itself
            // was left - a window of its own that the button opened has taken the activation.)
            Form form = FindForm();

            if (form != null && Form.ActiveForm == form)
                _lastInputWasMouse = false;

            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            if (_parts != null && Text != string.Concat(_parts))
            {
                _parts = null;
                DropGlyphs();
            }

            _isInkShiftKnown = false;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            _isInkShiftKnown = false;
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            _isInkShiftKnown = false;
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color fill = BackColor;

            if (Enabled && _isPressed)
                fill = FlatAppearance.MouseDownBackColor;
            else if (Enabled && _isHot)
                fill = FlatAppearance.MouseOverBackColor;

            using (SolidBrush brush = new SolidBrush(fill))
                g.FillRectangle(brush, ClientRectangle);

            int borderSize = Math.Min(FlatAppearance.BorderSize, Math.Min(Width, Height) / 2);

            if (borderSize > 0)
            {
                // Four strips, not DrawRectangle: a pen drawing a rectangle
                // leaves the pixel at its starting corner unpainted.
                using (SolidBrush brush = new SolidBrush(FlatAppearance.BorderColor))
                {
                    g.FillRectangle(brush, 0, 0, Width, borderSize);
                    g.FillRectangle(brush, 0, Height - borderSize, Width, borderSize);
                    g.FillRectangle(brush, 0, borderSize, borderSize, Height - 2 * borderSize);
                    g.FillRectangle(brush, Width - borderSize, borderSize, borderSize, Height - 2 * borderSize);
                }
            }

            if (_parts != null)
            {
                DrawSymbols(g);
            }
            else if (DrawnSymbols.IsDrawn(Text))
            {
                DrawnSymbols.Draw(g, ClientRectangle, ForeColor, Font.SizeInPoints / DrawnSymbols.DesignPoints * DeviceDpi / 96f);
            }
            else if (!string.IsNullOrEmpty(Text))
            {
                Rectangle area = ClientRectangle;
                Point shift = GetInkShift();
                area.Offset(-shift.X, -shift.Y);

                TextRenderer.DrawText(g, Text, Font, area, ForeColor, SymbolFlags);
            }

            if (Focused && ShowFocusCues && FocusRectangleWanted)
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -3, -3), ForeColor, fill);

            ButtonDecorations.Paint(this, g);
        }

        // How bright a pixel of the white-on-black symbol has to be to count as ink.
        private const int InkThreshold = 60;

        private const TextFormatFlags SymbolFlags =
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        // How far the visible part of the symbol lies from the middle of
        // the button when the framework centers the text. Found by drawing
        // the symbol white on black into a bitmap and looking at which
        // pixels it covers.
        private Point GetInkShift()
        {
            if (_isInkShiftKnown)
                return _inkShift;

            _inkShift = Point.Empty;
            _isInkShiftKnown = true;

            if (Width <= 0 || Height <= 0)
                return _inkShift;

            Rectangle ink = MeasureInk(Text, Font, Size);

            if (!ink.IsEmpty)
            {
                // Twice the offset of the center, to keep the half pixel.
                int shiftX = ink.Left + ink.Right - Width;
                int shiftY = ink.Top + ink.Bottom - Height;

                _inkShift = new Point(
                    (int)System.Math.Round(shiftX / 2.0, MidpointRounding.AwayFromZero),
                    (int)System.Math.Round(shiftY / 2.0, MidpointRounding.AwayFromZero));
            }

            return _inkShift;
        }

        // The pixels the text covers when it is drawn into the middle of a canvas of this size.
        private static Rectangle MeasureInk(string text, Font font, Size canvas)
        {
            using (Bitmap bitmap = new Bitmap(canvas.Width, canvas.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.Black);
                    TextRenderer.DrawText(g, text, font, new Rectangle(Point.Empty, canvas), Color.White, SymbolFlags);
                }

                // The pixels are read in one piece (GetPixel one by one is slow, and this runs again whenever the
                // text, the font or the size changes).
                BitmapData data = bitmap.LockBits(new Rectangle(Point.Empty, canvas), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                byte[] pixels = new byte[data.Stride * canvas.Height];

                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(data);
                }

                int minX = int.MaxValue, maxX = -1, minY = int.MaxValue, maxY = -1;

                for (int y = 0; y < canvas.Height; y++)
                {
                    int row = y * data.Stride;

                    for (int x = 0; x < canvas.Width; x++)
                    {
                        int at = row + x * 4; // blue, green, red, alpha

                        // All three channels: ClearType colors the edges of a glyph
                        // differently per channel, one alone would tilt the result.
                        if (pixels[at] + pixels[at + 1] + pixels[at + 2] <= InkThreshold * 3)
                            continue;

                        minX = System.Math.Min(minX, x);
                        maxX = System.Math.Max(maxX, x);
                        minY = System.Math.Min(minY, y);
                        maxY = System.Math.Max(maxY, y);
                    }
                }

                return maxX < 0 ? Rectangle.Empty : Rectangle.FromLTRB(minX, minY, maxX + 1, maxY + 1);
            }
        }
    }
}
