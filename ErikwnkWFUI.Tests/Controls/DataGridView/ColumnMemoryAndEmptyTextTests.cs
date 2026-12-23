using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;
using Grid = ErikwnkWFUI.Controls.DataGridView;
using List = ErikwnkWFUI.Controls.ListView;

namespace ErikwnkWFUI.Tests.Controls.DataGridView;

/// <summary>The text of an empty grid, and columns that are kept from one start to the next.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ColumnMemoryAndEmptyTextTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-columns-" + Guid.NewGuid().ToString("N"));
    private readonly string _before = WindowPlacementStore.Directory;

    public ColumnMemoryAndEmptyTextTests()
    {
        WindowPlacementStore.Directory = _folder;
    }

    public void Dispose()
    {
        WindowPlacementStore.Directory = _before;

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    public class Row
    {
        public string Name { get; set; } = "";
        public int Count { get; set; }
    }

    private static Form Shown(Control control)
    {
        Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false, ClientSize = new Size(400, 200) };
        control.Dock = DockStyle.Fill;
        form.Controls.Add(control);
        form.Show();
        Application.DoEvents();

        return form;
    }

    private static Grid MakeGrid()
    {
        return new Grid
        {
            AllowUserToAddRows = false,
            RememberColumnsKey = "grid",
            DataSource = new BindingList<Row> { new Row { Name = "b", Count = 2 }, new Row { Name = "a", Count = 1 } }
        };
    }

    [Fact]
    public void TheGrid_ComesBackAsItWasLeft()
    {
        using (Grid grid = MakeGrid())
        using (Form form = Shown(grid))
        {
            grid.Columns["Count"].DisplayIndex = grid.Columns["Name"].DisplayIndex;
            grid.Columns["Count"].Width = 77;
            grid.InvokePrivate("CycleSort", grid.Columns["Name"].Index);
            form.Close();
        }

        using Grid again = MakeGrid();
        using Form second = Shown(again);

        Assert.True(again.Columns["Count"].DisplayIndex < again.Columns["Name"].DisplayIndex);
        Assert.Equal(77, again.Columns["Count"].Width);
        Assert.Equal("a", again.Rows[0].Cells["Name"].Value);
    }

    private static List MakeList(bool filled)
    {
        List list = new List { View = View.Details, RememberColumnsKey = "list" };
        list.Columns.Add("Name", 100);
        list.Columns.Add("Count", 100);

        if (filled)
            list.Items.AddRange(new[] { new ListViewItem(new[] { "b", "2" }), new ListViewItem(new[] { "a", "1" }) });

        return list;
    }

    [Fact]
    public void TheList_ComesBackAsItWasLeft_AlsoWithItemsThatArriveLater()
    {
        using (List list = MakeList(true))
        using (Form form = Shown(list))
        {
            list.Columns[1].Width = 66;
            list.Columns[1].DisplayIndex = 0;
            list.InvokePrivate("CycleSort", 0);
            form.Close();
        }

        // An empty list keeps the saved sorting, also through another start.
        using (List empty = MakeList(false))
        using (Form form = Shown(empty))
            form.Close();

        using List again = MakeList(false);
        using Form second = Shown(again);
        Assert.Equal(66, again.Columns[1].Width);
        Assert.Equal(0, again.Columns[1].DisplayIndex);

        again.Items.AddRange(new[] { new ListViewItem(new[] { "b", "2" }), new ListViewItem(new[] { "a", "1" }) });
        again.RestoreColumns();

        Assert.Equal("a", again.Items[0].Text);
    }

    [Fact]
    public void WithoutAKey_NothingIsWritten()
    {
        using (Grid grid = new Grid { DataSource = new BindingList<Row> { new Row() } })
        using (Form form = Shown(grid))
            form.Close();

        Assert.False(Directory.Exists(_folder));
    }

    [Fact]
    public void TheEmptyText_IsDrawnOnlyWhileThereAreNoRows()
    {
        BindingList<Row> rows = new BindingList<Row>();
        using Grid grid = new Grid { DataSource = rows };
        using Form form = Shown(grid);
        using Bitmap plain = Picture(grid);

        grid.EmptyText = "No entries";
        using Bitmap hinted = Picture(grid);
        Assert.True(Differs(plain, hinted));

        rows.Add(new Row { Name = "x" });
        Application.DoEvents();
        Assert.False(grid.IsEmpty);
    }

    private static Bitmap Picture(Control control)
    {
        Bitmap picture = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(picture, new Rectangle(Point.Empty, control.Size));

        return picture;
    }

    private static bool Differs(Bitmap a, Bitmap b)
    {
        for (int x = 0; x < a.Width; x++)
        for (int y = 0; y < a.Height; y++)
        {
            if (a.GetPixel(x, y) != b.GetPixel(x, y))
                return true;
        }

        return false;
    }
}
