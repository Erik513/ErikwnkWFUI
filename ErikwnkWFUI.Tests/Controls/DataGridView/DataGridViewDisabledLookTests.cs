using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using WfuiDataGridView = ErikwnkWFUI.Controls.DataGridView;
using WfuiListView = ErikwnkWFUI.Controls.ListView;
using WfuiReadOnlyDataGridView = ErikwnkWFUI.Controls.ReadOnlyDataGridView;

namespace ErikwnkWFUI.Tests.Controls.DataGridView;

/// <summary>A table that is disabled is darker as a whole (rows, header, the room below the rows) - as the field of a text box is - and gets its colors back when it is enabled.</summary>
[Collection(AccentColorTestCollection.Name)]
public class DataGridViewDisabledLookTests : IDisposable
{
    public void Dispose()
    {
        UIColors.ApplyTheme(UIThemes.Dark);
    }

    private static Color Dimmed(Color color) => ErikwnkWFUI.Controls.InputField.GetDisabledBackground(color);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ADisabledGrid_HasDarkerRows_Header_AndBackground_AndAnEnabledOneHasTheOldOnesBack(bool light)
    {
        UIColors.ApplyTheme(light ? UIThemes.Light : UIThemes.Dark);
        using WfuiReadOnlyDataGridView grid = new WfuiReadOnlyDataGridView();
        Color row = grid.DefaultCellStyle.BackColor;
        Color header = grid.ColumnHeadersDefaultCellStyle.BackColor;
        Color background = grid.BackgroundColor;

        grid.Enabled = false;

        Assert.Equal(Dimmed(row).ToArgb(), grid.DefaultCellStyle.BackColor.ToArgb());
        Assert.Equal(Dimmed(header).ToArgb(), grid.ColumnHeadersDefaultCellStyle.BackColor.ToArgb());
        Assert.Equal(Dimmed(background).ToArgb(), grid.BackgroundColor.ToArgb());
        Assert.NotEqual(row.ToArgb(), grid.DefaultCellStyle.BackColor.ToArgb());

        grid.Enabled = true;

        Assert.Equal(row.ToArgb(), grid.DefaultCellStyle.BackColor.ToArgb());
        Assert.Equal(header.ToArgb(), grid.ColumnHeadersDefaultCellStyle.BackColor.ToArgb());
        Assert.Equal(background.ToArgb(), grid.BackgroundColor.ToArgb());
    }

    [Fact]
    public void ADisabledGrid_KeepsABackgroundThatWasSetByHand()
    {
        using WfuiReadOnlyDataGridView grid = new WfuiReadOnlyDataGridView();
        grid.BackgroundColor = Color.Maroon;

        grid.Enabled = false;
        grid.Enabled = true;

        Assert.Equal(Color.Maroon.ToArgb(), grid.BackgroundColor.ToArgb());
    }

    [Fact]
    public void TheEditableGrid_IsDarkerWhenDisabled_Too()
    {
        using WfuiDataGridView grid = new WfuiDataGridView();
        Color row = grid.DefaultCellStyle.BackColor;

        grid.Enabled = false;

        Assert.Equal(Dimmed(row).ToArgb(), grid.DefaultCellStyle.BackColor.ToArgb());
    }

    [Fact]
    public void ADisabledListView_PaintsDarkerRows_AndAnEnabledOneDoesNot()
    {
        using WfuiListView list = new WfuiListView();
        list.Columns.Add("Item", 100);
        list.Items.Add("A");
        Color row = list.RowBackColor;

        // (One window for both: closing it would dispose the list.)
        using Form form = OffscreenForm.Show(list, new Size(240, 120));

        Assert.Equal(row.ToArgb(), PaintedRowColor(list).ToArgb());

        list.Enabled = false;
        Application.DoEvents();

        Assert.Equal(Dimmed(row).ToArgb(), PaintedRowColor(list).ToArgb());
    }

    // The fill of the first row as the window paints it.
    private static Color PaintedRowColor(WfuiListView list)
    {
        using Bitmap picture = new Bitmap(list.Width, list.Height);
        list.DrawToBitmap(picture, new Rectangle(Point.Empty, list.Size));
        Rectangle item = list.Items[0].Bounds;

        return picture.GetPixel(item.Left + 80, item.Top + item.Height - 3);
    }
}
