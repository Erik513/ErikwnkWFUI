using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using TableLayoutPanel = System.Windows.Forms.TableLayoutPanel;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.Panels;

public class TableLayoutExtensionTests
{
    [Fact]
    public void SetColumns_ReplacesTheColumns_AndLaysThemOut()
    {
        using TableLayoutPanel table = UIStyles.TableLayoutPanels.CreateStandard(2, 1);
        table.Size = new Size(500, 100);
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 7));

        table.SetColumns(TableSize.Pixels(100), TableSize.Percent(1), TableSize.Percent(3));
        table.SetRows(TableSize.Percent(100));
        table.PerformLayout();

        Assert.Equal(3, table.ColumnCount);
        Assert.Equal(3, table.ColumnStyles.Count);
        Assert.Equal(new[] { 100, 100, 300 }, table.GetColumnWidths());
    }

    [Fact]
    public void SetRows_WorksOnAPlainTableToo_AndAutoFollowsTheContent()
    {
        using var table = new TableLayoutPanel { Size = new Size(200, 200) };
        table.SetColumns(TableSize.Percent(100));
        table.SetRows(TableSize.Auto, TableSize.Percent(100));
        table.Add(new Panel { Height = 30, Margin = new Padding(0) }, 0, 0);
        table.PerformLayout();

        Assert.Equal(new[] { 30, 170 }, table.GetRowHeights());
    }

    [Fact]
    public void Add_PutsTheControlIntoTheCell_OverTheSpan()
    {
        using TableLayoutPanel table = UIStyles.TableLayoutPanels.CreateStandard(3, 3);
        var control = new Button();

        table.Add(control, 1, 2, columnSpan: 2);

        Assert.Equal(new TableLayoutPanelCellPosition(1, 2), table.GetPositionFromControl(control));
        Assert.Equal(2, table.GetColumnSpan(control));
        Assert.Equal(1, table.GetRowSpan(control));
    }

    [Fact]
    public void NonsenseIsRefused()
    {
        using var table = new TableLayoutPanel();

        Assert.Throws<ArgumentException>(() => table.SetColumns());
        Assert.Throws<ArgumentOutOfRangeException>(() => TableSize.Percent(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => TableSize.Pixels(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => table.Add(new Button(), 0, 0, columnSpan: 0));
        Assert.Throws<ArgumentNullException>(() => table.Add(null!, 0, 0));
    }
}
