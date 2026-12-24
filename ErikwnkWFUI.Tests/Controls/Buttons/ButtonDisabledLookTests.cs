using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

// A disabled button keeps its picture and its layout: only the colors are dimmed.
public class ButtonDisabledLookTests
{
    private static Bitmap Orange()
    {
        Bitmap picture = new Bitmap(16, 16);
        using Graphics g = Graphics.FromImage(picture);
        g.FillRectangle(Brushes.Orange, 0, 0, 16, 16);

        return picture;
    }

    // The smallest rectangle around what differs from the fill, the outline left out.
    private static Rectangle Ink(Button button)
    {
        using Bitmap drawn = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(drawn, new Rectangle(0, 0, button.Width, button.Height));
        Color fill = drawn.GetPixel(4, 4);
        int left = int.MaxValue, top = int.MaxValue, right = -1, bottom = -1;

        for (int x = 3; x < drawn.Width - 3; x++)
        {
            for (int y = 3; y < drawn.Height - 3; y++)
            {
                Color pixel = drawn.GetPixel(x, y);

                if (Math.Abs(pixel.R - fill.R) + Math.Abs(pixel.G - fill.G) + Math.Abs(pixel.B - fill.B) <= 24)
                    continue;

                left = Math.Min(left, x);
                top = Math.Min(top, y);
                right = Math.Max(right, x);
                bottom = Math.Max(bottom, y);
            }
        }

        return Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
    }

    private static void AssertSamePlace(Button button)
    {
        using Form form = new Form { ClientSize = new Size(300, 100) };
        form.Controls.Add(button);
        button.CreateControl();
        Rectangle enabled = Ink(button);

        button.Enabled = false;
        Rectangle disabled = Ink(button);

        Assert.InRange(disabled.Left, enabled.Left - 2, enabled.Left + 2);
        Assert.InRange(disabled.Right, enabled.Right - 2, enabled.Right + 2);
        Assert.InRange(disabled.Top, enabled.Top - 2, enabled.Top + 2);
        Assert.InRange(disabled.Bottom, enabled.Bottom - 2, enabled.Bottom + 2);
    }

    [Theory]
    [InlineData(ContentAlignment.MiddleLeft)]
    [InlineData(ContentAlignment.MiddleRight)]
    [InlineData(ContentAlignment.TopCenter)]
    [InlineData(ContentAlignment.BottomLeft)]
    public void Disabled_KeepsTheAlignmentOfTheText(ContentAlignment alignment)
    {
        Button button = UIStyles.Buttons.CreateStandard("Save", "", new Size(160, 60));
        button.TextAlign = alignment;

        AssertSamePlace(button);
    }

    [Theory]
    [InlineData(TextImageRelation.ImageBeforeText)]
    [InlineData(TextImageRelation.ImageAboveText)]
    [InlineData(TextImageRelation.TextBeforeImage)]
    [InlineData(TextImageRelation.Overlay)]
    public void Disabled_KeepsThePictureBesideTheText(TextImageRelation relation)
    {
        using Bitmap picture = Orange();
        Button button = UIStyles.Buttons.CreatePrimary("Save", "", new Size(160, 60));
        button.Image = picture;
        button.ImageAlign = ContentAlignment.MiddleLeft;
        button.TextImageRelation = relation;

        AssertSamePlace(button);
    }

    [Fact]
    public void Disabled_ShowsThePictureGrayed()
    {
        using Bitmap picture = Orange();
        Button button = UIStyles.Buttons.CreateStandard("Save", "", new Size(160, 40));
        button.Image = picture;
        button.ImageAlign = ContentAlignment.MiddleLeft;
        using Form form = new Form { ClientSize = new Size(300, 100) };
        form.Controls.Add(button);
        button.Enabled = false;

        using Bitmap drawn = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(drawn, new Rectangle(Point.Empty, button.Size));
        int colored = 0, grays = 0;
        Color fill = drawn.GetPixel(4, 4);

        for (int x = 3; x < 30; x++)
        {
            for (int y = 3; y < drawn.Height - 3; y++)
            {
                Color pixel = drawn.GetPixel(x, y);

                if (pixel.GetSaturation() > 0.5f && pixel.GetBrightness() > 0.3f)
                    colored++;
                else if (pixel.ToArgb() != fill.ToArgb())
                    grays++;
            }
        }

        Assert.Equal(0, colored);
        Assert.True(grays > 100, $"Only {grays} pixels of the picture are there.");
    }
}
