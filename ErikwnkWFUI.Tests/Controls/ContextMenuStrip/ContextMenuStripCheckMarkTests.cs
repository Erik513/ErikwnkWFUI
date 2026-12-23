using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using WfuiContextMenuStrip = ErikwnkWFUI.Controls.ContextMenuStrip;

namespace ErikwnkWFUI.Tests.Controls.ContextMenuStrip;

[Collection(AccentColorTestCollection.Name)]
public class ContextMenuStripCheckMarkTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheBoxOfACheckedItem_HasNoColorOfTheSystem(bool withPicture)
    {
        using Bitmap dot = new Bitmap(16, 16);

        using (Graphics g = Graphics.FromImage(dot))
            g.FillEllipse(Brushes.Orange, 2, 2, 12, 12);
        using WfuiContextMenuStrip menu = new WfuiContextMenuStrip();
        ToolStripMenuItem item = new ToolStripMenuItem("Checked") { Checked = true };

        if (withPicture)
            item.Image = dot;

        menu.Items.Add(item);
        _ = menu.Handle;
        menu.PerformLayout();
        menu.Size = menu.GetPreferredSize(Size.Empty);
        using Bitmap picture = new Bitmap(menu.Width, menu.Height);
        menu.DrawToBitmap(picture, new Rectangle(Point.Empty, menu.Size));

        // The picture of the item is there.
        if (withPicture)
        {
            Assert.Contains(Enumerable.Range(0, 24), x => Enumerable.Range(0, picture.Height).Any(y => picture.GetPixel(x, y).ToArgb() == Color.Orange.ToArgb()));
        }

        else
        {
            // The mark itself, light on the dark box.
            Assert.Contains(Enumerable.Range(6, 14), x => Enumerable.Range(6, picture.Height - 12).Any(y => picture.GetPixel(x, y).GetBrightness() > 0.7f));
        }

        // Only grays in the margin of the marks, in the dark theme: no light blue.
        for (int x = 0; x < 24; x++)
        {
            for (int y = 0; y < picture.Height; y++)
            {
                Color color = picture.GetPixel(x, y);
                Assert.False(color.B > 150 && color.B - color.R > 40, $"blue at {x},{y}: {color}");
            }
        }
    }
}
