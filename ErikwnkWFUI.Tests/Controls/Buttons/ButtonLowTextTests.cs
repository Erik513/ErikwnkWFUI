using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>A low button with text shows its letters whole, descenders included.</summary>
public class ButtonLowTextTests
{
    // How many rows, from the first to the last one with ink, the text takes inside the frame.
    private static int InkHeight(int height)
    {
        using Button button = UIStyles.Buttons.CreateStandard("Sign out gjy", "", new Size(120, height));
        button.CreateControl();

        using Bitmap picture = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(picture, new Rectangle(Point.Empty, button.Size));

        int first = -1;
        int last = -1;

        for (int y = 2; y < picture.Height - 2; y++)
        {
            for (int x = 2; x < picture.Width - 2; x++)
            {
                if (picture.GetPixel(x, y).GetBrightness() < 0.5f)
                    continue;

                if (first < 0)
                    first = y;

                last = y;
                break;
            }
        }

        return last - first + 1;
    }

    [Theory]
    [InlineData(20)]
    [InlineData(22)]
    [InlineData(24)]
    public void TheTextOfALowButton_IsAsHighAsThatOfATallOne(int height)
    {
        Assert.InRange(InkHeight(height), InkHeight(36) - 1, InkHeight(36) + 1);
    }
}
