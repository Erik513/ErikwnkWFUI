using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The right-click menu of the box: Undo, Cut, Copy, Paste, Select all in the language of the library; read-only and password boxes offer less. [Collection]: the language is static state of the process.</summary>
[Collection(LanguageTestCollection.Name)]
public class TextBoxContextMenuTests : IDisposable
{
    private readonly TextBoxHost _host = new TextBoxHost();

    public void Dispose()
    {
        _host.Dispose();
        UIStrings.Language = UILanguage.English;
    }

    private static ToolStripMenuItem Item(TextField box, string text)
    {
        box.UpdateEditMenu();

        return box.EditMenu.Items.OfType<ToolStripMenuItem>().First(item => item.Text == text);
    }

    [Fact]
    public void AnEditableBox_OffersCutAndCopyForASelection_AndSelectAllForText()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard());
        box.Text = "hello";

        Assert.False(Item(box, "Copy").Enabled);
        Assert.True(Item(box, "Select all").Enabled);

        box.SelectAll();
        Assert.True(Item(box, "Cut").Enabled);
        Assert.True(Item(box, "Copy").Enabled);
        Assert.True(Item(box, "Cut").Available);
    }

    [Fact]
    public void AReadOnlyBox_KeepsCopyAndSelectAll_AndHidesWhatChangesTheText()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard());
        box.Text = "hello";
        box.ReadOnly = true;
        box.SelectAll();

        Assert.True(Item(box, "Copy").Enabled);
        Assert.True(Item(box, "Select all").Available);
        Assert.False(Item(box, "Cut").Available);
        Assert.False(Item(box, "Paste").Available);
        Assert.False(Item(box, "Undo").Available);
    }

    [Fact]
    public void ABoxForAPassword_NeverOffersCutOrCopy()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard());
        box.UseSystemPasswordChar = true;
        box.Text = "secret";
        box.SelectAll();

        Assert.False(Item(box, "Cut").Enabled);
        Assert.False(Item(box, "Copy").Enabled);
    }

    [Fact]
    public void TheTexts_AreInTheLanguageOfTheLibrary()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard());
        UIStrings.Language = UILanguage.German;

        Assert.True(Item(box, "Ausschneiden").Available);
        Assert.True(Item(box, "Einfügen").Available);
        Assert.True(Item(box, "Alles auswählen").Available);
    }

    [Fact]
    public void TheSwitch_IsOnByDefault_AndAMenuOfTheProgramIsLeftAlone()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard());

        Assert.True(box.ThemedContextMenu);
        Assert.Null(box.ContextMenuStrip);
    }
}
