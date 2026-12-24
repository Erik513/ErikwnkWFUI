using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using Button = System.Windows.Forms.Button;
using ComboBox = System.Windows.Forms.ComboBox;

namespace ErikwnkWFUI.Showcase
{
    // The OptionsForm part of the forms tab: ONE options window and the switches that say what it has. Every change closes it and opens it again
    // in the same place. It is not modal, so what the options do (the theme, the accent color, the language, always on top) can be seen on
    // this window while it is open; Cancel and the close button take it back, Save keeps it and shows what SaveClicked can read.
    public partial class ShowcaseForm
    {
        private OptionsForm _optionsForm;
        private ComboBox _optionsLook;
        private ComboBox _optionsSize;
        private ToggleSwitch _optionTheme;
        private ToggleSwitch _optionAccent;
        private ToggleSwitch _optionLanguage;
        private ToggleSwitch _optionTop;
        private ToggleSwitch _optionStart;
        private ToggleSwitch _optionReset;
        private ToggleSwitch _optionButtons;
        private ToggleSwitch _optionToasts;
        private ToggleSwitch _optionOwnRows;
        private ToggleSwitch _optionHeaderButton;

        // The program's own texts (here: the own rows of the options window) are registered once, in one place, for both languages; the label
        // of a row is given as a function, so it follows the language that the options window (or anything else) sets.
        private static bool _optionTextsRegistered;

        private static void RegisterOptionTexts()
        {
            if (_optionTextsRegistered)
                return;

            AppLocalization.Register(AppLanguage.English, new Dictionary<string, string>
            {
                ["showcase.ownRows"] = "Own rows",
                ["showcase.name"] = "Name",
                ["showcase.notifications"] = "Notifications"
            });
            AppLocalization.Register(AppLanguage.German, new Dictionary<string, string>
            {
                ["showcase.ownRows"] = "Eigene Zeilen",
                ["showcase.name"] = "Name",
                ["showcase.notifications"] = "Benachrichtigungen"
            });
            _optionTextsRegistered = true;
        }

        private void AddOptionsFormSection(PropertyTable table)
        {
            CloseOptionsForm();
            RegisterOptionTexts();

            table.AddSection("OptionsForm: a settings window with ready-made options (one window, it is reopened in place)");

            Button open = UIStyles.Buttons.CreateStandard("Open", size: new Size(110, 32));
            Button close = UIStyles.Buttons.CreateStandard("Close", size: new Size(110, 32));
            open.Click += (sender, e) => ReopenOptionsForm();
            close.Click += (sender, e) => CloseOptionsForm();
            table.AddRow("Options window", open, close);

            _optionsLook = CreateFormChoice("Standard", "Primary", "colors: Yellow");
            _optionsLook.SelectedIndexChanged += (sender, e) => ReopenOptionsFormIfOpen();
            table.AddRow("Colors", _optionsLook);

            _optionsSize = CreateFormChoice(SizeChoiceDefault, "Small", "Medium", "Large", SizeChoiceOwn);
            _optionsSize.SelectedIndexChanged += (sender, e) => ReopenOptionsFormIfOpen();
            table.AddRow("size (width of the card)", _optionsSize);

            table.AddSection("AddOption(OptionsPreset...)");

            _optionTheme = CreateOptionSwitch();
            _optionAccent = CreateOptionSwitch();
            _optionLanguage = CreateOptionSwitch();
            _optionTop = CreateOptionSwitch();
            table.AddRow("OptionsPreset.Theme", _optionTheme);
            table.AddRow("OptionsPreset.AccentColor", _optionAccent);
            table.AddRow("OptionsPreset.Language", _optionLanguage);
            table.AddRow("OptionsPreset.AlwaysOnTop", _optionTop);

            _optionStart = CreateOptionSwitch();
            _optionStart.Checked = false; // it writes the Run key of Windows when the user saves
            _optionReset = CreateOptionSwitch();
            table.AddRow("OptionsPreset.StartWithWindows (writes on Save)", _optionStart);
            table.AddRow("OptionsPreset.ResetToDefaults", _optionReset);

            table.AddSection("OptionsForm");

            _optionButtons = CreateOptionSwitch();
            _optionOwnRows = CreateOptionSwitch();
            _optionToasts = CreateOptionSwitch();
            table.AddRow("ShowButtons", _optionButtons);
            table.AddRow("ShowToasts (\"Settings saved\" / \"Defaults restored\")", _optionToasts);
            table.AddRow("Own rows in the table", _optionOwnRows);
            _optionHeaderButton = CreateOptionSwitch();
            table.AddRow("AddHeaderButton (a symbol in the top strip)", _optionHeaderButton);
        }

        private ToggleSwitch CreateOptionSwitch()
        {
            ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(true);
            toggle.CheckedChanged += (sender, e) => ReopenOptionsFormIfOpen();

            return toggle;
        }

        private void ReopenOptionsFormIfOpen()
        {
            if (_optionsForm != null && !_optionsForm.IsDisposed)
                ReopenOptionsForm();
        }

        private void ReopenOptionsForm()
        {
            // The page does not jump while windows close and open (see ReopenSampleForm).
            ScrollableControl scrollHost = FindScrollHost(_optionsLook);
            Point scrolled = scrollHost == null ? Point.Empty : new Point(-scrollHost.AutoScrollPosition.X, -scrollHost.AutoScrollPosition.Y);
            Point? place = null;

            if (_optionsForm != null && !_optionsForm.IsDisposed)
            {
                place = _optionsForm.Location;
                _optionsForm.Close();
            }

            List<OptionsPreset> presets = new List<OptionsPreset>();

            if (_optionTheme.Checked) presets.Add(OptionsPreset.Theme);
            if (_optionAccent.Checked) presets.Add(OptionsPreset.AccentColor);
            if (_optionLanguage.Checked) presets.Add(OptionsPreset.Language);
            if (_optionTop.Checked) presets.Add(OptionsPreset.AlwaysOnTop);
            if (_optionStart.Checked) presets.Add(OptionsPreset.StartWithWindows);
            if (_optionReset.Checked) presets.Add(OptionsPreset.ResetToDefaults);

            OptionsForm form;

            switch ((string)_optionsLook.SelectedItem)
            {
                case "Primary":
                    form = UIStyles.Forms.CreateOptionsPrimary(presets: presets.ToArray(), size: ParseSizeChoice(_optionsSize));
                    break;
                case "colors: Yellow":
                    form = UIStyles.Forms.CreateOptionsStandard(colors: UIStyles.Colors.Sets.Yellow, presets: presets.ToArray(), size: ParseSizeChoice(_optionsSize));
                    break;
                default:
                    form = UIStyles.Forms.CreateOptionsStandard(presets: presets.ToArray(), size: ParseSizeChoice(_optionsSize));
                    break;
            }

            form.ShowButtons = _optionButtons.Checked;

            if (_optionHeaderButton.Checked)
                form.AddHeaderButton(UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Help, "Help", flat: true), atLeft: true);

            if (_optionOwnRows.Checked)
            {
                // Own rows with their texts as functions: they change with the language, like the rows of the library.
                form.PropertyTable.AddSection(() => AppLocalization.Get("showcase.ownRows"));
                form.PropertyTable.AddRow(() => AppLocalization.Get("showcase.name"), UIStyles.TextBoxes.CreateStandard("My app"));
                form.PropertyTable.AddRow(() => AppLocalization.Get("showcase.notifications"), UIStyles.ToggleSwitches.CreateStandard());
            }

            // The window tells the user itself (in the language of the library) that the settings were saved and that the defaults were restored;
            // what the program keeps is read in SaveClicked from SelectedTheme, SelectedAccentColor, SelectedLanguage and SelectedAlwaysOnTop
            // (or UIStyles.RememberAppearance() keeps the look for it).
            form.ShowToasts = _optionToasts.Checked;

            form.FitToContent();

            if (place != null)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = place.Value;
            }

            form.FormClosed += (sender, e) =>
            {
                if (ReferenceEquals(_optionsForm, form))
                    _optionsForm = null;
            };

            _optionsForm = form;
            form.Show(this);
            Activate();

            RestoreScroll(scrollHost, scrolled);

            if (scrollHost != null)
                BeginInvoke(new Action(() => RestoreScroll(scrollHost, scrolled)));
        }

        private void CloseOptionsForm()
        {
            if (_optionsForm != null && !_optionsForm.IsDisposed)
                _optionsForm.Close();

            _optionsForm = null;
        }
    }
}
