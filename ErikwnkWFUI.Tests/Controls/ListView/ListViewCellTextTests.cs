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
