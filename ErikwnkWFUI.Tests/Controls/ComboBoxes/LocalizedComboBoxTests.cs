using System.Windows.Forms;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

/// <summary>The combo box of values with texts in the program's language, and tooltips that follow the language.</summary>
[Collection(LanguageTestCollection.Name)]
public class LocalizedComboBoxTests
{
    private enum Size3 { Small, Middle, Large }

    private static void WithLanguages(Action check)
    {
        UILanguage before = UIStyles.Language;

        try
        {
            UIStyles.Language = UILanguage.English;
            check();
        }
        finally
        {
            UIStyles.Language = before;
        }
    }

    private static string Word(string english, string german) => UIStyles.Language == UILanguage.German ? german : english;

    private static ErikwnkWFUI.Controls.LocalizedComboBox<Size3> Box()
    {
        return UIStyles.ComboBoxes.CreateLocalizedStandard<Size3>()
            .Add(Size3.Small, () => Word("Small", "Klein"))
            .Add(Size3.Middle, () => Word("Middle", "Mittel"))
            .Add(Size3.Large, () => Word("Large", "Groß"));
    }

    [Fact]
    public void TheText_FollowsTheLanguage_AlsoWithoutAWindow()
    {
        WithLanguages(() =>
        {
            using var box = Box();
            box.Value = Size3.Large;
            Assert.Equal("Large", box.Text);

            UIStyles.Language = UILanguage.German;

            Assert.Equal("Groß", box.Text);
        });
    }

    [Fact]
    public void TheFirstChoiceIsSelected_AndSettingTheValueIsSilent()
    {
        WithLanguages(() =>
        {
            using var box = Box();
            box.CreateControl();
            int changes = 0;
            box.ValueChanged += (s, e) => changes++;

            Assert.Equal(Size3.Small, box.Value);
            box.Value = Size3.Large;

            Assert.Equal(Size3.Large, box.Value);
            Assert.Equal(2, box.SelectedIndex);
            Assert.Equal(0, changes);
        });
    }

    [Fact]
    public void AChoiceOfTheUser_RaisesValueChanged_Once()
    {
        WithLanguages(() =>
        {
            using var box = Box();
            box.CreateControl();
            int changes = 0;
            box.ValueChanged += (s, e) => changes++;

            box.SelectedIndex = 1;
            box.InvokePrivate("OnSelectionChangeCommitted", EventArgs.Empty);
            box.InvokePrivate("OnSelectionChangeCommitted", EventArgs.Empty);

            Assert.Equal(1, changes);
            Assert.Equal(Size3.Middle, box.Value);
        });
    }

    [Fact]
    public void TheTextsFollowTheLanguage_AndTheValueStays()
    {
        WithLanguages(() =>
        {
            using var box = Box();
            box.CreateControl();
            box.Value = Size3.Large;
            int changes = 0;
            box.ValueChanged += (s, e) => changes++;

            UIStyles.Language = UILanguage.German;

            Assert.Equal("Groß", box.GetItemText(box.SelectedItem));
            Assert.Equal("Klein", box.GetItemText(box.Items[0]));
            Assert.Equal(Size3.Large, box.Value);
            Assert.Equal(0, changes);
        });
    }

    [Fact]
    public void ATooltipOfAButton_FollowsTheLanguage_AndASecondCallReplacesIt()
    {
        WithLanguages(() =>
        {
            using Button button = UIStyles.LocalizeTooltip(UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add), () => Word("Add", "Neu"));
            Assert.Equal("Add", button.AccessibleName);

            UIStyles.Language = UILanguage.German;
            Assert.Equal("Neu", button.AccessibleName);

            UIStyles.LocalizeTooltip(button, () => Word("Plus", "Mehr"));
            Assert.Equal("Mehr", button.AccessibleName);

            UIStyles.Language = UILanguage.English;
            Assert.Equal("Plus", button.AccessibleName);
        });
    }

    [Fact]
    public void TheFactories_TakeTheTooltipAsAFunction_AndItFollowsTheLanguage()
    {
        WithLanguages(() =>
        {
            using Button preset = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add, () => Word("Add", "Neu"));
            using Button symbol = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Folder, () => Word("Folder", "Ordner"), flat: true);
            using var toggle = UIStyles.ToggleSwitches.CreatePrimary(true, () => Word("On", "An"), () => Word("Off", "Aus"));

            Assert.Equal(("Add", "Folder", "On"), (preset.AccessibleName, symbol.AccessibleName, toggle.ToolTipTextChecked));

            UIStyles.Language = UILanguage.German;

            Assert.Equal(("Neu", "Ordner", "An"), (preset.AccessibleName, symbol.AccessibleName, toggle.ToolTipTextChecked));
            Assert.Equal("Aus", toggle.ToolTipTextUnchecked);
        });
    }

    [Fact]
    public void ATooltipOfAToggleSwitch_HasATextForEachState_AndFollowsTheLanguage()
    {
        WithLanguages(() =>
        {
            using var toggle = UIStyles.LocalizeTooltip(UIStyles.ToggleSwitches.CreateStandard(), () => Word("On", "An"), () => Word("Off", "Aus"));
            Assert.Equal(("On", "Off"), (toggle.ToolTipTextChecked, toggle.ToolTipTextUnchecked));

            UIStyles.Language = UILanguage.German;
            Assert.Equal(("An", "Aus"), (toggle.ToolTipTextChecked, toggle.ToolTipTextUnchecked));
        });
    }
}
