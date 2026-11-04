using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // The button in the box has a window of its own on top of the box. The system paints the line (the selection, the background) straight
    // onto the box at a click, a key, a drag of the mouse - over a symbol that the box painted itself - and the symbol was painted again only
    // afterwards: a flicker. A window above the box is left out of what the box paints (the box clips its child windows), so nothing is ever
    // painted over the symbol. The window is invisible to the mouse: every mouse message goes to the box as before.
    public partial class TextField
    {
        private InnerShield _shield;

        // Makes, moves or takes away the window of the button in the box.
        private void UpdateShield()
        {
            if (_innerGlyph == null)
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
                _shield = new InnerShield(this);
                Controls.Add(_shield);
            }

            Rectangle bounds = InnerBounds;

            if (_shield.Bounds != bounds)
                _shield.Bounds = bounds;

            _shield.Invalidate();
        }

        // Whether the button is painted by its own window (and so not by the paint of the box).
        internal bool InnerHasWindow
        {
            get { return _shield != null; }
        }

        /// <inheritdoc/>
        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);

            // (The state of the button - hot, pressed, switched on, the colors - changes with an Invalidate of the box.)
            if (_shield != null)
                _shield.Invalidate();
        }

        // The window of the button in the box: it paints the symbol and takes no mouse message.
        private sealed class InnerShield : Control
        {
            private const int WM_NCHITTEST = 0x0084;
            private static readonly IntPtr HtTransparent = (IntPtr)(-1);

            private readonly TextField _owner;

            public InnerShield(TextField owner)
            {
                _owner = owner;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                _owner.PaintShield(e.Graphics, Location);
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

        // The background of the box and the button on it, in the coordinates of the window of the button.
        private void PaintShield(Graphics graphics, Point origin)
        {
            using (SolidBrush brush = new SolidBrush(BackColor))
                graphics.FillRectangle(brush, new Rectangle(Point.Empty, _shield.Size));

            PaintInnerButton(graphics, new Point(-origin.X, -origin.Y));
        }
    }
}
