using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.PropertyTables;

/// <summary>Sections that fold away, the description of a row, and clearing while a list is open.</summary>
[Collection(AccentColorTestCollection.Name)]
public class PropertyTableSectionsTests : IDisposable
{
    private readonly Form _form;
    private readonly PropertyTable _table;

    public PropertyTableSectionsTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(360, 400)
        };
        _table = UIStyles.PropertyTables.CreateStandard();
        _form.Controls.Add(_table);
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private static Control Header(PropertyRow section) => section.GetPrivateField<Control[]>("_parts")[0];

    private static void Press(Control header, Keys key) => header.InvokePrivate("OnKeyDown", new KeyEventArgs(key));

    [Fact]
    public void ACollapsedSection_HidesItsRows_UpToTheNextSection()
    {
        PropertyRow first = _table.AddSection("One");
        PropertyRow a = _table.AddRow("a", new TextBox());
        PropertyRow second = _table.AddSection("Two");
        PropertyRow b = _table.AddRow("b", new TextBox());
        int open = _table.PreferredHeight;
        int changes = 0;
        first.CollapsedChanged += (s, e) => changes++;

        first.Collapsed = true;

        Assert.True(_table.PreferredHeight < open);
        Assert.False(Header(a).Visible);
        Assert.True(Header(b).Visible);
        Assert.True(a.Visible); // what the program says stays
        Assert.Equal(1, changes);

        // A row added to a folded section is folded away too.
        PropertyRow late = _table.AddRow("late", new TextBox());
        _table.MoveRow(late, second);
        Assert.False(Header(late).Visible);

        first.Collapsed = false;
        Assert.True(Header(a).Visible);
        Assert.True(Header(late).Visible);
    }

    [Fact]
    public void AHiddenRow_StaysHidden_WhenItsSectionOpens_AndAHiddenSectionFoldsNothing()
    {
        PropertyRow section = _table.AddSection("One");
        PropertyRow row = _table.AddRow("a", new TextBox());
        row.Visible = false;
        section.Collapsed = true;
        section.Collapsed = false;
        Assert.False(Header(row).Visible);

        row.Visible = true;
        section.Collapsed = true;
        section.Visible = false;
        Assert.True(Header(row).Visible);
    }

    [Fact]
    public void TheHeader_TakesClicksAndKeys_OnlyWhenSectionsCanBeFolded()
    {
        PropertyRow section = _table.AddSection("One");
        Control header = Header(section);

        Press(header, Keys.Space);
        header.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.False(section.Collapsed);
        Assert.False(header.TabStop);

        _table.CollapsibleSections = true;
        Assert.True(header.TabStop);
        header.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.True(section.Collapsed);
        Press(header, Keys.Right);
        Assert.False(section.Collapsed);
        Press(header, Keys.Left);
        Press(header, Keys.Left);
        Assert.True(section.Collapsed);
        Press(header, Keys.Enter);
        Assert.False(section.Collapsed);
    }

    [Fact]
    public void ADescription_MakesTheRowHigher_WrapsWithTheWidth_AndGoesAgain()
    {
        PropertyRow row = _table.AddRow("a", new TextBox());
        int plain = _table.PreferredHeight;

        row.Description = "Applies after a restart.";
        int oneLine = _table.PreferredHeight;
        Assert.True(oneLine > plain);

        row.Description = "Applies after a restart of the program, and only to the windows that are opened after that restart has been made.";
        int wrapped = _table.PreferredHeight;
        Assert.True(wrapped > oneLine);

        _form.ClientSize = new Size(900, 400);
        Assert.True(_table.PreferredHeight < wrapped);

        row.Visible = false;
        row.Visible = true;
        Assert.True(_table.PreferredHeight > plain);

        row.Description = "";
        Assert.Equal(plain, _table.PreferredHeight);
    }

    [Fact]
    public void ClearingWhileAListIsOpen_ClosesIt_AndTheBoxCanBeUsedAgain()
    {
        System.Windows.Forms.ComboBox box = UIStyles.ComboBoxes.CreateStandard();
        box.Items.AddRange(new object[] { "a", "b" });
        _table.AddRow("choice", box);
        box.DroppedDown = true;

        _table.ClearRows();

        Assert.False(box.DroppedDown);
        _table.AddRow("choice", box);
        Assert.Equal(2, box.Items.Count);
        box.DroppedDown = true;
        Assert.True(box.DroppedDown);
        box.DroppedDown = false;
    }
}
