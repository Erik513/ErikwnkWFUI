using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Controls.ToastForms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary><c>AppForm.UseSizeFor</c>: a size of its own for each view, next to the size of the window.</summary>
[Collection(AccentColorTestCollection.Name)]
public class AppFormViewSizeTests : ToastTestBase
{
    private static readonly Size Own = new Size(500, 300);
    private static readonly Size Large = new Size(700, 420);

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-viewsize-" + Guid.NewGuid().ToString("N"));

    public AppFormViewSizeTests()
    {
        WindowPlacementStore.Directory = _folder;
    }

    public override void Dispose()
    {
        WindowPlacementStore.Directory = null;

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);

        base.Dispose();
    }

    private static AppForm Window(string? key = null)
    {
        AppForm form = new AppForm(new FormOptions { Title = "Window" }) { RememberBoundsKey = key, StartPosition = FormStartPosition.Manual, Size = Own };
        form.Location = new Point(100, 100);

        return form;
    }

    private static Point Middle(Form form)
    {
        return new Point(form.Left + form.Width / 2, form.Top + form.Height / 2);
    }

    [Fact]
    public void AView_StartsWithTheGivenSize_AroundTheSameMiddle_AndTheOwnSizeComesBack()
    {
        using AppForm form = Window();
        form.Show();
        Point middle = Middle(form);

        form.UseSizeFor("page", Large);
        Assert.Equal(Large, form.Size);
        Assert.InRange(Middle(form).X, middle.X - 110, middle.X + 110);

        form.UseSizeFor(null);
        Assert.Equal(Own, form.Size);
    }

    [Fact]
    public void AViewWithNothingKept_HasTheOwnSize_AndIsKeptOnlyOnceItIsChanged()
    {
        using (AppForm form = Window())
        {
            form.Show();
            form.UseSizeFor("untouched");
            Assert.Equal(Own, form.Size);
            form.UseSizeFor("changed");
            form.Size = Large;
            form.UseSizeFor(null);
        }

        using AppForm next = Window();
        next.Show();
        next.UseSizeFor("changed");
        Assert.Equal(Large, next.Size);
        next.UseSizeFor("untouched");
        Assert.Equal(Own, next.Size);
        Assert.False(File.Exists(Path.Combine(_folder, "view.untouched.txt")));
    }

    [Fact]
    public void ClosedWhileShowingAView_TheWindowKeepsItsOwnSize_AndTheViewItsOwn()
    {
        using (AppForm form = Window("main"))
        {
            form.Show();
            form.UseSizeFor("page");
            form.Size = Large;
            form.Close();
        }

        using AppForm next = Window("main");
        next.Show();
        Assert.Equal(Own, next.Size);
        next.UseSizeFor("page");
        Assert.Equal(Large, next.Size);
    }

    [Fact]
    public void AskedBeforeTheWindowIsShown_OrWhileMinimized_TheSizeFollows()
    {
        using AppForm form = Window();
        form.UseSizeFor("page", Large);
        form.Show();
        Assert.Equal(Large, form.Size);

        form.WindowState = FormWindowState.Minimized;
        form.UseSizeFor(null);
        form.WindowState = FormWindowState.Normal;
        Application.DoEvents();
        Assert.Equal(Own, form.Size);
    }

    [Fact]
    public void AskedInFullScreen_TheSizeFollows_WhenItEnds()
    {
        using AppForm form = Window();
        form.Show();
        form.FullScreen = true;

        form.UseSizeFor("page", Large);
        form.FullScreen = false;

        Assert.Equal(Large, form.Size);
    }
}
