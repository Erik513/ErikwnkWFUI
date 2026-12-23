using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.RadioButtons;

/// <summary>A group of radio buttons made from texts or from an enum.</summary>
[Collection(AccentColorTestCollection.Name)]
public class RadioPanelTests : IDisposable
{
    private enum Quality { Low = 5, High = 9, Best = 9, Off = 1 }

    private readonly UILanguage _language = UIStyles.Language;
    private readonly Form _form;

    public RadioPanelTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 300)
        };
        _form.Show();
    }

    public void Dispose()
    {
        UIStyles.Language = _language;
        _form.Dispose();
    }

    [Theory]
    [InlineData(Orientation.Vertical)]
    [InlineData(Orientation.Horizontal)]
    public void TheButtons_AreLaidOut_AndOneIsChosen(Orientation orientation)
    {
        var panel = UIStyles.RadioButtons.CreateGroupStandard(new[] { "One", "Two", "Three" }, 1, orientation);
        _form.Controls.Add(panel);
        int changes = 0;
        panel.SelectionChanged += (s, e) => changes++;

        Assert.Equal(3, panel.Buttons.Count);
        Assert.Equal(1, panel.SelectedIndex);

        for (int i = 1; i < 3; i++)
        {
            if (orientation == Orientation.Vertical)
                Assert.True(panel.Buttons[i].Top >= panel.Buttons[i - 1].Bottom);
            else
                Assert.True(panel.Buttons[i].Left >= panel.Buttons[i - 1].Right);
        }

        Assert.True(panel.Width >= panel.Buttons[2].Right && panel.Height >= panel.Buttons[2].Bottom);

        panel.Buttons[2].Checked = true;
        Assert.Equal(2, panel.SelectedIndex);
        Assert.False(panel.Buttons[1].Checked);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void AnEnumGroup_ReadsAndSetsTheValue()
    {
        var panel = UIStyles.RadioButtons.CreateGroupPrimary<Quality>();
        _form.Controls.Add(panel);

        // (Two names with one value are one button.)
        Assert.Equal(3, panel.Buttons.Count);

        panel.SelectedValue = Quality.High;
        Assert.Equal(Quality.High, panel.SelectedValue);

        panel.SelectedValue = (Quality)77;
        Assert.Null(panel.SelectedValue);
        Assert.Equal(-1, panel.SelectedIndex);
    }

    [Fact]
    public void TheTextsOfAnEnumGroup_FollowTheLanguage()
    {
        UIStyles.Language = UILanguage.English;
        var panel = UIStyles.RadioButtons.CreateGroupStandard<Quality>(
            value => (UIStyles.Language == UILanguage.German ? "de " : "en ") + (int)value, Quality.Low);
        _form.Controls.Add(panel);

        UIStyles.Language = UILanguage.German;

        Assert.All(panel.Buttons, button => Assert.StartsWith("de ", button.Text));
        Assert.Equal(Quality.Low, panel.SelectedValue);
    }

    [Fact]
    public void InAPropertyTable_TheRowIsAsHighAsTheGroup()
    {
        var table = UIStyles.PropertyTables.CreateStandard();
        _form.Controls.Add(table);
        var panel = UIStyles.RadioButtons.CreateGroupStandard(new[] { "One", "Two", "Three" });

        table.AddRow("Choice", panel);

        Assert.True(panel.Height >= panel.Buttons[2].Bottom);
        Assert.True(table.PreferredHeight >= panel.Height);
    }
}
