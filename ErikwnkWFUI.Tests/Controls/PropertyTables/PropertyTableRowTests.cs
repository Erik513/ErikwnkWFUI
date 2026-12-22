using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.PropertyTableHost;
using PropertyTable = ErikwnkWFUI.Controls.PropertyTable;

namespace ErikwnkWFUI.Tests.Controls.PropertyTables;

/// <summary>What a row handle can do (hide, disable), the width of the label column and the tooltip of a label that is cut.</summary>
[Collection(AccentColorTestCollection.Name)]
public class PropertyTableRowTests : IDisposable
{
    private const string LongText = "A very long name of a setting that needs more than the label column has room for in two lines";

    private readonly PropertyTableHost _host = new PropertyTableHost(new Size(1200, 400));

    public void Dispose()
    {
        _host.Dispose();
    }

    [Fact]
    public void RowHeight_IsTheHeightOfRowsAddedWithoutOne_AndPreferredHeightFollowsTheShownRows()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        Assert.Equal(42, table.RowHeight);

        table.RowHeight = 38;
        PropertyRow first = table.AddRow("a", new Label { Text = "x" });
        PropertyRow second = table.AddRow("b", new Label { Text = "y" });
        PropertyRow own = table.AddRow("c", 50, new Label { Text = "z" });
        PropertyRow section = table.AddSection("s");
        int all = table.PreferredHeight;

        Assert.Equal(Dpi.Scale(table, 38 + 38 + 50 + 32) + table.Padding.Vertical, all);

        second.Visible = false;
        Assert.Equal(all - Dpi.Scale(table, 38), table.PreferredHeight);

        section.Visible = false;
        own.Visible = false;
        first.Visible = false;
        Assert.Equal(table.Padding.Vertical, table.PreferredHeight);

        table.RowHeight = 0;
        Assert.Equal(1, table.RowHeight);
    }

    [Fact]
    public void TheWindow_FitsTheHeightOfItsTable_AndCanLockIt()
    {
        PropertyTable table = new PropertyTable { Dock = DockStyle.Fill };
        using AppForm form = new AppForm(FormOptions.CreateStandard("Fit"))
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, -3000),
            ShowInTaskbar = false,
            Opacity = 0
        };
        form.ContentPanel.Controls.Add(table);
        PropertyRow hiddenRow = null!;

        for (int i = 0; i < 6; i++)
        {
            PropertyRow row = table.AddRow("r" + i, new Label { Text = "x" });
            hiddenRow ??= row;
        }

        form.Show();
        Application.DoEvents();

        form.FitHeightTo(table);
        Application.DoEvents();
        Assert.True(Math.Abs(table.Height - table.PreferredHeight) <= 1, table.Height + " vs " + table.PreferredHeight);

        int sixRows = form.Height;
        table.AddRow("more", new Label { Text = "z" });
        form.FitHeightTo(table, lockHeight: true);
        Application.DoEvents();

        Assert.True(form.Height > sixRows);
        Assert.Equal(form.Height, form.MinimumSize.Height);
        Assert.Equal(form.Height, form.MaximumSize.Height);

        int sevenRows = form.Height;
        hiddenRow.Visible = false;
        form.FitHeightTo(table, lockHeight: true);
        Application.DoEvents();

        Assert.True(form.Height < sevenRows);
        Assert.Equal(form.Height, form.MaximumSize.Height);
        Assert.Throws<ArgumentNullException>(() => form.FitHeightTo(null!));
        form.Close();
    }

    [Theory]
    [InlineData(600, 600)]
    [InlineData(0, 0)]
    [InlineData(400, 900)]
    public void LockingTheHeight_KeepsTheWidthLimits_AndTheWindowStaysAsHighAsTheTable(int minWidth, int maxWidth)
    {
        PropertyTable table = new PropertyTable { Dock = DockStyle.Fill };
        using AppForm form = new AppForm(FormOptions.CreateStandard("Fit"))
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, -3000),
            ShowInTaskbar = false,
            Opacity = 0,
            ClientSize = new Size(600, 500)
        };
        form.ContentPanel.Controls.Add(table);

        for (int i = 0; i < 6; i++)
            table.AddRow("r" + i, new Label { Text = "x" });

        form.Show();
        Application.DoEvents();
        form.MinimumSize = new Size(minWidth, minWidth == 600 ? form.Height : 0);
        form.MaximumSize = new Size(maxWidth, maxWidth > 0 ? form.Height : 0);
        int width = form.Width;

        for (int round = 0; round < 2; round++)
        {
            form.FitHeightTo(table, lockHeight: true);
            Application.DoEvents();

            Assert.Equal(width, form.Width);
            Assert.True(Math.Abs(table.Height - table.PreferredHeight) <= 1, table.Height + " vs " + table.PreferredHeight);
            Assert.Equal(form.Height, form.MinimumSize.Height);
            Assert.Equal(form.Height, form.MaximumSize.Height);
        }

        // The width stays free where it was free, the height does not move.
        int height = form.Height;
        form.Size = new Size(width + 100, height + 100);
        Application.DoEvents();

        Assert.Equal(height, form.Height);
        Assert.Equal(maxWidth == 600 ? width : width + 100, form.Width);
        form.Close();
    }

    [Fact]
    public void ACenteredColumn_HoldsItsButtonInTheMiddleOfTheCell_AnOrdinaryOneAtTheLeft()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        Button centered = new Button { Text = "c", Size = new Size(30, 30) };
        Button plain = new Button { Text = "p", Size = new Size(30, 30) };
        table.AddRow("Centered", PropertyColumn.Absolute(centered, 80).CenterControl(), PropertyColumn.Auto(null));
        table.AddRow("Plain", PropertyColumn.Absolute(plain, 80), PropertyColumn.Auto(null));
        Relayout(table);

        Control cell = centered.Parent.Parent;
        int left = centered.Left;
        int right = centered.Parent.Width - centered.Right;
        Assert.InRange(Math.Abs(left - right), 0, 1);
        Assert.True(plain.Left < plain.Parent.Width - plain.Right - 10, "an ordinary button stays at the left");
    }

    [Fact]
    public void AHiddenRow_TakesNoRoom_TheRowsBelowMoveUp_AndShowingItBringsItBack()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        Button first = new Button { Text = "a" };
        Button second = new Button { Text = "b" };
        PropertyRow row = table.AddRow("First", first);
        table.AddRow("Second", second);
        Relayout(table);
        int top = LabelOf(table, "Second").Top;
        int height = table.Height;

        row.Visible = false;
        Relayout(table);

        Assert.False(row.Visible);
        Assert.False(first.Visible);
        Assert.False(LabelOf(table, "First").Visible);
        Assert.True(LabelOf(table, "Second").Top < top);
        Assert.True(table.Height < height);

        row.Visible = true;
        Relayout(table);

        Assert.True(first.Visible);
        Assert.Equal(top, LabelOf(table, "Second").Top);
        Assert.Equal(height, table.Height);
    }

    [Fact]
    public void ADisabledRow_LocksTheEditors_ButTheyKeepTheirOwnEnabled()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        Button free = new Button();
        Button locked = new Button { Enabled = false };
        PropertyRow row = table.AddRow("Row", free, locked);
        Relayout(table);

        row.Enabled = false;

        Assert.False(row.Enabled);
        Assert.False(free.Enabled);
        Assert.False(LabelOf(table, "Row").Enabled);

        row.Enabled = true;

        Assert.True(row.Enabled);
        Assert.True(free.Enabled);
        Assert.False(locked.Enabled);
    }

    [Fact]
    public void ASectionCanBeHiddenToo_AndAHandleOfClearedRowsDoesNothing()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        PropertyRow section = table.AddSection("Section");
        PropertyRow row = table.AddRow("Row", new Button());
        Relayout(table);

        section.Visible = false;
        Assert.False(LabelOf(table, "Section").Visible);

        table.ClearRows();

        Assert.Null(Record.Exception(() => row.Visible = false));
        Assert.Null(Record.Exception(() => row.Enabled = false));
        Assert.Null(Record.Exception(() => section.Visible = true));
    }

    [Fact]
    public void TheLabelWidth_IsScaledToTheScreen_AndFollowedByTheRowsThatAreThere()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        table.AddRow("Row", new Button());
        Relayout(table);

        Assert.Equal(130, table.LabelWidth);
        Assert.Equal(Dpi.Scale(table, 130), LabelOf(table, "Row").Width);

        table.LabelWidth = 220;
        Relayout(table);

        Assert.Equal(Dpi.Scale(table, 220), LabelOf(table, "Row").Width);
        Assert.Throws<ArgumentOutOfRangeException>(() => table.LabelWidth = 0);
    }

    [Fact]
    public void ALabelIsCutOnlyWhenItsTextDoesNotFitTheRow_AndAWiderColumnHoldsIt()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        table.AddRow("Short", new Button());
        table.AddRow(LongText, new Button());
        Relayout(table);

        Assert.False(PropertyTable.IsCut((ScrollingLabel)LabelOf(table, "Short")));
        Assert.True(PropertyTable.IsCut((ScrollingLabel)LabelOf(table, LongText)));

        table.LabelWidth = 900;
        Relayout(table);

        Assert.False(PropertyTable.IsCut((ScrollingLabel)LabelOf(table, LongText)));
    }

    [Fact]
    public void ALongLabel_WrapsOntoMoreLines_AndIsNotCutWhileTheLinesFitTheRow()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        string twoLines = "Name of the folder for the files";
        table.AddRow(twoLines, new Button());
        Relayout(table);
        ScrollingLabel label = (ScrollingLabel)LabelOf(table, twoLines);

        int oneLine = TextRenderer.MeasureText("A", label.Font).Height;
        int needed = TextRenderer.MeasureText(twoLines, label.Font, new Size(label.ClientSize.Width - label.Padding.Horizontal, int.MaxValue), label.GetTextFormatFlags()).Height;

        Assert.False(label.AutoEllipsis);
        Assert.True(needed >= 2 * oneLine - 2, "the text did not wrap");
        Assert.False(PropertyTable.IsCut(label));
    }

    [Fact]
    public void ThePointerOverALabel_DoesNotBreakWhenTheLabelIsCutOrNot()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        table.AddRow("Short", new Button());
        table.AddRow(LongText, new Button());
        Relayout(table);

        foreach (string text in new[] { "Short", LongText })
            Assert.Null(Record.Exception(() => LabelOf(table, text).InvokePrivate("OnMouseEnter", EventArgs.Empty)));
    }

    [Fact]
    public void TheTextOfARow_CanBeReadAndChanged_AndFollowsASourceThatIsAskedForAgain()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        PropertyRow row = table.AddRow("First", new Button());
        Assert.Equal("First", row.Text);

        row.Text = "Other";
        Assert.Equal("Other", row.Text);
        row.Text = null!;
        Assert.Equal("", row.Text);

        string current = "one";
        int assigned = 0;
        row.TextSource = () => current;
        Assert.Equal("one", row.Text);

        current = "two";
        row.InvokePrivate("RefreshText");
        Assert.Equal("two", row.Text);
        Assert.NotNull(row.TextSource);

        row.TextSource = null!;
        current = "three";
        row.InvokePrivate("RefreshText");
        Assert.Equal("two", row.Text);
        Assert.Equal(0, assigned);
    }

    [Fact]
    public void ARowWithNoControlsAtAll_HasNoTextAndIsEnabled()
    {
        PropertyTable table = _host.Show(new PropertyTable());
        PropertyRow section = table.AddSection("Section");

        Assert.Equal("Section", section.Text);
        Assert.True(section.Enabled);
    }

    [Fact]
    public void TheDesigner_DoesNotSeeTheColorSet_AndKnowsTheLabelWidth()
    {
        using PropertyTable table = new PropertyTable();
        System.ComponentModel.PropertyDescriptorCollection properties = System.ComponentModel.TypeDescriptor.GetProperties(table);

        Assert.False(properties["Colors"]!.IsBrowsable);
        Assert.False(properties["LabelWidth"]!.ShouldSerializeValue(table));
        properties["LabelWidth"]!.SetValue(table, 200);
        Assert.True(properties["LabelWidth"]!.ShouldSerializeValue(table));
    }
}
