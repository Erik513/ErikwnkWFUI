using System.ComponentModel;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using EditGrid = ErikwnkWFUI.Controls.DataGridView;

namespace ErikwnkWFUI.Tests.Controls.DataGridViews;

[Collection(AccentColorTestCollection.Name)]
public class SymbolAndFitColumnTests
{
    public sealed class Entry
    {
        public string Name { get; set; } = "";
    }

    private static (Form, T) Show<T>(params string[] names) where T : ReadOnlyDataGridView, new()
    {
        var form = new Form { ShowInTaskbar = false, Width = 600, Height = 300 };
        var grid = new T { Dock = DockStyle.Fill };
        form.Controls.Add(grid);
        grid.DataSource = new BindingList<Entry>(names.Select(n => new Entry { Name = n }).ToList());
        form.Show();
        Application.DoEvents();

        return (form, grid);
    }

    private static void Click(ReadOnlyDataGridView grid, DataGridViewColumn column, int row)
    {
        grid.InvokePrivate("OnCellClick", new DataGridViewCellEventArgs(column.Index, row));
        Application.DoEvents();
    }

    [Fact]
    public void AClick_CallsTheActionWithTheRow()
    {
        var (form, grid) = Show<ReadOnlyDataGridView>("a", "b");
        using Form _ = form;
        string? pressed = null;
        DataGridViewColumn column = grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open", row => pressed = ((Entry)row.DataBoundItem).Name);

        Click(grid, column, 1);

        Assert.Equal("b", pressed);
        Assert.Equal(UIStyles.Symbols.Folder, grid.Rows[0].Cells[column.Index].FormattedValue);
    }

    [Fact]
    public void ASymbolOfTheIconFont_IsDrawnInIt()
    {
        var (form, grid) = Show<ReadOnlyDataGridView>("a");
        using Form _ = form;
        DataGridViewColumn column = grid.AddSymbolColumn(UIStyles.Symbols.Download, "Download", _ => { });

        var style = grid.Rows[0].Cells[column.Index].InheritedStyle;
        var args = new DataGridViewCellFormattingEventArgs(column.Index, 0, null, typeof(string), style);
        grid.InvokePrivate("OnCellFormatting", args);

        Assert.Equal(UIStyles.Symbols.GetFontName(UIStyles.Symbols.Download), args.CellStyle.Font.Name);
    }

    [Fact]
    public void ARowThatIsNotEnabled_DoesNothing()
    {
        var (form, grid) = Show<ReadOnlyDataGridView>("a", "b");
        using Form _ = form;
        int pressed = 0;
        DataGridViewColumn column = grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open", _ => pressed++, row => row.Index == 0);

        Click(grid, column, 1);
        Assert.Equal(0, pressed);

        Click(grid, column, 0);
        Assert.Equal(1, pressed);
    }

    [Theory]
    [InlineData(Keys.Space)]
    [InlineData(Keys.Enter)]
    public void TheKeyboard_PressesIt(Keys key)
    {
        var (form, grid) = Show<ReadOnlyDataGridView>("a", "b");
        using Form _ = form;
        int pressed = 0;
        DataGridViewColumn column = grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open", _ => pressed++);
        grid.CurrentCell = grid.Rows[0].Cells[column.Index];

        grid.InvokePrivate("OnKeyDown", new KeyEventArgs(key));
        Application.DoEvents();

        Assert.Equal(1, pressed);
        Assert.Equal(0, grid.CurrentCell.RowIndex);
    }

    [Fact]
    public void TheyStandBehindTheData_BeforeTheDeleteColumn_AlsoAfterMoreColumns()
    {
        var (form, grid) = Show<EditGrid>("a");
        using Form _ = form;
        grid.ShowDeleteRowColumn = true;
        DataGridViewColumn first = grid.AddSymbolColumn(UIStyles.Symbols.Folder, "1", _ => { });
        DataGridViewColumn second = grid.AddSymbolColumn(UIStyles.Symbols.Check, "2", _ => { });
        grid.Columns.Add("later", "Later");

        int last = grid.Columns.Count - 1;
        Assert.Equal(last - 2, first.DisplayIndex);
        Assert.Equal(last - 1, second.DisplayIndex);
        Assert.False(grid.IsColumnReorderable(first.Index));
        Assert.Equal(DataGridViewColumnSortMode.NotSortable, first.SortMode);

        grid.Columns.Remove(first);
        Assert.Equal(last - 2, second.DisplayIndex);
    }

    [Fact]
    public void FitColumn_TakesTheWidestText_AndStaysWithTheNewFont()
    {
        var (form, grid) = Show<ReadOnlyDataGridView>("a");
        using Form _ = form;
        DataGridViewColumn column = grid.Columns[0];

        grid.FitColumn(column, "1", "a much much longer text than the header");
        int wide = column.Width;
        grid.FitColumn(column, "1");
        int narrow = column.Width;

        Assert.True(wide > narrow + 100, $"{narrow} {wide}");
        Assert.Equal(DataGridViewAutoSizeColumnMode.None, column.AutoSizeMode);

        grid.FitColumn(column, "a much much longer text than the header");
        grid.Font = new System.Drawing.Font(grid.Font.FontFamily, grid.Font.Size * 2);
        Assert.True(column.Width > wide, $"{wide} {column.Width}");
    }

    [Fact]
    public void FitColumn_WithoutTexts_MeasuresTheCells_AlsoWhenTheyComeLater()
    {
        using var form = new Form { ShowInTaskbar = false, Width = 600, Height = 300 };
        var grid = new ReadOnlyDataGridView { Dock = DockStyle.Fill };
        form.Controls.Add(grid);
        grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "n", HeaderText = "N", DataPropertyName = "Name" });
        grid.AutoGenerateColumns = false;
        grid.FitColumn(grid.Columns[0]);
        int header = grid.Columns[0].Width;

        grid.DataSource = new BindingList<Entry> { new() { Name = "a long name that is much wider than N" } };
        form.Show();
        Application.DoEvents();

        Assert.True(grid.Columns[0].Width > header + 100, $"{header} {grid.Columns[0].Width}");
    }

    [Fact]
    public void FitColumn_RefusesAColumnOfAnotherGrid()
    {
        using var grid = new ReadOnlyDataGridView();

        Assert.Throws<ArgumentException>(() => grid.FitColumn(new DataGridViewTextBoxColumn()));
    }
}
