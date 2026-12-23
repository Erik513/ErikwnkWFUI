using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using Button = System.Windows.Forms.Button;
using ComboBox = System.Windows.Forms.ComboBox;

namespace ErikwnkWFUI.Showcase
{
    // The AppForm tab: ONE sample window and the controls that set its options. Every change closes the window and opens it again in the
    // same place with the new options, so there is never more than one window; what the change does is written in the window itself.
    public partial class ShowcaseForm
    {
        private AppForm _sampleForm;
        private ComboBox _formKind;
        private ComboBox _formLook;
        private ComboBox _formSizeChoice;
        private ComboBox _formAlign;
        private ComboBox _formBorder;
        private ComboBox _formBar;
        private ToggleSwitch _formMinimize;
        private ToggleSwitch _formMaximize;
        private ToggleSwitch _formClose;
        private ToggleSwitch _formCloseEnabled;
        private ToggleSwitch _formShadow;
        private ToggleSwitch _formHideContent;
        private ToggleSwitch _formShowVersion;
        private ToggleSwitch _formUpdateButton;
        private ToggleSwitch _formTitleButtons;
        private ToggleSwitch _formBusy;
        private ToggleSwitch _formCloseTwice;
        private ToggleSwitch _formViewSize;
        private ToggleSwitch _formResizable;
        private ToggleSwitch _formBorderless;
        private ToggleSwitch _formEscape;
        private ToggleSwitch _formVersion;
        private ToggleSwitch _formRemember;
        private bool _syncingFormControls;

        private const string FormDefaultChoice = "default";
        private const string FormOwnVersionText = "v9.9 (own text)";

        private void AddFormsSection(PropertyTable table)
        {
            CloseSampleForm();

            table.AddSection("Sample window (one window: a change below shows in it at once)");

            Button open = UIStyles.Buttons.CreateStandard("Open", size: new Size(110, 32));
            Button close = UIStyles.Buttons.CreateStandard("Close", size: new Size(110, 32));
            open.Click += (sender, e) => ReopenSampleForm("Change the kind, the colors and the properties of the window in the Showcase: this window changes in place.");
            close.Click += (sender, e) => CloseSampleForm();
            table.AddRow("Sample window", open, close);

            _formKind = CreateFormChoice("Window", "Dialog", "Settings");
            _formLook = CreateFormChoice("Standard", "Primary", "colors: Yellow");
            _formKind.SelectedIndexChanged += (sender, e) => OnFormPresetChanged("The kind of window: a Window can be resized, minimized and maximized; a Dialog has only the close button, a fixed size, and Escape closes it; Settings is a Dialog with the version of the program in the strip below.");
            _formLook.SelectedIndexChanged += (sender, e) => OnFormPresetChanged("The colors: Standard is the usual dark title bar, Primary a very dark shade of the accent, and with colors a color set colors the title bar.");
            table.AddSection("UIStyles.Forms");
            table.AddRow("Kind", _formKind);
            table.AddRow("Colors", _formLook);

            _formSizeChoice = CreateFormChoice(SizeChoiceDefault, "Small", "Medium", "Large", SizeChoiceOwn);
            _formSizeChoice.SelectedIndexChanged += (sender, e) => ReopenSampleFormIfOpen("The size: the three sizes of the kind of window (a Dialog is smaller than a Window), or an own Size - the size: parameter of UIStyles.Forms.Create... . Without one the window has the size it has by itself.");
            table.AddRow("size (FormSize or own Size)", _formSizeChoice);

            _formAlign = CreateFormChoice("MiddleLeft", "MiddleCenter", "MiddleRight");
            _formBorder = CreateFormChoice(FormDefaultChoice, "Crimson", "Teal");
            _formBar = CreateFormChoice(FormDefaultChoice, "DarkGreen", "SteelBlue");
            _formAlign.SelectedIndexChanged += (sender, e) => ReopenSampleFormIfOpen("TitleTextAlign: where the title stands. In the middle it keeps clear of the buttons when the window gets narrow.");
            _formBorder.SelectedIndexChanged += (sender, e) => ReopenSampleFormIfOpen("BorderColor: the thin edge around the window (black by default). It has no effect with the native frame.");
            _formBar.SelectedIndexChanged += (sender, e) => ReopenSampleFormIfOpen("TitleBarBackColor: a color of the bar alone, which does not follow the theme.");
            table.AddSection("FormOptions: appearance");
            table.AddRow("TitleTextAlign", _formAlign);
            table.AddRow("BorderColor", _formBorder);
            table.AddRow("TitleBarBackColor", _formBar);

            _formMinimize = CreateFormSwitch("ShowMinimizeButton: without it the taskbar and the system menu cannot minimize the window either.");
            _formMaximize = CreateFormSwitch("ShowMaximizeButton: the maximize button of the title bar.");
            _formClose = CreateFormSwitch("ShowCloseButton: without it close the window with Alt+F4 or from the system menu (right-click the title bar).");
            _formCloseEnabled = CreateFormSwitch("CloseEnabled = false: the close button is greyed out and Alt+F4, the system menu, the taskbar and Escape cannot close the window (for a window that has to finish first). Use Close in the Showcase to close it.");
            table.AddSection("FormOptions: title bar buttons");
            table.AddRow("ShowMinimizeButton", _formMinimize);
            table.AddRow("ShowMaximizeButton", _formMaximize);
            table.AddRow("ShowCloseButton", _formClose);
            table.AddRow("CloseEnabled", _formCloseEnabled);

            _formShadow = CreateFormSwitch("Shadow: the drop shadow around a window without a frame.");
            _formResizable = CreateFormSwitch("Resizable: whether the window can be resized by its edges.");
            _formBorderless = CreateFormSwitch("Borderless = false: the native frame of Windows, and no title bar of the library (BorderColor and Shadow have nothing to show then).");
            table.AddSection("FormOptions: frame");
            table.AddRow("Shadow", _formShadow);
            table.AddRow("Resizable", _formResizable);
            table.AddRow("Borderless", _formBorderless);

            _formHideContent = CreateFormSwitch("HideContentWhileResizing: the content is hidden while an edge is dragged and laid out once when the mouse is let go (for windows full of controls).");
            _formShowVersion = CreateFormSwitch("ShowVersion: the strip at the bottom with the version of the program, for any kind of window.");
            _formViewSize = CreateFormSwitch("UseSizeFor: a button in the title bar switches the window to the size of a second view and back; each keeps what you make of it.");
            _formBusy = CreateFormSwitch("BusyReason: closing the window shows the reason and asks whether to close anyway.");
            _formCloseTwice = CreateFormSwitch("CloseConfirmation = ClickTwice: the first click on the close button leaves it red with a note, the second one closes (with BusyReason the note says the reason and no box asks).");
            _formTitleButtons = CreateFormSwitch("AddTitleBarButton: own buttons in the title bar, one next to the logo and one before the minimize button.");
            _formUpdateButton = CreateFormSwitch("AddUpdateButton: the green button of a known update next to the version (a made-up release).");
            _formEscape = CreateFormSwitch("CloseOnEscape: Escape closes the window, as it does in every dialog.");
            _formVersion = CreateFormSwitch("VersionText: the strip at the bottom shows this text instead of the version of the program (without it a Window has no strip).");
            _formRemember = CreateFormSwitch("RememberBoundsKey: move this window, resize it, close it with Close and open it again: it comes back where it was.");
            table.AddSection("FormOptions: behavior");
            table.AddRow("CloseOnEscape", _formEscape);
            table.AddRow("VersionText (own text)", _formVersion);
            table.AddRow("UIStyles.Corners (windows, buttons, check boxes, boxes, cards, popups)", CreateCornerButtons());
            table.AddRow("RememberBoundsKey", _formRemember);
            table.AddRow("HideContentWhileResizing", _formHideContent);
            table.AddRow("AddTitleBarButton (window.AddTitleBarButton)", _formTitleButtons);
            table.AddRow("BusyReason (window.BusyReason)", _formBusy);
            table.AddRow("CloseConfirmation = ClickTwice", _formCloseTwice);
            table.AddRow("UseSizeFor (window.UseSizeFor)", _formViewSize);
            table.AddRow("ShowVersion", _formShowVersion);
            table.AddRow("AddUpdateButton (window.AddUpdateButton)", _formUpdateButton);

            Button openBar = UIStyles.Buttons.CreateStandard("Open a bar", size: new Size(110, 32));
            openBar.Click += (sender, e) => ShowToolBarSample();
            table.AddRow("DragToMove (no title bar)", openBar);

            SyncFormControlsToPreset();
        }

        // ---- the controls

        // A small window without a title bar, moved by its content: UIStyles.Forms.DragToMove.
        private void ShowToolBarSample()
        {
            ErikwnkWFUI.Forms.AppForm bar = UIStyles.Forms.CreateStandard("Bar", size: new Size(320, 60));
            bar.TitleBar.Visible = false;
            bar.MinimumSize = Size.Empty;
            bar.TopMost = true;

            Label hint = UIStyles.Labels.CreateStandard("Drag me to move the window");
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleCenter;
            Button close = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Close, "Close", new Size(32, 32));
            close.Dock = DockStyle.Right;
            close.Click += (sender, e) => bar.Close();

            bar.ContentPanel.Controls.Add(hint);
            bar.ContentPanel.Controls.Add(close);
            UIStyles.Forms.DragToMove(hint);
            bar.Show(this);
        }

        private ComboBox CreateFormChoice(params string[] items)
        {
            ComboBox combo = UIStyles.ComboBoxes.CreateStandard();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.AddRange(items);
            combo.SelectedIndex = 0;

            return combo;
        }

        private ToggleSwitch CreateFormSwitch(string description)
        {
            ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(true);
            toggle.CheckedChanged += (sender, e) => ReopenSampleFormIfOpen(description);

            return toggle;
        }

        // ---- the options of the window, as the controls set them

        private FormOptions CreateFormPreset()
        {
            string title = "Sample window";
            bool primary = (string)_formLook.SelectedItem == "Primary";

            switch ((string)_formKind.SelectedItem)
            {
                case "Dialog":
                    return primary ? FormOptions.CreateDialogPrimary(title) : FormOptions.CreateDialog(title);
                case "Settings":
                    return primary ? FormOptions.CreateSettingsPrimary(title) : FormOptions.CreateSettings(title);
                default:
                    return primary ? FormOptions.CreatePrimary(title) : FormOptions.CreateStandard(title);
            }
        }

        private static Color? FormColorOf(ComboBox combo)
        {
            string name = (string)combo.SelectedItem;

            return name == FormDefaultChoice ? (Color?)null : Color.FromName(name);
        }

        private FormOptions CreateFormOptions()
        {
            FormOptions options = CreateFormPreset();

            if ((string)_formLook.SelectedItem == "colors: Yellow")
                options.Colors = UIStyles.Colors.Sets.Yellow;

            options.TitleTextAlign = (ContentAlignment)Enum.Parse(typeof(ContentAlignment), (string)_formAlign.SelectedItem);
            options.BorderColor = FormColorOf(_formBorder);
            options.TitleBarBackColor = FormColorOf(_formBar);
            options.ShowMinimizeButton = _formMinimize.Checked;
            options.ShowMaximizeButton = _formMaximize.Checked;
            options.ShowCloseButton = _formClose.Checked;
            options.CloseEnabled = _formCloseEnabled.Checked;
            options.Shadow = _formShadow.Checked;
            options.Resizable = _formResizable.Checked;
            options.Borderless = _formBorderless.Checked;
            options.CloseOnEscape = _formEscape.Checked;
            options.HideContentWhileResizing = _formHideContent.Checked;
            options.ShowVersion = _formShowVersion.Checked;

            if (_formVersion.Checked)
                options.VersionText = FormOwnVersionText;

            if (_formRemember.Checked)
                options.RememberBoundsKey = "Showcase.Sample";

            return options;
        }

        // A new kind or new colors start from that preset: the controls show what it has.
        private void SyncFormControlsToPreset()
        {
            FormOptions preset = CreateFormPreset();
            _syncingFormControls = true;

            try
            {
                _formAlign.SelectedItem = preset.TitleTextAlign.ToString();
                _formBorder.SelectedItem = FormDefaultChoice;
                _formBar.SelectedItem = FormDefaultChoice;
                _formMinimize.Checked = preset.ShowMinimizeButton;
                _formMaximize.Checked = preset.ShowMaximizeButton;
                _formClose.Checked = preset.ShowCloseButton;
                _formCloseEnabled.Checked = preset.CloseEnabled;
                _formShadow.Checked = preset.Shadow;
                _formResizable.Checked = preset.Resizable;
                _formBorderless.Checked = preset.Borderless;
                _formEscape.Checked = preset.CloseOnEscape;
                _formVersion.Checked = false;
                _formRemember.Checked = false;
                _formHideContent.Checked = false;
                _formShowVersion.Checked = preset.ShowVersion;
                _formUpdateButton.Checked = false;
                _formTitleButtons.Checked = false;
                _formBusy.Checked = false;
                _formCloseTwice.Checked = false;
                _formViewSize.Checked = false;
            }
            finally
            {
                _syncingFormControls = false;
            }
        }

        private void OnFormPresetChanged(string description)
        {
            if (_syncingFormControls)
                return;

            SyncFormControlsToPreset();
            ReopenSampleFormIfOpen(description);
        }

        // What differs from the preset: the properties that were changed.
        private string DescribeFormChanges()
        {
            FormOptions preset = CreateFormPreset();
            FormOptions now = CreateFormOptions();
            List<string> changes = new List<string>();

            if ((string)_formLook.SelectedItem == "colors: Yellow")
                changes.Add("Colors = Sets.Yellow");

            if (now.TitleTextAlign != preset.TitleTextAlign) changes.Add("TitleTextAlign = " + now.TitleTextAlign);
            if (now.BorderColor != null) changes.Add("BorderColor = " + now.BorderColor.Value.Name);
            if (now.TitleBarBackColor != null) changes.Add("TitleBarBackColor = " + now.TitleBarBackColor.Value.Name);
            if (now.ShowMinimizeButton != preset.ShowMinimizeButton) changes.Add("ShowMinimizeButton = " + now.ShowMinimizeButton);
            if (now.ShowMaximizeButton != preset.ShowMaximizeButton) changes.Add("ShowMaximizeButton = " + now.ShowMaximizeButton);
            if (now.ShowCloseButton != preset.ShowCloseButton) changes.Add("ShowCloseButton = " + now.ShowCloseButton);
            if (now.CloseEnabled != preset.CloseEnabled) changes.Add("CloseEnabled = " + now.CloseEnabled);
            if (now.Shadow != preset.Shadow) changes.Add("Shadow = " + now.Shadow);
            if (now.Resizable != preset.Resizable) changes.Add("Resizable = " + now.Resizable);
            if (now.Borderless != preset.Borderless) changes.Add("Borderless = " + now.Borderless);
            if (now.ShowVersion != preset.ShowVersion) changes.Add("ShowVersion = " + now.ShowVersion);
            if (_formUpdateButton.Checked) changes.Add("AddUpdateButton");
            if (_formTitleButtons.Checked) changes.Add("AddTitleBarButton");
            if (_formBusy.Checked) changes.Add("BusyReason");
            if (_formCloseTwice.Checked) changes.Add("CloseConfirmation");
            if (_formViewSize.Checked) changes.Add("UseSizeFor");
            if (now.HideContentWhileResizing) changes.Add("HideContentWhileResizing = True");
            if (now.CloseOnEscape != preset.CloseOnEscape) changes.Add("CloseOnEscape = " + now.CloseOnEscape);
            if (now.VersionText != preset.VersionText) changes.Add("VersionText = \"" + now.VersionText + "\"");
            if (now.RememberBoundsKey != null) changes.Add("RememberBoundsKey = \"" + now.RememberBoundsKey + "\"");

            return changes.Count == 0 ? "The preset as it is." : "Changed from the preset: " + string.Join(", ", changes) + ".";
        }

        // ---- the one window

        private void ReopenSampleFormIfOpen(string description)
        {
            if (_syncingFormControls || _sampleForm == null || _sampleForm.IsDisposed)
                return;

            ReopenSampleForm(description);
        }

        private void ReopenSampleForm(string description)
        {
            Rectangle? old = null;
            bool wasResizable = false;

            // The page is not to jump: closing and opening windows gives the focus back to the first control of the page, which scrolls
            // it to the top. Where it was scrolled to is put back afterwards.
            ScrollableControl scrollHost = FindScrollHost(_formKind);
            Point scrolled = scrollHost == null ? Point.Empty : new Point(-scrollHost.AutoScrollPosition.X, -scrollHost.AutoScrollPosition.Y);

            if (_sampleForm != null && !_sampleForm.IsDisposed)
            {
                old = _sampleForm.Bounds;
                wasResizable = _sampleForm.MinimumSize != Size.Empty;
                _sampleForm.Close();
            }

            FormOptions options = CreateFormOptions();
            AppForm form = new AppForm(options);

            if (_formTitleButtons.Checked)
            {
                form.AddTitleBarButton(UIStyles.Symbols.Settings, "Settings (next to the logo)", null, atLeft: true);
                form.AddTitleBarButton(UIStyles.Symbols.Pin, "Always on top", (sender, e) => form.TopMost = !form.TopMost);
            }

            if (_formViewSize.Checked)
            {
                bool large = false;
                form.AddTitleBarButton(UIStyles.Symbols.Maximize, "Large view / back", (sender, e) =>
                {
                    large = !large;
                    form.UseSizeFor(large ? "Showcase.LargeView" : null, new Size(1100, 750));
                });
            }

            if (_formBusy.Checked)
                form.BusyReason = () => "The sample is busy with something.";

            if (_formCloseTwice.Checked)
                form.CloseConfirmation = ErikwnkWFUI.Forms.CloseConfirmation.ClickTwice;

            if (_formUpdateButton.Checked)
            {
                form.AddUpdateButton(new AppUpdater("owner", "repo", VersionPanelDemoClient, VersionPanelDemoClient),
                    new ErikwnkCore.Updater.UpdateCheckResult(new Version(9, 9, 9), "", null), new Version(1, 0, 0));
            }

            Label text = UIStyles.Labels.CreateStandard(description + "\r\n\r\n" + DescribeFormChanges() + "\r\n\r\nRight-click the title bar, or press Alt+Space, for the system menu.");
            text.AutoSize = false;
            text.Dock = DockStyle.Fill;
            text.Padding = new Padding(16);
            text.AutoEllipsis = false;
            form.ContentPanel.Controls.Add(text);

            form.ClientSize = new Size(520, 230);

            // A size that was chosen is the size of the window (the three sizes of its kind, or an own one).
            Size? chosen = GetSampleFormSize();

            if (chosen != null)
                form.Size = chosen.Value;

            // The same place (and the size the user gave it) as the window before.
            if (old != null)
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = old.Value.Location;

                if (wasResizable && options.Resizable && chosen == null)
                    form.Size = old.Value.Size;
            }

            form.FormClosed += (sender, e) =>
            {
                if (ReferenceEquals(_sampleForm, form))
                    _sampleForm = null;
            };

            _sampleForm = form;
            form.Show(this);

            // The controls that were changed stay in front: the sample window does not take the keyboard from them.
            Activate();

            RestoreScroll(scrollHost, scrolled);

            if (scrollHost != null)
                BeginInvoke(new Action(() => RestoreScroll(scrollHost, scrolled)));
        }

        // The size the choice gives to the sample window: made by the factory of its kind, so it is the real size of that kind of window.
        private Size? GetSampleFormSize()
        {
            FormSizeOption? size = ParseSizeChoice(_formSizeChoice);

            if (size == null)
                return null;

            string kind = (string)_formKind.SelectedItem;

            using (AppForm probe = kind == "Dialog"
                ? UIStyles.Forms.CreateDialogStandard("", size: size)
                : kind == "Settings" ? UIStyles.Forms.CreateSettingsStandard("", size: size) : UIStyles.Forms.CreateStandard("", size: size))
            {
                return probe.Size;
            }
        }

        private const string SizeChoiceDefault = "default";
        private const string SizeChoiceOwn = "own: 640 x 400";

        // What a "size" combo says: nothing (the default of the window), one of the three sizes, or an own one.
        private static FormSizeOption? ParseSizeChoice(ComboBox combo)
        {
            switch ((string)combo.SelectedItem)
            {
                case "Small": return FormSize.Small;
                case "Medium": return FormSize.Medium;
                case "Large": return FormSize.Large;
                case SizeChoiceOwn: return new Size(640, 400);
                default: return null;
            }
        }

        private static ScrollableControl FindScrollHost(Control control)
        {
            for (Control parent = control == null ? null : control.Parent; parent != null; parent = parent.Parent)
            {
                if (parent is ScrollableControl scrollable && scrollable.AutoScroll)
                    return scrollable;
            }

            return null;
        }

        private static void RestoreScroll(ScrollableControl host, Point position)
        {
            if (host != null && !host.IsDisposed && -host.AutoScrollPosition.Y != position.Y)
                host.AutoScrollPosition = position;
        }

        private void CloseSampleForm()
        {
            if (_sampleForm != null && !_sampleForm.IsDisposed)
                _sampleForm.Close();

            _sampleForm = null;
        }

        // The corners of every window of the program (Windows 11); the controls follow as they are reached in the second pass.
        private static Control CreateCornerButtons()
        {
            System.Windows.Forms.FlowLayoutPanel row = new System.Windows.Forms.FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0), BackColor = Color.Transparent };

            foreach (UICorners corners in new[] { UICorners.Square, UICorners.Slight, UICorners.Round })
            {
                Button button = UIStyles.Buttons.CreateStandard(corners + " (" + (int)corners + " px)", "", new Size(130, 30));
                button.Margin = new Padding(0, 0, 8, 0);
                button.Click += (sender, e) => UIStyles.Corners = corners;
                row.Controls.Add(button);
            }

            return row;
        }
    }
}
