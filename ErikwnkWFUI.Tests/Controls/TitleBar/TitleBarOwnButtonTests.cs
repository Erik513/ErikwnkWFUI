using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TitleBar;

/// <summary>Own buttons of a program in the title bar: where they stand, what the title is left with, and what a change of a button does.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TitleBarOwnButtonTests
{
    private static Form HostWith(TitleBarControl bar, int width = 500)
    {
        Form form = OffscreenForm.Create(new Size(width, 120), Color.Black);
        form.Controls.Add(bar);
        form.Show();
        Application.DoEvents();

        return form;
    }

    [Fact]
    public void TheButtons_StandNextToTheLogo_AndBeforeMinimize_InTheOrderOfTheCalls()
    {
        using Bitmap logo = new Bitmap(16, 16);
        using TitleBarControl bar = new TitleBarControl(logo, "Window", ContentAlignment.MiddleLeft);
        using Form host = HostWith(bar);
        Label title = bar.GetPrivateField<Label>("_titleLabel")!;
        Button minimize = bar.GetPrivateField<Button>("_minimizeButton")!;

        Button first = bar.AddButton(UIStyles.Symbols.Settings, "First", null, atLeft: true);
        Button second = bar.AddButton(UIStyles.Symbols.Help, "Second", null, atLeft: true);
        Button third = bar.AddButton(UIStyles.Symbols.Pin, "Third", null);
        Button fourth = bar.AddButton(UIStyles.Symbols.Help, "Fourth", null);

        Assert.True(first.Left > 0, "after the logo");
        Assert.Equal(first.Right, second.Left);
        Assert.Equal(second.Right, title.Left);
        Assert.Equal(third.Right, fourth.Left);
        Assert.True(fourth.Right < minimize.Left, "room for the line");
        Assert.Equal(third.Left, title.Right);
        Assert.Equal(minimize.Size, first.Size);
        Assert.Equal("First", first.AccessibleName);
    }

    [Fact]
    public void AHiddenOrDisposedButton_LeavesNoGap()
    {
        using TitleBarControl bar = new TitleBarControl(title: "Window", titleTextAlign: ContentAlignment.MiddleLeft);
        using Form host = HostWith(bar);
        Label title = bar.GetPrivateField<Label>("_titleLabel")!;
        Button minimize = bar.GetPrivateField<Button>("_minimizeButton")!;
        Button left = bar.AddButton(UIStyles.Symbols.Settings, "Left", null, atLeft: true);
        Button right = bar.AddButton(UIStyles.Symbols.Help, "Right", null);

        left.Visible = false;
        right.Visible = false;

        Assert.Equal(0, title.Left);
        Assert.Equal(minimize.Left, title.Right);

        left.Visible = true;
        Assert.Equal(left.Right, title.Left);

        left.Dispose();
        right.Dispose();
        Assert.Equal(0, title.Left);
        Assert.Equal(minimize.Left, title.Right);
    }

    [Fact]
    public void AClickRunsTheHandler_AndALaterSymbolGetsItsFont()
    {
        using TitleBarControl bar = new TitleBarControl(title: "Window");
        using Form host = HostWith(bar);
        int clicks = 0;
        Button button = bar.AddButton(UIStyles.Symbols.Settings, "Settings", (sender, e) => clicks++);

        typeof(Control).GetMethod("OnClick", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(button, new object[] { EventArgs.Empty });
        button.Text = UIStyles.Symbols.Pin;

        Assert.Equal(1, clicks);
        Assert.Equal(UIStyles.Symbols.GetFontName(UIStyles.Symbols.Pin), button.Font.Name);
    }

    [Fact]
    public void ALocalizedTooltip_FollowsTheLanguage()
    {
        UILanguage before = UIStyles.Language;

        try
        {
            UIStyles.Language = UILanguage.English;
            using TitleBarControl bar = new TitleBarControl(title: "Window");
            Button button = bar.AddButton(UIStyles.Symbols.Settings, () => UIStyles.Language == UILanguage.German ? "Einstellungen" : "Settings", null);
            Assert.Equal("Settings", button.AccessibleName);

            UIStyles.Language = UILanguage.German;
            Assert.Equal("Einstellungen", button.AccessibleName);
        }
        finally
        {
            UIStyles.Language = before;
        }
    }

    [Fact]
    public void NoSymbol_IsRefused()
    {
        using TitleBarControl bar = new TitleBarControl();

        Assert.Throws<ArgumentException>(() => bar.AddButton("", "x", null));
        Assert.Throws<ArgumentNullException>(() => bar.AddButton(UIStyles.Symbols.Help, (Func<string>)null!, null));
    }

    [Fact]
    public void AWindow_PutsTheButtonIntoItsBar_AlsoBeforeItIsShown()
    {
        using AppForm form = new AppForm(new FormOptions { Title = "Window" });

        Button button = form.AddTitleBarButton(UIStyles.Symbols.Settings, "Settings", null, atLeft: true);

        Assert.Same(form.TitleBar, button.Parent);
    }
}
