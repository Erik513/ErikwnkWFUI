using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;

namespace ErikwnkWFUI.Tests.Styles;

public class UICornersTests : IDisposable
{
    public void Dispose()
    {
        UIStyles.Corners = UICorners.Square;
    }

    private static AppForm Window(UICorners? corners = null)
    {
        AppForm form = new AppForm(new FormOptions { Title = "Window", Corners = corners });
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(100, 100);
        form.Size = new Size(400, 300);

        return form;
    }

    [Fact]
    public void Square_IsTheDefault_ForControlsAndWindows()
    {
        using Button button = new Button();
        using AppForm form = Window();

        Assert.Equal(UICorners.Square, UIStyles.Corners);
        Assert.Equal(UICorners.Square, button.GetCorners());
        Assert.Equal(1, CornerSettings.WindowPreference(form));
    }

    [Fact]
    public void AControlFollowsTheProgram_UntilItHasCornersOfItsOwn()
    {
        using Button follows = new Button();
        using Button own = new Button();
        own.SetCorners(UICorners.Square);

        UIStyles.Corners = UICorners.Round;

        Assert.Equal(UICorners.Round, follows.GetCorners());
        Assert.Equal(UICorners.Square, own.GetCorners());

        own.SetCorners(null);
        Assert.Equal(UICorners.Round, own.GetCorners());
    }

    [Theory]
    [InlineData(UICorners.Slight, 3)]
    [InlineData(UICorners.Round, 2)]
    public void AWindow_AsksWindowsForTheRadius_AndForNoneWhileMaximized(UICorners corners, int preference)
    {
        UIStyles.Corners = corners;
        using AppForm form = Window();
        form.Show();

        Assert.Equal(preference, CornerSettings.WindowPreference(form));

        form.WindowState = FormWindowState.Maximized;
        Assert.Equal(1, CornerSettings.WindowPreference(form));
    }

    [Fact]
    public void TheOptionsOfAWindow_WinOverTheProgram()
    {
        UIStyles.Corners = UICorners.Round;
        using AppForm form = Window(UICorners.Square);

        Assert.Equal(1, CornerSettings.WindowPreference(form));
    }

    [Fact]
    public void AWindowWithTheFrameOfWindows_IsLeftToWindows_UntilSomethingIsAskedFor()
    {
        using Form form = new Form();

        Assert.Equal(0, CornerSettings.WindowPreference(form));
        form.SetCorners(UICorners.Square);
        Assert.Equal(1, CornerSettings.WindowPreference(form));
    }

    [Fact]
    public void ChangingTheCorners_TellsWhatListensForTheTheme()
    {
        int told = 0;
        EventHandler count = (sender, e) => told++;
        ErikwnkWFUI.Styles.UIColors.ThemeChanged += count;

        try
        {
            UIStyles.Corners = UICorners.Slight;
            UIStyles.Corners = UICorners.Slight;
        }
        finally
        {
            ErikwnkWFUI.Styles.UIColors.ThemeChanged -= count;
        }

        Assert.Equal(1, told);
    }
}
