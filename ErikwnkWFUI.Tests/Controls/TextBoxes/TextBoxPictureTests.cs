using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The picture of UITesting.Render: the hint of an empty box stands in it once, not twice a few pixels apart.</summary>
public class TextBoxPictureTests
{
    // How big the letters in the box are in the picture of a window that was never shown.
    private static Size InkOf(string text, string placeholder)
    {
        using ErikwnkWFUI.Forms.AppForm form = UIStyles.Forms.CreateStandard("p", size: new Size(320, 100));
        TextBox box = UIStyles.TextBoxes.CreateStandard(text, placeholder);
        box.SetBounds(20, 20, 250, 28);
        form.ContentPanel.Controls.Add(box);

        using Bitmap picture = UITesting.Render(form);

        Point origin = form.PointToClient(box.PointToScreen(Point.Empty));
        Color back = picture.GetPixel(origin.X + box.Width - 10, origin.Y + box.Height / 2);
        Rectangle ink = Rectangle.Empty;

        for (int x = 3; x < box.Width / 2; x++)
        {
            for (int y = 3; y < box.Height - 3; y++)
            {
                if (picture.GetPixel(origin.X + x, origin.Y + y) == back)
                    continue;

                Rectangle pixel = new Rectangle(x, y, 1, 1);
                ink = ink.IsEmpty ? pixel : Rectangle.Union(ink, pixel);
            }
        }

        return ink.Size;
    }

    [Fact]
    public void TheHint_IsInThePictureOnce_AsBigAsTheSameWordsAsText()
    {
        Assert.Equal(InkOf("HHHH", ""), InkOf("", "HHHH"));
    }
}
