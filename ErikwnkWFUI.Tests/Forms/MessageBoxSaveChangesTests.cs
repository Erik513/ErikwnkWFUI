using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using MessageBoxButtons = ErikwnkWFUI.Forms.MessageBoxButtons;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The question "save your changes?" with three answers.</summary>
[Collection(AccentColorTestCollection.Name)]
public class MessageBoxSaveChangesTests : IDisposable
{
    public void Dispose()
    {
        UIStrings.Language = UILanguage.English;
        AppLocalization.Language = AppLanguage.English;
    }

    [Fact]
    public void TheTexts_ExistInBothLanguages_AndTheGermanOnesAreGerman()
    {
        foreach (UILanguage language in new[] { UILanguage.English, UILanguage.German })
        {
            UIStrings.Language = language;

            foreach (string key in new[] { "Save", "Discard", "SaveChanges", "SaveChangesTitle" })
                Assert.NotEqual("MessageBox." + key, UIStrings.Get("MessageBox." + key));
        }

        Assert.Equal("Speichern", UIStrings.Get("MessageBox.Save"));
        Assert.Equal("Nicht speichern", UIStrings.Get("MessageBox.Discard"));
    }

    [Fact]
    public void TheQuestion_IsAThreeButtonBox_WithSaveFirst_AndSaveAsTheDefault()
    {
        using MessageBoxForm form = UIStyles.Forms.CreateMessageStandard(
            UIStrings.Get("MessageBox.SaveChanges"), UIStrings.Get("MessageBox.SaveChangesTitle"), MessageBoxButtons.YesNoCancel, ErikwnkWFUI.Forms.MessageBoxIcon.Question,
            null, null, null, MessageBoxDefault.Button1,
            new[] { UIStrings.Get("MessageBox.Save"), UIStrings.Get("MessageBox.Discard"), null }, false);

        List<Button> buttons = form.GetPrivateField<List<Button>>("_dialogButtons")!;

        Assert.Equal(3, buttons.Count);
        Assert.Equal("Save", buttons[0].Text);
        Assert.Equal("Don't save", buttons[1].Text);
    }
    [Fact]
    public void OwnButtonTexts_ReplaceTheOnesOfTheLibrary()
    {
        string[] seen = null!;

        // The window is made and read while it is open; a timer closes it (it counts as Cancel).
        using System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 50 };
        timer.Tick += (sender, e) =>
        {
            MessageBoxForm? form = Application.OpenForms.OfType<MessageBoxForm>().FirstOrDefault();

            if (form == null)
                return;

            timer.Stop();
            seen = form.GetPrivateField<List<Button>>("_dialogButtons")!.Select(button => button.Text).ToArray();
            form.Close();
        };
        timer.Start();

        SaveChangesResult result = ErikwnkWFUI.Forms.MessageBox.AskSaveChanges(saveText: "Save and close", discardText: "Close anyway");

        Assert.Equal(SaveChangesResult.Cancel, result);
        Assert.Equal(new[] { "Save and close", "Close anyway" }, seen.Take(2).ToArray());
    }

}
