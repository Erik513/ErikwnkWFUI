using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Helpers;

/// <summary>UITesting.Render: a picture of a window or a control without showing it.</summary>
[Collection(AccentColorTestCollection.Name)]
public class UITestingTests : IDisposable
{
    public void Dispose()
    {
        UIColors.ApplyTheme(UIThemes.Dark);
    }

    private static int DistinctColors(Bitmap picture)
    {
        HashSet<int> colors = new HashSet<int>();

        for (int y = 0; y < picture.Height; y += 2)
        {
            for (int x = 0; x < picture.Width; x += 2)
                colors.Add(picture.GetPixel(x, y).ToArgb());
        }

        return colors.Count;
    }

    [Fact]
    public void AWindowThatWasNeverShown_IsPrintedWithItsTitleBarAndItsControls_AndStaysHidden()
    {
        using AppForm form = new AppForm(FormOptions.CreateStandard("A window to look at"));
        form.ClientSize = new Size(420, 260);
        Button button = UIStyles.Buttons.CreatePrimary("Press me");
        button.Location = new Point(20, 60);
        form.ContentPanel.Controls.Add(button);

        using Bitmap picture = UITesting.Render(form);

        Assert.Equal(form.Width, picture.Width);
        Assert.Equal(form.Height, picture.Height);
        Assert.False(form.Visible, "the window was not shown");
        Assert.True(DistinctColors(picture) > 6, "the picture shows the title bar, the content and the button");

        // The button of the content is in the picture: its fill is the accent.
        // (Where the button is in the window: asked of the form, which has been laid out by the print.)
        Point onButton = form.PointToClient(button.PointToScreen(new Point(10, 6)));
        Assert.Equal(button.BackColor.ToArgb(), picture.GetPixel(onButton.X, onButton.Y).ToArgb());
    }

    [Fact]
    public void AControl_IsPrintedInItsOwnSize_AndSavedAsAPngFile()
    {
        using Label label = UIStyles.Labels.CreateStandard("Hello");
        label.AutoSize = false;
        label.Size = new Size(120, 30);

        string path = Path.Combine(Path.GetTempPath(), "uitesting-" + Guid.NewGuid().ToString("N"), "label.png");

        try
        {
            UITesting.Render(label, path);

            using Bitmap saved = new Bitmap(path);
            Assert.Equal(new Size(120, 30), saved.Size);
        }
        finally
        {
            Directory.Delete(Path.GetDirectoryName(path)!, true);
        }
    }

    [Fact]
    public void ANullControlOrAnEmptyPath_IsRefused()
    {
        Assert.Throws<ArgumentNullException>(() => UITesting.Render(null!));
        using Label label = UIStyles.Labels.CreateStandard("x");
        Assert.Throws<ArgumentException>(() => UITesting.Render(label, ""));
    }
}
