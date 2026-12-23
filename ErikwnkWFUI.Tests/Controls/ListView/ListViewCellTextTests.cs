using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using WfuiListView = ErikwnkWFUI.Controls.ListView;

namespace ErikwnkWFUI.Tests.Controls.ListView;

/// <summary>Where the text of a cell goes, which is also what the tooltip for a cut-off text measures against.</summary>
public class ListViewCellTextTests
{
    private static Rectangle TextRectangle(WfuiListView list, Rectangle cell, int column) =>
        list.InvokePrivate<Rectangle>("GetCellTextRectangle", cell, column);

    private static bool Truncated(WfuiListView list, string text, int column) =>
        list.InvokePrivate<bool>("IsTextTruncated", text, list.Font, list.Columns[column]);

    [Theory]
    [InlineData(HorizontalAlignment.Left)]
    [InlineData(HorizontalAlignment.Center)]
    [InlineData(HorizontalAlignment.Right)]
    public void CellsAndHeader_FollowTheAlignmentOfTheColumn(HorizontalAlignment alignment)
    {
        using Form form = new Form { ClientSize = new Size(500, 200) };
        WfuiListView list = new WfuiListView { Size = new Size(480, 150) };
        list.Columns.Add("A", 100);
        list.Columns.Add("B", 300, alignment);
        list.Items.Add(new ListViewItem(new[] { "a", "99" }));
        form.Controls.Add(list);
        _ = list.Handle;
        using Bitmap picture = new Bitmap(list.Width, list.Height);
        list.DrawToBitmap(picture, new Rectangle(Point.Empty, list.Size));
        Rectangle row = list.Items[0].Bounds;

        // Where the ink of the cell and of the header of column B is, from its left edge at 100.
        foreach (int y in new[] { row.Top, 1 })
        {
            Color page = picture.GetPixel(250 + (alignment == HorizontalAlignment.Center ? 60 : 0), y + 3);
            List<int> inked = Enumerable.Range(103, 294)
                .Where(x => Enumerable.Range(y + 3, row.Height - 6).Any(line => Math.Abs(picture.GetPixel(x, line).GetBrightness() - page.GetBrightness()) > 0.15f))
                .ToList();
            Assert.NotEmpty(inked);
            int middle = (inked.First() + inked.Last()) / 2;

            switch (alignment)
            {
                case HorizontalAlignment.Left: Assert.InRange(middle, 103, 130); break;
                case HorizontalAlignment.Center: Assert.InRange(middle, 235, 265); break;
                default: Assert.InRange(middle, 370, 397); break;
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheFirstCell_ShowsThePictureOfItsRow_AndTheTextStartsBehindIt(bool checkBoxes)
    {
        using ImageList images = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };
        using Bitmap red = new Bitmap(16, 16);
        using (Graphics g = Graphics.FromImage(red))
            g.Clear(Color.Red);
        images.Images.Add("red", red);
        using Form form = new Form { ClientSize = new Size(500, 200) };
        WfuiListView list = new WfuiListView { Size = new Size(480, 150), CheckBoxes = checkBoxes };
        list.Columns.Add("A", 200);
        list.Columns.Add("B", 100);
        Rectangle before = TextRectangle(list, new Rectangle(0, 0, 200, 20), 0);
        list.SmallImageList = images;
        list.Items.Add(new ListViewItem(new[] { "by key", "x" }, "red"));
        list.Items.Add(new ListViewItem(new[] { "by index", "x" }, 0));
        list.Items.Add(new ListViewItem(new[] { "none", "x" }));
        form.Controls.Add(list);
        _ = list.Handle;
        using Bitmap picture = new Bitmap(list.Width, list.Height);
        list.DrawToBitmap(picture, new Rectangle(Point.Empty, list.Size));

        bool IsRed(int row, int x) => picture.GetPixel(x, list.Items[row].Bounds.Top + list.Items[row].Bounds.Height / 2).ToArgb() == Color.Red.ToArgb();
        int imageAt = before.Left + 8;

        Assert.True(IsRed(0, imageAt));
        Assert.True(IsRed(1, imageAt));
        Assert.False(IsRed(2, imageAt));
        Assert.Equal(before.Left + 16 + 4, TextRectangle(list, new Rectangle(0, 0, 200, 20), 0).Left);
        Assert.Equal(6, TextRectangle(list, new Rectangle(0, 0, 100, 20), 1).Left);
    }

    [Fact]
    public void TheImageListOfTheRowHeight_TakesNoRoom()
    {
        using WfuiListView list = new WfuiListView { DpiOverride = 96, RowHeight = 30 };
        list.Columns.Add("A", 200);

        Assert.Equal(6, TextRectangle(list, new Rectangle(0, 0, 200, 20), 0).Left);
    }

    private static Bitmap Draw(Form form, WfuiListView list)
    {
        form.Controls.Add(list);
        _ = list.Handle;
        Bitmap picture = new Bitmap(list.Width, list.Height);
        list.DrawToBitmap(picture, new Rectangle(Point.Empty, list.Size));
        return picture;
    }

    [Fact]
    public void ACellOfItsOwnStyle_ShowsItsColors_AndSoDoesARow()
    {
        using Form form = new Form { ClientSize = new Size(500, 200) };
        WfuiListView list = new WfuiListView { Size = new Size(480, 150) };
        list.Columns.Add("A", 100);
        list.Columns.Add("B", 100);
        ListViewItem cell = new ListViewItem(new[] { "a", "b" }) { UseItemStyleForSubItems = false };
        cell.SubItems[1].BackColor = Color.FromArgb(200, 10, 10);
        ListViewItem row = new ListViewItem(new[] { "c", "d" }) { BackColor = Color.FromArgb(10, 120, 10) };
        list.Items.Add(cell);
        list.Items.Add(row);

        using Bitmap picture = Draw(form, list);

        Color At(int index, int x) => picture.GetPixel(x, list.Items[index].Bounds.Top + 3);
        Assert.Equal(Color.FromArgb(200, 10, 10).ToArgb(), At(0, 180).ToArgb());
        Assert.NotEqual(Color.FromArgb(200, 10, 10).ToArgb(), At(0, 80).ToArgb());
        Assert.Equal(Color.FromArgb(10, 120, 10).ToArgb(), At(1, 80).ToArgb());
        Assert.Equal(Color.FromArgb(10, 120, 10).ToArgb(), At(1, 180).ToArgb());
    }

    [Fact]
    public void GridLines_AreDrawnInTheColorOfTheLines()
    {
        using Form form = new Form { ClientSize = new Size(500, 200) };
        WfuiListView list = new WfuiListView { Size = new Size(480, 150), GridLines = true, BorderColor = Color.FromArgb(10, 200, 200) };
        list.Columns.Add("A", 100);
        list.Columns.Add("B", 100);
        list.Items.Add(new ListViewItem(new[] { "a", "b" }));

        using Bitmap picture = Draw(form, list);
        Rectangle row = list.Items[0].Bounds;

        Assert.True(list.GridLines);
        Assert.Equal(Color.FromArgb(10, 200, 200).ToArgb(), picture.GetPixel(99, row.Top + 3).ToArgb());
        Assert.Equal(Color.FromArgb(10, 200, 200).ToArgb(), picture.GetPixel(50, row.Bottom - 1).ToArgb());

        // None of the system's light lines in the empty room below.
        Assert.True(picture.GetPixel(99, row.Bottom + row.Height).GetBrightness() < 0.5f);
        Assert.True(picture.GetPixel(50, row.Bottom + row.Height - 1).GetBrightness() < 0.5f);
    }

#if !NET48
    // A closed group hides its rows: with such a list shown, the program stood still while painting.
    [Fact]
    public void RowsInAClosedGroup_AreNoProblem()
    {
        Application.EnableVisualStyles();
        using Form form = new Form { ClientSize = new Size(500, 200) };
        WfuiListView list = new WfuiListView { Size = new Size(480, 150) };
        list.Columns.Add("A", 200);
        ListViewGroup open = new ListViewGroup("open");
        ListViewGroup closed = new ListViewGroup("closed");
        list.Groups.AddRange(new[] { open, closed });
        list.Items.Add(new ListViewItem("a", open));
        list.Items.Add(new ListViewItem("b", closed));
        form.Controls.Add(list);
        _ = list.Handle;
        closed.CollapsedState = ListViewGroupCollapsedState.Collapsed;

        list.InvokePrivate<int>("GetRowsBottom");
        Assert.Equal(0, list.InvokePrivate<int>("GetNearestRowIndex", new Point(10, 1000)));

        list.ShowGroups = false;
        Assert.True(list.InvokePrivate<int>("GetRowsBottom") > 0);
    }
#endif

    [Fact]
    public void TheTextOfACell_StartsSixPixelsFromTheLeft_AndEndsThreeBeforeTheRight()
    {
        using WfuiListView list = new WfuiListView { DpiOverride = 96 };

        Rectangle text = TextRectangle(list, new Rectangle(10, 4, 100, 20), 1);

        Assert.Equal(new Rectangle(16, 4, 91, 20), text);
    }

    [Fact]
    public void TheRoomAroundTheText_GrowsWithTheScreen()
    {
        using WfuiListView list = new WfuiListView { DpiOverride = 192 };

        Rectangle text = TextRectangle(list, new Rectangle(10, 4, 100, 20), 1);

        Assert.Equal(new Rectangle(22, 4, 100 - 12 - 6, 20), text);
    }

    [Fact]
    public void TheTextOfTheFirstCell_OfAListWithCheckBoxes_StartsBehindTheBox()
    {
        using WfuiListView list = new WfuiListView { CheckBoxes = true, DpiOverride = 96 };
        Rectangle cell = new Rectangle(0, 0, 100, 20);

        Rectangle first = TextRectangle(list, cell, 0);
        Rectangle second = TextRectangle(list, cell, 1);

        Assert.True(first.Left >= 2 + 16 + 6, "inside the box: " + first);
        Assert.Equal(6, second.Left);
        Assert.Equal(cell.Right - 3, first.Right);
    }

    [Fact]
    public void ATextThatFitsTheColumn_ButNotBehindTheBox_GetsATooltipOnlyInTheFirstColumn()
    {
        using WfuiListView list = new WfuiListView { CheckBoxes = true };
        list.Columns.Add("A", 120);
        list.Columns.Add("B", 120);
        int width = TextRenderer.MeasureText("A text of some length", list.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
        list.Columns[0].Width = list.Columns[1].Width = width + 10;

        Assert.False(Truncated(list, "A text of some length", 1));
        Assert.True(Truncated(list, "A text of some length", 0));
    }
}
