using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using Tabs = ErikwnkWFUI.Controls.TabControl;

namespace ErikwnkWFUI.Tests.Controls.TabControl;

/// <summary>Dragging a tab to another place and closing one with the middle button.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TabControlMoveTests : IDisposable
{
    private readonly Form _form;
    private readonly Tabs _tabs;
    private readonly TabPage[] _pages;

    public TabControlMoveTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(600, 300)
        };
        _tabs = UIStyles.TabControls.CreateStandard();
        _tabs.Dock = DockStyle.Fill;
        _pages = new[] { new TabPage("One"), new TabPage("A much longer second tab"), new TabPage("Three") };
        _tabs.TabPages.AddRange(_pages);
        _form.Controls.Add(_tabs);
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private Point Middle(int index)
    {
        Rectangle rect = _tabs.GetTabRect(index);

        return new Point(rect.Left + rect.Width / 2, rect.Top + rect.Height / 2);
    }

    private void Mouse(string name, MouseButtons button, Point at)
    {
        MethodInfo method = typeof(Tabs).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!;
        method.Invoke(_tabs, new object[] { new MouseEventArgs(button, 1, at.X, at.Y, 0) });
    }

    private void Drag(int from, Point to, MouseButtons button = MouseButtons.Left)
    {
        Mouse("OnMouseDown", button, Middle(from));
        Mouse("OnMouseMove", button, to);
        Mouse("OnMouseMove", button, to);
        Mouse("OnMouseUp", button, to);
    }

    private string Order() => string.Join(",", _tabs.TabPages.Cast<TabPage>().Select(page => Array.IndexOf(_pages, page)));

    [Theory]
    [InlineData(0, 2, "1,2,0")]
    [InlineData(2, 0, "2,0,1")]
    [InlineData(1, 0, "1,0,2")]
    public void ADraggedTab_GoesThere_AndStaysSelected(int from, int to, string order)
    {
        _tabs.SelectedIndex = from;
        TabPage dragged = _tabs.TabPages[from];
        var moves = new List<string>();
        int selections = 0;
        _tabs.TabMoved += (s, e) => moves.Add(e.OldIndex + ">" + e.NewIndex);
        _tabs.SelectedIndexChanged += (s, e) => selections++;
        Rectangle target = _tabs.GetTabRect(to);
        Point end = new Point(to > from ? target.Right - 3 : target.Left + 3, target.Top + 5);

        Drag(from, end);

        Assert.Equal(order, Order());
        Assert.Same(dragged, _tabs.SelectedTab);
        Assert.True(dragged.Visible);
        Assert.Equal(new[] { from + ">" + to }, moves);
        Assert.Equal(0, selections);
    }

    [Fact]
    public void JustReachingAWiderNeighbor_DoesNotSwapYet()
    {
        _tabs.SelectedIndex = 0;

        Drag(0, new Point(_tabs.GetTabRect(1).Left + 3, Middle(1).Y));

        Assert.Equal("0,1,2", Order());
    }

    [Fact]
    public void SwitchedOff_NothingMoves()
    {
        _tabs.AllowUserToReorderTabs = false;

        Drag(0, new Point(_tabs.GetTabRect(2).Right - 3, Middle(2).Y));

        Assert.Equal("0,1,2", Order());
    }

    [Fact]
    public void MoveTab_PutsAPageElsewhere_AndALockStays()
    {
        _tabs.SetTabClosable(_pages[2], false);
        _tabs.SelectedIndex = 1;

        _tabs.MoveTab(_pages[2], 0);

        Assert.Equal("2,0,1", Order());
        Assert.Same(_pages[1], _tabs.SelectedTab);
        Assert.Equal(0, _pages[2].ImageIndex);
        Assert.Throws<ArgumentOutOfRangeException>(() => _tabs.MoveTab(_pages[0], 3));
    }

    [Fact]
    public void TheMiddleButton_ClosesATab_UnlessItIsLocked_OrSwitchedOff()
    {
        _tabs.SetTabClosable(_pages[2], false);
        Drag(2, Middle(2), MouseButtons.Middle);
        Assert.Equal(3, _tabs.TabCount);

        _tabs.CloseTabOnMiddleClick = false;
        Drag(1, Middle(1), MouseButtons.Middle);
        Assert.Equal(3, _tabs.TabCount);

        _tabs.CloseTabOnMiddleClick = true;
        int asked = 0;
        _tabs.TabClosing += (s, e) => asked++;
        Drag(1, Middle(1), MouseButtons.Middle);

        Assert.Equal("0,2", Order());
        Assert.Equal(1, asked);
    }

    [Fact]
    public void SortTabs_OrdersByName_WithNumbersAsNumbers_AndKeepsTheSelection()
    {
        _pages[0].Text = "Tab 10";
        _pages[1].Text = "Tab 2";
        _pages[2].Text = "alpha";
        _tabs.SelectedIndex = 0;

        _tabs.SortTabs();

        Assert.Equal("2,1,0", Order());
        Assert.Same(_pages[0], _tabs.SelectedTab);

        _tabs.SortTabs((a, b) => a.Text.Length.CompareTo(b.Text.Length));

        // ("alpha" and "Tab 2" are equally long and keep their order.)
        Assert.Equal("2,1,0", Order());
    }

    [Fact]
    public void TheMenuEntry_IsThereOnlyWhenSwitchedOn_AndReportsAChangedOrder()
    {
        ToolStripItem Entry()
        {
            var menu = _tabs.ContextMenuStrip!;
            menu.Show(_tabs, new Point(5, 5));
            ToolStripItem item = menu.Items[menu.Items.Count - 1];
            menu.Close();

            return item;
        }

        Assert.Equal(3, _tabs.ContextMenuStrip!.Items.Count);

        _tabs.AllowUserToSortTabs = true;
        int sorted = 0;
        _tabs.TabsSorted += (s, e) => sorted++;
        _pages[0].Text = "c";
        _pages[1].Text = "b";
        _pages[2].Text = "a";
        ToolStripItem entry = Entry();

        Assert.True(entry.Available);
        entry.PerformClick();
        entry.PerformClick();

        Assert.Equal("2,1,0", Order());
        Assert.Equal(1, sorted);
    }

    [Fact]
    public void LettingGoOfTheMiddleButtonElsewhere_ClosesNothing()
    {
        Drag(0, Middle(1), MouseButtons.Middle);

        Assert.Equal(3, _tabs.TabCount);
    }
}
