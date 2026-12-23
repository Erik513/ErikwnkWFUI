using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The rounded corners of the input fields: text box, combo box and number field.</summary>
[Collection(AccentColorTestCollection.Name)]
public class FieldCornerTests : IDisposable
{
    private readonly UICorners _corners = UIStyles.Corners;
    private readonly Form _form;

    public FieldCornerTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 100),
            BackColor = Color.FromArgb(10, 90, 40)
        };
        _form.Show();
    }

    public void Dispose()
    {
        UIStyles.Corners = _corners;
        _form.Dispose();
    }

    private Control Add(string kind)
    {
        Control field = kind == "text" ? UIStyles.TextBoxes.CreateStandard("x")
            : kind == "combo" ? UIStyles.ComboBoxes.CreateStandard()
            : (Control)UIStyles.NumericUpDowns.CreateStandard();
        field.Bounds = new Rectangle(10, 10, 160, 30);
        _form.Controls.Add(field);
        Application.DoEvents();

        return field;
    }

    // The very corner of the field: the color of the page where it is rounded.
    private bool CornerIsPage(Control field)
    {
        using var picture = new Bitmap(field.Width, field.Height);
        field.DrawToBitmap(picture, new Rectangle(Point.Empty, field.Size));
        Color corner = picture.GetPixel(0, 0);

        return Math.Abs(corner.R - _form.BackColor.R) < 6 && Math.Abs(corner.G - _form.BackColor.G) < 6
            && Math.Abs(corner.B - _form.BackColor.B) < 6;
    }

    [Theory]
    [InlineData("text")]
    [InlineData("combo")]
    [InlineData("number")]
    public void AField_IsRoundedAsAsked_AndSquareAgain(string kind)
    {
        UIStyles.Corners = UICorners.Square;
        Control field = Add(kind);
        Assert.False(CornerIsPage(field));

        UIStyles.Corners = UICorners.Round;
        Application.DoEvents();
        Assert.True(CornerIsPage(field));

        field.SetCorners(UICorners.Square);
        Application.DoEvents();
        Assert.False(CornerIsPage(field));
    }
}
