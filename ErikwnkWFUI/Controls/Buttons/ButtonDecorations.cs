using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // What is painted over a button after its own painting: the spinner of a busy button, the arrow of a button with a menu and the rounded
    // corners. A plain button gets them by its Paint event (Hook), a SymbolButton calls Paint itself.
    internal static class ButtonDecorations
    {
        // 96 dpi pixels.
        private const int SpinnerSize96 = 12;
        private const int SpinnerGap96 = 5;
        private const int MenuRoom96 = 14;
        private const float DegreesPerSecond = 300f;
        private const float ArcSweep = 270f;

        // A click that closed the menu must not open it again: the press follows the closing within this time.
        private const int ReopenGuardMilliseconds = 100;

        internal sealed class State
        {
            public bool Hooked;
            public bool Busy;
            public float Angle;
            public FrameTicker Ticker;

            public System.Windows.Forms.ContextMenuStrip Menu;
            public bool MenuListening;
            public int MenuRoom;
            public int ClosedByButtonAt;
            public bool ClosedByButton;
            public bool SkipClick;
        }

        private static readonly ConditionalWeakTable<Button, State> States = new ConditionalWeakTable<Button, State>();

        private static State Of(Button button)
        {
            return States.GetOrCreateValue(button);
        }

        // (A SymbolButton paints itself and calls Paint at the end of it.)
        public static void Hook(Button button)
        {
            State state = Of(button);

            if (state.Hooked || button is SymbolButton)
                return;

            state.Hooked = true;
            button.Paint += (sender, e) => Paint((Button)sender, e.Graphics);
        }

        public static bool IsBusy(Button button)
        {
            State state;

            return States.TryGetValue(button, out state) && state.Busy;
        }

        public static async Task RunBusy(Button button, Func<Task> work)
        {
            Hook(button);
            State state = Of(button);

            if (state.Busy)
                return;

            bool wasEnabled = button.Enabled;
            state.Busy = true;
            state.Angle = -90f;
            button.Enabled = false;

            if (state.Ticker == null)
            {
                state.Ticker = new FrameTicker(button, milliseconds =>
                {
                    state.Angle = (float)((state.Angle + DegreesPerSecond * milliseconds / 1000.0) % 360.0);
                    button.Invalidate();
                });
                button.Disposed += (sender, e) => state.Ticker.Dispose();
            }

            // (Windows has the animations switched off: the ring stands still.)
            if (AnimationSettings.Enabled())
                state.Ticker.Start();

            button.Invalidate();

            try
            {
                await work();
            }
            finally
            {
                state.Busy = false;
                state.Ticker.Stop();

                if (!button.IsDisposed)
                {
                    button.Enabled = wasEnabled;
                    button.Invalidate();
                }
            }
        }

        public static void AttachMenu(Button button, System.Windows.Forms.ContextMenuStrip menu)
        {
            Hook(button);
            State state = Of(button);

            if (state.Menu != null)
                state.Menu.Closed -= NoteClosing(button);

            state.Menu = menu;

            if (menu != null && !state.MenuListening)
            {
                state.MenuListening = true;
                button.Click += OnMenuButtonClick;
                button.MouseDown += OnMenuButtonMouseDown;
                button.KeyDown += OnMenuButtonKeyDown;
                button.PreviewKeyDown += (sender, e) =>
                {
                    if (e.Alt && e.KeyCode == Keys.Down && Of((Button)sender).Menu != null)
                        e.IsInputKey = true;
                };
            }

            MakeRoomForArrow(button, state, menu != null && !(button is SymbolButton));
            button.Invalidate();
        }

        // (One handler per button, so that it can be taken off the menu again.)
        private static readonly ConditionalWeakTable<Button, ToolStripDropDownClosedEventHandler> Closings =
            new ConditionalWeakTable<Button, ToolStripDropDownClosedEventHandler>();

        private static ToolStripDropDownClosedEventHandler NoteClosing(Button button)
        {
            return Closings.GetValue(button, b => (sender, e) =>
            {
                State state = Of(b);

                if (e.CloseReason == ToolStripDropDownCloseReason.AppClicked && !b.IsDisposed && b.IsHandleCreated
                    && b.ClientRectangle.Contains(b.PointToClient(Cursor.Position)))
                {
                    state.ClosedByButton = true;
                    state.ClosedByButtonAt = Environment.TickCount;
                }
            });
        }

        private static void OnMenuButtonMouseDown(object sender, MouseEventArgs e)
        {
            State state = Of((Button)sender);

            state.SkipClick = state.ClosedByButton && unchecked(Environment.TickCount - state.ClosedByButtonAt) < ReopenGuardMilliseconds;
            state.ClosedByButton = false;
        }

        private static void OnMenuButtonClick(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            State state = Of(button);
            bool skip = state.SkipClick;
            state.SkipClick = false;

            if (!skip)
                Open(button, state);
        }

        private static void OnMenuButtonKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F4 && !(e.Alt && e.KeyCode == Keys.Down))
                return;

            Button button = (Button)sender;
            e.Handled = true;
            Open(button, Of(button));
        }

        private static void Open(Button button, State state)
        {
            if (state.Menu == null || state.Menu.IsDisposed || state.Busy)
                return;

            state.Menu.Closed -= NoteClosing(button);
            state.Menu.Closed += NoteClosing(button);
            state.Menu.Show(button, new Point(0, button.Height));
        }

        // The arrow stands in padding of its own on the right; a button that becomes too narrow for its text by it grows.
        private static void MakeRoomForArrow(Button button, State state, bool wanted)
        {
            int room = wanted ? Dpi.Scale(button, MenuRoom96) : 0;

            if (room == state.MenuRoom)
                return;

            Padding padding = button.Padding;
            padding.Right = Math.Max(0, padding.Right - state.MenuRoom + room);
            state.MenuRoom = room;
            button.Padding = padding;

            if (room > 0 && !button.AutoSize)
                button.Width = Math.Max(button.Width, button.GetPreferredSize(Size.Empty).Width);
        }

        public static void Paint(Button button, Graphics graphics)
        {
            State state;
            States.TryGetValue(button, out state);

            if (button.Width <= 0 || button.Height <= 0)
                return;

            if (state != null && state.Busy)
                DrawBusy(button, state, graphics);
            else if (state != null && state.Menu != null)
                DrawArrow(button, graphics);

            if (!(button is Factories.CaptionButton))
                DrawCorners(button, graphics);
        }

        private static void DrawBusy(Button button, State state, Graphics graphics)
        {
            int inset = button.FlatAppearance.BorderSize + 1;
            Rectangle inner = Rectangle.Inflate(button.ClientRectangle, -inset, -inset);

            if (inner.Width <= 0 || inner.Height <= 0)
                return;

            using (SolidBrush brush = new SolidBrush(button.BackColor))
                graphics.FillRectangle(brush, inner);

            int size = Math.Min(Dpi.Scale(button, SpinnerSize96), Math.Min(inner.Width, inner.Height));
            int gap = Dpi.Scale(button, SpinnerGap96);

            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;

            if (!button.UseMnemonic)
                flags |= TextFormatFlags.NoPrefix;

            // Spinner and text together where both fit whole; else the spinner alone (a cut caption helps nobody).
            string text = button is SymbolButton || button.Text.IndexOf('\n') >= 0 || button.Text.Length <= 1 ? "" : button.Text;
            int textWidth = text.Length == 0 ? 0 : TextRenderer.MeasureText(graphics, text, button.Font, Size.Empty, flags).Width;
            bool withText = textWidth > 0 && size + gap + textWidth <= inner.Width;
            int left = inner.Left + (inner.Width - (withText ? size + gap + textWidth : size)) / 2;

            DrawRing(graphics, new Rectangle(left, (button.ClientSize.Height - size) / 2, size, size), button.ForeColor, state.Angle);

            if (withText)
                TextRenderer.DrawText(graphics, text, button.Font, new Rectangle(left + size + gap, 0, textWidth, button.ClientSize.Height), button.ForeColor, flags);
        }

        private static void DrawRing(Graphics graphics, Rectangle area, Color color, float angle)
        {
            float thickness = Math.Max(1.5f, area.Width / 7f);
            RectangleF ring = RectangleF.Inflate(area, -thickness / 2f, -thickness / 2f);

            if (ring.Width <= 0 || ring.Height <= 0)
                return;

            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(color, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                graphics.DrawArc(pen, ring, angle, ArcSweep);

            graphics.SmoothingMode = smoothing;
        }

        // Beside the text; on a symbol button a small mark in the lower right corner.
        private static void DrawArrow(Button button, Graphics graphics)
        {
            bool corner = button is SymbolButton;
            int width = Dpi.Scale(button, corner ? 6 : 8);
            int height = width / 2;
            int inset = button.FlatAppearance.BorderSize;

            int left = corner ? button.Width - inset - width - Dpi.Scale(button, 2) : button.Width - inset - width - Dpi.Scale(button, 6);
            int top = corner ? button.Height - inset - height - Dpi.Scale(button, 3) : (button.Height - height) / 2;

            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(button.ForeColor))
                graphics.FillPolygon(brush, new[] { new Point(left, top), new Point(left + width, top), new Point(left + width / 2, top + height) });

            graphics.SmoothingMode = smoothing;
        }

        // What lies outside the rounded outline is painted in the color of what the button lies on, and the outline is drawn along the curve.
        private static void DrawCorners(Button button, Graphics graphics)
        {
            int radius = Dpi.Scale(button, (int)button.GetCorners());

            if (radius <= 0)
                return;

            Color surface = button.Parent == null ? SystemColors.Control : SurfaceColor.Of(button.Parent);
            Rectangle bounds = button.ClientRectangle;

            SmoothingMode smoothing = graphics.SmoothingMode;
            PixelOffsetMode offset = graphics.PixelOffsetMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;

            using (GraphicsPath outside = RoundedRectangle.CreatePath(bounds, radius))
            using (SolidBrush brush = new SolidBrush(surface))
            {
                outside.FillMode = FillMode.Alternate;
                outside.AddRectangle(Rectangle.Inflate(bounds, 1, 1));
                graphics.FillPath(brush, outside);
            }

            float border = button.FlatAppearance.BorderSize;

            if (border > 0)
            {
                Color color = button.FlatAppearance.BorderColor.IsEmpty ? button.ForeColor : button.FlatAppearance.BorderColor;
                RectangleF line = new RectangleF(border / 2f, border / 2f, bounds.Width - border, bounds.Height - border);

                using (GraphicsPath path = RoundedRectangle.CreatePath(line, radius - border / 2f))
                using (Pen pen = new Pen(color, border))
                    graphics.DrawPath(pen, path);
            }

            graphics.SmoothingMode = smoothing;
            graphics.PixelOffsetMode = offset;
        }
    }
}
