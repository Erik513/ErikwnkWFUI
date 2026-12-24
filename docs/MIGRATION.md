# Moving a project to this version

For the projects that use ErikwnkWFUI (each one is changed in its own chat). Go from top to bottom: first
what stops the build, then what only looks or behaves differently, then what can be made simpler.
The full list of changes is in [../CHANGELOG.md](../CHANGELOG.md).

A chat that migrates a project reads [MIGRATE-A-PROJECT.md](MIGRATE-A-PROJECT.md) (the brief) and writes its findings to [MIGRATION-FEEDBACK.md](MIGRATION-FEEDBACK.md).

## 1. Build the project and follow the compiler

Names with an `[Obsolete]` alias still compile (with a warning); the others are gone.

### Gone (no alias): rename them

| Old | New |
|---|---|
| `ThemedLabel` | `ScrollingLabel` |
| `UIStyles.Labels.CreateNormal` | `CreateStandard` |
| `ListBoxControl` | `TitledListBox` (made with `UIStyles.TitledListBoxes.CreateStandard(headerTitle:, displayMember:, ...)`; the parameter `displayTextMember` is `displayMember` now, `ItemHeightCustom` is `ItemHeight`, default 35) |
| `SliderBar`, `VolumeSlider` | `TrackBar` (the volume slider is the same control; for a mute button plus slider use `VolumeControl`). The percent popup of `VolumeSliders.CreatePrimary` is not on by default: `TrackBars.CreatePrimary(maximum: 1, showValuePopup: true, formatValue: TrackBar.FormatPercent)` (`FormatPercent` is a static method). |
| `SliderBar.TrackInset` | `TrackBar.TrackInset` (const, 96 dpi); on a scaled screen use the instance property `TrackInsetPixels` |
| `Spinner.Progress` (`int?`) | `Value` plus `ShowPercentage` (`null` -> `ShowPercentage = false`) |
| `ToggleSwitch` factory `checkedState:` | `isChecked:` |
| `ToggleSwitches.CreateSmall` / `CreateLarge` | `CreateStandard(size: ...)` |
| `UIStyles.Buttons.CreateBrowse(tooltip, size, isIcon)` | `UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Browse, tooltip, size)` (always a symbol button; the third argument chose the icon look and has no counterpart) |
| `CheckedBackColor`, `UncheckedBackColor`, `KnobColor` of the switch | `colors:` (a `UIColorSet`) or `Colors` |

### Still works, but renamed (`[Obsolete]`): change them when you are there

| Old | New |
|---|---|
| `UIStyles.TextBoxes.CreateBorderstyleNone` | `CreateBorderless` |
| `UIStyles.Buttons.CreateThemeToggle` | `CreateThemeToggleStandard` |
| `UIColumn` | `PropertyColumn` (`UIColumn.Percent/Absolute/Auto(...)` return a `PropertyColumn`; a variable declared as `UIColumn` breaks when the alias goes) |
| `StyledForm` | `AppForm` |
| `StyledFormOptions` | `FormOptions` |
| `StyledFormType` | dropped: `FormOptions.CreateStandard / CreateDialog / CreateSettings` (or `UIStyles.Forms.Create...`) |
| `StyledOptionsForm` | `OptionsForm` |
| `MessageBoxSize` | `FormSize`, or an own `Size`, in `MessageBox.Show` |

Search the project for each old name (`grep -rn "StyledForm\|UIColumn\|CreateBorderstyleNone\|MessageBoxSize"`).

### Factories that return the standard types

`UIStyles.TableLayoutPanels.Create...` and `UIStyles.FlowLayoutPanels.Create...` (and `UIStyles.Panels`),
`UIStyles.ProgressBars.Create...`, `UIStyles.NumericUpDowns.Create...`, `UIStyles.ComboBoxes.Create...`,
`UIStyles.ListBoxes.Create...` and the text boxes return the types of `System.Windows.Forms` (the objects are the library
ones, but the declared type is the standard one). A field or variable written with an alias to the library type does not
compile (CS0266): point the alias at `System.Windows.Forms` (`using TableLayoutPanel = System.Windows.Forms.TableLayoutPanel;`),
or take `var`. To reach a property that only the library control has (`ProgressBar.ShowPercentage`, `ComboBox.DropDownDirection`),
cast the result: `(ErikwnkWFUI.Controls.ProgressBar)UIStyles.ProgressBars.CreateStandard()`.

Some factories also set a layout the standard constructor does not: the panels of `UIStyles.Panels` dock themselves to fill (except the
variants that say otherwise) and `UIStyles.FlowLayoutPanels` size themselves to their content. A project that places controls by `Bounds`
resets `Dock` (to `DockStyle.None`) or `AutoSize` after the call.

### Names that clash with `System.Windows.Forms`

`Panel`, `TableLayoutPanel`, `FlowLayoutPanel`, `ProgressBar`, `NumericUpDown`, `TrackBar`, `ComboBox`, `ListBox`
and the other controls of the library carry the names of the standard ones. A file with both
`using System.Windows.Forms;` and `using ErikwnkWFUI.Controls;` gets CS0104 (ambiguous) on each of them: write the
full name or an alias (`using Panel = ErikwnkWFUI.Controls.Panel;`). Better than the whole namespace: an alias for each
control the file really uses (`using PropertyTable = ErikwnkWFUI.Controls.PropertyTable;`) - it does not break again
when the library gets another control with a standard name.

## 2. What looks or behaves differently

Nothing to change in the code, but look at the windows once.

- **Settings window:** `FormOptions.CreateSettings` (and `CreateDialog`, on which it is built) also turns on `CloseOnEscape`: Esc closes the window.
  A `StyledFormType.Settings` window did not.
- **MessageBox:** a box closed without a button now returns the *safe* answer (No for Yes/No - it was
  Cancel; Abort for Abort/Retry/Ignore). The safe button has the focus and answers Enter from anywhere.
  Look for `MessageBox.Show` with Yes/No whose result is compared with `Cancel`, and for code that relies
  on Enter = Yes (`defaultButton: Button1` brings it back).
- **Full screen:** a maximized window covers the work area (not the taskbar); `AppForm.FullScreen = true` (or `ToggleFullScreen()`, say on F11) covers the whole screen.
- **Windows (`AppForm`):** open centered (over the owner if there is one), a resizable one has a least size
  of 260 x 140 (set `MinimumSize` after the constructor to change it), a drop shadow, flat caption buttons
  that never take the focus, the version strip is `BackgroundDark` in every window, a maximized frameless
  window respects the taskbar.
- **PropertyTable:** the frame of every editor cell is visible now; row labels wrap onto two lines; a row
  grows with a tall editor; row heights are scaled to the screen.
- **PropertyTable and a language switch (found in two projects):** a row given as a function (`AddRow(() => text, ...)`) follows the
  language by itself. Do not `ClearRows` and add the rows again in the language handler (the usual pattern before):
  that takes the editor in use out of the table - an open drop-down or a focused box of the language row itself
  goes empty.
- **ReadOnlyDataGridView:** the grid resizes and reorders its columns itself (`AllowColumnResizing`,
  `AllowColumnReordering`, both default true). A column with the standard `DataGridViewColumn.Resizable = False`
  stays as it is (that works as before); the standard `AllowUserToResizeColumns` and `AllowUserToOrderColumns` of the
  grid have no effect - set `AllowColumnResizing` / `AllowColumnReordering` to stop a resize or a reorder.
  A press on a column border (a resize) no longer raises `ColumnHeaderMouseClick`.
- **Splitting the width of a grid between columns:** give the columns `AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill` with a `FillWeight` each (the delete-row column and your own narrow columns stay `None` with their width), and do not work the widths out in the `Resize` event: the grid has laid itself out at the new width before that event is raised, so for a moment the columns are too wide and a horizontal scroll bar - faded, as the scroll bars of the theme come and go - shows up and disappears again while a window is made narrower. With `Fill` the grid does it inside its own layout and no bar shows (checked while narrowing a window in steps, with the delete-row column and a fixed column).
- **Disabled tables:** a `ListView` or a grid with `Enabled = false` is darker as a whole (rows, header, background), not only gray in its text.
- **Lists:** a click somewhere else in the window takes the selection of a `ListBox` / `TitledListBox` away
  (`DeselectOnOutsideClick`, on by default; every control that takes input is exempt: buttons, tool bars, `TrackBar`, `VolumeControl`, `ToggleSwitch`, text and combo boxes, spin boxes, check boxes, scroll bars - a click on a label, a panel or the empty form deselects). This holds for `ListView` and the grid, too. A list whose selection drives a
  detail view next to it (an editor with boxes): set `DeselectOnOutsideClick = false`, or a click into the editor
  empties the selection and closes the editor. `TitledListBox.IndexFromPoint` takes the coordinates of the
  `TitledListBox` (as its mouse events); `InnerListBox.IndexFromPoint` those of the inner list.
- **The accent:** `CreateStandard` is neutral gray (the accent moved to `CreatePrimary`). A program that calls
  `SetAccent(...)` and used `CreateStandard` for its inputs (combo boxes, number boxes, text boxes, labels, buttons) loses
  the color without a message: use `CreatePrimary` for the ones that should carry the accent.
- **Colors:** `UIColors.White` is a fixed white (invisible on a light surface); `TextPrimary`,
  `BackgroundDark/Medium/Light` and the other named colors follow the theme. A color copied into a control
  (`BackColor = UIStyles.Colors.BackgroundLight`) is a snapshot and does not follow a later theme change.
  Pass no color to `FormOptions.CreateStandard / CreateDialog / CreateSettings` (`backColor`) unless the title bar must not change with the
  theme (a color given there is fixed; `null` follows; a title bar in the elevated gray that still follows the theme: `options.TitleBarBackColorSource = () => UIStyles.Colors.BackgroundDarkElevated`); for the pages and panels of your own use `UIStyles.Colors.Follow(control, () => control.BackColor = ...)`
  or `FollowBackColor`.
- **Frame of text and number boxes:** without the focus the frame of a box with a color set (`CreatePrimary`, `colors:`) is the color of the frame with the focus at about half its strength (it was plain gray); with the focus a box without a set has a lighter gray (it was the text color, nearly white). Own colors: `BorderColor` and `FocusBorderColor` of `TextField` and `NumericUpDown`.
- **Check boxes, radio buttons, group boxes:** the text is readable on any surface; a `ForeColor` you set is used.
- **Sizes:** the title bar, the ring, the slim bar and the default button follow the screen scaling.
- **Tab key:** progress bars are no Tab stops.
- **Language:** one setting. `UIStyles.Language` and `AppLocalization.Language` follow each other; your own
  texts follow a switch when you give them as functions (`PropertyTable.AddRow(() => text, ...)`,
  `UIStyles.Localize(control, () => text)`).
- **Designer files:** the designer now writes a color or similar property only where you set it. Open and
  save a form once; the `Designer.cs` gets shorter.

## 3. What can be made simpler

- `AppForm.VersionStrip` and `VersionLabel` still exist; `FormOptions.CreateSettings` fills the version text,
  and the stand-alone strip with the update button is `VersionPanel`. In a form that is already an `AppForm`
  and has its update button (`AppUpdater.CreateUpdateAvailableButton` added to `VersionStrip.Controls`) leave it as it
  is - it works; take `VersionPanel` (`ShowUpdate(appUpdater, result)`) only for a window or page that has no strip.
- A message for a wrong entry in a text box (instead of an own `ToolTip`): `textBox.ErrorText = "..."`, null when it is right.
- A text box that must look like the cell or card it stands in: `UIStyles.TextBoxes.CreateTransparent` (no hand-made `BackColor`).
- A text box that is locked with a button: `UIStyles.TextBoxes.CreateLockable` (a text that is not right is refused in `EditAccepting`: `e.Cancel = true`, the message in `ErrorText`, the box stays open); a description of several lines: `UIStyles.TextBoxes.CreateLockableMultiline(text, placeholder, lines: 4)`; a password box:
  `CreatePassword`; `CanUnlock = false` takes the pencil away (and F2/Enter do nothing) while the box looks as usual; the placeholder is painted (`Placeholder`), no code for focus events needed.
- Two hand-made settings windows (PropertyTable plus Save and Cancel): `OptionsForm` (`CreateOptionsPrimary` gives its choices, switches and theme button the accent; `AddHeaderButton` puts an own button, a help button say, next to the theme button).
- A window that asks for a text or a password: `InputBox.Show(...)`; a window with a bar and a status text:
  `ProgressForm`.
- The version in the strip of a window made with `FormOptions.CreateStandard`: `options.VersionText = FormOptions.EntryVersionText`
  (the same text as `CreateSettings`). `UpdateCheckResult` and `UpdateOutcome` live in `ErikwnkCore.Updater` /
  `ErikwnkWFUI.Forms` - add the `using` of `ErikwnkCore.Updater`. `ShowUpdatePromptAsync(allowSkip: true)` returns
  `UpdateOutcome.Skipped` but stores nothing: the program keeps the skipped version itself.
- A picture of a window for a test, a check or a document, without showing it: `UITesting.Render(form, path)` (or `Bitmap UITesting.Render(control)`) instead of an own harness with an off-screen form.
- A button that switches between two looks (sign in / sign out, edit / save): one symbol button and `UIStyles.Buttons.SetPreset(button, UIStyles.Buttons.Presets.Check, "Save")` on a click - no pair of buttons in a host panel. A state color (ok, warning, error) on one button: `UIStyles.Buttons.SetColors(button, UIStyles.Colors.Sets.Orange)` instead of coloring it by hand (the hover colors stay).
- A window with the version and an update button: `UIStyles.Forms.CreateSettingsStandard(...)` and
  `VersionPanel`.
- A color of your own that must differ per theme (a helper that picks by brightness and re-applies on `ThemeChanged`): `UIStyles.Colors.FollowBackColor(control, dark, light)`, `FollowForeColor`, or `Follow(control, () => ...)` with `UIStyles.Colors.IsLight`.
- Colors: instead of single colors per state give a color set, `colors: UIStyles.Colors.Sets.Green` or
  `UIStyles.Colors.CreateSet(color)`, to any `CreateStandard`.
- A language choice in an own window (no hand-made combo box): `UIStyles.ComboBoxes.CreateLanguageStandard()` / `CreateLanguagePrimary()` - it sets `UIStyles.Language` and follows a change from elsewhere.
- A German / English program in five steps (found in SmartRoutine): (1) a table of your texts per language (`AppLocalization`, key to text);
  (2) `Loc.S(key)` for a text made on demand and `Loc.F(key)` (a `Func<string>`) for rows and labels; (3) `UIStyles.Localize(control, () => text)` and
  `PropertyTable.AddRow(() => text, ...)` so that nothing is rebuilt on a switch; (4) `UIStyles.ComboBoxes.CreateLanguagePrimary()` as the choice;
  (5) `UIStyles.RememberAppearance()` keeps it. Tooltips follow a switch through `UIStyles.LocalizeTooltip(control, () => text)`.
- A combo box of choices with translated texts (item classes with `ToString()`, refilling on a language change, a flag against the events): `UIStyles.ComboBoxes.CreateLocalizedStandard<T>()` with `Add(value, () => text)`, `Value` and `ValueChanged`.
- A version strip in the surface of the panels of a page (dark gray, not the darkest background): `UIStyles.VersionPanels.CreateElevated()`.
- Remember the theme, accent and language: `UIStyles.RememberAppearance()` once at the start - it loads them and saves every later change by itself (`autoSave: false` to switch that off; a program that keeps the language itself should not call it or pass `false`).
- Windows that remember their place: `FormOptions.RememberBoundsKey`.

## 4. Last item: remove the aliases from the library

When every project is changed, the `[Obsolete]` names are removed from ErikwnkWFUI together with their
tests (list in [ROUND-TWO.md](ROUND-TWO.md), "The `[Obsolete]` aliases"; the places of use are in the notes
of the maintainer). Do not remove them before the last project builds without the warning.

## Limits to know

Right-to-left layouts and the Windows text-size setting are not followed (README, "Known limitations").
