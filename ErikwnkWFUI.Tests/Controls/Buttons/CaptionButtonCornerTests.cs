using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

public class CaptionButtonCornerTests
{
    [Fact]
    public void TheButtonsOfATitleBar_StaySquare_WhateverTheCornersAre()
    {
        using var form = new Form { BackColor = Color.FromArgb(10, 200, 30) };
        var button = ErikwnkWFUI.Factories.UIButtonFactory.CreateCaptionButton(
            "X", "", new Size(46, 30), () => Color.FromArgb(40, 40, 40), null, true);
        form.Controls.Add(button);
        _ = form.Handle;
        button.SetCorners(UICorners.Round);

        using var picture = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(picture, new Rectangle(Point.Empty, button.Size));

        Assert.NotEqual(form.BackColor.ToArgb(), picture.GetPixel(0, 0).ToArgb());
    }
}
