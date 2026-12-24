using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

/// <summary>The language choice: every language with its own name, the current one selected; a choice sets the language, a change from elsewhere moves the selection.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ComboBoxLanguageTests : IDisposable
{
    public ComboBoxLanguageTests()
    {
        UIStyles.Language = UILanguage.English;
    }

    public void Dispose()
    {
        UIStyles.Language = UILanguage.English;
        UIColors.SetAccent(UIAccentColors.Blue);
    }

    [Fact]
    public void TheChoice_ListsTheLanguagesByTheirOwnNames_SelectsTheCurrentOne_AndSetsTheLanguage()
    {
        UIStyles.Language = UILanguage.German;
        System.Windows.Forms.ComboBox box = UIStyles.ComboBoxes.CreateLanguageStandard();

        Assert.Equal(ComboBoxStyle.DropDownList, box.DropDownStyle);
        Assert.Equal(new[] { "English", "Deutsch" }, box.Items.Cast<string>().ToArray());
        Assert.Equal(1, box.SelectedIndex);

        box.SelectedIndex = 0;
        Assert.Equal(UILanguage.English, UIStyles.Language);

        box.SelectedIndex = 1;
        Assert.Equal(UILanguage.German, UIStyles.Language);
        box.Dispose();
    }

    [Fact]
    public void LanguageChosen_IsRaisedForThePickOfTheUser_NotForALanguageTheProgramSets()
    {
        UIStyles.Language = UILanguage.English;
        ErikwnkWFUI.Controls.LanguageComboBox box = UIStyles.ComboBoxes.CreateLanguageStandard();
        ErikwnkWFUI.Controls.LanguageComboBox other = UIStyles.ComboBoxes.CreateLanguagePrimary();
        int chosen = 0;
        int otherChosen = 0;
        box.LanguageChosen += (s, e) => chosen++;
        other.LanguageChosen += (s, e) => otherChosen++;

        UIStyles.Language = UILanguage.German;
        Assert.Equal(0, chosen);

        box.SelectedIndex = 0;
        Assert.Equal(1, chosen);
        Assert.Equal(UILanguage.English, UIStyles.Language);
        Assert.Equal(0, otherChosen);

        box.Dispose();
        other.Dispose();
    }

    [Fact]
    public void AChangeOfTheLanguageFromElsewhere_MovesTheSelection_WithoutSettingItAgain()
    {
        System.Windows.Forms.ComboBox box = UIStyles.ComboBoxes.CreateLanguagePrimary();
        int raised = 0;
        UIStyles.LanguageChanged += (_, _) => raised++;

        Assert.Equal(0, box.SelectedIndex);

        UIStyles.Language = UILanguage.German;
        Assert.Equal(1, box.SelectedIndex);
        Assert.Equal(1, raised);

        box.Dispose();
        UIStyles.Language = UILanguage.English;
    }

    [Fact]
    public void ThePrimaryChoice_FollowsTheAccent_AndTheStandardOneTakesAColorSet()
    {
        ErikwnkWFUI.Controls.ComboBox primary = (ErikwnkWFUI.Controls.ComboBox)UIStyles.ComboBoxes.CreateLanguagePrimary();
        ErikwnkWFUI.Controls.ComboBox yellow = (ErikwnkWFUI.Controls.ComboBox)UIStyles.ComboBoxes.CreateLanguageStandard(UIStyles.Colors.Sets.Yellow);

        Assert.Equal(UIColors.PrimarySet.Basic.ToArgb(), primary.Colors.Basic.ToArgb());
        Assert.Equal(UIStyles.Colors.Sets.Yellow.Basic.ToArgb(), yellow.Colors.Basic.ToArgb());

        UIColors.SetAccent(Color.OrangeRed);
        Assert.Equal(UIColors.PrimarySet.Basic.ToArgb(), primary.Colors.Basic.ToArgb());

        primary.Dispose();
        yellow.Dispose();
    }
}
