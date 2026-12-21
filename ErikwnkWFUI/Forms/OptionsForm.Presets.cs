using System.ComponentModel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using Button = System.Windows.Forms.Button;
using Panel = System.Windows.Forms.Panel;
using ComboBox = System.Windows.Forms.ComboBox;

namespace ErikwnkWFUI.Forms
{
    // The ready-made options (OptionsPreset): the rows, how they are applied as they are chosen, and how they are taken back.
    public partial class OptionsForm
    {
        private const int HeaderButtonGap96 = 4;

        private static readonly string[] AccentNames =
        {
            "Blue", "Red", "Orange", "Amber", "Yellow", "Green", "Teal", "Cyan", "Indigo", "Purple", "Magenta", "Pink", "Brown", "Gray", "BlackOrWhite"
        };

        private readonly Dictionary<OptionsPreset, PropertyRow> _presetRows = new Dictionary<OptionsPreset, PropertyRow>();
        private PropertyRow _optionsSection;
        private Panel _headerStrip;
        private Button _themeButton;
        private readonly List<Button> _headerButtons = new List<Button>();
        private readonly List<Button> _leftHeaderButtons = new List<Button>();
        private Func<UIColorSet> _optionColors;
        private ComboBox _accentBox;
        private ComboBox _languageBox;
        private ToggleSwitch _topMostSwitch;
        private ToggleSwitch _startSwitch;
        private Button _resetButton;
        private bool _originalStartWithWindows;

        // True while the items of the choices are filled: setting them is no choice of the user and applies nothing.
        private bool _loadingOptions;

        // Whether this window holds back the automatic saving of the appearance (see UIStyles.RememberAppearance).
        private bool _holdsAutoSave;

        // Whether the user chose anything, so that closing without Save has something to take back.
        private bool _optionsChanged;

        // How a toast is shown (the message and the window it stands over); the seam of the tests.
        internal Action<string, Form> ShowToast = (message, owner) => UIStyles.Toasts.ShowPrimary(message, owner, icon: ToastIcon.Success);

        // What was applied when the window was made, to give it back when the window is closed without Save.
        private UIColorTheme _originalTheme;
        private Color _originalAccent;
        private UILanguage _originalLanguage;
        private AppLanguage _originalAppLanguage;
        private Form _topMostTarget;
        private bool _topMostTouched;
        private bool _originalTopMost;

        /// <summary>The theme that is applied now (dark or light).</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UIColorTheme SelectedTheme
        {
            get { return UIColors.IsLight(UIColors.BackgroundMedium) ? UIThemes.Light : UIThemes.Dark; }
        }

        /// <summary>The accent color that is applied now.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectedAccentColor
        {
            get { return UIColors.Primary; }
        }

        /// <summary>The language of the library that is applied now.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UILanguage SelectedLanguage
        {
            get { return UIStrings.Language; }
        }

        /// <summary>Whether the program is to start with Windows: what the switch says (written when the user saves), or - without that option - what Windows has.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectedStartWithWindows
        {
            get { return _startSwitch != null ? _startSwitch.Checked : WindowsAutoStart.IsEnabled(); }
        }

        /// <summary>
        /// Arguments the program is started with when it starts with Windows (null: none), so it can tell that it was not started by the user
        /// - to stay in the tray, say. Used when <see cref="OptionsPreset.StartWithWindows"/> is saved.
        /// </summary>
        [DefaultValue(null)]
        public string StartWithWindowsArguments { get; set; }

        /// <summary>
        /// Whether the window tells the user by a toast, in the language of the library, that the settings were saved ("Settings saved", over the
        /// window that owns this one - none without an owner) and that the defaults were restored (over this window). The default.
        /// </summary>
        [DefaultValue(true)]
        public bool ShowToasts { get; set; } = true;

        /// <summary>Raised after the button of <see cref="OptionsPreset.ResetToDefaults"/> has put the options of the library back: reset your own rows here.</summary>
        public event EventHandler DefaultsRestored;

        /// <summary>Whether the window that owns this one (the main window) is always on top now.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectedAlwaysOnTop
        {
            get
            {
                Form target = ResolveTopMostTarget();

                return target != null && target.TopMost;
            }
        }

        /// <summary>
        /// Puts a ready-made option into the table (under the section "General", which is made with the first one): the row, its choice, and
        /// what applying it does. The program keeps the result where it keeps its settings: read <see cref="SelectedTheme"/>,
        /// <see cref="SelectedAccentColor"/>, <see cref="SelectedLanguage"/> and <see cref="SelectedAlwaysOnTop"/> in <see cref="SaveClicked"/>.
        /// An option that is there already is not added twice: its row is returned. The theme has no row (it is a button in the top right corner
        /// of the window), so <see cref="OptionsPreset.Theme"/> returns null.
        /// </summary>
        public PropertyRow AddOption(OptionsPreset preset)
        {
            PropertyRow existing;

            if (_presetRows.TryGetValue(preset, out existing))
                return existing;

            // The theme is no row of the table: a button in the top right corner of the window switches between dark and light.
            if (preset == OptionsPreset.Theme)
            {
                AddThemeButton();

                return null;
            }

            if (_optionsSection == null)
                _optionsSection = _propertyTable.AddSection(UIStrings.Get("OptionsForm.General"));

            PropertyRow row;

            switch (preset)
            {
                case OptionsPreset.AccentColor:
                    _accentBox = CreateOptionChoice();
                    row = _propertyTable.AddRow(GetOptionText(preset), _accentBox);
                    _accentBox.SelectedIndexChanged += (s, e) =>
                    {
                        if (_accentBox.SelectedIndex >= 0)
                            ApplyOption(() => UIColors.SetAccent(UIAccentColors.All[_accentBox.SelectedIndex]));
                    };
                    break;

                case OptionsPreset.Language:
                    _languageBox = CreateOptionChoice();
                    row = _propertyTable.AddRow(GetOptionText(preset), _languageBox);
                    _languageBox.SelectedIndexChanged += (s, e) => ApplyOption(() => UIStyles.SetLanguage(_languageBox.SelectedIndex == 1 ? AppLanguage.German : AppLanguage.English));
                    break;

                case OptionsPreset.StartWithWindows:
                    _originalStartWithWindows = WindowsAutoStart.IsEnabled();
                    _startSwitch = UIStyles.ToggleSwitches.CreateStandard(_originalStartWithWindows);
                    ColorOption(_startSwitch);

                    // Written when the user saves; without the buttons there is no save, so at once.
                    _startSwitch.CheckedChanged += (s, e) =>
                    {
                        if (!_showButtons && !_loadingOptions)
                            WindowsAutoStart.Set(_startSwitch.Checked, StartWithWindowsArguments);
                    };
                    row = _propertyTable.AddRow(GetOptionText(preset), _startSwitch);
                    break;

                case OptionsPreset.ResetToDefaults:
                    _resetButton = _optionColors != null
                        ? UIButtonFactory.CreateColoredFollowing(UIStrings.Get("OptionsForm.ResetToDefaults"), null, null, false, _optionColors)
                        : UIStyles.Buttons.CreateStandard(UIStrings.Get("OptionsForm.ResetToDefaults"));
                    _resetButton.AutoSize = true;
                    _resetButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                    _resetButton.Click += (s, e) => RestoreDefaults();
                    row = _propertyTable.AddRow(GetOptionText(preset), _resetButton);
                    break;

                default: // OptionsPreset.AlwaysOnTop
                    _topMostSwitch = UIStyles.ToggleSwitches.CreateStandard(false);
                    ColorOption(_topMostSwitch);
                    row = _propertyTable.AddRow(GetOptionText(preset), _topMostSwitch);
                    _topMostSwitch.CheckedChanged += (s, e) => ApplyOption(ApplyAlwaysOnTop);
                    SyncAlwaysOnTopSwitch();
                    break;
            }

            _presetRows[preset] = row;
            FillOptionItems();

            return row;
        }

        /// <summary>Puts several ready-made options into the table, in this order.</summary>
        public void AddOptions(params OptionsPreset[] presets)
        {
            foreach (OptionsPreset preset in presets)
                AddOption(preset);
        }

        // ---- applying

        private void RememberOriginalSettings()
        {
            _originalTheme = SelectedTheme;
            _originalAccent = UIColors.Primary;
            _originalLanguage = UIStrings.Language;
            _originalAppLanguage = AppLocalization.Language;
        }

        // A change of a choice: applied at once - except while the items are being filled.
        private void ApplyOption(Action apply)
        {
            if (_loadingOptions)
                return;

            _optionsChanged = true;
            apply();
        }

        // The window that always-on-top acts on: the one it was applied to, else the owner, else the first other open window of the program.
        private Form ResolveTopMostTarget()
        {
            return _topMostTarget ?? Owner ?? Application.OpenForms.Cast<Form>().FirstOrDefault(form => form != this && !form.IsDisposed);
        }

        private void ApplyAlwaysOnTop()
        {
            Form target = ResolveTopMostTarget();

            if (target == null)
                return;

            if (!_topMostTouched)
            {
                _topMostTarget = target;
                _originalTopMost = target.TopMost;
                _topMostTouched = true;
            }

            target.TopMost = _topMostSwitch.Checked;
        }

        // The switch shows whether the window it acts on is on top already.
        private void SyncAlwaysOnTopSwitch()
        {
            if (_topMostSwitch == null)
                return;

            Form target = ResolveTopMostTarget();
            bool wasLoading = _loadingOptions;
            _loadingOptions = true;

            try
            {
                _topMostSwitch.Checked = target != null && target.TopMost;
            }
            finally
            {
                _loadingOptions = wasLoading;
            }
        }

        // What the user chose for Windows is written when the user saves: only when it differs from what Windows has now.
        private void ApplyStartWithWindows()
        {
            if (_startSwitch != null && _startSwitch.Checked != _originalStartWithWindows)
                WindowsAutoStart.Set(_startSwitch.Checked, StartWithWindowsArguments);
        }

        // The defaults of the options of the library (as the choices say): dark, blue, the language of Windows, not on top.
        private void RestoreDefaults()
        {
            if (_themeButton != null && SelectedTheme != UIThemes.Dark)
                ApplyOption(() => UIColors.ApplyTheme(UIThemes.Dark));

            if (_accentBox != null)
                _accentBox.SelectedIndex = Array.FindIndex(UIAccentColors.All, color => color.ToArgb() == UIAccentColors.Blue.ToArgb());

            if (_languageBox != null)
                _languageBox.SelectedIndex = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de" ? 1 : 0;

            if (_topMostSwitch != null)
                _topMostSwitch.Checked = false;

            if (_startSwitch != null)
                _startSwitch.Checked = false;

            DefaultsRestored?.Invoke(this, EventArgs.Empty);

            if (ShowToasts)
                ShowToast(UIStrings.Get("OptionsForm.DefaultsRestored"), this);
        }

        // "Settings saved" over the window that owns this one (it stays when this one is closed).
        private void ShowSavedToast()
        {
            if (ShowToasts && Owner != null && !Owner.IsDisposed)
                ShowToast(UIStrings.Get("OptionsForm.Saved"), Owner);
        }

        // The owner (the window the always-on-top switch acts on) is only known when the window is shown, not when it is made.
        /// <inheritdoc/>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SyncAlwaysOnTopSwitch();

            // What is tried here is taken back on Cancel: the remembered appearance is not written at every change while the window is open.
            if (_showButtons && !_holdsAutoSave)
            {
                _holdsAutoSave = true;
                UIStyles.HoldAutoSave();
            }
        }

        private void ReleaseAutoSave(bool restored = false)
        {
            if (!_holdsAutoSave)
                return;

            _holdsAutoSave = false;
            UIStyles.ReleaseAutoSave(restored);
        }

        // Closed without Save: what the user tried is taken back.
        /// <inheritdoc/>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            bool restored = _optionsChanged && _showButtons && DialogResult != DialogResult.OK;

            if (restored)
                RestoreOriginalSettings();

            ReleaseAutoSave(restored);
        }

        private void RestoreOriginalSettings()
        {
            UIColors.ApplyTheme(_originalTheme);
            UIColors.SetAccent(_originalAccent);
            AppLocalization.Language = _originalAppLanguage;
            UIStrings.Language = _originalLanguage;

            if (_topMostTouched && _topMostTarget != null && !_topMostTarget.IsDisposed)
                _topMostTarget.TopMost = _originalTopMost;

            _optionsChanged = false;
        }

        // ---- the texts and the items

        private ComboBox CreateOptionChoice()
        {
            ComboBox box = UIStyles.ComboBoxes.CreateStandard();
            box.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_optionColors != null)
                ((Controls.ComboBox)box).FollowColors(_optionColors);

            return box;
        }

        // The controls of the options have the color set of the window, when it has one.
        private void ColorOption(ToggleSwitch toggle)
        {
            if (_optionColors != null)
                toggle.FollowColors(_optionColors);
        }

        private static string GetOptionText(OptionsPreset preset)
        {
            switch (preset)
            {
                case OptionsPreset.AccentColor:
                    return UIStrings.Get("OptionsForm.AccentColor");
                case OptionsPreset.Language:
                    return UIStrings.Get("OptionsForm.Language");
                case OptionsPreset.StartWithWindows:
                    return UIStrings.Get("OptionsForm.StartWithWindows");
                case OptionsPreset.ResetToDefaults:
                    return ""; // the button says it all
                default:
                    return UIStrings.Get("OptionsForm.AlwaysOnTop");
            }
        }

        // The items of the choices, in the language of the library; what is applied now is selected.
        private void FillOptionItems()
        {
            bool wasLoading = _loadingOptions;
            _loadingOptions = true;

            try
            {
                if (_accentBox != null)
                {
                    _accentBox.Items.Clear();

                    foreach (string name in AccentNames)
                        _accentBox.Items.Add(UIStrings.Get("OptionsForm.Accent." + name));

                    _accentBox.SelectedIndex = Array.FindIndex(UIAccentColors.All, color => color.ToArgb() == UIColors.Primary.ToArgb());
                }

                if (_languageBox != null)
                {
                    _languageBox.Items.Clear();
                    _languageBox.Items.Add("English");
                    _languageBox.Items.Add("Deutsch");
                    _languageBox.SelectedIndex = UIStrings.Language == UILanguage.German ? 1 : 0;
                }
            }
            finally
            {
                _loadingOptions = wasLoading;
            }
        }

        // ---- the theme button

        // The strip at the top of the window, for the theme button and the buttons added with AddHeaderButton.
        private void EnsureHeaderStrip()
        {
            if (_headerStrip != null)
                return;

            _headerStrip = UIStyles.Panels.CreateMedium();
            _headerStrip.Dock = DockStyle.Top;
            _headerStrip.Resize += (s, e) => PositionHeaderButtons();
            ContentPanel.Controls.Add(_headerStrip);
        }

        /// <summary>
        /// Puts a button into the strip in the top right corner of the window, to the left of the theme button (and of the buttons added before),
        /// as big as the theme button - a help button, say. The strip is made when there is none (an options window without the theme button).
        /// The window sizes and places the button; its look and its click are the caller's.
        /// </summary>
        /// <param name="button">The button.</param>
        /// <param name="atLeft">True puts it at the left edge of the strip instead (the next one to its right) - a help button, say, while the theme button is at the right.</param>
        public void AddHeaderButton(Button button, bool atLeft = false)
        {
            if (button == null)
                throw new ArgumentNullException(nameof(button));

            if (_headerButtons.Contains(button) || _leftHeaderButtons.Contains(button))
                return;

            EnsureHeaderStrip();
            (atLeft ? _leftHeaderButtons : _headerButtons).Add(button);
            _headerStrip.Controls.Add(button);

            ApplyScale();
        }

        private void AddThemeButton()
        {
            if (_themeButton != null)
                return;

            EnsureHeaderStrip();

            // The button of the library that switches the theme by itself, shows the theme it switches to and follows the language and any other
            // change of the theme; here only the note that an option was changed (what is only tried is taken back when the window is closed
            // without Save) is added - its own handler has switched the theme when this one runs.
            _themeButton = UIButtonFactory.CreateThemeToggle(null, _optionColors);
            _themeButton.Click += (s, e) => { if (!_loadingOptions) _optionsChanged = true; };

            _headerStrip.Controls.Add(_themeButton);

            ApplyScale();
        }

        // From the right: the theme button, then the buttons that were added, each one to the left of the one before.
        private void PositionHeaderButtons()
        {
            if (_headerStrip == null)
                return;

            int right = _headerStrip.ClientSize.Width;

            if (_themeButton != null)
            {
                _themeButton.Location = new Point(right - _themeButton.Width, (_headerStrip.ClientSize.Height - _themeButton.Height) / 2);
                right = _themeButton.Left - Scale(HeaderButtonGap96);
            }

            foreach (Button button in _headerButtons)
            {
                button.Location = new Point(right - button.Width, (_headerStrip.ClientSize.Height - button.Height) / 2);
                right = button.Left - Scale(HeaderButtonGap96);
            }

            int left = 0;

            foreach (Button button in _leftHeaderButtons)
            {
                button.Location = new Point(left, (_headerStrip.ClientSize.Height - button.Height) / 2);
                left = button.Right + Scale(HeaderButtonGap96);
            }
        }

        // After a switch of the language: the names of the rows and the items.
        private void RefreshOptionTexts()
        {
            if (_optionsSection == null)
                return;

            _optionsSection.Text = UIStrings.Get("OptionsForm.General");

            foreach (KeyValuePair<OptionsPreset, PropertyRow> pair in _presetRows)
                pair.Value.Text = GetOptionText(pair.Key);

            if (_resetButton != null)
                _resetButton.Text = UIStrings.Get("OptionsForm.ResetToDefaults");

            FillOptionItems();
        }
    }
}
