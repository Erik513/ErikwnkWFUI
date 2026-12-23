using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.PropertyTables;

/// <summary>The texts of the left column can be selected and copied.</summary>
[Collection(AccentColorTestCollection.Name)]
public class PropertyTableSelectableLabelTests : IDisposable
{
    private readonly Form _form;
    private readonly PropertyTable _table;

    public PropertyTableSelectableLabelTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(360, 300)
        };
        _table = UIStyles.PropertyTables.CreateStandard();
        _form.Controls.Add(_table);
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private static Control Label(PropertyRow row) => row.GetPrivateField<Control[]>("_parts")[0];

    private static TextBox Text(PropertyRow row) => Label(row).Controls.OfType<TextBox>().Single();

    [Fact]
    public void TheText_CanBeSelected_ButNotChanged_AndTabPassesIt()
    {
        PropertyRow row = _table.AddRow("Download folder", new TextBox());
        TextBox text = Text(row);

        Assert.Equal("Download folder", text.Text);
        Assert.True(text.ReadOnly);
        Assert.False(text.TabStop);
        Assert.True(text.Visible);
        text.SelectAll();
        Assert.Equal("Download folder", text.SelectedText);
        Assert.True(Label(row).ClientRectangle.Contains(text.Bounds), text.Bounds + " in " + Label(row).ClientSize);

        row.Text = "Zielordner";
        Assert.Equal("Zielordner", text.Text);
        Assert.Equal("Zielordner", row.Text);
    }

    [Fact]
    public void ALongText_Wraps_WithinTheLabel()
    {
        PropertyRow row = _table.AddRow("A label so long that even two lines do not hold all of it, and some more", new TextBox());
        TextBox text = Text(row);

        Assert.True(text.Height > text.Font.Height);
        Assert.True(Label(row).ClientRectangle.Contains(text.Bounds), text.Bounds + " in " + Label(row).ClientSize);
    }

    [Fact]
    public void ADisabledRow_AndTheSwitchOff_ShowTheOrdinaryLabel()
    {
        PropertyRow row = _table.AddRow("Name", new TextBox());

        row.Enabled = false;
        Assert.False(Text(row).Visible);
        row.Enabled = true;
        Assert.True(Text(row).Visible);

        _table.SelectableLabels = false;
        Assert.False(Text(row).Visible);
        Assert.False(Text(_table.AddRow("Later", new TextBox())).Visible);
    }
}
