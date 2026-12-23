using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;
using Split = ErikwnkWFUI.Controls.SplitContainer;

namespace ErikwnkWFUI.Tests.Controls.Panels;

/// <summary>The centered block and the divided view.</summary>
[Collection(AccentColorTestCollection.Name)]
public class CenteredAndSplitTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-tests-" + Guid.NewGuid().ToString("N"));
    private readonly string? _before = WindowPlacementStore.Directory;
    private readonly Form _form;

    public CenteredAndSplitTests()
    {
        Directory.CreateDirectory(_folder);
        WindowPlacementStore.Directory = _folder;
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 300)
        };
    }

    public void Dispose()
    {
        _form.Dispose();
        WindowPlacementStore.Directory = _before;
        Directory.Delete(_folder, true);
    }

    private static Panel Box(int width, int height) => new Panel { Size = new Size(width, height), Margin = new Padding(4) };

    [Fact]
    public void TheBlock_StaysInTheMiddle_AndAHiddenControlTakesNoRoom()
    {
        Panel first = Box(100, 20), second = Box(60, 30);
        var panel = UIStyles.Panels.CreateCentered(first, second);
        _form.Controls.Add(panel);
        _form.Show();

        foreach (Size size in new[] { new Size(400, 300), new Size(600, 200) })
        {
            _form.ClientSize = size;
            Assert.Equal((size.Width - 100) / 2, first.Left);
            Assert.Equal((size.Width - 60) / 2, second.Left);
            Assert.Equal((size.Height - 66) / 2 + 4, first.Top);
            Assert.Equal(first.Bottom + 8, second.Top);
        }

        first.Visible = false;
        Assert.Equal((200 - 38) / 2 + 4, second.Top);
    }

    [Fact]
    public void ARow_IsSideBySide_AndATooSmallPanelScrolls()
    {
        Panel first = Box(100, 20), second = Box(100, 40);
        var panel = UIStyles.Panels.CreateCenteredRow(first, second);
        _form.Controls.Add(panel);
        _form.Show();

        Assert.Equal(first.Right + 8, second.Left);
        Assert.Equal(first.Top + first.Height / 2, second.Top + second.Height / 2);

        _form.ClientSize = new Size(120, 100);
        Assert.True(panel.HorizontalScroll.Visible);
        Assert.Equal(4, first.Left);
    }

    private Split Shown(string? key, FixedPanel fixedPanel = FixedPanel.None)
    {
        Split view = UIStyles.SplitContainers.CreateStandard(rememberKey: key);
        view.FixedPanel = fixedPanel;
        _form.Controls.Add(view);
        _form.Show();
        Application.DoEvents();

        return view;
    }

    private static void Drag(Split view, int to)
    {
        int x = view.SplitterRectangle.X + 2;
        view.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, 50, 0));
        view.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, to + 2, 50, 0));
        view.InvokePrivate("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, to + 2, 50, 0));
    }

    [Fact]
    public void TheDivider_FollowsTheMouse_WithinTheSmallestSizes()
    {
        Split view = Shown(null);

        Drag(view, 250);
        Assert.Equal(250, view.SplitterDistance);
        Assert.False(view.IsSplitterFixed);

        Drag(view, 5000);
        Assert.Equal(view.Width - view.Panel2MinSize - view.SplitterWidth, view.SplitterDistance);
    }

    [Fact]
    public void ThePlace_IsKeptOverAStart()
    {
        Split view = Shown("tests.split", FixedPanel.Panel1);
        Drag(view, 130);
        view.Dispose();

        Split again = Shown("tests.split", FixedPanel.Panel1);

        Assert.Equal(130, again.SplitterDistance);
    }
}
