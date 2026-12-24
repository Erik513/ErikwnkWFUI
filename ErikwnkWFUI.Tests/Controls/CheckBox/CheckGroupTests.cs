using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.CheckBox;

public class CheckGroupTests
{
    private static System.Windows.Forms.CheckBox Box(bool isChecked = false) => UIStyles.CheckBoxes.CreateStandard("x", isChecked: isChecked);

    [Fact]
    public void TheBoxAbove_ShowsNoneSomeOrAll()
    {
        var all = Box();
        var one = Box(true);
        var two = Box();
        using var group = new CheckGroup(all, one, two);

        Assert.Equal(CheckState.Indeterminate, all.CheckState);
        two.Checked = true;
        Assert.Equal(CheckState.Checked, all.CheckState);
        one.Checked = two.Checked = false;
        Assert.Equal(CheckState.Unchecked, all.CheckState);
    }

    [Fact]
    public void AClickAbove_ChecksAll_AndTheNextOneUnchecksAll_AndTellsOnceEach()
    {
        var all = Box();
        var one = Box(true);
        var two = Box();
        using var group = new CheckGroup(all, one, two);
        int told = 0;
        group.SelectionChanged += (_, _) => told++;

        all.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.Equal(2, group.CheckedBoxes.Count);
        Assert.Equal(CheckState.Checked, all.CheckState);

        all.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.Empty(group.CheckedBoxes);
        Assert.Equal(2, told);
    }

    [Fact]
    public void ADisabledBox_IsLeftAsItIs()
    {
        var all = Box();
        var free = Box();
        var locked = Box();
        locked.Enabled = false;
        using var group = new CheckGroup(all, free, locked);

        all.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.True(free.Checked);
        Assert.False(locked.Checked);
        Assert.Equal(CheckState.Indeterminate, all.CheckState);

        all.InvokePrivate("OnClick", EventArgs.Empty);
        Assert.False(free.Checked);
    }

    [Fact]
    public void SettingTheBoxAbove_FromTheProgram_ChangesTheOthers_AndDisposingLetsGo()
    {
        var all = Box();
        var one = Box();
        var group = new CheckGroup(all, one);

        all.Checked = true;
        Assert.True(one.Checked);

        group.Dispose();
        Assert.True(all.AutoCheck);
        all.Checked = false;
        Assert.True(one.Checked);
    }

    [Theory]
    [InlineData(UICorners.Square, true)]
    [InlineData(UICorners.Round, false)]
    public void TheCornersOfTheBox_FollowTheSetting(UICorners corners, bool cornerIsFilled)
    {
        var box = (ErikwnkWFUI.Controls.CheckBox)UIStyles.CheckBoxes.CreateStandard("", isChecked: true);
        box.AutoSize = false;
        box.Size = new Size(20, 20);
        box.SetCorners(corners);

        using var picture = new Bitmap(20, 20);
        box.DrawToBitmap(picture, new Rectangle(0, 0, 20, 20));

        int side = Enumerable.Range(0, 20).First(x => picture.GetPixel(x, 10) != picture.GetPixel(0, 0));
        int top = Enumerable.Range(0, 20).First(y => picture.GetPixel(10, y) != picture.GetPixel(0, 0));

        Assert.Equal(cornerIsFilled, picture.GetPixel(side, top) != picture.GetPixel(0, 0));
    }
}
