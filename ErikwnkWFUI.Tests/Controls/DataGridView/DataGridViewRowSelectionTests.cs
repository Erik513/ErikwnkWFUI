using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Tests.Controls.DataGridView;

/// <summary>No dotted focus frame when whole rows are selected; a cell tooltip does not hang over a row that went.</summary>
public class DataGridViewRowSelectionTests
{
    [Theory]
    [InlineData(DataGridViewSelectionMode.FullRowSelect, 0, true)]
    [InlineData(DataGridViewSelectionMode.RowHeaderSelect, 3, true)]
    [InlineData(DataGridViewSelectionMode.CellSelect, 0, false)]
    [InlineData(DataGridViewSelectionMode.ColumnHeaderSelect, 0, false)]
    [InlineData(DataGridViewSelectionMode.FullRowSelect, -1, false)]
    public void TheFrame_IsHiddenOnlyForDataRowsOfAWholeRowSelection(DataGridViewSelectionMode mode, int row, bool hidden)
    {
        Assert.Equal(hidden, ReadOnlyDataGridView.ShouldHideFocusFrame(mode, row));
    }

    // Records whether the grid took the focus frame out of the painting of a data row (it marks the cell as handled when it did).
    private sealed class RecordingGrid : ReadOnlyDataGridView
    {
        public bool DataRowHandled;
        public bool DataRowSeen;

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);

            if (e.RowIndex >= 0)
            {
                DataRowSeen = true;
                DataRowHandled |= e.Handled;
            }
        }
    }

    private static RecordingGrid Painted(DataGridViewSelectionMode mode)
    {
        using Form form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000), ClientSize = new Size(300, 200) };
        RecordingGrid grid = new RecordingGrid { SelectionMode = mode, Dock = DockStyle.Fill };
        grid.Columns.Add("a", "a");
        grid.Rows.Add("x");
        form.Controls.Add(grid);
        _ = form.Handle;
        _ = grid.Handle;
        using Bitmap bitmap = new Bitmap(300, 200);
        grid.DrawToBitmap(bitmap, new Rectangle(0, 0, 300, 200));

        return grid;
    }

    [Fact]
    public void AGridOfWholeRows_PaintsNoFocusFrame_AGridOfCells_Does()
    {
        RecordingGrid rows = Painted(DataGridViewSelectionMode.FullRowSelect);
        RecordingGrid cells = Painted(DataGridViewSelectionMode.CellSelect);

        Assert.True(rows.DataRowSeen);
        Assert.True(cells.DataRowSeen);
        Assert.True(rows.DataRowHandled);
        Assert.False(cells.DataRowHandled);
    }

    [Fact]
    public void RemovingARow_ClosesACellTooltip_AndTheTooltipsStayOn()
    {
        using Form form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000) };
        ReadOnlyDataGridView grid = new ReadOnlyDataGridView { ShowCellToolTips = true };
        grid.Columns.Add("a", "a");
        grid.Rows.Add("one");
        grid.Rows.Add("two");
        form.Controls.Add(grid);
        _ = form.Handle;
        _ = grid.Handle;

        int before = grid.HangingToolTipDismissals;
        grid.Rows.RemoveAt(0);

        Assert.Equal(before + 1, grid.HangingToolTipDismissals);
        Assert.True(grid.ShowCellToolTips);

        grid.ShowCellToolTips = false;
        grid.Rows.RemoveAt(0);

        Assert.Equal(before + 1, grid.HangingToolTipDismissals);
        Assert.False(grid.ShowCellToolTips);
    }
    [Fact]
    public void AccentSelection_ColorsOnlyTheSelection()
    {
        using var plain = (ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard();
        using var accent = (ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(accentSelection: true);
        using var editable = (ErikwnkWFUI.Controls.DataGridView)UIStyles.DataGridViews.CreateStandard(accentSelection: true);

        Assert.Equal(UIStyles.Colors.Primary.ToArgb(), accent.SelectionBackColor.ToArgb());
        Assert.Equal(accent.SelectionBackColor, editable.SelectionBackColor);
        Assert.NotEqual(plain.SelectionBackColor, accent.SelectionBackColor);
        Assert.Equal(plain.BorderColor, accent.BorderColor);
    }

}
