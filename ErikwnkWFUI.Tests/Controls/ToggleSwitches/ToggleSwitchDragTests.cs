using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.ToggleSwitches;

[Collection(AccentColorTestCollection.Name)]
public class ToggleSwitchDragTests
{
    private static void Mouse(ToggleSwitch toggle, string method, int x)
    {
        toggle.InvokePrivate(method, new MouseEventArgs(MouseButtons.Left, 1, x, toggle.Height / 2, 0));
    }

    private static void Pull(ToggleSwitch toggle, int from, int to)
    {
        Mouse(toggle, "OnMouseDown", from);
        Mouse(toggle, "OnMouseMove", to);
        Mouse(toggle, "OnMouseUp", to);
    }

    [Theory]
    [InlineData(false, 10, 40, true)]
    [InlineData(true, 40, 5, false)]
    [InlineData(false, 10, 16, false)]     // not far enough: back
    [InlineData(true, 30, 90, true)]       // pulled further in its own direction, and beyond the edge
    [InlineData(false, 30, 200, true)]     // let go outside the switch
    public void TheEndTheKnobIsNearerToCounts(bool before, int from, int to, bool after)
    {
        using ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(before);
        int changes = 0;
        toggle.CheckedChanged += (s, e) => changes++;

        Pull(toggle, from, to);

        Assert.Equal(after, toggle.Checked);
        Assert.Equal(before == after ? 0 : 1, changes);
        Assert.Equal(after ? 1.0 : 0.0, toggle.GetPrivateField<double>("_position"));
    }

    [Fact]
    public void TheKnobFollowsTheMouse_AlsoAfterItHasLeftTheSwitch()
    {
        using ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(false);

        Mouse(toggle, "OnMouseDown", 10);
        Mouse(toggle, "OnMouseMove", 20);
        toggle.InvokePrivate("OnMouseLeave", EventArgs.Empty);
        double half = toggle.GetPrivateField<double>("_position");
        Mouse(toggle, "OnMouseMove", 60);

        Assert.InRange(half, 0.2, 0.8);
        Assert.Equal(1.0, toggle.GetPrivateField<double>("_position"));
    }

    [Fact]
    public void APressThatHardlyMoves_IsAClick()
    {
        using ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(false);

        Pull(toggle, 10, 11);

        Assert.True(toggle.Checked);
    }

    [Theory]
    [InlineData(UICorners.Square, true, false)]
    [InlineData(UICorners.Slight, false, false)]
    [InlineData(UICorners.Round, false, true)]
    public void TheShapeFollowsTheCorners(UICorners corners, bool sharp, bool pill)
    {
        using ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(true);
        toggle.BackColor = Color.Black;
        toggle.SetCorners(corners);
        using var picture = new Bitmap(toggle.Width, toggle.Height);

        toggle.DrawToBitmap(picture, toggle.ClientRectangle);

        Color corner = picture.GetPixel(2, 2);                      // the corner of the track
        Color nearCorner = picture.GetPixel(5, 3);                  // beside it, inside all shapes but the pill
        Assert.Equal(sharp, corner.ToArgb() != Color.Black.ToArgb());
        Assert.Equal(pill, nearCorner.ToArgb() == Color.Black.ToArgb());
    }
}
