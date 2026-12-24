using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Native;

namespace ErikwnkWFUI.Helpers
{
    // The rounded corners of an input field (text box, combo box, number field). Their windows stay rectangles: at the corners
    // what lies outside the arc is painted in the color of the page and the frame is drawn along the arc. Only a thin band along
    // the arc is touched, so that no letter is covered, and painting it again gives the same picture.
    internal static class FieldCorners
    {
        public static int Radius(Control field)
        {
            int radius = Dpi.Scale(field, (int)field.GetCorners());

            return Math.Max(0, Math.Min(radius, Math.Min(field.Width, field.Height) / 2));
        }

        // The band, in the coordinates of a field of this size.
        public static Region GetBand(Size size, int radius)
        {
            var band = new Region(Rectangle.Empty);

            if (radius <= 0)
                return band;

            band.Union(new Rectangle(0, 0, radius, radius));
            band.Union(new Rectangle(size.Width - radius, 0, radius, radius));
            band.Union(new Rectangle(0, size.Height - radius, radius, radius));
            band.Union(new Rectangle(size.Width - radius, size.Height - radius, radius, radius));

            using (GraphicsPath inner = RoundedRectangle.CreatePath(
                new RectangleF(2f, 2f, size.Width - 4f, size.Height - 4f), Math.Max(0f, radius - 2f)))
                band.Exclude(inner);

            return band;
        }

        // Paints the corners of a field whose top left is the origin of the graphics.
        public static void Paint(Graphics graphics, Size size, int radius, Color page, Color inside, Color line, float thickness)
        {
            if (radius <= 0 || size.Width <= 0 || size.Height <= 0)
                return;

            GraphicsState state = graphics.Save();

            using (Region band = GetBand(size, radius))
                graphics.IntersectClip(band);

            using (SolidBrush back = new SolidBrush(inside))
                graphics.FillRectangle(back, 0, 0, size.Width, size.Height);

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;

            using (GraphicsPath outside = RoundedRectangle.CreatePath(new RectangleF(0, 0, size.Width, size.Height), radius))
            {
                // (With the rectangle around it, the alternating fill takes what lies between the two.)
                outside.AddRectangle(new RectangleF(-1, -1, size.Width + 2, size.Height + 2));

                using (SolidBrush brush = new SolidBrush(page))
                    graphics.FillPath(brush, outside);
            }

            using (GraphicsPath edge = RoundedRectangle.CreatePath(
                new RectangleF(thickness / 2f, thickness / 2f, size.Width - thickness, size.Height - thickness), radius - thickness / 2f))
            using (Pen pen = new Pen(line, thickness))
                graphics.DrawPath(pen, edge);

            graphics.Restore(state);
        }

        // Where a window that lies in the field (or the field's own client area) stands in the window of the field.
        public static Point OffsetIn(Control field, Control part)
        {
            NativeRect window;

            if (!field.IsHandleCreated || !NativeMethods.GetWindowRect(field.Handle, out window))
                return Point.Empty;

            Point client = part.PointToScreen(Point.Empty);

            return new Point(client.X - window.Left, client.Y - window.Top);
        }

        // The corners of the field as far as they lie in that part of it, painted onto the graphics of the part.
        public static void PaintPart(Graphics graphics, Control field, Control part, Color inside, Color line)
        {
            int radius = Radius(field);

            if (radius <= 0)
                return;

            Point offset = OffsetIn(field, part);
            GraphicsState state = graphics.Save();
            graphics.TranslateTransform(-offset.X, -offset.Y);
            Paint(graphics, field.Size, radius, InputField.GetPageColor(field), inside, line, 1f);
            graphics.Restore(state);
        }
    }
}
