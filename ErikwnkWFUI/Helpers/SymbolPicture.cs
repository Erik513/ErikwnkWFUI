using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    // A symbol as a picture: one color on transparent, in the middle of the given size.
    internal static class SymbolPicture
    {
        private const TextFormatFlags Flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        public static Bitmap Create(string symbol, Size size, Color color)
        {
            Bitmap picture = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);

            if (DrawnSymbols.IsDrawn(symbol))
            {
                using (Graphics g = Graphics.FromImage(picture))
                    DrawnSymbols.Draw(g, new Rectangle(Point.Empty, size), color, size.Height / 20f);

                return picture;
            }

            float pixels = size.Height * UIStyles.Symbols.GetSizeFactor(symbol);
            Size canvas = new Size(size.Width * 4, size.Height * 4);
            Rectangle ink = Measure(symbol, pixels, canvas);

            // (Some symbols are larger than their font size: made smaller until they fit.)
            if (ink.Width > size.Width || ink.Height > size.Height)
            {
                pixels *= Math.Min((float)size.Width / ink.Width, (float)size.Height / ink.Height);
                ink = Measure(symbol, pixels, canvas);
            }

            if (ink.IsEmpty)
                return picture;

            using (Bitmap drawn = Draw(symbol, pixels, canvas))
            {
                int left = (size.Width - ink.Width) / 2;
                int top = (size.Height - ink.Height) / 2;

                for (int y = 0; y < ink.Height && top + y < size.Height; y++)
                for (int x = 0; x < ink.Width && left + x < size.Width; x++)
                {
                    if (left + x < 0 || top + y < 0)
                        continue;

                    // (White on black: the brightness is how much of the pixel is covered.)
                    Color seen = drawn.GetPixel(ink.X + x, ink.Y + y);
                    int cover = (seen.R + seen.G + seen.B) / 3;
                    picture.SetPixel(left + x, top + y, Color.FromArgb(cover, color));
                }
            }

            return picture;
        }

        private static Bitmap Draw(string symbol, float pixels, Size canvas)
        {
            Bitmap bitmap = new Bitmap(canvas.Width, canvas.Height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bitmap))
            using (Font font = new Font(UIStyles.Symbols.GetFontName(symbol), Math.Max(1f, pixels), GraphicsUnit.Pixel))
            {
                g.Clear(Color.Black);
                TextRenderer.DrawText(g, symbol, font, new Rectangle(Point.Empty, canvas), Color.White, Color.Black, Flags);
            }

            return bitmap;
        }

        private static Rectangle Measure(string symbol, float pixels, Size canvas)
        {
            int minX = int.MaxValue, maxX = -1, minY = int.MaxValue, maxY = -1;

            using (Bitmap bitmap = Draw(symbol, pixels, canvas))
            {
                for (int y = 0; y < canvas.Height; y++)
                for (int x = 0; x < canvas.Width; x++)
                {
                    if (bitmap.GetPixel(x, y).GetBrightness() <= 0.2f)
                        continue;

                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }

            return maxX < 0 ? Rectangle.Empty : Rectangle.FromLTRB(minX, minY, maxX + 1, maxY + 1);
        }
    }
}
