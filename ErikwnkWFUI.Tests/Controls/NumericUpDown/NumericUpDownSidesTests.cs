using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using Box = ErikwnkWFUI.Controls.NumericUpDown;

namespace ErikwnkWFUI.Tests.Controls.NumericUpDown;

/// <summary>The compact form with "-" and "+" at the sides.</summary>
[Collection(AccentColorTestCollection.Name)]
public class NumericUpDownSidesTests : IDisposable
{
    private readonly Form _form;

    public NumericUpDownSidesTests()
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

    private Box Create()
    {
        Box box = UIStyles.NumericUpDowns.CreateStepper(0, 10, 1, 5);
        box.Width = 120;
        _form.Controls.Add(box);
        box.Refresh();

        return box;
    }

    private static void Click(Box box, int field)
    {
        Rectangle place = box.GetSideField(field);
        var e = new MouseEventArgs(MouseButtons.Left, 1, place.X + place.Width / 2, place.Y + place.Height / 2, 0);
        box.InvokePrivate("OnMouseDown", e);
        box.InvokePrivate("OnMouseUp", e);
    }

    private static Control Edit(Box box) => box.Controls.Cast<Control>().First(child => child is TextBox);

    [Fact]
    public void TheNumber_SitsBetweenTheTwoButtons_AlsoAfterAResize()
    {
        Box box = Create();

        foreach (int width in new[] { 120, 200, 90 })
        {
            box.Width = width;
            Control edit = Edit(box);
            Assert.True(edit.Left >= box.GetSideField(1).Right, edit.Bounds + " / " + box.GetSideField(1));
            Assert.True(edit.Right <= box.GetSideField(0).Left, edit.Bounds + " / " + box.GetSideField(0));
            Assert.True(edit.Width > 20);
        }
    }

    [Fact]
    public void TheButtons_StepDownAndUp_WithinTheLimits()
    {
        Box box = Create();

        Click(box, 0);
        Assert.Equal(6m, box.Value);

        Click(box, 1);
        Click(box, 1);
        Assert.Equal(4m, box.Value);

        box.Value = 10;
        Click(box, 0);
        Assert.Equal(10m, box.Value);
    }

    [Fact]
    public void SwitchedOff_TheArrowsAreBack()
    {
        Box box = Create();

        box.ButtonsAtSides = false;

        Control arrows = box.Controls.Cast<Control>().First(child => child is not TextBox);
        Assert.True(arrows.Visible);
        Assert.Equal(0, Edit(box).Left - Math.Min(Edit(box).Left, 3) );
        Assert.True(Edit(box).Right <= arrows.Left);
    }
}
