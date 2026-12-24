using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>Dragging files out of lists, and the text of an empty list view.</summary>
[Collection(AccentColorTestCollection.Name)]
public class FileDragTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-tests-" + Guid.NewGuid().ToString("N"));
    private readonly Action<Control, string[]> _startDrag = FileDragSupport.StartDrag;
    private readonly string _copyRoot = FileDragSupport.CopyRoot;
    private readonly List<string[]> _drags = new List<string[]>();
    private readonly Form _form;

    public FileDragTests()
    {
        Directory.CreateDirectory(_folder);
        FileDragSupport.CopyRoot = Path.Combine(_folder, "copies");
        FileDragSupport.StartDrag = (control, files) => _drags.Add(files);
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 200)
        };
        _form.Show();
    }

    public void Dispose()
    {
        FileDragSupport.StartDrag = _startDrag;
        FileDragSupport.CopyRoot = _copyRoot;
        _form.Dispose();
        Directory.Delete(_folder, true);
    }

    private string NewFile(string name)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllText(path, name);

        return path;
    }

    [Fact]
    public void Files_GoUnderTheirOwnName_OrAsACopyUnderAnother_AndMissingOnesAreLeftOut()
    {
        string first = NewFile("a1.txt");
        string second = NewFile("b2.txt");

        string[] files = FileDragSupport.Prepare(
            new[] { first, second, Path.Combine(_folder, "gone.txt") },
            path => path,
            path => path == second ? "Artist: feat. Someone?" : null);

        Assert.Equal(2, files.Length);
        Assert.Equal(first, files[0]);
        Assert.Equal("Artist_ feat. Someone_.txt", Path.GetFileName(files[1]));
        Assert.Equal("b2.txt", File.ReadAllText(files[1]));
    }

    [Fact]
    public void AListBox_DragsTheSelection_AfterTheMouseHasMoved()
    {
        string first = NewFile("a.txt");
        string second = NewFile("b.txt");
        System.Windows.Forms.ListBox list = UIStyles.ListBoxes.CreateStandard();
        list.Size = new Size(200, 150);
        _form.Controls.Add(list);
        list.SelectionMode = SelectionMode.MultiSimple;
        list.Items.Add(first);
        list.Items.Add(second);
        list.SetSelected(0, true);
        list.SetSelected(1, true);
        UIStyles.FileDrag.Enable(list, item => (string)item);
        int y = list.GetItemRectangle(1).Top + 5;

        list.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 40, y, 0));
        list.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, 41, y, 0));
        Assert.Empty(_drags);

        list.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, 90, y, 0));
        Assert.Equal(new[] { first, second }, Assert.Single(_drags));
    }

    [Fact]
    public void AListViewAndAGrid_DragTheirFiles()
    {
        string first = NewFile("a.txt");

        System.Windows.Forms.ListView view = UIStyles.ListViews.CreateStandard();
        _form.Controls.Add(view);
        view.Items.Add(new ListViewItem("a") { Tag = first });
        UIStyles.FileDrag.Enable(view, item => (string)item.Tag!);
        view.InvokePrivate("OnItemDrag", new ItemDragEventArgs(MouseButtons.Left, view.Items[0]));

        System.Windows.Forms.DataGridView grid = UIStyles.DataGridViews.CreateStandard();
        grid.Size = new Size(200, 100);
        _form.Controls.Add(grid);
        grid.Columns.Add("name", "Name");
        grid.Rows.Add(first);
        UIStyles.FileDrag.Enable(grid, row => (string)row.Cells[0].Value);
        Rectangle cell = grid.GetCellDisplayRectangle(0, 0, false);
        grid.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, cell.Left + 5, cell.Top + 5, 0));
        grid.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, cell.Left + 60, cell.Top + 5, 0));

        Assert.Equal(2, _drags.Count);
        Assert.All(_drags, files => Assert.Equal(new[] { first }, files));
    }

    [Fact]
    public void AnEmptyListView_ShowsItsText()
    {
        var view = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
        view.Size = new Size(250, 150);
        _form.Controls.Add(view);
        view.Columns.Add("Name", 100);
        view.Refresh();
        int without = Painted(view);

        view.EmptyText = "No entries";
        view.Refresh();
        Assert.True(Painted(view) > without + 20);

        view.Items.Add("one");
        view.Items.Clear();
        view.Refresh();
        Assert.True(Painted(view) > without + 20);
    }

    // The pixels below the header that are not the background.
    private static int Painted(System.Windows.Forms.ListView view)
    {
        using Bitmap picture = new Bitmap(view.Width, view.Height);
        view.DrawToBitmap(picture, new Rectangle(Point.Empty, view.Size));
        Color back = picture.GetPixel(picture.Width - 10, picture.Height - 10);
        int count = 0;

        for (int x = 3; x < picture.Width - 3; x++)
        {
            for (int y = 60; y < picture.Height - 3; y++)
            {
                if (picture.GetPixel(x, y) != back)
                    count++;
            }
        }

        return count;
    }
}
