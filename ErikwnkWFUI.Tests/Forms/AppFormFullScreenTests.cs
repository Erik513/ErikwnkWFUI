using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>A window can be maximized (the work area of the screen) or full screen (the whole screen, the taskbar too).</summary>
[Collection(AccentColorTestCollection.Name)]
public class AppFormFullScreenTests : IDisposable
{
    private readonly AppFormHost _host = new AppFormHost();

    public void Dispose()
    {
        _host.Dispose();
    }

    [Fact]
    public void Maximized_CoversTheWorkArea_AndFullScreen_TheWholeScreen_AndBackAgain()
    {
        AppForm form = _host.Show(new AppForm(FormOptions.CreateStandard("Window")));
        Rectangle normal = form.Bounds;
        Screen screen = Screen.FromControl(form);
        int raised = 0;
        form.FullScreenChanged += (_, _) => raised++;

        form.WindowState = FormWindowState.Maximized;
        TestPictures.Pump(60);
        Assert.Equal(screen.WorkingArea.Size, form.Bounds.Size);
        Assert.False(form.FullScreen);

        form.FullScreen = true;
        TestPictures.Pump(60);
        Assert.True(form.FullScreen);
        Assert.Equal(FormWindowState.Maximized, form.WindowState);
        Assert.Equal(screen.Bounds.Size, form.Bounds.Size);
        Assert.False(form.TitleBar.Visible);

        form.FullScreen = false;
        TestPictures.Pump(60);
        Assert.Equal(FormWindowState.Maximized, form.WindowState);
        Assert.Equal(screen.WorkingArea.Size, form.Bounds.Size);
        Assert.True(form.TitleBar.Visible);

        form.WindowState = FormWindowState.Normal;
        TestPictures.Pump(60);
        form.ToggleFullScreen();
        TestPictures.Pump(60);
        Assert.Equal(screen.Bounds.Size, form.Bounds.Size);

        form.ToggleFullScreen();
        TestPictures.Pump(60);
        Assert.Equal(FormWindowState.Normal, form.WindowState);
        Assert.Equal(normal.Size, form.Bounds.Size);
        Assert.Equal(4, raised);
    }

    [Fact]
    public void EntryVersionText_IsTheVersionOfTheProgramInTheFormOfTheSettingsWindow()
    {
        Assert.Equal(FormOptions.CreateSettings("Settings").VersionText, FormOptions.EntryVersionText);
    }

    [Fact]
    public void TheFullScreenPlacement_IsTheWholeScreenFromItsCorner()
    {
        Assert.Equal(new Rectangle(0, 0, 1920, 1080), AppForm.GetFullScreenPlacement(new Rectangle(-1920, 0, 1920, 1080)));
    }
}
