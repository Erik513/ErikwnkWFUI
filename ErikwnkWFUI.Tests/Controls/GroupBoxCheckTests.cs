using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using GroupBox = ErikwnkWFUI.Controls.GroupBox;
using Button = System.Windows.Forms.Button;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>The check box in the title of a group box.</summary>
public class GroupBoxCheckTests
{
    [Fact]
    public void Unchecked_LocksTheContents_AndCheckedFreesWhatItLocked()
    {
        using var group = new GroupBox { ShowCheckBox = true };
        var usable = new Button();
        var disabled = new Button { Enabled = false };
        group.Controls.Add(usable);
        group.Controls.Add(disabled);

        group.Checked = false;
        var late = new Button();
        group.Controls.Add(late);
        Assert.False(usable.Enabled);
        Assert.False(late.Enabled);

        group.Checked = true;
        Assert.True(usable.Enabled);
        Assert.True(late.Enabled);
        Assert.False(disabled.Enabled);
    }

    [Fact]
    public void ADisabledGroup_StillRemembersWhatItLocked()
    {
        using var group = new GroupBox { ShowCheckBox = true, Enabled = false };
        var button = new Button();
        group.Controls.Add(button);

        group.Checked = false;
        group.Enabled = true;
        Assert.False(button.Enabled);

        group.Checked = true;
        Assert.True(button.Enabled);
    }

    [Fact]
    public void WithoutTheCheckBox_NothingIsLocked()
    {
        using var group = new GroupBox { ShowCheckBox = true, Checked = false };
        var button = new Button();
        group.Controls.Add(button);

        group.ShowCheckBox = false;

        Assert.True(button.Enabled);
    }

    [Fact]
    public void AClickOnTheTitle_Toggles_AClickElsewhereDoesNot()
    {
        using var form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
        var group = new GroupBox { Text = "Proxy", ShowCheckBox = true, Size = new Size(200, 100) };
        int changes = 0;
        group.CheckedChanged += (sender, e) => changes++;
        form.Controls.Add(group);
        form.Show();
        group.Refresh();

        group.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 100, 60, 0));
        group.InvokePrivate("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 100, 60, 0));
        Assert.True(group.Checked);

        group.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 16, 7, 0));
        group.InvokePrivate("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 16, 7, 0));
        Assert.False(group.Checked);

        group.InvokePrivate("OnKeyUp", new KeyEventArgs(Keys.Space));
        Assert.True(group.Checked);
        Assert.Equal(2, changes);
    }
}
