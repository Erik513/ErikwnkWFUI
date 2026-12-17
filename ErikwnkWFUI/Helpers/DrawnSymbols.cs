using System.Drawing;
using System.Drawing.Drawing2D;

namespace ErikwnkWFUI.Helpers
{
    // The symbols that no font has: they are drawn. A button that carries one draws it here instead of its text.
    internal static class DrawnSymbols
    {
        // The measures of the shapes are those of a button 24 pixels high (at 96 dpi), where a symbol has this font size.
        internal const float DesignPoints = 24f * 13f / 30f;

        private const float PenWidth = 1.7f;

        public static bool IsDrawn(string symbol)
        {
            return symbol == UIStyles.Symbols.MicrophoneHandheld;
        }

        // In the middle of the area, one color, "scale" times the design size.
        public static void Draw(Graphics graphics, Rectangle area, Color color, float scale)
        {
            using (GraphicsPath path = CreateHandheldMicrophone())
            using (Pen pen = new Pen(color, PenWidth * scale))
            {
                using (Matrix shape = new Matrix())
                {
                    shape.Scale(scale, scale);
                    shape.Rotate(45f);
                    path.Transform(shape);
                }

                // (Centered on what is seen of it, not on its origin: tilted, the shape is not symmetric about that.)
                RectangleF seen = path.GetBounds();

                using (Matrix move = new Matrix())
                {
                    move.Translate(
                        area.X + area.Width / 2f - (seen.X + seen.Width / 2f),
                        area.Y + area.Height / 2f - (seen.Y + seen.Height / 2f));
                    path.Transform(move);
                }

                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                SmoothingMode before = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawPath(pen, path);
                graphics.SmoothingMode = before;
            }
        }

        // Upright: a full circle for the head, and the handle as an open line whose ends lie on it.
        private static GraphicsPath CreateHandheldMicrophone()
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(-4.2f, -8.5f, 8.4f, 8.4f);
            path.StartFigure();
            path.AddLines(new[] { new PointF(3f, -1.36f), new PointF(1.5f, 9.2f), new PointF(-1.5f, 9.2f), new PointF(-3f, -1.36f) });

            return path;
        }
    }
}
