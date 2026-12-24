using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>Edge cases of the content of the controls: none, taken away again, empty values, a great many.</summary>
[Collection(AccentColorTestCollection.Name)]
public class DataEdgeCaseTests
{
    public sealed class Entry
    {
        public string? Name { get; set; }
        public int? Number { get; set; }
    }

    private static Form Show(Control control)
    {
        Form host = OffscreenForm.Show(control, new Size(500, 300), Color.Black, new Point(5, 5));
        Application.DoEvents();

        return host;
    }

    private static void Invoke(object target, string method, params object[] arguments)
    {
        for (Type? type = target.GetType(); type != null; type = type.BaseType)
        {
            MethodInfo? found = type.GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly, null,
                arguments.Select(a => a.GetType()).ToArray(), null);

            if (found != null)
            {
                found.Invoke(target, arguments);
                return;
            }
        }

        throw new MissingMethodException(method);
    }

    [Fact]
    public void AGrid_WithEmptyValues_SortsInBothDirections_AndBack()
    {
        var items = new BindingList<Entry> { new() { Name = "b", Number = 2 }, new(), new() { Name = "a" }, new() { Number = -1 } };
        var grid = (ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(items);
        using Form host = Show(grid);

        for (int column = 0; column < grid.Columns.Count; column++)
        {
            for (int click = 0; click < 3; click++)
                Invoke(grid, "CycleSort", column);
        }

        Assert.Equal(4, grid.Rows.Count);
        Assert.Equal(new[] { "b", null, "a", null }, items.Select(e => e.Name));
    }

    [Fact]
    public void AGrid_EmptiedWhileCellsAreSelected_AndFilledAgain()
    {
        var items = new BindingList<Entry> { new() { Name = "a" }, new() { Name = "b" } };
        var grid = (ErikwnkWFUI.Controls.DataGridView)UIStyles.DataGridViews.CreateStandard(items);
        using Form host = Show(grid);
        grid.ShowDeleteRowColumn = true;
        grid.ShowEnumeration = true;
        grid.AddSymbolColumn(UIStyles.Symbols.Play, "Play", _ => { });
        grid.SelectAll();

        items.Clear();
        Invoke(grid, "OnKeyDown", new KeyEventArgs(Keys.Delete));
        Invoke(grid, "OnKeyDown", new KeyEventArgs(Keys.Control | Keys.A));
        Invoke(grid, "CycleSort", 0);
        items.Add(new Entry { Name = "c" });
        Application.DoEvents();
        grid.DataSource = null;
        grid.DataSource = new BindingList<Entry>();
        Application.DoEvents();

        using Bitmap picture = TestPictures.Draw(grid);
    }

    [Fact]
    public void ADeletedItem_AfterSorting_IsTheRightOne()
    {
        var items = new BindingList<Entry> { new() { Name = "c" }, new() { Name = "a" }, new() { Name = "b" } };
        var grid = (ErikwnkWFUI.Controls.DataGridView)UIStyles.DataGridViews.CreateStandard(items);
        using Form host = Show(grid);
        Invoke(grid, "CycleSort", 0);

        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.ClearSelection();
        grid.Rows[0].Cells[0].Selected = true;
        Invoke(grid, "OnKeyDown", new KeyEventArgs(Keys.Delete));
        Application.DoEvents();

        Assert.Equal(new[] { "b", "c" }, items.Select(e => e.Name).OrderBy(n => n));
    }

    [Fact]
    public void AListView_ClearedWithASelection_ThenSortedAndCopiedAsEmpty()
    {
        var list = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
        list.Columns.Add("Name");
        list.Columns.Add("Number");
        using Form host = Show(list);
        list.Items.Add(new ListViewItem(new[] { "b" }));           // (a row with fewer cells than there are columns)
        list.Items.Add(new ListViewItem(new[] { "a", "2", "3" })); // (and one with more)
        list.Items.Add(new ListViewItem());

        for (int column = 0; column < 2; column++)
        {
            for (int click = 0; click < 3; click++)
                Invoke(list, "CycleSort", column);
        }

        list.Items[0].Selected = true;
        list.Items.Clear();
        Invoke(list, "OnKeyDown", new KeyEventArgs(Keys.Delete));
        Invoke(list, "OnKeyDown", new KeyEventArgs(Keys.Control | Keys.A));
        Invoke(list, "CycleSort", 1);
        list.Columns.Clear();

        using Bitmap picture = TestPictures.Draw(list);
    }

    [Fact]
    public void AListBox_ClearedWithASelection_AndGivenAGreatMany()
    {
        var list = UIStyles.ListBoxes.CreateStandard();
        using Form host = Show(list);
        list.Items.Add("");
        list.Items.Add(new Entry());
        list.Items.Add("a\r\nb");
        list.SelectedIndex = 1;

        list.Items.Clear();
        Invoke(list, "OnKeyDown", new KeyEventArgs(Keys.Delete));
        Invoke(list, "OnKeyDown", new KeyEventArgs(Keys.Control | Keys.A));
        list.Items.AddRange(Enumerable.Range(0, 20000).Cast<object>().ToArray());
        list.TopIndex = list.Items.Count - 1;
        Application.DoEvents();

        using Bitmap picture = TestPictures.Draw(list);
        Assert.Equal(20000, list.Items.Count);
    }

    [Fact]
    public void ATabControl_ThatLosesAllItsPages()
    {
        var tabs = UIStyles.TabControls.CreateStandard();
        using Form host = Show(tabs);
        tabs.TabPages.Add(new TabPage("a"));
        tabs.TabPages.Add(new TabPage(""));
        tabs.SelectedIndex = 1;

        tabs.TabPages.Clear();

        foreach (Keys key in new[] { Keys.Left, Keys.Right, Keys.Delete, Keys.F2, Keys.Control | Keys.Tab })
            Invoke(tabs, "OnKeyDown", new KeyEventArgs(key));

        Invoke(tabs, "OnMouseUp", new MouseEventArgs(MouseButtons.Right, 1, 10, 10, 0));
        tabs.TabPages.Add(new TabPage(new string('x', 500)));
        Application.DoEvents();

        using Bitmap picture = TestPictures.Draw(tabs);
    }

    [Fact]
    public void AMultiPanel_WhosePagesAreTakenAway()
    {
        var panel = UIStyles.MultiPanels.CreateStandard();
        using Form host = Show(panel);
        var first = panel.AddPage("a");
        var second = panel.AddPage();

        Assert.True(panel.RemovePage(first));
        Assert.False(panel.RemovePage(first));
        Assert.True(panel.RemovePage(second));

        foreach (Keys key in new[] { Keys.Left, Keys.Right, Keys.Home, Keys.End })
            Invoke(panel, "OnKeyDown", new KeyEventArgs(key));

        panel.AddPage("again");

        using Bitmap picture = TestPictures.Draw(panel);
    }

    [Fact]
    public void AComboBox_WithoutItems_AndCleared()
    {
        var combo = UIStyles.ComboBoxes.CreateStandard();
        using Form host = Show(combo);
        Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Delete));
        Invoke(combo, "OnKeyDown", new KeyEventArgs(Keys.Down));
        combo.Items.Add("");
        combo.Items.Add(new Entry());
        combo.SelectedIndex = 1;
        combo.Items.Clear();
        combo.Placeholder = new string('p', 1000);
        Application.DoEvents();

        using Bitmap picture = TestPictures.Draw(combo);
    }
}
