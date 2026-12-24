using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using MessageBox = ErikwnkWFUI.Forms.MessageBox;
using MessageBoxButtons = ErikwnkWFUI.Forms.MessageBoxButtons;
using MessageBoxIcon = ErikwnkWFUI.Forms.MessageBoxIcon;
using FlowLayoutPanel = System.Windows.Forms.FlowLayoutPanel;
using Panel = System.Windows.Forms.Panel;
using TableLayoutPanel = System.Windows.Forms.TableLayoutPanel;

namespace ErikwnkWFUI.Showcase
{
    // The plain controls: buttons, check boxes, text input, labels and the context menu.
    public partial class ShowcaseForm
    {
        // Every "small control" row (everything but Lists, which keeps its
        // own wider/taller layout) goes through this one helper so all rows
        // share the same 3 equal-width editor columns - Variant 1 (standard
        // state) | Variant 2 (another state, or empty) | Disabled. Equal
        // Percent columns line up across rows because every row's editor
        // area is the same overall width, not because the widths are
        // absolute - see PropertyTable.CreateEditorLayout.
        private const float UniformColumnPercent = 100f / 3f;

        private void AddUniformRow(
            PropertyTable table,
            string labelText,
            Control variant1,
            Control variant2,
            Control disabled)
        {
            table.AddRow(
                labelText,
                PropertyColumn.Percent(variant1, UniformColumnPercent),
                PropertyColumn.Percent(variant2, UniformColumnPercent),
                PropertyColumn.Percent(disabled, UniformColumnPercent));
        }

        // For sections where every row only ever has a Variant 1 and a
        // Disabled control - no natural "another state" to put in the
        // middle slot (Buttons, ProgressBars, Labels) - AddUniformRow's
        // always-null Variant 2 column just sat there empty in every single
        // row of those sections. Two 50/50 columns instead of three, at the
        // cost of no longer lining up column-for-column with sections that
        // DO use all three (CheckBoxes/ToggleSwitches, TextBoxes, Panels -
        // this doesn't attempt to keep cross-section alignment, only
        // requested for the sections that never used the middle slot).
        private const float TwoColumnPercent = 50f;

        // rowHeight: the height of the row at 96 dpi; 0 leaves it to the content (right for one control, too tall for a flow panel of buttons).
        private void AddTwoColumnRow(
            PropertyTable table,
            string labelText,
            Control primary,
            Control disabled,
            int rowHeight = 0)
        {
            if (rowHeight > 0)
            {
                table.AddRow(
                    labelText,
                    rowHeight,
                    PropertyColumn.Percent(primary, TwoColumnPercent),
                    PropertyColumn.Percent(disabled, TwoColumnPercent));

                return;
            }

            table.AddRow(
                labelText,
                PropertyColumn.Percent(primary, TwoColumnPercent),
                PropertyColumn.Percent(disabled, TwoColumnPercent));
        }

        private void AddButtonsSection(PropertyTable table)
        {
            Size textButtonSize = new Size(110, 32);

            Button standard = UIStyles.Buttons.CreateStandard("Standard", size: textButtonSize);
            Button standardDisabled = UIStyles.Buttons.CreateStandard("Disabled", size: textButtonSize);
            standardDisabled.Enabled = false;
            AddTwoColumnRow(table, "CreateStandard", standard, standardDisabled);

            Button primary = UIStyles.Buttons.CreatePrimary("Primary", size: textButtonSize);
            Button primaryDisabled = UIStyles.Buttons.CreatePrimary("Disabled", size: textButtonSize);
            primaryDisabled.Enabled = false;
            AddTwoColumnRow(table, "CreatePrimary", primary, primaryDisabled);

            AddTwoColumnRow(table, "CreateSymbolText: Standard, Primary",
                UIStyles.Buttons.CreateSymbolTextStandard(UIStyles.Symbols.Logout, "Sign out", size: textButtonSize),
                UIStyles.Buttons.CreateSymbolTextPrimary(UIStyles.Symbols.Save, "Save", size: textButtonSize));

            AddTwoColumnRow(table, "CreateToggleSymbol: Standard, Primary (click)",
                UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, () => "Mute", () => "Unmute", true),
                UIStyles.Buttons.CreateToggleSymbolPrimary(UIStyles.Symbols.MicrophoneHandheld, tooltipOn: () => "Hide the lyrics", tooltipOff: () => "Show the lyrics", isChecked: true));

            Button flatCopy = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy", flat: true);
            Button flatDisabled = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy", flat: true);
            flatDisabled.Enabled = false;
            AddTwoColumnRow(table, "CreateSymbol(flat: true): enabled, disabled", flatCopy, flatDisabled);
            AddTwoColumnRow(table, "CreateSymbol, toggle (colors:, flat: true)",
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Delete, "Delete", colors: UIStyles.Colors.Sets.Red, flat: true),
                UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, () => "Mute", () => "Unmute", true, flat: true));

            // What any button can do besides being clicked: busy while work runs, and a menu below it.
            Button save = UIStyles.Buttons.CreatePrimary("Save", size: textButtonSize);
            save.Click += async (sender, e) => await save.RunBusy(() => Task.Delay(2500));
            Button export = UIStyles.Buttons.CreateStandard("Export", size: textButtonSize);
            var exportMenu = UIStyles.ContextMenuStrips.CreateStandard();
            exportMenu.Items.Add("As text");
            exportMenu.Items.Add("As table");
            export.AttachMenu(exportMenu);
            export.Disposed += (sender, e) => exportMenu.Dispose();
            AddTwoColumnRow(table, "RunBusy, AttachMenu (click)", CreateButtonLine(save, export), new Panel { Size = Size.Empty });

            AddTwoColumnRow(table, "CreateSymbols (several on one button)",
                CreateButtonLine(
                    UIStyles.Buttons.CreateSymbols(new[] { UIStyles.Symbols.Play, UIStyles.Symbols.Pause }, "Play or pause"),
                    UIStyles.Buttons.CreateSymbols(new[] { UIStyles.Symbols.Copy, UIStyles.Symbols.Delete }, "Copy and delete", colors: UIStyles.Colors.Sets.Blue),
                    UIStyles.Buttons.CreateSymbols(new[] { UIStyles.Symbols.File, UIStyles.Symbols.Add, UIStyles.Symbols.Edit }, "Three", flat: true)),
                new Panel { Size = Size.Empty });

            // Corners of their own; without SetCorners a button follows UIStyles.Corners.
            AddTwoColumnRow(table, "SetCorners: Square, Slight, Round", CreateCornerButtons(enabled: true), CreateCornerButtons(enabled: false), rowHeight: 46);

            // Any color, ready-made or your own: fill, hover, pressed, disabled
            // and the text on each come from the color set.
            (string Name, UIColorSet Set)[] sets =
            {
                ("Primary", UIStyles.Colors.Sets.Primary),
                ("Red", UIStyles.Colors.Sets.Red),
                ("Orange", UIStyles.Colors.Sets.Orange),
                ("Yellow", UIStyles.Colors.Sets.Yellow),
                ("Green", UIStyles.Colors.Sets.Green),
                ("Teal", UIStyles.Colors.Sets.Teal),
                ("Blue", UIStyles.Colors.Sets.Blue),
                ("Purple", UIStyles.Colors.Sets.Purple),
                ("Pink", UIStyles.Colors.Sets.Pink),
                ("Brown", UIStyles.Colors.Sets.Brown),
                ("Gray", UIStyles.Colors.Sets.Gray)
            };

            table.AddRow(
                "CreateStandard(colors: …)",
                118,
                PropertyColumn.Percent(CreateSetButtons(sets, enabled: true), TwoColumnPercent),
                PropertyColumn.Percent(CreateSetButtons(sets, enabled: false), TwoColumnPercent));

            // The two short forms for confirming and for destructive actions, in one row (each with its disabled look on the right).
            AddTwoColumnRow(
                table,
                "CreateGreen, CreateRed",
                CreateShortFormButtons(textButtonSize, enabled: true),
                CreateShortFormButtons(textButtonSize, enabled: false),
                rowHeight: 46);

            // Ready-made designs: pass a preset to CreateSymbol and it brings the symbol and
            // the colors. All presets of UIStyles.Buttons.Presets, found by reflection so a
            // new one shows up by itself. Hover over one for its name.
            (string Name, UIButtonPreset Preset)[] presets = typeof(UIStyles.Buttons.Presets)
                .GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Select(property => (property.Name, (UIButtonPreset)property.GetValue(null)))
                .ToArray();

            const int presetsPerLine = 18;
            int presetLines = (presets.Length + presetsPerLine - 1) / presetsPerLine;

            table.AddRow(
                "CreateSymbol (preset)",
                presetLines * 36 + 14,
                CreatePresetButtons(presets));

            // A symbol of your own (any character), in three sizes: the symbol grows with the height of the button. Neutral, in a color set, and in a plain Color.
            AddTwoColumnRow(table, "CreateSymbol (symbol, size, colors)", CreateOwnSymbolButtons(enabled: true), CreateOwnSymbolButtons(enabled: false), rowHeight: 64);

            // One button that changes its look while it lives: SetPreset (symbol, colors and tooltip of another preset - edit / save) and SetColors (a state
            // color - ok, warning, error - with the symbol kept). Click them.
            AddTwoColumnRow(table, "SetPreset, SetColors", CreateSwitchingButtons(enabled: true), CreateSwitchingButtons(enabled: false), rowHeight: 46);

            // The button that switches the theme by itself: it shows the sun or the moon (the theme a click leads to), switches the theme when
            // it is clicked and follows any other change of the theme and of the language. Click one: all three follow.
            AddTwoColumnRow(table, "CreateThemeToggleStandard", CreateThemeToggleButtons(enabled: true), CreateThemeToggleButtons(enabled: false), rowHeight: 46);

            (string Name, UIColorSet Set)[] custom =
            {
                ("Lime", UIStyles.Colors.CreateSet(Color.FromArgb(120, 200, 40))),
                ("Sky", UIStyles.Colors.CreateSet(Color.FromArgb(100, 180, 240))),
                ("White", UIStyles.Colors.CreateSet(Color.FromArgb(250, 250, 250))),
                ("Black", UIStyles.Colors.CreateSet(Color.FromArgb(15, 15, 15))),
                ("Navy", UIStyles.Colors.CreateSet(Color.FromArgb(10, 20, 100))),
                ("Lilac", UIStyles.Colors.CreateSet(Color.FromArgb(180, 150, 230)))
            };

            table.AddRow(
                "CreateSet(color)",
                84,
                PropertyColumn.Percent(CreateSetButtons(custom, enabled: true), TwoColumnPercent),
                PropertyColumn.Percent(CreateSetButtons(custom, enabled: false), TwoColumnPercent));
        }

        private static Control CreateButtonLine(params Button[] buttons)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = false;
            flow.Height = 36;

            foreach (Button button in buttons)
            {
                button.Margin = new Padding(0, 0, 8, 0);
                flow.Controls.Add(button);
            }

            return flow;
        }

        private static Control CreateCornerButtons(bool enabled)
        {
            Size size = new Size(80, 32);
            Button[] buttons =
            {
                UIStyles.Buttons.CreateStandard("Square", size: size),
                UIStyles.Buttons.CreatePrimary("Slight", size: size),
                UIStyles.Buttons.CreateStandard("Round", size: size)
            };
            buttons[0].SetCorners(UICorners.Square);
            buttons[1].SetCorners(UICorners.Slight);
            buttons[2].SetCorners(UICorners.Round);

            foreach (Button button in buttons)
                button.Enabled = enabled;

            return CreateButtonLine(buttons);
        }

        private static Control CreateSwitchingButtons(bool enabled)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = false;
            flow.Height = 36;

            // Edit <-> save: the same button, another preset on every click.
            Button edit = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Edit, "Edit (click: Save)");
            edit.Click += (sender, e) =>
            {
                bool editing = edit.Text == UIStyles.Buttons.Presets.Check.Symbol;
                UIStyles.Buttons.SetPreset(edit, editing ? UIStyles.Buttons.Presets.Edit : UIStyles.Buttons.Presets.Check, editing ? "Edit (click: Save)" : "Save (click: Edit)");
            };

            // A state: ok (green), warning (orange), error (red), one after the other.
            UIColorSet[] states = { UIStyles.Colors.Sets.Green, UIStyles.Colors.Sets.Orange, UIStyles.Colors.Sets.Red };
            int state = 0;
            Button status = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Info.WithColors(states[0]), "Status: click to change");
            status.Click += (sender, e) =>
            {
                state = (state + 1) % states.Length;
                UIStyles.Buttons.SetColors(status, states[state]);
            };

            foreach (Button button in new[] { edit, status })
            {
                button.Margin = new Padding(0, 0, 6, 6);
                button.Enabled = enabled;
                flow.Controls.Add(button);
            }

            return flow;
        }

        private static Control CreateOwnSymbolButtons(bool enabled)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;
            flow.Height = 54;

            foreach (Button button in new[]
            {
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Heart, 24 x 24", new Size(24, 24)),
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Heart, 30 x 30"),
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Heart, 48 x 48", new Size(48, 48)),
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Heart, color set", new Size(48, 48), UIStyles.Colors.Sets.Orange),
                UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Heart, a plain Color", new Size(48, 48), Color.HotPink)
            })
            {
                button.Margin = new Padding(0, 0, 6, 6);
                button.Enabled = enabled;
                flow.Controls.Add(button);
            }

            return flow;
        }

        // Standard, Primary and Standard(colors: Yellow), as on every page.
        private static Control CreateThemeToggleButtons(bool enabled)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;
            flow.Height = 34;

            foreach (Button button in new[]
            {
                UIStyles.Buttons.CreateThemeToggleStandard(),
                UIStyles.Buttons.CreateThemeTogglePrimary(),
                UIStyles.Buttons.CreateThemeToggleStandard(colors: UIStyles.Colors.Sets.Yellow)
            })
            {
                button.Margin = new Padding(0, 0, 6, 6);
                button.Enabled = enabled;
                flow.Controls.Add(button);
            }

            return flow;
        }

        private static Control CreateShortFormButtons(Size size, bool enabled)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;
            flow.Height = size.Height + 6;

            foreach (Button button in new[]
            {
                UIStyles.Buttons.CreateGreen(enabled ? "Confirm" : "Disabled", size: size),
                UIStyles.Buttons.CreateRed(enabled ? "Delete" : "Disabled", size: size)
            })
            {
                button.Margin = new Padding(0, 0, 6, 6);
                button.Enabled = enabled;
                flow.Controls.Add(button);
            }

            return flow;
        }

        private static Control CreatePresetButtons((string Name, UIButtonPreset Preset)[] presets)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;

            foreach ((string name, UIButtonPreset preset) in presets)
            {
                Button button = UIStyles.Buttons.CreateSymbol(preset, name);
                button.Margin = new Padding(0, 0, 6, 6);
                flow.Controls.Add(button);
            }

            return flow;
        }

        private static Control CreateSetButtons((string Name, UIColorSet Set)[] sets, bool enabled)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;

            foreach ((string name, UIColorSet set) in sets)
            {
                Button button = UIStyles.Buttons.CreateStandard(name, size: new Size(74, 30), colors: set);
                button.Margin = new Padding(0, 0, 6, 6);
                button.Enabled = enabled;
                flow.Controls.Add(button);
            }

            return flow;
        }

        private void AddCheckBoxesSection(PropertyTable table)
        {
            System.Windows.Forms.CheckBox checkedBox = UIStyles.CheckBoxes.CreateStandard("Checked", true);
            System.Windows.Forms.CheckBox uncheckedBox = UIStyles.CheckBoxes.CreateStandard("Unchecked", false);
            System.Windows.Forms.CheckBox disabledBox = UIStyles.CheckBoxes.CreateStandard("Disabled", true);
            disabledBox.Enabled = false;
            AddUniformRow(table, "CreateStandard", checkedBox, uncheckedBox, disabledBox);

            System.Windows.Forms.CheckBox primaryChecked = UIStyles.CheckBoxes.CreatePrimary("Checked", true);
            System.Windows.Forms.CheckBox primaryUnchecked = UIStyles.CheckBoxes.CreatePrimary("Unchecked", false);
            System.Windows.Forms.CheckBox primaryDisabled = UIStyles.CheckBoxes.CreatePrimary("Disabled", true);
            primaryDisabled.Enabled = false;
            AddUniformRow(table, "CreatePrimary", primaryChecked, primaryUnchecked, primaryDisabled);

            // CreateStandard with a color set.
            System.Windows.Forms.CheckBox yellowChecked = UIStyles.CheckBoxes.CreateStandard("Checked", true, UIStyles.Colors.Sets.Yellow);
            System.Windows.Forms.CheckBox yellowUnchecked = UIStyles.CheckBoxes.CreateStandard("Unchecked", false, UIStyles.Colors.Sets.Yellow);
            System.Windows.Forms.CheckBox yellowDisabled = UIStyles.CheckBoxes.CreateStandard("Disabled", true, UIStyles.Colors.Sets.Yellow);
            yellowDisabled.Enabled = false;
            AddUniformRow(table, "CreateStandard(colors: Yellow)", yellowChecked, yellowUnchecked, yellowDisabled);

            System.Windows.Forms.CheckBox compactChecked = UIStyles.CheckBoxes.CreateStandardCompact(true);
            System.Windows.Forms.CheckBox compactUnchecked = UIStyles.CheckBoxes.CreateStandardCompact(false);
            System.Windows.Forms.CheckBox compactDisabled = UIStyles.CheckBoxes.CreateStandardCompact(true);
            compactDisabled.Enabled = false;
            AddUniformRow(table, "CreateStandardCompact", compactChecked, compactUnchecked, compactDisabled);

            System.Windows.Forms.CheckBox compactPrimaryChecked = UIStyles.CheckBoxes.CreatePrimaryCompact(true);
            System.Windows.Forms.CheckBox compactPrimaryUnchecked = UIStyles.CheckBoxes.CreatePrimaryCompact(false);
            System.Windows.Forms.CheckBox compactPrimaryDisabled = UIStyles.CheckBoxes.CreatePrimaryCompact(true);
            compactPrimaryDisabled.Enabled = false;
            AddUniformRow(table, "CreatePrimaryCompact", compactPrimaryChecked, compactPrimaryUnchecked, compactPrimaryDisabled);

            // The third state (ThreeState and CheckState): Standard, Primary and the disabled Standard one.
            AddUniformRow(
                table,
                "ThreeState (undetermined)",
                CreateUndetermined(UIStyles.CheckBoxes.CreateStandard("Undetermined", true), enabled: true),
                CreateUndetermined(UIStyles.CheckBoxes.CreatePrimary("Undetermined", true), enabled: true),
                CreateUndetermined(UIStyles.CheckBoxes.CreateStandard("Disabled", true), enabled: false));

            var group = CreateCheckGroup();
            AddUniformRow(table, "CheckGroup (select all)", group.All, group.First, group.Second);

            // Corners of their own; without SetCorners a box follows UIStyles.Corners.
            AddUniformRow(table, "SetCorners", CreateCornered(UICorners.Square), CreateCornered(UICorners.Slight), CreateCornered(UICorners.Round));

            // CheckAlign: the box at the right edge, the label at the left, as in many lists of settings (any of the three right-hand values does it).
            AddUniformRow(
                table,
                "CheckAlign = MiddleRight",
                CreateBoxOnTheRight(UIStyles.CheckBoxes.CreateStandard("Checked", true), enabled: true),
                CreateBoxOnTheRight(UIStyles.CheckBoxes.CreateStandard("Unchecked", false), enabled: true),
                CreateBoxOnTheRight(UIStyles.CheckBoxes.CreateStandard("Disabled", true), enabled: false));
        }

        // A CheckGroup: the box above follows the two below, a click on it sets both.
        private static (System.Windows.Forms.CheckBox All, System.Windows.Forms.CheckBox First, System.Windows.Forms.CheckBox Second) CreateCheckGroup()
        {
            var all = UIStyles.CheckBoxes.CreateStandard("Select all", false);
            var first = UIStyles.CheckBoxes.CreateStandard("Bold", true);
            var second = UIStyles.CheckBoxes.CreateStandard("Italic", false);
            var group = new CheckGroup(all, first, second);
            all.Disposed += (sender, e) => group.Dispose();

            return (all, first, second);
        }

        private static System.Windows.Forms.CheckBox CreateCornered(UICorners corners)
        {
            var box = UIStyles.CheckBoxes.CreateStandard(corners.ToString(), true);
            box.SetCorners(corners);

            return box;
        }

        private static System.Windows.Forms.CheckBox CreateBoxOnTheRight(System.Windows.Forms.CheckBox box, bool enabled)
        {
            box.CheckAlign = ContentAlignment.MiddleRight;
            box.Width = 200;
            box.Enabled = enabled;

            return box;
        }

        private static System.Windows.Forms.CheckBox CreateUndetermined(System.Windows.Forms.CheckBox box, bool enabled)
        {
            box.ThreeState = true;
            box.CheckState = CheckState.Indeterminate;
            box.Enabled = enabled;

            return box;
        }

        private void AddToggleSwitchesSection(PropertyTable table)
        {
            // The columns: on, off, disabled (on). Every row is one factory call; the tooltips say On and Off.
            ToggleSwitch disabledToggle = UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off");
            disabledToggle.Enabled = false;
            AddUniformRow(table, "CreateStandard",
                UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off"),
                UIStyles.ToggleSwitches.CreateStandard(false, "On", "Off"),
                disabledToggle);

            ToggleSwitch primaryDisabled = UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off");
            primaryDisabled.Enabled = false;
            AddUniformRow(table, "CreatePrimary",
                UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off"),
                UIStyles.ToggleSwitches.CreatePrimary(false, "On", "Off"),
                primaryDisabled);

            ToggleSwitch yellowDisabled = UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off", UIStyles.Colors.Sets.Yellow);
            yellowDisabled.Enabled = false;
            AddUniformRow(table, "CreateStandard(colors: Yellow)",
                UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off", UIStyles.Colors.Sets.Yellow),
                UIStyles.ToggleSwitches.CreateStandard(false, "On", "Off", UIStyles.Colors.Sets.Yellow),
                yellowDisabled);

            // A single color instead of a color set: it is taken as the main color.
            ToggleSwitch purpleDisabled = UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off", Color.MediumPurple);
            purpleDisabled.Enabled = false;
            AddUniformRow(table, "CreateStandard(colors: MediumPurple)",
                UIStyles.ToggleSwitches.CreateStandard(true, "On", "Off", Color.MediumPurple),
                UIStyles.ToggleSwitches.CreateStandard(false, "On", "Off", Color.MediumPurple),
                purpleDisabled);

            // The shape follows UIStyles.Corners; here it is set for single switches.
            foreach (UICorners corners in new[] { UICorners.Slight, UICorners.Round })
            {
                ToggleSwitch on = UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off");
                ToggleSwitch off = UIStyles.ToggleSwitches.CreatePrimary(false, "On", "Off");
                ToggleSwitch disabled = UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off");
                disabled.Enabled = false;
                on.SetCorners(corners);
                off.SetCorners(corners);
                disabled.SetCorners(corners);
                AddUniformRow(table, "SetCorners(" + corners + ")", on, off, disabled);
            }

            // Another size: small (35 x 20) and large (55 x 30).
            ToggleSwitch smallDisabled = UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off", new Size(35, 20));
            smallDisabled.Enabled = false;
            AddUniformRow(table, "size: 35 x 20",
                UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off", new Size(35, 20)),
                UIStyles.ToggleSwitches.CreatePrimary(false, "On", "Off", new Size(35, 20)),
                smallDisabled);

            ToggleSwitch largeDisabled = UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off", new Size(55, 30));
            largeDisabled.Enabled = false;
            AddUniformRow(table, "size: 55 x 30",
                UIStyles.ToggleSwitches.CreatePrimary(true, "On", "Off", new Size(55, 30)),
                UIStyles.ToggleSwitches.CreatePrimary(false, "On", "Off", new Size(55, 30)),
                largeDisabled);

            // The event: raised for every change, by the user and by code alike (as on a standard check box).
            ToggleSwitch live = UIStyles.ToggleSwitches.CreatePrimary(false, "On", "Off");
            Label shown = UIStyles.Labels.CreateStandard("Checked = False");
            shown.AutoSize = true;
            live.CheckedChanged += delegate { shown.Text = "Checked = " + live.Checked; };
            table.AddRow("CheckedChanged",
                PropertyColumn.Percent(live, UniformColumnPercent),
                PropertyColumn.Percent(shown, UniformColumnPercent * 2));
        }

        // The property table makes a text box that it holds borderless (its cells are the frame). Inside a panel the box keeps its own
        // frame - a quiet outline, and while the box has the focus the color of the factory: this is what the rows below show.
        private static Control Framed(TextBox box)
        {
            // (The cell gives a control the height it has, so the holder is as high as the box and its padding.)
            Panel holder = new Panel { BackColor = Color.Transparent, Padding = new Padding(0, 2, 0, 2), Height = box.PreferredHeight + 4 };
            box.Dock = DockStyle.Fill;
            holder.Controls.Add(box);

            return holder;
        }

        private static TextBox Disabled(TextBox box)
        {
            box.Enabled = false;

            return box;
        }

        // One box in the width of a column (the disabled look is shown once, beside the standard box, and once beside one with a symbol).
        private void AddSingleRow(PropertyTable table, string label, Control box)
        {
            table.AddRow(label, PropertyColumn.Percent(box, TwoColumnPercent));
        }

        private void AddTextBoxesSection(PropertyTable table)
        {
            AddTwoColumnRow(table, "CreatePath: file, folder (F4)",
                Framed(UIStyles.TextBoxes.CreatePath(placeholder: "A file", filter: "Text files|*.txt|All files|*.*")),
                Framed(UIStyles.TextBoxes.CreatePath(placeholder: "A folder", folder: true)));

            var dropBox = UIStyles.TextBoxes.CreateStandard("", "Drag a text or a link from a browser onto this box");
            ErikwnkWFUI.Helpers.TextDragDropHelper.EnableTextDragDrop(dropBox, dropped => dropBox.Text = dropped, acceptLinks: true);
            AddSingleRow(table, "EnableTextDragDrop (acceptLinks: true)", Framed(dropBox));

            // Click into a box to see the frame while it has the focus; a click anywhere else takes the focus out of it again.
            AddTwoColumnRow(table, "CreateStandard",
                Framed(UIStyles.TextBoxes.CreateStandard("", "Standard")),
                Framed(Disabled(UIStyles.TextBoxes.CreateStandard("Disabled", ""))));

            AddSingleRow(table, "CreatePrimary", Framed(UIStyles.TextBoxes.CreatePrimary("", "Primary")));

            AddSingleRow(table, "CreateStandard(colors: Yellow)", Framed(UIStyles.TextBoxes.CreateStandard("", "Yellow", UIStyles.Colors.Sets.Yellow)));

            // The frame in a color of your own: BorderColor (no focus) on the left, FocusBorderColor (click into it) on the right.
            TextBox ownBorder = UIStyles.TextBoxes.CreateStandard("", "BorderColor");
            ((TextField)ownBorder).BorderColor = Color.OrangeRed;
            TextBox ownFocus = UIStyles.TextBoxes.CreateStandard("", "FocusBorderColor");
            ((TextField)ownFocus).FocusBorderColor = Color.LimeGreen;
            AddTwoColumnRow(table, "BorderColor, FocusBorderColor", Framed(ownBorder), Framed(ownFocus));

            // A single color instead of a color set: it is taken as the main color.
            AddSingleRow(table, "CreateStandard(colors: MediumPurple)", Framed(UIStyles.TextBoxes.CreateStandard("", "MediumPurple", System.Drawing.Color.MediumPurple)));

            // The text can be read, selected and copied, only not changed: the background is set apart (less than a disabled one).
            TextBox readOnly = UIStyles.TextBoxes.CreateStandard("ReadOnly = true", "");
            readOnly.ReadOnly = true;
            AddSingleRow(table, "ReadOnly = true", Framed(readOnly));

            // A pencil in the box unlocks it (it gets the focus and its text is selected), the check mark or Enter accepts the text, Escape gives the
            // old text back; F2 or Enter on a locked box start the editing too.
            AddTwoColumnRow(table, "CreateLockable",
                Framed(UIStyles.TextBoxes.CreateLockable("Playlist name")),
                Framed(Disabled(UIStyles.TextBoxes.CreateLockable("Disabled"))));

            // For a password: hidden text, and the eye left of the pencil shows it, also while the box is locked.
            AddSingleRow(table, "password: true", Framed(UIStyles.TextBoxes.CreateLockable("secret", "Password", password: true)));

            // Unlocked at the start, with the colors of a set: the frame while the box has the focus (the symbols are gray or white, never colored).
            AddSingleRow(table, "locked: false, colors: Yellow", Framed(UIStyles.TextBoxes.CreateLockable("Unlocked", "", false, UIStyles.Colors.Sets.Yellow)));

            LockableTextBox events = UIStyles.TextBoxes.CreateLockable("Edit me");
            Label eventText = UIStyles.Labels.CreateStandard("locked");
            eventText.AutoSize = true;
            events.LockedChanged += delegate { eventText.Text = events.IsLocked ? "locked" : "unlocked"; };
            events.EditAccepted += delegate { eventText.Text = "EditAccepted: " + events.Text; };
            events.EditCancelled += delegate { eventText.Text = "EditCancelled: " + events.Text; };
            AddTwoColumnRow(table, "Lockable events", Framed(events), eventText);

            // EditAccepting: the program can refuse the text; the box stays open with a message (ErrorText) until the text is changed. Empty the box and accept it.
            LockableTextBox veto = UIStyles.TextBoxes.CreateLockable("Name", "", false);
            veto.EditAccepting += (sender, e) =>
            {
                if (veto.Text.Trim().Length == 0)
                {
                    veto.ErrorText = "A name is needed.";
                    e.Cancel = true;
                }
            };
            AddSingleRow(table, "EditAccepting (veto)", Framed(veto));

            // A locked box of several lines (a description): the pencil and the check mark stay at the top right corner; Enter is a new line, Ctrl+Enter accepts.
            AddSingleRow(table, "CreateLockableMultiline", UIStyles.TextBoxes.CreateLockableMultiline(
                "A description of the playlist" + Environment.NewLine + "that has several lines" + Environment.NewLine + "and can only be changed on purpose.",
                "Description",
                lines: 4));

            // What is typed is hidden; the eye in the box shows it, the next click hides it again.
            AddSingleRow(table, "CreatePassword", Framed(UIStyles.TextBoxes.CreatePassword("secret", "Password")));

            AddSingleRow(table, "CreatePassword(colors: Yellow)", Framed(UIStyles.TextBoxes.CreatePassword("", "Password", UIStyles.Colors.Sets.Yellow)));

            // A box of several lines with a scroll bar: the frame is one line, the bar lies inside it (cross the frame, press on the bar, drag the thumb).
            TextBox lines = UIStyles.TextBoxes.CreateStandard("", "");
            lines.Multiline = true;
            lines.ScrollBars = ScrollBars.Vertical;
            lines.Text = string.Join(Environment.NewLine, Enumerable.Range(1, 30).Select(i => "Line " + i));

            // (In a holder of its own: a box that is given to the table directly is made a single line there, and the holder is as high as the box is to be.)
            Panel linesHolder = new Panel { BackColor = Color.Transparent, Padding = new Padding(0, 2, 0, 2), Height = 98 };
            lines.Dock = DockStyle.Fill;
            linesHolder.Controls.Add(lines);
            AddSingleRow(table, "Multiline, ScrollBars = Vertical", linesHolder);

            // A text that is wider than the box is the tooltip of the box (hover over it); ToolTipWhenCut = false switches it off.
            TextBox cut = UIStyles.TextBoxes.CreateStandard("A text that is much wider than this narrow box shows itself in a tooltip");
            TextBox noTip = UIStyles.TextBoxes.CreateStandard("A text that is much wider than this narrow box and has no tooltip");
            ((TextField)noTip).ToolTipWhenCut = false;
            AddTwoColumnRow(table, "ToolTipWhenCut", Framed(cut), Framed(noTip));

            // Without a frame the box blends into the surface behind it (the table shows every box like this).
            AddSingleRow(table, "CreateBorderless", UIStyles.TextBoxes.CreateBorderless("Borderless text", ""));
            AddSingleRow(table, "CreateBorderless(colors: Yellow)", UIStyles.TextBoxes.CreateBorderless("Borderless text", "", UIStyles.Colors.Sets.Yellow));
            AddSingleRow(table, "CreateTransparent", UIStyles.TextBoxes.CreateTransparent("Text on the surface behind it"));

            var clearable = (ErikwnkWFUI.Controls.TextField)UIStyles.TextBoxes.CreateStandard("Click the x to empty me");
            clearable.ShowClearButton = true;
            AddSingleRow(table, "ShowClearButton = true", Framed(clearable));

            var search = UIStyles.TextBoxes.CreateSearch("Search...");
            System.Windows.Forms.Label searched = UIStyles.Labels.CreateMuted("Nothing searched yet");
            search.SearchRequested += (sender, e) => searched.Text = "Searched for: \"" + search.Text + "\"";
            AddSingleRow(table, "CreateSearch", Framed(search));
            table.AddRow("SearchRequested", searched);

            var link = (ErikwnkWFUI.Controls.TextField)UIStyles.TextBoxes.CreateStandard("https://example.org/a-link-to-copy");
            link.ReadOnly = true;
            link.SelectAllOnClick = true;
            AddSingleRow(table, "ReadOnly, SelectAllOnClick", Framed(link));
        }
        private void AddComboBoxesSection(PropertyTable table)
        {
            AddComboBoxRow(table, "CreateStandard", () => UIStyles.ComboBoxes.CreateStandard());
            AddComboBoxRow(table, "CreatePrimary", () => UIStyles.ComboBoxes.CreatePrimary());
            AddComboBoxRow(table, "CreateStandard(colors: Yellow)", () => UIStyles.ComboBoxes.CreateStandard(colors: UIStyles.Colors.Sets.Yellow));

            // The choice of the language (it sets UIStyles.Language and follows a change from elsewhere): Standard, Primary, Standard(colors: Yellow).
            AddComboBoxesInARow(table, "CreateLanguage: Standard, Primary, colors",
                UIStyles.ComboBoxes.CreateLanguageStandard(),
                UIStyles.ComboBoxes.CreateLanguagePrimary(),
                UIStyles.ComboBoxes.CreateLanguageStandard(UIStyles.Colors.Sets.Yellow));

            // Values with texts in the language of the program (switch the language above): the value stays, only the texts change. The tooltip
            // follows the language too.
            AddComboBoxesInARow(table, "CreateLocalized: Standard, Primary, colors (LocalizeTooltip)",
                LocalizedSizes(UIStyles.ComboBoxes.CreateLocalizedStandard<int>()),
                LocalizedSizes(UIStyles.ComboBoxes.CreateLocalizedPrimary<int>()),
                LocalizedSizes(UIStyles.ComboBoxes.CreateLocalizedStandard<int>(UIStyles.Colors.Sets.Yellow)));

            // Where the list opens and whether it slides: Up (above the box), Auto (below, above where it would not fit inside the window - a box at
            // the bottom of a window), and no animation (opens at once).
            AddComboBoxesInARow(table, "DropDownDirection: Up, Auto; DropDownAnimation: false",
                WithDrop(UIStyles.ComboBoxes.CreateStandard(), DropDownDirection.Up, true, "Up"),
                WithDrop(UIStyles.ComboBoxes.CreateStandard(), DropDownDirection.Auto, true, "Auto"),
                WithDrop(UIStyles.ComboBoxes.CreateStandard(), DropDownDirection.Down, false, "No animation"));

            Controls.ComboBox noWheel = UIStyles.ComboBoxes.CreateStandard();
            noWheel.WheelChangesSelection = false;
            noWheel.Items.AddRange(new object[] { "The wheel changes nothing", "Option B" });
            noWheel.SelectedIndex = 0;

            Controls.ComboBox wideList = UIStyles.ComboBoxes.CreateStandard();
            wideList.AutoDropDownWidth = true;
            wideList.ShowClippedTooltip = true;
            wideList.Items.AddRange(new object[] { "A very long entry: the list is as wide as it needs, and the box shows a tooltip when it cuts the text", "Short" });
            wideList.SelectedIndex = 0;

            AddComboBoxesInARow(table, "WheelChangesSelection = false; AutoDropDownWidth + ShowClippedTooltip", noWheel, wideList);

            // A pale text while nothing is chosen, search as you type (type "ber"), a right click on an entry of the open list removes it.
            Controls.ComboBox hinted = UIStyles.ComboBoxes.CreateStandard();
            hinted.Placeholder = "Placeholder";
            hinted.Items.AddRange(CityNames());

            Controls.ComboBox search = UIStyles.ComboBoxes.CreateStandard();
            search.Placeholder = "Search (type \"ber\")";
            search.Items.AddRange(CityNames());
            search.SearchAsYouType = true;

            Controls.ComboBox removable = UIStyles.ComboBoxes.CreateStandard(ComboBoxStyle.DropDown);
            removable.AllowRemoveItems = true;
            removable.Placeholder = "Right-click an entry";
            removable.Items.AddRange(CityNames());

            AddComboBoxesInARow(table, "Placeholder; SearchAsYouType; AllowRemoveItems", hinted, search, removable);
        }

        private static object[] CityNames()
        {
            return new object[] { "Berlin", "Bern", "Hamburg", "Hannover", "Uber", "Vienna" };
        }

        // Boxes side by side in one row.
        private void AddComboBoxesInARow(PropertyTable table, string label, params System.Windows.Forms.ComboBox[] boxes)
        {
            float share = 100f / boxes.Length;

            table.AddRow(label, boxes.Select(box => PropertyColumn.Percent(box, share)).ToArray());
        }

        private static System.Windows.Forms.ComboBox LocalizedSizes(ErikwnkWFUI.Controls.LocalizedComboBox<int> box)
        {
            box.Add(1, () => UIStyles.Language == UILanguage.German ? "Klein" : "Small")
                .Add(2, () => UIStyles.Language == UILanguage.German ? "Mittel" : "Medium")
                .Add(3, () => UIStyles.Language == UILanguage.German ? "Groß" : "Large");

            return UIStyles.LocalizeTooltip(box, () => UIStyles.Language == UILanguage.German ? "Größe" : "Size");
        }

        private static System.Windows.Forms.ComboBox WithDrop(System.Windows.Forms.ComboBox box, DropDownDirection direction, bool animation, string text)
        {
            ErikwnkWFUI.Controls.ComboBox own = (ErikwnkWFUI.Controls.ComboBox)box;
            own.DropDownDirection = direction;
            own.DropDownAnimation = animation;
            box.Items.AddRange(new object[] { text, "Option B", "Option C" });
            box.SelectedIndex = 0;

            return box;
        }

        // Enabled on the left, disabled on the right.
        private void AddComboBoxRow(PropertyTable table, string label, Func<System.Windows.Forms.ComboBox> create)
        {
            System.Windows.Forms.ComboBox enabled = create();
            System.Windows.Forms.ComboBox disabled = create();
            disabled.Enabled = false;

            foreach (System.Windows.Forms.ComboBox box in new[] { enabled, disabled })
            {
                box.Items.AddRange(new object[] { "Option A", "Option B", "Option C" });
                box.SelectedIndex = 0;
            }

            AddTwoColumnRow(table, label, enabled, disabled);
        }

        private void AddContextMenusSection(PropertyTable table)
        {
            Button standardButton = UIStyles.Buttons.CreateStandard("Right-click here", size: new Size(140, 32));
            standardButton.ContextMenuStrip = BuildDemoContextMenu(UIStyles.ContextMenuStrips.CreateStandard());

            Button primaryButton = UIStyles.Buttons.CreateStandard("Right-click here", size: new Size(140, 32));
            primaryButton.ContextMenuStrip = BuildDemoContextMenu(UIStyles.ContextMenuStrips.CreatePrimary());

            Button colorsButton = UIStyles.Buttons.CreateStandard("Right-click here", size: new Size(140, 32));
            colorsButton.ContextMenuStrip = BuildDemoContextMenu(UIStyles.ContextMenuStrips.CreateStandard(UIStyles.Colors.Sets.Yellow));

            table.AddRow("CreateStandard", standardButton);
            table.AddRow("CreatePrimary", primaryButton);
            table.AddRow("CreateStandard(colors: Yellow)", colorsButton);
        }

        // Exercises every native ToolStripMenuItem feature (icon, checkmark,
        // disabled state, separator, submenu) so a look at this demo
        // confirms the themed renderer handles all of them, not just plain
        // text items.
        private ErikwnkWFUI.Controls.ContextMenuStrip BuildDemoContextMenu(ErikwnkWFUI.Controls.ContextMenuStrip menu)
        {
            var detailsItem = new ToolStripMenuItem("Show details") { CheckOnClick = true, Checked = true };
            var disabledItem = new ToolStripMenuItem("Disabled item") { Enabled = false };

            var moreItem = new ToolStripMenuItem("More");
            moreItem.DropDownItems.Add(new ToolStripMenuItem("Sub item 1"));
            moreItem.DropDownItems.Add(new ToolStripMenuItem("Sub item 2"));

            // One line per entry: text, symbol (in the color of the text) and action.
            menu.Add("Open", UIStyles.Symbols.FolderOpen, () => { });
            menu.Add("Save", UIStyles.Symbols.Save, () => { });
            menu.Add("Delete", UIStyles.Symbols.Delete, () => { });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(detailsItem);
            menu.Items.Add(disabledItem);
            menu.Items.Add(moreItem);

            return menu;
        }

        private void AddNumericUpDownsSection(PropertyTable table)
        {
            AddNumericUpDownRow(table, "CreateStandard", () => UIStyles.NumericUpDowns.CreateStandard(0, 100, 1, 42));
            AddNumericUpDownRow(table, "CreatePrimary", () => UIStyles.NumericUpDowns.CreatePrimary(0, 100, 1, 42));
            AddNumericUpDownRow(table, "CreateStandard(colors: Yellow)", () => UIStyles.NumericUpDowns.CreateStandard(0, 100, 1, 42, UIStyles.Colors.Sets.Yellow));
            AddNumericUpDownRow(table, "Suffix", () =>
            {
                ErikwnkWFUI.Controls.NumericUpDown box = (ErikwnkWFUI.Controls.NumericUpDown)UIStyles.NumericUpDowns.CreatePrimary(0, 100, 5, 40);
                box.Suffix = " %";

                return box;
            });
            AddNumericUpDownRow(table, "Prefix", () =>
            {
                ErikwnkWFUI.Controls.NumericUpDown box = (ErikwnkWFUI.Controls.NumericUpDown)UIStyles.NumericUpDowns.CreatePrimary(0, 1000, 10, 250);
                box.Prefix = "$ ";

                return box;
            });
            AddNumericUpDownRow(table, "CreateOptional (empty = any; Shift: steps of ten)", () => UIStyles.NumericUpDowns.CreateOptional("any", 0, 1000));
            AddNumericUpDownRow(table, "CreateStepper (compact: - number +)", () =>
            {
                ErikwnkWFUI.Controls.NumericUpDown box = UIStyles.NumericUpDowns.CreateStepper(-10, 10, 0.5m, 0.5m);
                box.DecimalPlaces = 1;
                box.Suffix = " s";

                return box;
            });
        }

        // Enabled on the left, disabled on the right.
        private void AddNumericUpDownRow(PropertyTable table, string label, Func<System.Windows.Forms.NumericUpDown> create)
        {
            System.Windows.Forms.NumericUpDown enabled = create();
            System.Windows.Forms.NumericUpDown disabled = create();
            disabled.Enabled = false;
            AddTwoColumnRow(table, label, enabled, disabled);
        }

        private void AddLabelsSection(PropertyTable table)
        {
            AddTwoColumnRow(table, "CreateInfoSymbol: info, warning (hover)",
                UIStyles.Labels.CreateInfoSymbolStandard(() => "What is this?", () => "A small symbol that explains something."),
                UIStyles.Labels.CreateInfoSymbolStandard(() => "Careful", () => "Something does not work as expected.", UIStyles.Symbols.Warning, UIStyles.Colors.Sets.Orange));
            AddSingleRow(table, "CreateInfoSymbolPrimary",
                UIStyles.Labels.CreateInfoSymbolPrimary(() => "In the accent", () => "The same symbol in the accent color."));

            table.AddSection("Normal");

            AddLabelRow(table, "CreateStandard", "Standard body text", text => UIStyles.Labels.CreateStandard(text));
            AddLabelRow(table, "CreatePrimary", "Body text in the accent color", text => UIStyles.Labels.CreatePrimary(text));
            AddLabelRow(table, "CreateStandard(colors: Yellow)", "Body text in a color set", text => UIStyles.Labels.CreateStandard(text, UIStyles.Colors.Sets.Yellow));

            table.AddSection("Title");

            AddLabelRow(table, "CreateTitle", "Title label", text => UIStyles.Labels.CreateTitle(text));
            AddLabelRow(table, "CreateTitle(colors: Yellow)", "Title label in a color set", text => UIStyles.Labels.CreateTitle(text, UIStyles.Colors.Sets.Yellow));

            table.AddSection("Muted");

            AddLabelRow(table, "CreateMuted", "Muted / de-emphasized text", text => UIStyles.Labels.CreateMuted(text));
            AddLabelRow(table, "CreateMuted(colors: Yellow)", "Muted text in a color set (dimmed)", text => UIStyles.Labels.CreateMuted(text, UIStyles.Colors.Sets.Yellow));

            table.AddSection("Link");

            AddLabelRow(table, "CreateLink (click, or Tab and Enter)", "A web page", text => UIStyles.Labels.CreateLink(text, "https://github.com/Erik513/ErikwnkWFUI"));

            table.AddSection("Status");

            AddTwoColumnRow(table, "CreateStatus + Add (click to change)", CreateStatusSample(enabled: true), CreateStatusSample(enabled: false));

            table.AddSection("Cut text");

            AddLabelRow(table, "CreateStandard, too long (hover)", "A text that is too long for the label ends in an ellipsis, and the whole of it shows in the tooltip of the library.", text => UIStyles.Labels.CreateStandard(text));

            table.AddSection("Animated");

            // A text that is too long for its label moves instead of ending in an ellipsis: back and forth with a
            // rest at both ends, or endlessly in one direction, coming again behind a gap and a separator.
            const string longText = "This text is much longer than the label it is shown in, so it rests at its start, moves to its end, rests there and moves back again - and a label that is disabled shows the start with an ellipsis instead.";

            // Each row as on every page: enabled on the left, disabled on the right (a disabled label does not move: it shows the start of its text with an ellipsis).
            AddTwoColumnRow(table, "CreatePrimary (scroll: BackAndForth)",
                CreateScrolling(longText, LabelScroll.BackAndForth(), enabled: true),
                CreateScrolling(longText, LabelScroll.BackAndForth(), enabled: false));

            AddTwoColumnRow(table, "CreatePrimary (scroll: Endless)",
                CreateScrolling(longText, LabelScroll.Endless(), enabled: true),
                CreateScrolling(longText, LabelScroll.Endless(), enabled: false));

            // Endless moves whether the text fits or not: a short text keeps the room of the label.
            AddTwoColumnRow(table, "CreatePrimary (scroll: Endless, short text)",
                CreateScrolling("Short text", LabelScroll.Endless(), enabled: true),
                CreateScrolling("Short text", LabelScroll.Endless(), enabled: false));

            // Several texts, one behind the other: the same room after each of them, the separator in its middle (disabled: the texts joined by the separator).
            LabelScroll several = LabelScroll.Endless(new[] { "First message", "Second message", "Third" });

            AddTwoColumnRow(table, "CreatePrimary (scroll: Endless, texts)",
                CreateScrolling("", several, enabled: true),
                CreateScrolling("", several, enabled: false));
        }

        private static Label CreateScrolling(string text, LabelScroll scroll, bool enabled)
        {
            Label label = UIStyles.Labels.CreatePrimary(text, scroll: scroll);
            label.Enabled = enabled;

            return label;
        }

        // One row: the label, and the same label disabled in the second column.
        // States of its own: a text and a color each; a click goes on to the next one.
        private static Control CreateStatusSample(bool enabled)
        {
            var status = UIStyles.Labels.CreateStatus("No state yet (click)");
            status.Add("off", "Not connected", UIStyles.Colors.Sets.Red);
            status.Add("search", "Searching …", UIStyles.Colors.Sets.Yellow);
            status.Add("online", "Connected", UIStyles.Colors.Sets.Green);
            status.Add("ready", "Ready (no color)");

            string[] states = { "off", "search", "online", "ready" };
            int next = 0;
            status.Click += (sender, e) => status.State = states[next++ % states.Length];
            status.Enabled = enabled;

            return status;
        }

        private void AddLabelRow(PropertyTable table, string name, string text, Func<string, Label> create)
        {
            Label label = create(text);
            Label disabled = create(text);
            disabled.Enabled = false;

            AddTwoColumnRow(table, name, label, disabled);
        }
    }
}
