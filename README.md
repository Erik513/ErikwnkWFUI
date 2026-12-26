# ErikwnkWFUI

A dark-themed WinForms UI control library: borderless windows with a custom
title bar, styled buttons/labels/lists/tables/dialogs, and a small theming
system (accent color + light/dark base palette). Targets `net48` and
`net8.0-windows`.

## Adding it to a project

The library builds on the non-UI library `ErikwnkCore`: its repository has to
lie next to this one (`..\ErikwnkCore`), otherwise the build fails.

With the source checked out alongside your app, add a project reference to
`ErikwnkWFUI/ErikwnkWFUI.csproj`; everything it needs comes along. Without
the source, copy the whole content of
`ErikwnkWFUI/bin/<Debug|Release>/<net48|net8.0-windows>/` and add a plain
assembly reference: `ErikwnkWFUI.dll` does not run without `ErikwnkCore.dll`,
and on net48 it also needs the `System.*.dll` and `Microsoft.Bcl.*.dll` files
built next to it. IntelliSense tooltips come from `ErikwnkWFUI.xml` - keep it
next to the DLL. Both libraries are MIT licensed; keep the license notice with
copies you pass on.

## Quick start

```csharp
using ErikwnkWFUI;
using ErikwnkWFUI.Forms;

// A resizable window with ErikwnkWFUI's own title bar (UIStyles.Forms.CreateDialogStandard and CreateSettingsStandard make dialogs).
using (var form = UIStyles.Forms.CreateStandard("My App"))
{
    var button = UIStyles.Buttons.CreatePrimary("Click me");
    button.Location = new Point(20, 20);
    form.ContentPanel.Controls.Add(button);

    Application.Run(form);
}
```

Everything goes through `UIStyles` - `UIStyles.Buttons.CreateStandard(...)`,
`UIStyles.Labels.CreateStandard(...)`, `UIStyles.ToggleSwitches.CreateStandard(...)`,
and so on. Start there and let IntelliSense guide you through what's
available; each nested class (`Buttons`, `Labels`, `Panels`, ...) has a
one-line summary of what it's for.

## Project layout

- **`UIStyles`** (root namespace) - the one class you're meant to call
  directly. Everything below is effectively an implementation detail behind
  it.
- **`Controls/`** - the actual custom controls (`ListBox`,
  `ListView`, `ToggleSwitch`, `RadioButton`, `GroupBox`, `MultiPanel`, `TitleBarControl`, ...), for when you
  need to reach past what a factory method gives you (e.g. subscribing to
  an event, or a property `UIStyles` doesn't proxy). In sub folders by kind:
  `Inputs`, `Labels`, `Lists`, `Panels`, `Progress`, `PropertyTable`, `Tables`,
  `Tabs`, `Support`.
- **`Forms/`** - `AppForm` and `FormOptions` (the base every ErikwnkWFUI window
  builds on, made by `UIStyles.Forms`), plus ready-made dialogs and popups (`MessageBoxForm`, `ToastForm`,
  `InfoPopupForm`, `UpdateAvailableForm`, `OptionsForm`).
- **`Factories/`** - internal. `UIStyles` is the only supported public
  entry point to these; if you're referencing anything under
  `ErikwnkWFUI.Factories` directly, use the equivalent `UIStyles.*` instead.
- **`Styles/`** - the color and font tables `UIStyles` reads from
  (`UIColors`, `UIFonts`, `UIThemes`, `UIAccentColors`).
- **`Localization/`** - the texts the library shows itself in German and
  English (`UIStrings`) and `AppCurrency`.
- **`Helpers/`** - low-level plumbing (borderless resize hit-testing,
  window dragging, rounded shapes, scroll bars in the style of the theme, DPI
  scaling) used internally by the controls above; not something you'd normally
  use directly.

## Color sets

Every `CreateStandard` takes an optional `colors` parameter - a color set
(`UIStyles.Colors.Sets.Green`, `UIStyles.Colors.CreateSet(color)`, or simply a
`Color`) that colors the control in all its states; hover, pressed, disabled and
the text on each are worked out for you. Without it the control is the neutral
gray, and `CreatePrimary` is the same control in the current accent.

```csharp
var green = UIStyles.ComboBoxes.CreateStandard(colors: UIStyles.Colors.Sets.Green);
var accent = UIStyles.ComboBoxes.CreatePrimary();
```

## Labels

`UIStyles.Labels` has `CreateStandard` (body text), `CreatePrimary` (the same in the
accent color), `CreateTitle` (bold, larger, centered) and `CreateMuted` (quiet text);
`CreateStandard`, `CreateTitle` and `CreateMuted` also take a color set. A text that is
too long can move instead of ending in an ellipsis, back and forth or endlessly, by
handing a `LabelScroll` to the factory:

```csharp
var back = UIStyles.Labels.CreateStandard(text, scroll: LabelScroll.BackAndForth());
var ticker = UIStyles.Labels.CreateStandard(text,
    scroll: LabelScroll.Endless(LabelScrollDirection.Left, LabelScrollSeparator.Dot));

// a banner: several texts, the same room after each, the separator in the middle of it
var banner = UIStyles.Labels.CreatePrimary("", scroll: LabelScroll.Endless(new[] { "News", "Sale", "Closed on Monday" }));
```

`CreateLink("Web page", "https://...")` is a link (or `CreateLink(text, () => ...)` for an action of your own): accent color, underlined under
the mouse, reached with Tab and followed with Enter. A text that ends in an ellipsis shows the whole of it in a tooltip.

`CreateStatus()` is a colored dot with a text for the state of something. The program says which states there are, then only sets the state
(also from a background thread); a state without a color has a gray dot:

```csharp
var status = UIStyles.Labels.CreateStatus("Not connected");
status.Add(Link.Online, "Connected", UIStyles.Colors.Sets.Green);
status.Add(Link.Lost, "Connection lost", Color.OrangeRed);
status.State = Link.Online;
```

The text moves smoothly on the beat of the display, back and forth stands still when the text fits (endless keeps going, a short text
keeps the room of the label), and not at
all where Windows has the animations switched off.

## List boxes

`UIStyles.ListBoxes` and `UIStyles.TitledListBoxes` make lists with icons, numbers and reordering by dragging. Beyond that:

```csharp
list.EmptyText = "No entries";                 // while there are no items
list.ShowCheckBoxes = true;                    // click the box, or Space
var chosen = list.CheckedItems;                // also: IsChecked, SetChecked, SetAllChecked, ItemCheckedChanged
list.ItemPopup = item => new[] { new InfoPopupSection("Details", item.ToString()) };   // about the item under the mouse (ItemPopupColors, ItemPopupShowAlways)
titled.ShowItemCount = true;                   // TitledListBox: "Files (12)"
titled.AddHeaderButton(UIStyles.Symbols.Add, "Add", AddFile);   // a small button in the title bar
```

A check mark belongs to its item, not to its place: it stays when the list is reordered, sorted or filled again with the same objects.
A screen reader is not told about the check marks.

## Files out of lists

```csharp
UIStyles.FileDrag.Enable(listView, item => (string)item.Tag, item => item.Text);   // also for a ListBox or a DataGridView
```

The user drags an entry, or the selection with it, into the Explorer or another program. The second function says which file belongs to
an entry, the third, optional, under which name it arrives: for that a copy is made in the temporary folder when the drag starts (a very
large file makes it wait a moment) and removed when the program ends.

## Number fields

`UIStyles.NumericUpDowns.CreateOptional("any", 0, 100)` is a field that may stay without a number: it starts empty with the hint, and
`box.NullableValue` is null until a number is there (`NullableValueChanged` tells). Every number field steps ten times as far while Shift is held.

`UIStyles.NumericUpDowns.CreateStepper(min, max, increment, value)` is the compact form for a small value that is stepped more often than typed: "-" at the left, the number, "+" at the right. Everything else (limits, `Suffix`, the wheel, a held button) works as in the usual field.

## Combo boxes

`UIStyles.ComboBoxes.CreateStandard()` is a drop-down list, `CreateStandard(ComboBoxStyle.DropDown)` also takes free text.

```csharp
box.Placeholder = "Please choose ...";   // pale, while nothing is chosen - also in a drop-down list
box.SearchAsYouType = true;              // typing shows the entries that contain the text anywhere
box.AllowRemoveItems = true;             // a right click on an entry of the open list offers "Remove"
box.ItemRemoved += (s, e) => Save(box.Items);
```

With `SearchAsYouType` a drop-down list gets a text field to type in but still takes only its entries: anything else goes back to the last choice when
the box is left. `ItemRemoving` can keep an entry (`e.Cancel = true`). Also: `AutoDropDownWidth`, `ShowClippedTooltip`, `WheelChangesSelection`,
`DropDownDirection`.

## Text boxes

`UIStyles.TextBoxes` makes the standard `TextBox`, with a quiet frame of the library: `CreateStandard` (the frame has the text color while the box has the
focus), `CreatePrimary` (the accent), `CreateStandard(colors: ...)` (a color set or a single color) and `CreateBorderless` (no frame; `colors:` colors its text). The fill and the
text follow the theme; a box that is `ReadOnly` has a slightly dimmed fill (less than a disabled one). A placeholder is passed to the factory
(`CreateStandard("", "Search")`); it is painted over the box and never is its `Text`, so a `PasswordChar` does not mask it and no `TextChanged`
comes for it (the `PlaceholderText` of .NET 5 and later is the same placeholder). A text that is wider than the box is the tooltip of the box
(`ToolTipWhenCut` of the `TextField`, on by default).

- `CreateSearch(placeholder)` is the box of a search (`SearchTextBox`): a magnifier and an x. `SearchRequested` comes once the user stops
  typing for a moment (`SearchDelay`), at once with Enter or the magnifier; Escape empties the box.
- `ShowClearButton = true` gives any box of the library the x that empties it, `SelectAllOnClick = true` marks the whole text with a click
  (for a read-only field that is there to be copied from).

The frames of text boxes, combo boxes and number fields follow `UIStyles.Corners` (and `SetCorners` for a single one), like the buttons.

Two boxes have a button inside the frame, at the right end:

- `CreateLockable` is locked (read-only) until the pencil is used - it unlocks the box, gives it the focus and selects the text; the check mark or the
  Enter key accepts the text and locks it again, Escape gives the old text back, F2 or Enter on the locked box start the editing. It makes a
  `LockableTextBox` with `IsLocked`, `LockedChanged`, `EditAccepted`, `EditCancelled` and `BeginEdit()`, `AcceptEdit()`, `CancelEdit()`.
- `CreatePassword` hides what is typed; the eye shows the password with a click (or Alt+F8) and hides it again with the next one.

```csharp
var name = UIStyles.TextBoxes.CreateLockable("My playlist");
name.EditAccepted += (s, e) => Save(name.Text);

var password = UIStyles.TextBoxes.CreatePassword(placeholder: "Password", colors: UIStyles.Colors.Sets.Green);
```

## Check boxes, radio buttons and group boxes

`UIStyles.CheckBoxes` and `UIStyles.RadioButtons` make a box that the library draws itself (a box with a check mark, a round one with a dot),
with the look of a button for hovered, pressed, keyboard focus and disabled: `CreateStandard` is gray when it is checked, `CreatePrimary` follows the
accent, `colors:` takes a color set or a single color, and `CreateStandardCompact` / `CreatePrimaryCompact` make just the box (25 x 25 at 96 dpi, for table
cells). Both boxes are as large as each other, so they line up in one column. A check box also has a third state (`ThreeState`, `CheckState.Indeterminate`).
They keep what is not looks from the standard controls: `Checked`, `AutoCheck`, the events, the keyboard and the mnemonic.

- "Select all": `new CheckGroup(all, bold, italic, underline)` puts one box above several others. It is checked when all of them are and shows the
  dash when only some are; a click on it checks all, or unchecks all. `CheckedBoxes` and `SelectionChanged` tell the choice.
- The corners of the box follow `UIStyles.Corners` and `SetCorners` (square by default; `Slight` is the gently rounded look).
- `CheckAlign` puts the box on the right edge with one of the right-hand values (`MiddleRight` ...), the label staying on the left; the box is always
  centered vertically. The other properties that only change how the standard control draws (`TextAlign`, `Appearance`, `Image`, `FlatStyle` ...) are ignored.
- `ForeColor` colors the label when you set it (it is then the color as you chose it, dimmed when the box is disabled; `Color.Empty` gives the color of the library back). Without one the label has the color of the theme, moved lighter or darker where the page behind it would leave it unread. The box and its mark keep the colors of the set (`colors:`).
- `AutoSize = true` works: the size follows `Text` and `Font`. The factories leave it off and size the control once for the text they are given.
- A whole group at once: `UIStyles.RadioButtons.CreateGroupStandard(new[] { "Small", "Large" })` (or `CreateGroupPrimary`, side by side with
  `orientation: Orientation.Horizontal`) gives a panel with the buttons; read `SelectedIndex`, react to `SelectionChanged`. For an enum,
  `CreateGroupStandard<Quality>(value => Text(value))` has `SelectedValue` instead of an index, and its texts follow the language.
- Radio buttons with the same parent are one group, as in WinForms: put every group in a panel or a group box of its own. A `RadioGroup` makes one
  choice of buttons in different parents (for example in the cells of a table): add the buttons, read `SelectedButton` / `SelectedIndex` (-1 clears it) and
  listen to `SelectionChanged`. It is not a control and draws nothing.

```csharp
var small = UIStyles.RadioButtons.CreateStandard("Small");
var large = UIStyles.RadioButtons.CreateStandard("Large", isChecked: true);
var size = new RadioGroup(small, large);
size.SelectionChanged += (s, e) => Apply(size.SelectedButton.Text);
```

`UIStyles.GroupBoxes` is a thin frame (rounded as `UIStyles.Corners` says) with the title in a gap of its upper edge: `CreateStandard` has the quiet line of the theme (or the color of a
set: `CreateStandard("Options", colors)`), `CreatePrimary` a frame in the accent. `BorderColor` and `TitleColor` set the colors by hand (`Color.Empty` gives the
theme's back). The surface is the one of the parent, and the children are added and laid out as in a standard group box.

## Tabs

`UIStyles.TabControls` makes the tab control: `CreateStandard` / `CreatePrimary` let the user add, rename, move and close tabs,
`CreateReadOnly...` only switch between them. A double-click renames a tab, dragging moves it (`AllowUserToReorderTabs`, the event
`TabMoved`, `MoveTab` to restore a saved order) and a middle click closes it (`CloseTabOnMiddleClick`; `TabClosing` can refuse).
`SortTabs()` orders them by name ("Tab 2" before "Tab 10") or by a comparison of yours; `AllowUserToSortTabs` puts that into the
right-click menu (`TabsSorted` to save the new order).

## Tables

`UIStyles.DataGridViews` and `UIStyles.ListViews` make the grid and the list. Two things they add to the standard ones:

```csharp
grid.EmptyText = "No entries";           // in the middle of a grid without rows
grid.RememberColumnsKey = "orders";      // widths, order and sorting come back at the next start (also list.RememberColumnsKey)
```

A column as wide as its content, and a symbol in every row that does something for it (`grid` is the
`ErikwnkWFUI.Controls.ReadOnlyDataGridView` or `DataGridView` the factory made):

```csharp
grid.FitColumn(timeColumn, "00:00:00", "Running");   // header and the longest text; no texts: the cells
grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open folder", row => Open(row.DataBoundItem),
    isEnabled: row => HasFolder(row.DataBoundItem));
```

Set the key before the table is shown, one per table. The columns are saved when the window closes, to
`%AppData%\ErikwnkWFUI\<program>\`. Rows that arrive later (loaded in the background) are sorted by calling `RestoreColumns()` after filling.

## Property table

`UIStyles.PropertyTables` makes a table of "label: editor" rows, grouped into sections - the usual shape of a settings page: `CreateStandard`
(no line at the section headers), `CreatePrimary` (a line in the accent color at the left edge of each header) and `CreateStandard(colors: ...)`
(a color set or a single color). `AddSection(title)` adds a header; `AddRow(label, editors...)` adds a row whose editors share the width, or
`AddRow(label, PropertyColumn.Absolute(a, 120), PropertyColumn.Percent(b, 30f), PropertyColumn.Auto(c))` for widths of your own (the old name
`UIColumn` still works, but is obsolete). The editors are placed by their kind: a button, check box, toggle switch, spinner or volume control keeps
its size at the left, a number box is as wide as it is, and the others (text box, combo box, track bar, panel ...) fill the cell.

- A row is 42 px high, or as high as its highest editor needs (`AddRow(label, rowHeight, ...)` gives a minimum). Row heights, the label column and
  the room around the editors are given for 96 dpi and scaled to the screen.
- `LabelWidth` sets the width of the label column (130 by default). A longer label wraps onto a second line; what still does not fit is the tooltip
  of the label.
- `AddRow` and `AddSection` return a `PropertyRow`: `Visible = false` hides the row (the rows below move up), `Enabled = false` locks it - for an
  option that depends on another one.
- `ClearRows()` removes all rows. The editors are only detached, not disposed, so they keep their state and can be added again - this is how a table
  is rebuilt after a language switch.
- `CollapsibleSections = true` lets the user fold a section away with a click on its header (or Space, Enter and the arrow keys); the program sets
  `Collapsed` on the handle of the section and hears `CollapsedChanged`, to remember it.
- The texts of the left column can be selected and copied (Ctrl+C or the right-click menu); `SelectableLabels = false` switches that off.
- `Description` on the handle of a row writes a quiet line under its editors that says what the setting does (`DescriptionSource` follows the language).

```csharp
var table = UIStyles.PropertyTables.CreatePrimary();
table.LabelWidth = 160;
table.AddSection("General");
table.AddRow("Name", UIStyles.TextBoxes.CreateStandard("My playlist")).Description = "Shown in the title bar.";
var advanced = UIStyles.ToggleSwitches.CreateStandard(isChecked: false);
table.AddRow("Advanced", advanced);
PropertyRow details = table.AddRow("Details", UIStyles.TextBoxes.CreateStandard());
details.Visible = false;
advanced.CheckedChanged += (s, e) => details.Visible = advanced.Checked;
```

## Windows

`AppForm` is the window of the library: its own title bar instead of the native one, no frame, resizable by its edges, a drop shadow, and the
work area of the screen when it is maximized. `UIStyles.Forms` makes one: `CreateStandard` (resizable, with minimize, maximize and close),
`CreateDialogStandard` (a fixed size, only the close button, Escape closes it) and `CreateSettingsStandard` (a dialog with the version of the
program in a strip at the bottom); each also as `...Primary` (the title bar in a very dark shade of the accent) and, for the Standard ones, with
`colors:` (the title bar in a color set). Put the content into `ContentPanel`; a window of your own derives from `AppForm` and hands
`FormOptions` to the constructor.

- A window opens in the middle of the screen, or over its owner (`Show(owner)`, `ShowDialog(owner)`); a resizable one has a least size
  (`FormOptions.MinimumSize`, 260 x 140 at 96 dpi). `StartPosition` can be changed.
- The thin edge around the window is black (`BorderColor` changes it), the version strip is a darker gray than the content. `TitleBarBackColor`
  colors the bar alone; `TitleTextAlign`, `ShowMinimizeButton`, `ShowMaximizeButton` and `ShowCloseButton` shape the bar. The title keeps clear of the
  buttons when the window gets narrow. `FormTitle` sets the title of the window and of the bar at once.
- Right-click the title bar, or press Alt+Space, for the system menu (`ShowSystemMenu` shows it from code).
- `RememberBoundsKey` makes a window come back where it was (position, size, maximized), as long as that is still on a screen; a fixed-size window
  remembers only its position. `CloseEnabled = false` greys out the close button and keeps the user from closing the window (Alt+F4, the taskbar,
  Escape) while the program can still close it - for an update that is being installed.
- `Borderless = false` keeps the native frame of Windows (and has no title bar of the library, no edge, no shadow).

```csharp
using var form = UIStyles.Forms.CreateSettingsStandard("Settings");
form.ContentPanel.Controls.Add(UIStyles.Labels.CreateStandard("Hello"));
form.RememberBoundsKey = "Settings";
form.Show(owner);
```

`OptionsForm` is a settings window around a property table: it starts with ready-made options (a sun/moon button in the top right corner for the
theme, accent color, language, always on top; start with Windows and a reset button on request), applies them as they are chosen, takes them back
when the window is closed without Save, and tells the user by a toast that the settings were saved. Dispose it (`using`) after `ShowDialog`: it
listens to the theme and the language while it exists, and a modal window is not disposed by closing it.

```csharp
using var options = UIStyles.Forms.CreateOptionsStandard();
options.PropertyTable.AddRow("Notifications", UIStyles.ToggleSwitches.CreateStandard());
options.FitToContent();
options.ShowDialog(this);
```

Every window and dialog of the library can be given one of three sizes - `FormSize.Small`, `Medium`, `Large` - or an own `Size`, with the same
`size:` parameter (`UIStyles.Forms.Create...`, `InputBox.Show`, `MessageBox.Show`, `OptionsForm`). What a size means depends on the kind of window:
a normal window is larger than a dialog, and an input box or progress dialog gets its width from the size while its height follows the content
(an own size is then the width and the least height). The sizes are for 96 dpi and scaled to the screen (the message box takes pixels as they are).
Without a `size:` a window keeps the size it has by itself.

```csharp
var window = UIStyles.Forms.CreateStandard("Main", size: FormSize.Large);          // 1200 x 800 at 96 dpi
var dialog = UIStyles.Forms.CreateDialogStandard("Notice", size: new Size(500, 300));
string name = InputBox.Show("Name?", size: FormSize.Small);
MessageBox.Show("Done.", size: FormSize.Small);                                    // was MessageBoxSize.Small (now obsolete)
```

The old names `StyledForm`, `StyledFormOptions`, `StyledFormType` and `StyledOptionsForm` still work but are obsolete: they are `AppForm`, `FormOptions`
(its presets `CreateStandard`, `CreateDialog` and `CreateSettings` are the same) and `OptionsForm`; the type is not needed any more.

## Message box

`MessageBox.Show` is the themed box of Windows: it returns the button that was clicked, or the safe one (No, Cancel, Abort or OK, as the set
has it) when the window is closed without a button. The box that stands behind it is made by `UIStyles.Forms.CreateMessageStandard` /
`CreateMessagePrimary` (`colors:` for the title bar, `size:`), so a program can also set things on it before `ShowDialog`.

```csharp
MessageBox.Show("Done.");
MessageBox.Show("Delete it?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

// Retry/Cancel and Abort/Retry/Ignore too; own texts replace the symbols; a null entry keeps the usual one.
MessageBox.Show("Save the changes?", buttons: MessageBoxButtons.YesNoCancel, buttonTexts: new[] { "Save", "Discard", null });

// The text of an exception under a "Details" button, and the sound of the icon.
MessageBox.Show("Could not save.", icon: MessageBoxIcon.Error, details: exception.ToString(), playSound: true);

// A check box ("Do not ask again"): isChecked is what it starts with and what the user left it at.
bool dontAsk = false;
MessageBox.ShowWithCheckBox("Delete it?", "Do not ask again", ref dontAsk, buttons: MessageBoxButtons.YesNo);

// A help button: set on the form, the dialog stays open while HelpClicked is raised.
var box = UIStyles.Forms.CreateMessageStandard("Needs a key.", icon: MessageBoxIcon.Info);
box.ShowHelpButton = true;
box.HelpClicked += (s, e) => OpenHelp();
box.ShowDialog(this);
```

The safe button has the focus first and answers Enter from anywhere in the window (`defaultButton:` names another one: `Button1`, `Button2`,
`Button3`); Escape closes the box with the safe result - also a box with only OK. A long message makes the window higher (up to the screen) and then
scrolls; the window gets wider when help, details and the buttons do not fit side by side. Ctrl+C copies the text of the box in the form the box of
Windows uses. A `&` in an own button text makes the next letter its access key (`&&` is a letter). The texts follow a change of the language while
the box is open; a title or button text that was given stays as it is.
## Dialogs in one call, text dialog, About

```csharp
if (UIStyles.Dialogs.Confirm("Delete it?", owner: this))        // Yes / No; Enter answers No
    UIStyles.Dialogs.Notify("Deleted", this);                   // a toast over the window, a box when none is visible
UIStyles.Dialogs.Error("Could not save.", details: ex.ToString());   // also Info, Warning, AskYesNoCancel, Input

UIStyles.Dialogs.Service = new RecordingDialogService { ConfirmAnswer = true };   // in a test: no window opens, Shown lists them

MessageBox.ShowText(helpText, "How to get a client id", this);  // a longer text: left-aligned, the window fitted to it
MessageBox.ShowText(helpText, "Help", this, actionText: "Open web page", action: OpenPage);  // a button that leaves it open
options.About = new AboutInfo { License = "MIT License", Link = "https://github.com/..." };   // a click on the version of the window
versionPanel.About = options.About;                             // the same on a VersionPanel
```

A `ProgressForm` also shows its progress on the program's button in the taskbar (`TaskbarProgress = false` switches it off). The release notes of
the update window are shown formatted (headings, lists, bold, code, links).

A window can ask for a second click instead of a box: the first click leaves the close button red with a note, the second one closes.

```csharp
window.CloseConfirmation = CloseConfirmation.ClickTwice;   // with BusyReason set, the note says the reason
```

A group box can carry a check box in its title that locks its contents or frees them:

```csharp
group.ShowCheckBox = true;
group.Checked = false;                       // the contents are greyed out
group.CheckedChanged += (s, e) => Save();    // click, Space or the title's access key
```

The info popup can stand in for the tooltips:

```csharp
UIStyles.InfoPopups.ReplaceToolTips = true;   // every tooltip the library shows (set at the start of the program)
UIStyles.InfoPopups.TakeOver(myToolTip);      // a ToolTip the program made itself
```

## Panels

A block of controls in the middle of a page, one under the other or side by side:

```csharp
page.Controls.Add(UIStyles.Panels.CreateCentered(title, startButton));
page.Controls.Add(UIStyles.Panels.CreateCenteredRow(backButton, nextButton));
```

Two areas with a divider the user can drag, kept over restarts when it has a name:

```csharp
var view = UIStyles.SplitContainers.CreateStandard(rememberKey: "main.split");
view.FixedPanel = FixedPanel.Panel1;   // the list keeps its width when the window grows
view.Panel1.Controls.Add(list);
view.Panel2.Controls.Add(details);
```

`UIStyles.Panels` are the surfaces a layout is built from: `CreateStandard` (the usual
background), `CreatePrimary` (a very dark shade of the accent), `CreateStandard(colors)`,
`CreateDark`, `CreateMedium`, `CreateElevated`, `CreateTransparent`, and cards
(`CreateCardStandard`, `CreateCardPrimary`) with a thin line; their corners are those of `UIStyles.Corners`.
`UIStyles.TableLayoutPanels` and `UIStyles.FlowLayoutPanels` have the same surfaces for
tables and rows of controls (a flow panel with a background is as big as its content).

A panel has no frame by default; `BorderStyle = FixedSingle` (a thin frame, `BorderColor` for another
color) is the same on the panel, the table and the flow panel. A table can also have lines
around and between its cells (`CellBorderStyle`), of which only the ones between the cells
or only the ones around the table can be shown (`CellBorderLines`) and which can be
colored (`CellBorderColor`, `InnerCellBorderColor`, `OuterCellBorderColor`). The panels
are the standard controls in every other way; the scroll bars take the style of the
theme. A card does not scroll itself - put a panel with `AutoScroll` in it.

```csharp
var surface = UIStyles.Panels.CreateElevated();
var card = UIStyles.Panels.CreateCardStandard();
var table = (ErikwnkWFUI.Controls.TableLayoutPanel)UIStyles.TableLayoutPanels.CreateStandard(3, 2);   // the factories hand back the standard type; the cast reaches CellBorderLines
table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
table.CellBorderLines = CellBorderLines.InnerOnly;
table.SetColumns(TableSize.Percent(100), TableSize.Pixels(200), TableSize.Auto);   // on any TableLayoutPanel; SetRows alike
table.SetRows(TableSize.Auto, TableSize.Percent(100));
table.Add(new Button(), 0, 1, columnSpan: 3);                                      // control, column, row
UIStyles.FlowLayoutPanels.CreateDark().SetSpacing(8);                              // the same room between its controls
```

`UIStyles.MultiPanels` has several pages of which one is shown at a time, like a book
(flat or as a card): a header with the page count (`ShowPageCount`), the title of the
page and two arrows, and `AddPage(title)` gives each page for its controls.
`UIStyles.VersionPanels` is a narrow strip with the version of the program and, while an
update is known, a small update button (`ShowUpdate` or `CheckForUpdateAsync`).

```csharp
var book = UIStyles.MultiPanels.CreateCardStandard();
book.ShowPageCount = true;
var first = book.AddPage("Profile");
first.Controls.Add(UIStyles.Labels.CreateStandard("Name"));
book.AddPage("Settings");

var version = UIStyles.VersionPanels.CreateStandard();
await version.CheckForUpdateAsync(appUpdater, TimeSpan.FromSeconds(5));
```

## Context menus

`UIStyles.ContextMenuStrips.CreateStandard()` / `CreatePrimary()` make a `ContextMenuStrip` in the theme; everything of the standard one works as before.
An entry with a symbol and an action is one line, the symbol in the color of the entry's text:

```csharp
var menu = UIStyles.ContextMenuStrips.CreateStandard();
menu.Add("Edit", UIStyles.Symbols.Edit, Edit);
menu.Add("Delete", UIStyles.Symbols.Delete, Delete);
list.ContextMenuStrip = menu;
```

## Popups

- **`UIStyles.Toasts`** (`ToastForm.ShowToast(message, window)`) - a small message
  that closes itself, in the neutral gray or a color set (`ShowStandard`,
  `ShowPrimary`). It belongs to its window (moves with it, never takes the focus)
  and is shown only while that window is in front; a toast that cannot be shown
  waits and appears when the window is active again (at most three, for one
  minute). Optional: a title and own text colors (`InfoPopupSection`), a symbol
  (`ToastIcon`: check mark, info, warning, error, or any `UIStyles.Symbols`
  symbol), a place in the window (`ToastPosition`, below the middle by default),
  transparency, duration and delay. A click closes it, and it stays while the mouse
  is on it. A button (`ToastButton`, "Undo" say) runs an action of the program.
  While something is loaded, `UIStyles.Toasts.ShowLoading(window, text, title)` shows a toast with a turning ring
  (the ring alone, a low line or a large one); what it returns, a `LoadingToast`, closes it (`Done`, `Failed`, `using`).
  `UIStyles.Toasts.CreateStandard` keeps all these settings as
  properties for repeated use.
- **`UIStyles.InfoPopups`** - a popup with blocks of a header and a text, as a
  replacement for the standard tooltip (it also shows when Tab brings the focus to the control). `popup.AttachTo(control, "Text")` makes it
  the tooltip of a control (one popup can serve many); or set the content with
  `SetContent` and show it where you want (`ShowNextTo`, `ShowAtMouse`,
  `ShowCenteredAbove`). Transparency, how long it stays and the delay before it
  shows are set with `PopupTransparency`, `PopupDuration` and `PopupDelay`.

## Progress bars and spinners

`UIStyles.ProgressBars` (a bar with a border) and `UIStyles.SlimProgressBars` (a thin strip for tight places, such
as a status line) have `CreateStandard` (gray, or the color of a color set), `CreatePrimary` (the accent),
`CreateGreen` and `CreateStatus` (the fill goes from red over yellow to green with the value). Both offer what the
standard `ProgressBar` does (`Minimum`, `Maximum`, `Value`, `Step`, `PerformStep`, the styles Blocks and Marquee for an
action of unknown duration) and more: a `Text` (a message about the state) and `ShowPercentage`, both off by default
(the text stands on the left, the percentage on the right; `TextAlign`, `PercentageAlign` and, on the slim bar, `TextPosition`
move them). A text that is too long ends in an ellipsis or moves with `TextScroll` (as in a label); a tooltip shows it whole.

```csharp
var bar = UIStyles.ProgressBars.CreatePrimary();   // the factory hands back the library type, with Text and ShowPercentage
bar.Text = "Uploading";
bar.ShowPercentage = true;
bar.Value = 42;

var strip = UIStyles.SlimProgressBars.CreateStatus();   // under a text, as thin as it is
```

Both bars and the ring can glide to a greater value (`Animated`, off by default) and can say that something is wrong or
waits: `State = ProgressFillState.Error` fills red, `ProgressFillState.Paused` yellow, `ProgressFillState.Normal` gives the own color back.

```csharp
bar.Animated = true;
bar.State = ProgressFillState.Paused;
```

`UIStyles.Spinners` are loading circles: `CreateStandard(size, thickness, colors)`, `CreatePrimary`, `CreateGreen` and
`CreateStatus`, and the `CreateProgress*` versions (40 px by default) that also write the `Value` in the centre.
The size and the stroke width are the first two parameters of every method. The arc turns while the load is unknown;
with `IsIndeterminate = false` it fills up to the `Value` instead. `Text` (at the `TextPosition`), `Speed`, `IsSpinning`
and `HideWhenStopped` do what their names say.

```csharp
var wait = UIStyles.Spinners.CreatePrimary(40, 5);
wait.Text = "Loading data...";
wait.Width = 200;

var load = UIStyles.Spinners.CreateProgressStatus();
load.Value = 73;
```

While something is loading, a ring can lie over a control, a page or the whole window; the control is seen dimmed behind it and cannot be
used until the block ends (a window keeps its title bar). `ShowOverlay` returns a `LoadingOverlay`, whose `Text` can be changed:

```csharp
using (var overlay = UIStyles.Spinners.ShowOverlay(list, "Loading..."))
{
    await LoadAsync();
    overlay.Text = "Sorting...";
}
```

`UIStyles.VolumeControls` is a ready-made volume control for audio: a mute button (a loudspeaker, crossed out while muted) with a
`TrackBar` beside it, as on video sites. A click on the button (or the key M on the slider) mutes and brings the volume back the next
time, the slider moved to 0 mutes and moved away from 0 turns the sound on again, and the slider shows the percentage in a popup (or,
with `showPercentage: true`, as a number beside it). The mouse wheel over the button turns the volume like the wheel over the slider. Read
`EffectiveVolume` (0 while muted) for what the audio output gets and react to `VolumeChanged`.

A player is coupled with one line: it implements `IAudioVolume` of ErikwnkCore (or is derived from the ready-made `AudioVolumeState`, which limits
the volume, raises the event only on a change and has `EffectiveVolume`), and `volume.Target = player;` (or `target: player` in the factory call) does the rest - the control sets the player
and follows it when it changes by itself.

```csharp
var volume = UIStyles.VolumeControls.CreatePrimary(0.6);
volume.VolumeChanged += (s, e) => player.Volume = (float)volume.EffectiveVolume;
```

People do not hear loudness linearly (a plain linear gain at 50 % already sounds almost as loud as at 100 %), so an audio output usually gets a
curve of the slider: `AudioVolumeState.ToGain(volume)` (or `state.Gain()`) squares it, `ToGain(volume, 3)` makes a cube.

`UIStyles.TrackBars` is the slider alone (any range, fixed steps with `Step`, keys, wheel, a popup with the value).

`UIStyles.ToggleSwitches` is an on/off switch, an alternative to a check box: `CreateStandard` is gray while it is on, `CreatePrimary` follows
the accent, and `colors:` takes a color set or a single color (`Color.Red` for a switch that is always a danger); `size:` makes it smaller or
larger (45 x 25 at 96 dpi by default, scaled to the screen). A click toggles it and the knob glides; the space bar does too (Tab to it), and a
screen reader is told a check button with its state - set `AccessibleName`, as there is no text on the switch (put a label beside it).
`CheckedChanged` is raised for every change, also when code sets `Checked`.

```csharp
var dark = UIStyles.ToggleSwitches.CreatePrimary(isChecked: false, "Dark mode on", "Dark mode off");
dark.AccessibleName = "Dark mode";
dark.CheckedChanged += (s, e) => UIStyles.Colors.ApplyTheme(dark.Checked ? UIThemes.Dark : UIThemes.Light);
```

Everything that moves runs on one beat of the display (as the moving text of a label) and stands still where
Windows has the animations switched off or while the control is disabled; it starts again when they are switched on.

## Busy buttons, menu buttons, corners

```csharp
save.Click += async (s, e) => await save.RunBusy(SaveAsync);   // a spinner turns, the button cannot be clicked until it is done

export.AttachMenu(menu);                                       // a small arrow; a click (F4, Alt+Down) opens the menu below

UIStyles.Corners = UICorners.Slight;                           // all of the library, or one control:
save.SetCorners(UICorners.Round);
```

Several symbols side by side on one button: `UIStyles.Buttons.CreateSymbols(new[] { Symbols.Copy, Symbols.Delete }, "Copy and delete")`.

`IsBusy()` says whether work is running; a second `RunBusy` meanwhile does nothing. A failure of the work reaches the caller, and the button is usable again.

## Symbol buttons

Where WinForms wants a picture (a menu item, an image list, own drawing), `UIStyles.Symbols.ToImage(symbol, size, color)` gives a symbol
as a bitmap: one color on transparent, without a color the text color of the theme at that moment. Dispose it when you are done with it.

A button that shows a symbol instead of a caption always comes from
`UIStyles.Buttons.CreateSymbol`, in one of two ways.

**With a ready-made preset** - the preset already says which symbol the button
carries and in which colors; you add the tooltip and, optionally, the size:

```csharp
var add = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add, "Add");
var del = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Delete, "Delete", new Size(48, 48));
```

`UIStyles.Buttons.Presets` has a preset for every symbol of `UIStyles.Symbols`, named
like the symbol (Add, Delete, Save, Play, Warning, Lock ...); a few carry the name of
what they are for instead (Login, OpenFile, Browse). Your own are made
once with `new UIButtonPreset(symbol, colors)` and used everywhere.

**With a symbol and colors of your choice** - any symbol from `UIStyles.Symbols`
(or one of your own), in the neutral look or in the colors of a color set:

```csharp
var browse = UIStyles.Buttons.CreateSymbol(
    UIStyles.Symbols.Folder, "Choose folder", new Size(50, 30), UIStyles.Colors.Sets.Yellow);
var back = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Back, "Back");
var heart = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Like", colors: Color.Orange);
```

A preset is nothing but a symbol plus a color set, so both ways give the same
button. The symbol is drawn exactly in the middle and grows with the height of
the button; hover, pressed and disabled looks come from the color set and are the
same in Dark and Light. To draw a symbol yourself (in a label, a menu), use
`UIStyles.Fonts.Icon` - or the font `UIStyles.Symbols.GetFontName(symbol)` names
for the few symbols that come from the Windows icon font - through a control that
draws with `TextRenderer`. The Showcase's Symbols tab shows every symbol.

**A button that switches the theme** - one call does all of it: the button shows the
sun or the moon (the theme a click leads to), switches the theme itself when it is
clicked, and follows every other change of the theme and of the language (its tooltip
and its name for the screen reader say what a click does). It takes no focus, like
a button of a tool bar:

```csharp
var toggle = UIStyles.Buttons.CreateThemeToggleStandard();                 // neutral
var accent = UIStyles.Buttons.CreateThemeTogglePrimary(new Size(40, 32));  // in the accent
var yellow = UIStyles.Buttons.CreateThemeToggleStandard(colors: UIStyles.Colors.Sets.Yellow);

// To keep the choice, add a handler: it runs after the theme has been switched.
toggle.Click += (s, e) => UIAppearance.Capture().Save(appearancePath);
```

## Updates

```csharp
var updater = new AppUpdater("owner", "repository");   // releases of a GitHub repository
updater.PromptOncePerVersion = true;                   // ask about a version only once
await updater.CheckOnStartupAsync(window);             // silent check, update button in the window, the question
```

`AskOnStartup = false` shows the button only; `LastResult` keeps what was found, for a button elsewhere
(`window.AddUpdateButton(updater, updater.LastResult)`); a `VersionPanel` has `CheckOnStartupAsync(updater)`.
`BeforeUpdate` can hold an update back. The question shows the notes of the release, their Markdown (headings, lists, bold) formatted.

## Small helpers

| What | How |
|---|---|
| Rounded corners | `UIStyles.Corners = UICorners.Round` for the whole program, `control.SetCorners(...)` / `FormOptions.Corners` for one (windows on Windows 11; controls as they learn it) |
| "Save the changes?" with three answers | `MessageBox.AskSaveChanges(window)` (`saveText:`, `discardText:` for own texts) |
| Run on the thread of a control | `control.InvokeIfRequired(...)`, `control.BeginInvokeIfRequired(...)` (`ErikwnkWFUI.Helpers`) |
| Text or links dropped on a control | `TextDragDropHelper.EnableTextDragDrop(control, dropped, acceptLinks: true)` |
| A box for a file or folder path | `UIStyles.TextBoxes.CreatePath(...)` |
| Combo box: wheel, long entries | `WheelChangesSelection`, `AutoDropDownWidth`, `ShowClippedTooltip` |
| Grid selection in the accent | `UIStyles.DataGridViews.CreateStandard(accentSelection: true)` |
| A size of its own per view | `window.UseSizeFor("preview", new Size(1400, 900))`, `window.UseSizeFor(null)` |
| Busy: ask before closing, no update meanwhile | `window.BusyReason = () => running ? "Still working." : null` |
| Own buttons in the title bar | `window.AddTitleBarButton(UIStyles.Symbols.Settings, "Settings", click, atLeft: true)` |
| Window height that fits its table | `window.FitHeightTo(table)` |
| Stutter while an edge is dragged | `FormOptions.HideContentWhileResizing = true` |

Settings files, atomic writing, web address checks and text comparison are in the sibling library `ErikwnkCore`.

## Theming

Two independent knobs. Both can be changed **at any time, also while windows
are shown** - the controls of the library follow by themselves (a color set
on a control by hand stays as it was set):

```csharp
// Accent color: replaces the default blue everywhere (buttons, toggle
// switches, selection highlights, ...). Pick from UIAccentColors, or pass
// any Color.
UIStyles.Colors.SetAccent(UIAccentColors.Purple);

// Base theme: backgrounds/text/borders. Defaults to UIThemes.Dark
// (ErikwnkWFUI's original dark gray palette) - switch to UIThemes.Light
// for a light theme. Combine freely with SetAccent.
UIStyles.Colors.ApplyTheme(UIThemes.Light);

// Raised after either change - only needed for what the application draws
// or colors itself.
UIStyles.Colors.ThemeChanged += (sender, e) => { /* ... */ };
```

Most controls also expose their own colors as regular properties for a
one-off override (e.g. `ListBox.SelectedBackColor`; a switch, a slider or a progress bar takes a
color set instead: `UIStyles.ToggleSwitches.CreateStandard(colors: ...)`) - those work per-instance, any time,
independent of the two calls above.

## Localization

```csharp
UIStyles.Language = UILanguage.German;   // or UIStyles.SetLanguage(AppLanguage.German), or AppLocalization.Language = AppLanguage.German
```

There is ONE language setting. It switches the text ErikwnkWFUI's own built-in dialogs ship (title bar tooltips, the update-available prompt,
message box buttons, the options window ...) between English (default) and German, and it is the same setting as `AppLocalization.Language` of
`ErikwnkCore` (the texts of your own program): set either one and the other follows. `UIStyles.LanguageChanged` is raised when it changes,
whichever way it was set.

Your own texts follow the language when you give them as a function instead of a fixed text:

```csharp
AppLocalization.Register(AppLanguage.German, new Dictionary<string, string> { ["deck.mode"] = "Deck-Modus" });   // once, at startup

table.AddRow(() => AppLocalization.Get("deck.mode"), combo);            // a row of a property table (also AddSection(() => ...))
UIStyles.Localize(label, () => AppLocalization.Get("deck.mode"));       // any control: its Text now and at every change
UIStyles.Localize(button, b => b.AccessibleName = AppLocalization.Get("deck.tip"));   // anything else it shows
UIStyles.LocalizeTooltip(button, () => AppLocalization.Get("deck.tip"));              // its tooltip
UIStyles.LocalizeTooltip(toggle, () => Loc.S("on"), () => Loc.S("off"));              // a switch: a text for each state

var quality = UIStyles.ComboBoxes.CreateLocalizedStandard<Quality>()                  // values, not positions
    .Add(Quality.Low, () => Loc.S("low"))
    .Add(Quality.High, () => Loc.S("high"));
quality.Value = settings.Quality;                                                     // silent
quality.ValueChanged += (s, e) => settings.Quality = quality.Value;                   // the user only
```

The function can ask any source (`AppLocalization.Get`, a class of your own, ...). The table and the control listen themselves and stop when they
are disposed. A text that is given as a fixed string stays as it is.

## Remembering the appearance

The theme, the accent color and the language the user chose are kept in a `UIAppearance`. Two ways to keep it:

```csharp
// 1. The one line, for a program with no settings of its own: loads and applies the saved appearance now, and the options window writes it
//    to %AppData%\ErikwnkWFUI\<program>\appearance.json when the user saves. Call it at startup, before the first window is made.
UIStyles.RememberAppearance();
UIStyles.SaveAppearance();                       // writes it at once, when the program wants to (a closing window, say)

// 2. The program keeps its settings itself: UIAppearance has only plain values, so it is a member of the settings class.
settings.Look = UIAppearance.Capture();          // what is applied now
settings.Look.Apply();                           // at startup: theme, accent color, language (and the language of your own texts)
settings.Look.Save(path); UIAppearance.Load(path);   // or in a file of its own (a small JSON object)
```

Nothing is written at every change: an options window takes back what was only tried, so the appearance is written when the user saves.

## Icons/logo

Load your own app's icon or logo from an embedded resource rather than a
loose file next to the exe - a loose file can go missing or get left behind
by a self-update, an embedded resource can't:

```csharp
Image logo = UIIcons.LoadEmbedded(Assembly.GetExecutingAssembly(), "MyApp.Assets.Logo.png");
```

(Requires the image's Build Action set to `Embedded Resource` in your
project.) Pass the result to `FormOptions.Icon` or
`TitleBarControl.IconImage`.

## Known limitations

- A `ComboBox` is themed except for the text field of its editable style
  (selection color) and the `Simple` style, which keeps the system's drawing.
- Theme, accent and language changes reach the windows that are open: the
  controls read their colors and texts again (see `ThemeChanged` above). What the
  application draws or colors itself has to follow by hand, and a color that was
  set on a control by hand stays as it was set.
- Right-to-left layouts are not supported: a few controls read `RightToLeft`
  for the drawing of their own parts, but the library neither tests nor
  promises a mirrored window.
- The text-size setting of Windows (Settings, Accessibility, Text size) and very
  large fonts are not followed: the controls scale with the DPI of the screen
  and with the `Font` you set, their other sizes are fixed. Check a window with
  large text yourself before you ship it.

## More documents

- [CHANGELOG.md](CHANGELOG.md) - what changed.
- [docs/MIGRATION.md](docs/MIGRATION.md) - how to move a project to this version.
- [docs/CONTROLS.md](docs/CONTROLS.md) - every control, property and default (made by `tools\Update-ControlTable.ps1`).

## License

[MIT](LICENSE), Copyright (c) 2026 Erik Wink.
