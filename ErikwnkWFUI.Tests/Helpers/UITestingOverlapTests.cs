using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Helpers;

/// <summary>Controls that overlap stand in the picture of UITesting.Render as on the screen: the front one on top.</summary>
public class UITestingOverlapTests
{
    [Fact]
    public void TheFrontControl_IsOnTop_AlsoInsideAControlThatOverlapsItself_AndNothingLeavesItsParent()
    {
        using var form = UIStyles.Forms.CreateStandard("p", size: new Size(300, 160));
        var panel = new Panel { Bounds = new Rectangle(10, 10, 200, 70), BackColor = Color.Gray };
        var front = new Panel { Bounds = new Rectangle(20, 10, 80, 40), BackColor = Color.Lime };
        var back = new Panel { Bounds = new Rectangle(0, 0, 260, 30), BackColor = Color.Red };
        var innerFront = new Panel { Bounds = new Rectangle(0, 0, 40, 20), BackColor = Color.Blue };
        var innerBack = new Panel { Bounds = new Rectangle(0, 0, 80, 40), BackColor = Color.Yellow };
        front.Controls.Add(innerFront);
        front.Controls.Add(innerBack);
        panel.Controls.Add(front);
        panel.Controls.Add(back);
        form.ContentPanel.Controls.Add(panel);

        using Bitmap picture = UITesting.Render(form);

        Point origin = form.PointToClient(panel.PointToScreen(Point.Empty));
        int At(int x, int y) => picture.GetPixel(origin.X + x, origin.Y + y).ToArgb();

        Assert.Equal(Color.Blue.ToArgb(), At(30, 20));
        Assert.Equal(Color.Yellow.ToArgb(), At(90, 40));
        Assert.Equal(Color.Red.ToArgb(), At(150, 10));

        // (The red one is wider than its panel.)
        Assert.NotEqual(Color.Red.ToArgb(), At(230, 10));
    }
}
