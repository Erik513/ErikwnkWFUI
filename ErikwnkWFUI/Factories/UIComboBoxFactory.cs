using System;
using System.Collections.Generic;
using ErikwnkWFUI.Localization;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UIComboBoxFactory
    {
        public static Controls.ComboBox CreateStandard(
            ComboBoxStyle comboBoxStyle = ComboBoxStyle.DropDownList,
            UIColorSet colors = null)
        {
            Controls.ComboBox comboBox = Create(comboBoxStyle);
            comboBox.Colors = colors;

            return comboBox;
        }

        // The Standard one with the accent: the selected row in the primary color set.
        public static Controls.ComboBox CreatePrimary(
            ComboBoxStyle comboBoxStyle = ComboBoxStyle.DropDownList)
        {
            Controls.ComboBox comboBox = Create(comboBoxStyle);
            comboBox.FollowColors(() => UIColors.PrimarySet);

            return comboBox;
        }

        // The language of the library, as a choice: every language with its own name, the current one selected. A choice sets UIStyles.Language
        // (so every dialog and tooltip of the library follows, and the program's own texts, which are asked for the same setting), and a
        // change of the language from elsewhere moves the selection - as the theme button follows the theme.
        public static Controls.LanguageComboBox CreateLanguage(UIColorSet colors, bool primary)
        {
            Controls.LanguageComboBox comboBox = new Controls.LanguageComboBox();
            Style(comboBox, ComboBoxStyle.DropDownList);

            if (primary)
                comboBox.FollowColors(() => UIColors.PrimarySet);
            else
                comboBox.Colors = colors;

            string[] names = { "English", "Deutsch" };
            UILanguage[] languages = (UILanguage[])Enum.GetValues(typeof(UILanguage));
            bool syncing = false;

            foreach (UILanguage language in languages)
                comboBox.Items.Add(names[(int)language]);

            Action select = () =>
            {
                syncing = true;

                try
                {
                    comboBox.SelectedIndex = Array.IndexOf(languages, UIStyles.Language);
                }
                finally
                {
                    syncing = false;
                }
            };

            select();

            comboBox.SelectedIndexChanged += (sender, e) =>
            {
                if (syncing || comboBox.SelectedIndex < 0)
                    return;

                UIStyles.Language = languages[comboBox.SelectedIndex];
                comboBox.RaiseLanguageChosen();
            };

            EventHandler changed = (sender, e) =>
            {
                if (comboBox.IsDisposed)
                    return;

                if (comboBox.InvokeRequired)
                    comboBox.BeginInvoke(select);
                else
                    select();
            };

            UIStrings.LanguageChanged += changed;
            comboBox.Disposed += (sender, e) => UIStrings.LanguageChanged -= changed;

            return comboBox;
        }

        public static Controls.LocalizedComboBox<T> CreateLocalized<T>(UIColorSet colors, bool primary)
        {
            Controls.LocalizedComboBox<T> comboBox = new Controls.LocalizedComboBox<T>();
            Style(comboBox, ComboBoxStyle.DropDownList);

            if (primary)
                comboBox.FollowColors(() => UIColors.PrimarySet);
            else
                comboBox.Colors = colors;

            return comboBox;
        }

        private static Controls.ComboBox Create(ComboBoxStyle comboBoxStyle)
        {
            Controls.ComboBox comboBox = new Controls.ComboBox();
            Style(comboBox, comboBoxStyle);

            return comboBox;
        }

        private static void Style(Controls.ComboBox comboBox, ComboBoxStyle comboBoxStyle)
        {
            comboBox.Font = UIFonts.Normal;
            comboBox.DropDownStyle = comboBoxStyle;

            Controls.InputField.FollowBackground(comboBox);
            Controls.ThemeWatcher.FollowForeColor(comboBox, () => UIColors.TextPrimary);
        }

        // See UIStyles.ComboBoxes.ReplaceItems. The selection is kept by POSITION: the case this is for is a language switch,
        // where the same choices come back in the same order with new texts. SelectedIndexChanged is not suppressed - the
        // Items.Clear() and the restoring of the index can each raise it once (a handler sees the -1 in between).
        public static void ReplaceItems(ComboBox comboBox, IEnumerable<object> items, bool keepSelection = true)
        {
            if (comboBox == null || items == null)
                return;

            int previousSelectedIndex = keepSelection ? comboBox.SelectedIndex : -1;

            comboBox.BeginUpdate();
            try
            {
                comboBox.Items.Clear();
                foreach (object item in items)
                    comboBox.Items.Add(item);

                if (previousSelectedIndex >= 0 && previousSelectedIndex < comboBox.Items.Count)
                    comboBox.SelectedIndex = previousSelectedIndex;
            }
            finally
            {
                comboBox.EndUpdate();
            }
        }
    }
}
