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
    public void SeveralLines_GetTheirHeight_AndAreDrawnInTheMiddle(Func<ButtonBase> make)
    {
        using ButtonBase box = make();
        int oneLine = box.Height;

        box.Text = "First line\nSecond line\nThird line";

        Assert.True(box.Height >= oneLine + 2 * box.Font.Height - 4, $"{box.Height} px for three lines");

        using Form form = new Form { ClientSize = new Size(300, 200) };
        form.Controls.Add(box);
        using Bitmap picture = new Bitmap(box.Width, box.Height);
        box.DrawToBitmap(picture, new Rectangle(Point.Empty, box.Size));
        Color page = picture.GetPixel(picture.Width - 1, 0);
        List<int> inked = Enumerable.Range(0, picture.Height)
            .Where(y => Enumerable.Range(24, picture.Width - 24).Any(x => picture.GetPixel(x, y).ToArgb() != page.ToArgb()))
            .ToList();

        // Three lines, about as far from the top as from the bottom.
        Assert.True(inked.Last() - inked.First() > 2 * box.Font.Height - 6);
        Assert.InRange(inked.First() - (picture.Height - 1 - inked.Last()), -5, 5);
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
