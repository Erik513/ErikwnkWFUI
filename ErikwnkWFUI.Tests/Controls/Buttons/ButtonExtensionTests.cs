using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

public class ButtonExtensionTests
{
    private static Form Host(Button button)
    {
        var form = new Form { BackColor = Color.FromArgb(10, 200, 30) };
        form.Controls.Add(button);
        _ = form.Handle;
        _ = button.Handle;

        return form;
    }

    private static Color CornerPixel(Button button)
    {
        using var picture = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(picture, new Rectangle(Point.Empty, button.Size));

        return picture.GetPixel(0, 0);
    }

    [Fact]
    public void RunBusy_DisablesTheButtonWhileTheWorkRuns_AndASecondCallDoesNothing()
    {
        var button = UIStyles.Buttons.CreateStandard("Save");
        using var form = Host(button);
        var work = new TaskCompletionSource<bool>();
        int size = button.Width;
        int calls = 0;

        Task running = button.RunBusy(() => { calls++; return work.Task; });

        Assert.True(button.IsBusy());
        Assert.False(button.Enabled);
        Assert.Equal(size, button.Width);
        Assert.True(button.RunBusy(() => { calls++; return Task.CompletedTask; }).IsCompleted);
        Assert.Equal(1, calls);

        work.SetResult(true);
        Assert.True(SpinWaitWithEvents(() => running.IsCompleted));
        Assert.False(button.IsBusy());
        Assert.True(button.Enabled);
    }

    private static bool SpinWaitWithEvents(Func<bool> done)
    {
        for (int i = 0; i < 500 && !done(); i++)
        {
            Application.DoEvents();
            Thread.Sleep(2);
        }

        return done();
    }

    [Fact]
    public void RunBusy_WhenTheWorkFails_EnablesTheButtonAgain_AndPassesTheFailureOn()
    {
        var button = UIStyles.Buttons.CreateStandard("Save");
        using var form = Host(button);

        Task running = button.RunBusy(() => Task.FromException(new InvalidOperationException("no")));

        Assert.True(running.IsFaulted);
        Assert.False(button.IsBusy());
        Assert.True(button.Enabled);
    }

    [Fact]
    public void RunBusy_LeavesADisabledButtonDisabled()
    {
        var button = UIStyles.Buttons.CreateStandard("Save");
        button.Enabled = false;
        using var form = Host(button);

        button.RunBusy(() => Task.CompletedTask);

        Assert.False(button.Enabled);
    }

    [Fact]
    public void AttachMenu_MakesRoomForTheArrow_AndNullGivesItBack()
    {
        var button = UIStyles.Buttons.CreateStandard("Export");
        using var form = Host(button);
        using var menu = UIStyles.ContextMenuStrips.CreateStandard();
        int width = button.Width;
        int right = button.Padding.Right;

        button.AttachMenu(menu);
        button.AttachMenu(menu);

        Assert.True(button.Padding.Right > right);
        Assert.True(button.Width >= width);

        button.AttachMenu(null);

        Assert.Equal(right, button.Padding.Right);
    }

    [Fact]
    public void AttachMenu_AClickOpensTheMenu()
    {
        var button = UIStyles.Buttons.CreateStandard("Export");
        using var form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
        form.Controls.Add(button);
        form.Show();
        using var menu = UIStyles.ContextMenuStrips.CreateStandard();
        menu.Items.Add("A");
        button.AttachMenu(menu);

        button.PerformClick();

        Assert.True(menu.Visible);
        Assert.Same(button, menu.SourceControl);
        menu.Close();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoundedCorners_ShowWhatLiesBehindTheButton_SquareOnesDoNot(bool symbol)
    {
        var button = symbol ? UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Add) : UIStyles.Buttons.CreatePrimary("Save");
        using var form = Host(button);

        button.SetCorners(UICorners.Square);
        Assert.NotEqual(form.BackColor.ToArgb(), CornerPixel(button).ToArgb());

        button.SetCorners(UICorners.Round);
        Assert.Equal(form.BackColor.ToArgb(), CornerPixel(button).ToArgb());
    }
}
