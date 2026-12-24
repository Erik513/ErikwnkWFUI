using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Tests.Controls.PropertyTables;

// Single rows are removed, moved and (added and moved) inserted.
public class PropertyTableRowChangeTests
{
    private sealed class Table : IDisposable
    {
        public readonly Form Form = new Form { ClientSize = new Size(500, 400) };
        public readonly PropertyTable Value = new PropertyTable { Dock = DockStyle.Fill };
        public readonly TextBox[] Boxes = { new TextBox(), new TextBox(), new TextBox() };
        public readonly PropertyRow Section;
        public readonly PropertyRow[] Rows = new PropertyRow[3];

        public Table()
        {
            Section = Value.AddSection("Section");

            for (int i = 0; i < 3; i++)
                Rows[i] = Value.AddRow("Row " + i, Boxes[i]);

            Form.Controls.Add(Value);
            // (Shown, away from the screen: only a window that is shown lays out what is nested in it.)
            Form.StartPosition = FormStartPosition.Manual;
            Form.Location = new Point(-4000, -4000);
            Form.ShowInTaskbar = false;
            Form.Show();
        }

        public int Top(Control control) => control.PointToScreen(Point.Empty).Y;

        public void Dispose()
        {
            Form.Dispose();

            foreach (TextBox box in Boxes)
                box.Dispose();
        }
    }

    [Fact]
    public void ARemovedRow_IsGone_ItsEditorIsNot_AndTheRowsBelowMoveUp()
    {
        using Table table = new Table();
        int height = table.Value.PreferredHeight;
        // (Not the last row: that one takes the room the table has left over.)
        int placeOfFirst = table.Top(table.Boxes[0]);

        Assert.True(table.Value.RemoveRow(table.Rows[0]));

        Assert.False(table.Boxes[0].IsDisposed);
        Assert.Null(table.Boxes[0].Parent);
        Assert.True(table.Value.PreferredHeight < height);
        Assert.Equal(placeOfFirst, table.Top(table.Boxes[1]));
        Assert.False(table.Value.RemoveRow(table.Rows[0]));
        table.Rows[0].Visible = false;

        // The box can be used again.
        table.Value.AddRow("again", table.Boxes[0]);
        Assert.True(table.Top(table.Boxes[0]) > table.Top(table.Boxes[2]));
    }

    [Fact]
    public void AMovedRow_StandsInFrontOfTheOther_AndTabGoesThatWay()
    {
        using Table table = new Table();

        Assert.True(table.Value.MoveRow(table.Rows[2], table.Rows[0]));

        Assert.True(table.Top(table.Boxes[2]) < table.Top(table.Boxes[0]));
        Assert.True(table.Top(table.Boxes[0]) < table.Top(table.Boxes[1]));
        Assert.Same(table.Boxes[0], Next(table, table.Boxes[2]));

        Assert.True(table.Value.MoveRow(table.Rows[2], null));
        Assert.True(table.Top(table.Boxes[2]) > table.Top(table.Boxes[1]));
    }

    [Fact]
    public void ARowOfAnotherTable_IsRefused_AndASectionCanGoToo()
    {
        using Table table = new Table();
        using Table other = new Table();

        Assert.False(table.Value.RemoveRow(other.Rows[0]));
        Assert.False(table.Value.MoveRow(table.Rows[0], other.Rows[0]));
        Assert.False(table.Value.RemoveRow(null));
        Assert.True(table.Value.RemoveRow(table.Section));
    }

    private static Control Next(Table table, Control from)
    {
        Control control = from;

        do
        {
            control = table.Form.GetNextControl(control, true);
        }
        while (control != null && !(control is TextBox && control.TabStop));   // as the Tab key goes

        return control;
    }
}
