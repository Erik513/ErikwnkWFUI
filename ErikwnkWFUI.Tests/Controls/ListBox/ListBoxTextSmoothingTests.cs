using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using WfuiListBox = ErikwnkWFUI.Controls.ListBox;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

/// <summary>
/// The item text is clean through the buffer it is painted with: as in a buffer of the screen's kind (on a Bitmap the text smoothing came out
/// heavy and smeared), and at the item's place.
/// </summary>
public class ListBoxTextSmoothingTests
{
    [Fact]
    public void AnItem_IsPaintedCleanly_AtItsPlace()
    {
        using WfuiListBox list = (WfuiListBox)UIStyles.ListBoxes.CreateStandard();
        list.Size = new Size(260, 120);
        list.Items.Add("A wide item text, mmm WWW 1234");
        list.CreateControl();

        Rectangle atOrigin = new Rectangle(0, 0, 250, 30);
        Rectangle lower = new Rectangle(0, 40, 250, 30);
        using Bitmap painted = new Bitmap(250, 80, PixelFormat.Format24bppRgb);
        using Bitmap expected = new Bitmap(250, 30, PixelFormat.Format24bppRgb);

        using (Graphics g = Graphics.FromImage(painted))
            list.InvokePrivate("OnDrawItem", new DrawItemEventArgs(g, list.Font, lower, 0, DrawItemState.None));

        using (Graphics g = Graphics.FromImage(expected))
        using (BufferedGraphicsContext context = new BufferedGraphicsContext())
        using (BufferedGraphics buffer = context.Allocate(g, atOrigin))
        {
            list.InvokePrivate("DrawItemTo", buffer.Graphics, new DrawItemEventArgs(g, list.Font, atOrigin, 0, DrawItemState.None), atOrigin);
            buffer.Render(g);
        }

        int different = 0;

        for (int x = 0; x < atOrigin.Width; x++)
        {
            for (int y = 0; y < atOrigin.Height; y++)
            {
                if (painted.GetPixel(x, lower.Y + y) != expected.GetPixel(x, y))
                    different++;
            }
        }

        Assert.Equal(0, different);
    }
}
