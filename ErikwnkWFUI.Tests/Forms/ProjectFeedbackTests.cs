using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using MessageBoxButtons = ErikwnkWFUI.Forms.MessageBoxButtons;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>Wishes of the projects (2026-12-26): About on the version of an AppForm, typed factories, popups and text dialogs.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ProjectFeedbackTests
{
    [Fact]
    public void AboutInTheOptions_BringsTheVersionStrip_AndMakesTheVersionALink() => StaThread.Run(() =>
    {
        FormOptions options = FormOptions.CreateStandard();
        options.About = new AboutInfo { License = "MIT License" };

        using AppForm form = new AppForm(options);

        Assert.Same(options.About, form.About);
        Assert.NotNull(form.VersionLabel);
        Assert.Equal(Cursors.Hand, form.VersionLabel.Cursor);

        form.About = null;

        Assert.Equal(Cursors.Default, form.VersionLabel.Cursor);
    });

    [Fact]
    public void WithoutAbout_TheVersionIsOnlyAText_AndAWindowWithoutAStripTakesOneToo() => StaThread.Run(() =>
    {
        FormOptions options = FormOptions.CreateStandard();
        options.VersionText = "v1.0.0";

        using AppForm form = new AppForm(options);
        using AppForm bare = new AppForm();

        bare.About = new AboutInfo();

        Assert.NotEqual(Cursors.Hand, form.VersionLabel.Cursor);
        Assert.Null(bare.VersionLabel);
    });

    [Fact]
    public void TheVersionOfTheStripIsTheOneOfTheAboutWindow() => StaThread.Run(() =>
    {
        Assert.Equal("v2", new AboutInfo().WithVersion("v2").Version);
        Assert.Equal("7", new AboutInfo { Version = "7" }.WithVersion("v2").Version);
    });

    [Fact]
    public void FactoriesGiveTheTypesOfTheLibrary() => StaThread.Run(() =>
    {
        foreach (System.Type group in typeof(UIStyles).GetNestedTypes())
        {
            foreach (System.Reflection.MethodInfo method in group.GetMethods())
            {
                string returned = method.ReturnType.Name;

                if (method.ReturnType.Assembly == typeof(Control).Assembly && (returned == "TextBox" || returned == "ProgressBar" || returned == "CheckBox"
                        || returned == "RadioButton" || returned == "DataGridView" || returned == "ListView" || returned == "NumericUpDown" || returned == "GroupBox"))
                    Assert.Fail(group.Name + "." + method.Name + " returns the system " + returned);
            }
        }
    });

    [Fact]
    public void ATextDialogWithAColor_HasItOnTheButtonThatGoesOn_AndTheOtherIsNeutral() => StaThread.Run(() =>
    {
        UIColorSet colors = UIStyles.Colors.Sets.Primary;

        using MessageBoxForm plain = UIStyles.Forms.CreateTextStandard("Text", "Title", MessageBoxButtons.YesNo);
        using MessageBoxForm colored = UIStyles.Forms.CreateTextStandard("Text", "Title", MessageBoxButtons.YesNo, colors: colors);

        var before = Buttons(plain);
        var after = Buttons(colored);

        Assert.Equal(UIStyles.Colors.Sets.Green.Basic, before[0].BackColor);
        Assert.Equal(UIStyles.Colors.Sets.Red.Basic, before[1].BackColor);
        Assert.Equal(colors.Basic, after[0].BackColor);
        Assert.NotEqual(UIStyles.Colors.Sets.Red.Basic, after[1].BackColor);
        Assert.NotEqual(colors.Basic, after[1].BackColor);
    });

    [Fact]
    public void TheListBoxHandsOnShowAlwaysToItsTitledForm() => StaThread.Run(() =>
    {
        using TitledListBox titled = new TitledListBox();

        Assert.False(titled.ItemPopupShowAlways);

        titled.ItemPopupShowAlways = true;

        Assert.True(titled.ItemPopupShowAlways);
    });

    [Theory]
    [InlineData(ComboBoxStyle.DropDown)]
    [InlineData(ComboBoxStyle.DropDownList)]
    public void SearchAsYouType_KeepsTheHeight_AndTheTextFieldStandsWhereTheTextOfAListIs(ComboBoxStyle style) => StaThread.Run(() =>
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
        ErikwnkWFUI.Controls.ComboBox box = new ErikwnkWFUI.Controls.ComboBox { DropDownStyle = style, Width = 200 };
        box.Items.Add("Berlin");
        form.Controls.Add(box);
        form.Show();
        int height = box.Height;

        box.SearchAsYouType = true;
        box.Refresh();
        Application.DoEvents();

        Assert.Equal(height, box.Height);

        if (box.DropDownStyle != ComboBoxStyle.DropDown)
            return;

        Info info = new Info { cbSize = Marshal.SizeOf(typeof(Info)) };
        GetComboBoxInfo(box.Handle, ref info);
        GetWindowRect(info.edit, out Rect r);
        Rectangle field = box.RectangleToClient(Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom));

        Assert.Equal((box.Height - box.Font.Height) / 2, field.Top);
        Assert.True(field.Left >= 8);
    });

    [Fact]
    public void AnActionButtonOfAMessageBox_RunsItsAction_AndLeavesTheBoxOpen() => StaThread.Run(() =>
    {
        using MessageBoxForm form = UIStyles.Forms.CreateTextStandard("Text", "Title");
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-4000, -4000);
        int runs = 0;

        form.AddActionButton("Open the web page of the developer", () => runs++);
        form.Show();

        Button button = Find(form, "Open the web page of the developer")!;
        button.PerformClick();

        Assert.Equal(1, runs);
        Assert.True(form.Visible);
        Assert.Equal(DialogResult.None, form.DialogResult);
        Assert.True(button.Width >= TextRenderer.MeasureText(button.Text, button.Font).Width);
        Assert.Throws<System.ArgumentException>(() => form.AddActionButton("", () => { }));
        Assert.Throws<System.ArgumentNullException>(() => form.AddActionButton("x", null!));
    });

    [Fact]
    public void ThePopupColorsOfAList_AreKept_AndTheAccentFollows() => StaThread.Run(() =>
    {
        using TitledListBox titled = new TitledListBox();

        Assert.Null(titled.ItemPopupColors);

        titled.ItemPopupColors = UIStyles.Colors.Sets.Green;
        Assert.Equal(UIStyles.Colors.Sets.Green.Basic, titled.ItemPopupColors.Basic);

        titled.ItemPopupColors = UIStyles.Colors.Sets.Primary;
        Color before = UIStyles.Colors.Primary;

        try
        {
            UIStyles.Colors.SetAccent(Color.FromArgb(150, 40, 40));

            Assert.Equal(UIStyles.Colors.Sets.Primary.Basic, titled.ItemPopupColors.Basic);
        }
        finally
        {
            UIStyles.Colors.SetAccent(before);
        }
    });

    private static Button? Find(Control parent, string text)
    {
        foreach (Control child in parent.Controls)
        {
            if (child is Button button && button.Text == text)
                return button;

            if (Find(child, text) is Button found)
                return found;
        }

        return null;
    }

    private static System.Collections.Generic.List<Button> Buttons(MessageBoxForm form)
    {
        return (System.Collections.Generic.List<Button>)typeof(MessageBoxForm)
            .GetField("_dialogButtons", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(form)!;
    }

    private struct Rect { public int Left, Top, Right, Bottom; }

    private struct Info { public int cbSize; public Rect item; public Rect button; public int state; public System.IntPtr combo, edit, list; }

    [DllImport("user32.dll")] private static extern bool GetComboBoxInfo(System.IntPtr handle, ref Info info);

    [DllImport("user32.dll")] private static extern bool GetWindowRect(System.IntPtr handle, out Rect rect);
}
