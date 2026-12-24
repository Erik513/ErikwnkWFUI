using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using Label = System.Windows.Forms.Label;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

[Collection(AccentColorTestCollection.Name)]
public class TitledListBoxHeaderTests
{
    private static string Shown(TitledListBox box) => box.GetPrivateField<Label>("_titleLabel")!.Text;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheCount_FollowsTheItems(bool withWindow)
    {
        using var form = new Form { ShowInTaskbar = false };
        TitledListBox box = UIStyles.TitledListBoxes.CreateStandard("Files");
        form.Controls.Add(box);

        if (withWindow)
            form.Show();

        box.Items.Add("a");
        box.ShowItemCount = true;
        box.Items.AddRange(new object[] { "b", "c" });

        if (!withWindow)
            form.Show();                                  // the items reach the native list now

        Assert.Equal("Files (3)", Shown(box));
        Assert.Equal("Files", box.Title);

        box.Items.RemoveAt(0);
        Assert.Equal("Files (2)", Shown(box));

        box.Items.Clear();
        Assert.Equal("Files (0)", Shown(box));

        box.DataSource = new[] { "x", "y" };
        Assert.Equal("Files (2)", Shown(box));

        box.ShowItemCount = false;
        Assert.Equal("Files", Shown(box));
    }

    [Fact]
    public void HeaderButtons_StandSideBySideAtTheRight_AndRunTheirAction()
    {
        using var form = new Form { ShowInTaskbar = false, ClientSize = new System.Drawing.Size(300, 200) };
        TitledListBox box = UIStyles.TitledListBoxes.CreateStandard("Files");
        box.Dock = DockStyle.Fill;
        form.Controls.Add(box);
        form.Show();
        int added = 0;

        System.Windows.Forms.Button add = box.AddHeaderButton(UIStyles.Symbols.Add, "Add", () => added++);
        System.Windows.Forms.Button delete = box.AddHeaderButton(UIStyles.Symbols.Delete, () => "Delete", () => { });
        form.PerformLayout();
        add.PerformClick();

        Assert.Equal(1, added);
        Assert.True(add.Right <= delete.Left);
        Assert.True(box.GetPrivateField<Label>("_titleLabel")!.Right <= add.Parent!.Left, "the title lies under the buttons");
        Assert.Equal(box.HeaderHeight, add.Top + add.Height + add.Top, 1.0);

        box.HeaderHeight = 40;
        Assert.InRange(add.Top, 6, 10);
    }

    [Fact]
    public void AButtonShowsTheTitleBar_AlsoWithoutATitle()
    {
        using TitledListBox box = UIStyles.TitledListBoxes.CreateStandard();
        var header = box.GetPrivateField<System.Windows.Forms.Panel>("_headerPanel")!;
        using var form = new Form { ShowInTaskbar = false };
        form.Controls.Add(box);
        form.Show();

        Assert.False(header.Visible);

        box.AddHeaderButton(UIStyles.Symbols.Add, "Add", () => { });

        Assert.True(header.Visible);
        Assert.Throws<ArgumentNullException>(() => box.AddHeaderButton(UIStyles.Symbols.Add, "Add", null!));
    }
}
