using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TitleBar;

/// <summary>
/// The title bar of a window that was never shown (the picture of UITesting.Render): Control.Visible is false for everything in it, and the
/// bar must lay out its logo and its buttons all the same.
/// </summary>
public class TitleBarRenderTests
{
    [Fact]
    public void ThePictureOfAWindowThatWasNeverShown_HasTheLogoAndTheButtonsInTheirPlaces()
    {
        using Bitmap logo = new Bitmap(32, 32);

        using (Graphics graphics = Graphics.FromImage(logo))
            graphics.Clear(Color.Lime);

        using ErikwnkWFUI.Forms.AppForm form = UIStyles.Forms.CreateStandard("Title", icon: logo, size: new Size(500, 160));

        Assert.True(form.TitleBar.ShowCloseButton);
        Assert.True(form.TitleBar.ShowMaximizeButton);
        Assert.True(form.TitleBar.ShowMinimizeButton);

        using Bitmap picture = UITesting.Render(form);

        ErikwnkWFUI.Controls.TitleBarControl bar = form.TitleBar;
        Button close = bar.GetPrivateField<Button>("_closeButton")!;
        Button minimize = bar.GetPrivateField<Button>("_minimizeButton")!;
        PictureBox icon = bar.GetPrivateField<PictureBox>("_iconPictureBox")!;

        Assert.Equal(bar.Width, close.Right);
        Assert.Equal(close.Left - 2 * close.Width, minimize.Left - 0);

        Color middleOfTheLogo = picture.GetPixel(bar.Left + icon.Left + icon.Width / 2, bar.Top + icon.Top + icon.Height / 2);
        Assert.Equal(Color.Lime.ToArgb(), middleOfTheLogo.ToArgb());
    }

    [Fact]
    public void AButtonThatIsSwitchedOff_IsNotCounted_BeforeTheWindowIsShownEither()
    {
        using ErikwnkWFUI.Forms.AppForm form = UIStyles.Forms.CreateStandard("Title");

        form.TitleBar.ShowMaximizeButton = false;

        Assert.False(form.TitleBar.ShowMaximizeButton);
        Assert.True(form.TitleBar.ShowCloseButton);
    }
}
