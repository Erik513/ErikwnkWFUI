using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>A themed <see cref="ComboBox"/>: the closed box, the rows and the frame of the open list follow the theme (the scroll bars of the list are the system's dark ones in a dark theme).</summary>
        public static class ComboBoxes
        {
            /// <summary>A themed combo box; the selected (or hovered) row of the list is the neutral gray.</summary>
            /// <param name="comboBoxStyle">The standard WinForms style; a drop-down list the user only picks from by default.</param>
            /// <param name="colors">
            /// A color set for the selected (or hovered) row of the list instead of the neutral gray:
            /// one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a
            /// <see cref="Color"/>.
            /// </param>
            public static System.Windows.Forms.ComboBox CreateStandard(
                ComboBoxStyle comboBoxStyle = ComboBoxStyle.DropDownList,
                UIColorSet colors = null)
            {
                return UIComboBoxFactory.CreateStandard(
                    comboBoxStyle,
                    colors);
            }

            /// <summary>Like <see cref="CreateStandard"/> but with the selected row in the current accent instead of the neutral gray - mirrors <see cref="Buttons.CreatePrimary"/>.</summary>
            public static System.Windows.Forms.ComboBox CreatePrimary(
                ComboBoxStyle comboBoxStyle = ComboBoxStyle.DropDownList)
            {
                return UIComboBoxFactory.CreatePrimary(
                    comboBoxStyle);
            }

            /// <summary>
            /// A choice among values with texts that follow the language: add them with <c>Add(value, () =&gt; text)</c>, read and set
            /// <c>Value</c>, and <c>ValueChanged</c> is raised for a choice of the user only.
            /// </summary>
            /// <example>
            /// <code>
            /// var quality = UIStyles.ComboBoxes.CreateLocalizedStandard&lt;Quality&gt;()
            ///     .Add(Quality.Low, () =&gt; Loc.S("low"))
            ///     .Add(Quality.High, () =&gt; Loc.S("high"));
            /// quality.Value = settings.Quality;                 // silent
            /// quality.ValueChanged += (s, e) =&gt; settings.Quality = quality.Value;
            /// </code>
            /// </example>
            /// <param name="colors">A color set for the selected row of the list, as on <see cref="CreateStandard"/>.</param>
            public static LocalizedComboBox<T> CreateLocalizedStandard<T>(UIColorSet colors = null)
            {
                return UIComboBoxFactory.CreateLocalized<T>(colors, false);
            }

            /// <summary>Like <see cref="CreateLocalizedStandard{T}"/> with the selected row in the current accent.</summary>
            public static LocalizedComboBox<T> CreateLocalizedPrimary<T>()
            {
                return UIComboBoxFactory.CreateLocalized<T>(null, true);
            }

            /// <summary>
            /// A choice of the language of the library and of the program's own texts (<see cref="UIStyles.Language"/>): every language with its
            /// own name (English, Deutsch), the current one selected. A choice sets the language - every dialog and tooltip of the library follows, and so
            /// do the program's own texts that are given as functions or asked for <c>UIStyles.LanguageChanged</c> - and a change of the language from
            /// elsewhere moves the selection (as the theme button follows the theme). With <see cref="UIStyles.RememberAppearance"/> the choice is kept.
            /// <see cref="Controls.LanguageComboBox.LanguageChosen"/> is raised for what the user picked only.
            /// </summary>
            /// <param name="colors">A color set for the selected row of the list, as on <see cref="CreateStandard"/>.</param>
            public static Controls.LanguageComboBox CreateLanguageStandard(UIColorSet colors = null)
            {
                return UIComboBoxFactory.CreateLanguage(colors, false);
            }

            /// <summary>The language choice (see <see cref="CreateLanguageStandard"/>) with the selected row in the current accent.</summary>
            public static Controls.LanguageComboBox CreateLanguagePrimary()
            {
                return UIComboBoxFactory.CreateLanguage(null, true);
            }

            /// <summary>
            /// Clears the items of <paramref name="comboBox"/> and fills it from <paramref name="items"/> - for example because
            /// a language switch changed the texts - and selects again what was selected before, by its POSITION in the list
            /// (so the same choices in the same order are assumed, only relabeled). <c>SelectedIndexChanged</c> can be raised
            /// once by the clearing and once by the selecting.
            /// </summary>
            public static void ReplaceItems(
                System.Windows.Forms.ComboBox comboBox,
                System.Collections.Generic.IEnumerable<object> items,
                bool keepSelection = true)
            {
                UIComboBoxFactory.ReplaceItems(
                    comboBox,
                    items,
                    keepSelection);
            }
        }
    }
}
