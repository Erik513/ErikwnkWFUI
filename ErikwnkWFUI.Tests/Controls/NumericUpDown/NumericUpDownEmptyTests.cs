using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using Box = ErikwnkWFUI.Controls.NumericUpDown;

namespace ErikwnkWFUI.Tests.Controls.NumericUpDown;

/// <summary>The empty field, and the steps of ten with Shift.</summary>
[Collection(AccentColorTestCollection.Name)]
public class NumericUpDownEmptyTests : IDisposable
{
    private readonly Form _form;

    public NumericUpDownEmptyTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 100)
        };
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private Box Add(Box box)
    {
        box.Width = 120;
        _form.Controls.Add(box);
        box.Refresh();

        return box;
    }

    private static void Type(Box box, string text)
    {
        box.Controls.Cast<Control>().First(child => child is TextBox).Text = text;
    }

    [Fact]
    public void AnOptionalField_StartsEmpty_AndTakesWhatIsTyped()
    {
        Box box = Add(UIStyles.NumericUpDowns.CreateOptional("any", 0, 100));
        var seen = new List<decimal?>();
        box.NullableValueChanged += (sender, e) => seen.Add(box.NullableValue);

        Assert.Null(box.NullableValue);
        Assert.Equal("", box.Text);

        Type(box, "0");
        box.InvokePrivate("ValidateEditText");
        Assert.Equal(0m, box.NullableValue);
        Assert.Equal("0", box.Text);

        Type(box, "42");
        box.InvokePrivate("ValidateEditText");
        Assert.Equal(42m, box.NullableValue);

        Type(box, "");
        box.InvokePrivate("ValidateEditText");
        Assert.Null(box.NullableValue);
        Assert.Equal("", box.Text);
        Assert.Equal(42m, box.Value);
        Assert.Equal(new decimal?[] { 0m, 42m, null }, seen);
    }

    [Fact]
    public void AnArrowOnAnEmptyField_ShowsTheNumberAgain_AndTheNextOneSteps()
    {
        Box box = Add(UIStyles.NumericUpDowns.CreateOptional("any", 5, 100));

        box.UpButton();
        Assert.Equal(5m, box.NullableValue);

        box.UpButton();
        Assert.Equal(6m, box.NullableValue);
    }

    [Fact]
    public void ASetValue_FillsTheField_AlsoTheNumberItHad_AndNullEmptiesIt()
    {
        Box box = Add(UIStyles.NumericUpDowns.CreateOptional("any"));
        box.Suffix = " px";
        Assert.Equal("", box.Text);

        box.NullableValue = 0;
        Assert.Equal("0 px", box.Text);

        box.NullableValue = null;
        Assert.Equal("", box.Text);

        box.Value = 7;
        Assert.Equal(7m, box.NullableValue);
    }

    [Fact]
    public void AnOrdinaryField_CannotBeEmptied()
    {
        Box box = Add((Box)UIStyles.NumericUpDowns.CreateStandard(value: 3));

        Assert.Equal(3m, box.NullableValue);
        Assert.Throws<InvalidOperationException>(() => box.NullableValue = null);
    }

    [Fact]
    public void Shift_MakesTheStepTenTimesAsLarge_ForArrowsKeysAndWheel()
    {
        Box box = Add((Box)UIStyles.NumericUpDowns.CreateStandard(0, 1000, 2, 100));
        box.HeldKeys = () => Keys.Shift;

        box.UpButton();
        Assert.Equal(120m, box.Value);

        box.InvokePrivate("OnTextBoxKeyDown", box, new KeyEventArgs(Keys.Shift | Keys.Down));
        Assert.Equal(100m, box.Value);

        box.InvokePrivate("OnMouseWheel", new HandledMouseEventArgs(MouseButtons.None, 0, 0, 0, 120));
        Assert.Equal(120m, box.Value);
        Assert.Equal(2m, box.Increment);

        box.HeldKeys = () => Keys.None;
        box.UpButton();
        Assert.Equal(122m, box.Value);
    }
}
