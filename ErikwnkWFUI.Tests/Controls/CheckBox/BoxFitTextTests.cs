using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Controls.CheckBox;

// The size of a box the factory made follows its text until somebody sets a size.
public class BoxFitTextTests
{
    public static IEnumerable<object[]> Boxes()
    {
        yield return new object[] { (Func<ButtonBase>)(() => UIStyles.CheckBoxes.CreateStandard("Ok")) };
        yield return new object[] { (Func<ButtonBase>)(() => UIStyles.RadioButtons.CreateStandard("Ok")) };
    }

    [Theory]
    [MemberData(nameof(Boxes))]
    public void ALongerTextOrABiggerFont_MakesTheBoxBigger(Func<ButtonBase> make)
    {
        using ButtonBase box = make();
        Size first = box.Size;

        box.Text = "A much longer caption now";
        Assert.Equal(box.GetPreferredSize(Size.Empty), box.Size);
        Assert.True(box.Width > first.Width);

        using Font big = new Font("Segoe UI", 16f);
        box.Font = big;
        Assert.Equal(box.GetPreferredSize(Size.Empty), box.Size);
    }

    [Theory]
    [MemberData(nameof(Boxes))]
    public void ASizeThatWasSet_Stays(Func<ButtonBase> make)
    {
        using ButtonBase box = make();
        box.Size = new Size(90, 30);

        box.Text = "A much longer caption now";

        Assert.Equal(new Size(90, 30), box.Size);
    }
}
