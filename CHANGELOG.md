# Changelog

All notable changes of ErikwnkWFUI. The old names that still work are marked `[Obsolete]`
in the code; how to change a project to the new ones is in [docs/MIGRATION.md](docs/MIGRATION.md).

## 2.0.0 (not released yet) - the cleanup of every control and the analysis of the whole project

Round one went through every control (naming, one factory pattern, the original behavior, light theme,
tests, comments). Round two (`docs/ANALYSIS.md`) went through the whole project, unit by unit: bugs,
documentation, the Showcase, tests of at least 85 % of the lines per control, and the table
`docs/CONTROLS.md`.

### Wishes of the projects (2026-12-26)

- Added: `AppForm.About` / `FormOptions.About`: a click on the version at the bottom of a window opens the "About" window (before only `VersionPanel`).
- Changed: the factories of the text boxes, progress bars, number fields, check boxes, radio buttons, group boxes, grids and list views return the
  types of the library (`TextField`, `Controls.ProgressBar`, ...); casts are not needed any more. Rebuild a program that copies the DLLs.
- Added: `ListBox.ItemPopupColors` (also `TitledListBox`): the colors of the popup of an item; the primary set follows the accent.
- Added: `MessageBox.ShowText(..., actionText, action)` and `MessageBoxForm.AddActionButton`: a button that does something and leaves the box open.
- Added: `ListBox.ItemPopupShowAlways` (also `TitledListBox`): the popup of an item shows while another program is in front.
- Changed: with `colors`, `MessageBox.ShowText` colors the button that goes on and leaves the others neutral, not green and red
  (`Forms.CreateTextPrimary`: the accent).
- Fixed: an editable combo box (also one with `SearchAsYouType`) has its text where a drop-down list has it, not one pixel higher and further left.

### Small building blocks (from the findings of LyricsSync, 2026-12-17)

- **Changed look:** the switches of `ToggleSwitches.CreateStandard` are light while on (dark theme), so on and off differ by more than the knob.
- Added: `ToggleSwitch.SetCheckedSilently`, `ProgressForm.LocalizeCancelButton`.
- Added: `Labels.CreateInfoSymbolStandard` / `Primary` - a symbol with a popup on hover (info, warning).
- Added: `Buttons.CreateToggleSymbolStandard` / `Primary` (`Controls.ToggleSymbolButton`) and `Buttons.CreateSymbolTextStandard` / `Primary`.
  The symbol button is the public class `Controls.SymbolButton` now. A standard toggle shows its state by the symbol alone
  (in the accent or a given color while on, muted while off); the primary one is filled with the accent while on.
- Added: `Symbols.MicrophoneHandheld` and `Presets.MicrophoneHandheld`, the first symbol that the button draws itself.
- Added: `UIStyles.Shell.OpenFolder` / `OpenUrl`, `UIStyles.Scale(control, pixelsAt96)`, `UIStyles.Forms.BringForward` / `BringRunningInstanceForward`.
- Added: `ListView.StretchLastColumn`, `TabControl.EqualTabWidths`, `FormOptions.FullScreenKeys` (F11, Escape) with the cancelable `AppForm.FullScreenRequested`.

### Second pass: AppForm (2026-12-22)

- New: `FormOptions.HideContentWhileResizing` / `AppForm.HideContentWhileResizing`: the content of the window is hidden while an edge is dragged and laid out once when the mouse is let go, so a window full of controls follows the mouse smoothly. Off by default.

### Second pass: TextBoxes (2026-12-23)

- Added: `TextField.ShowClearButton` - an x in the box that empties it.
- Added: `UIStyles.TextBoxes.CreateSearch` (`SearchTextBox`) with `SearchRequested` after a pause in typing.
- Added: `TextField.SelectAllOnClick`.
- Added: `colors:` for `CreateBorderless`.
- Changed: text boxes, combo boxes and number fields follow `UIStyles.Corners` / `SetCorners` (square by default).

### Second pass: TabControl (2026-12-23)

- Added: tabs can be dragged to another place (`AllowUserToReorderTabs`, `TabMoved`, `MoveTab`).
- Added: a middle click closes a tab (`CloseTabOnMiddleClick`).
- Changed: both are on by default on the editable tab control.
- Added: `SortTabs()`, and "Sort tabs by name" in the right-click menu with `AllowUserToSortTabs` (`TabsSorted`).
- Fixed: a text box given thousands of characters before it was made multiline took seconds to show (the details of a message box with it); so did the update window with an overlong version string.
- Fixed (programs with visual styles): the number of a number box sits in the middle again, and a list with a fixed number of rows no longer shows scroll bars over its last row.
- Fixed: a read-only grid no longer copies the symbols of its symbol columns; a toggle switch disabled or hidden while its knob is pulled no longer stays half way; toasts and info popups no longer stay on the screen when their window is hidden (a toast comes back with it); a loading toast also closes with a window that is disposed.
- Added: grids: `FitColumn(column, texts)` - as wide as header and longest text - and `AddSymbolColumn(symbol, tooltip, onClick, isEnabled)` - a symbol in every row that does something for it.
- Added: `UIStyles.Toasts.ShowLoading(window, text, title)` - a toast with a turning ring while something is loaded (`Done`, `Failed`, `Close` or `using`); `size:` for the ring alone.
- Changed: in a `VolumeControl` the slider's popup shows while the mouse is on any part of it, the mute button too.
- Added: `TrackBar.Step` - what the user sets is a whole number of steps.
- Changed: the thumb of a `TrackBar` (also in `SeekBar` and `VolumeControl`) follows `UIStyles.Corners` - **square by default now**.
- Changed: the button of a `VolumeControl` shows how loud it is; new symbols `VolumeLow`, `VolumeMedium`.
- Added: `ShowItemCount` and `AddHeaderButton(symbol, tooltip, action)` on `TitledListBox`.
- Added: the knob of a `ToggleSwitch` can be pulled to the other end with the mouse.
- Changed: a `ToggleSwitch` follows `UIStyles.Corners` - **square by default now**; `Round` is the pill it was before.
- Added: `SetSpacing(pixels)` on any `FlowLayoutPanel` and `UIStyles.FlowLayoutPanels.CreateDark()`.
- Added: `SetColumns` / `SetRows` (with `TableSize`) and `Add(control, column, row, columnSpan, rowSpan)` on any `TableLayoutPanel`.
- Added: a button in a toast (`new ToastButton("Undo", ...)`, the last parameter of the `Show...` methods); a toast with one stays at least six seconds.
- Fixed: a page that the user switches to comes up in one piece, not as an empty area with a scroll bar first.

### Second pass: Symbols (2026-12-23)

- Added: `UIStyles.Symbols.ToImage(symbol, size, color)` - a symbol as a bitmap.

### Second pass: Spinner (2026-12-23)

- Added: `UIStyles.Spinners.ShowOverlay(control, text)` - a ring over a control that is busy (`LoadingOverlay`).

### Second pass: RadioButtons (2026-12-23)

- Added: `UIStyles.RadioButtons.CreateGroupStandard` / `CreateGroupPrimary` - a whole group from its texts (`RadioPanel`).
- Added: the same for an enum, `CreateGroupStandard<T>` / `CreateGroupPrimary<T>` with `SelectedValue` (`EnumRadioPanel<T>`).

### Second pass: PropertyTable (2026-12-23)

- Added: `CollapsibleSections`, `PropertyRow.Collapsed` and `CollapsedChanged` - sections that fold away.
- Added: `PropertyRow.Description` / `DescriptionSource` - a quiet line under the editors of a row.
- **Changed:** the texts of the left column can be selected and copied (`SelectableLabels`, on by default).
- Fixed: `ClearRows` and `RemoveRow` close an open combo box list first.

### Second pass: ProgressBars (2026-12-23)

- Added: `Animated` on `ProgressBar`, `SlimProgressBar` and `Spinner` (a known load) - the fill glides to a greater value; off by default, and off while Windows has its animations off.
- Added: `State` (`ProgressFillState.Normal`, `Error`, `Paused`) on the same three - a red or yellow fill without losing the control's own color.

### Second pass: Panels (2026-12-23)

- Added: `UIStyles.Panels.CreateCentered(...)` / `CreateCenteredRow(...)` - a block of controls that stays in the middle of the panel; it scrolls where the panel is too small.
- Added: `UIStyles.SplitContainers.CreateStandard` / `CreatePrimary` - two areas with a divider that moves with the mouse; `rememberKey` keeps its place over restarts.

### Second pass: NumericUpDown (2026-12-23)

- Added: `UIStyles.NumericUpDowns.CreateOptional(...)` / `AllowEmpty`, `NullableValue`, `NullableValueChanged` and `EmptyText` - a field that may stay without a number ("any").
- Added: `UIStyles.NumericUpDowns.CreateStepper(...)` / `ButtonsAtSides` - the compact form "-", number, "+".
- **Changed:** Shift with an arrow (mouse or key) or the wheel steps ten times as far; before, Shift with the wheel or a key did nothing.

### Second pass: ListView (2026-12-23)

- Added: `ListView.EmptyText`, the text of a list without items.
- Added: `UIStyles.FileDrag.Enable(list, path, name)` - files are dragged out of a list view, list box or table into the Explorer or another program, on request under another name.

### Second pass: ListBox (2026-12-23)

- Added: `EmptyText`, the text of a list without items.
- Added: `ShowCheckBoxes` with `IsChecked`, `SetChecked`, `SetAllChecked`, `CheckedItems` and `ItemCheckedChanged` - instead of a `CheckedListBox`.
- Added: `ItemPopup`, a popup about the item under the mouse.
- All of it is on `TitledListBox` too.

### Second pass: Labels (2026-12-23)

- Added: `UIStyles.Labels.CreateStatus()` - a `StatusLabel`: a colored dot and a text. The program adds its own states (`Add(value, text, color)`, gray without a color) and sets `State`, from any thread.
- Added: `UIStyles.Labels.CreateLink(text, url)` and `CreateLink(text, action)` - a link in the accent color, followed with a click or with Tab and Enter.
- **Changed:** a label whose text ends in an ellipsis shows the tooltip of the library instead of the one of Windows (so `ReplaceToolTips` reaches it too); `ShowFullTextToolTip = false` switches it off.

### Second pass: InfoPopupForm (2026-12-23)

- New: `UIStyles.InfoPopups.ReplaceToolTips` and `TakeOver(toolTip)`: info popups in place of tooltips (off by default).
- **Changed behavior:** an attached info popup also shows, next to the control, when the keyboard (Tab, arrows, access key) brings the focus to it.

### Second pass: GroupBoxes (2026-12-23)

- New: `GroupBox.ShowCheckBox` / `Checked` / `CheckedChanged`: a check box in the title locks or frees the contents.

### Second pass: dialogs (2026-12-23)

- New: `UIStyles.Dialogs` (`Info`, `Warning`, `Error`, `Confirm`, `AskYesNoCancel`, `Notify`, `Input`) over `IDialogService`, replaceable by `RecordingDialogService` in tests.
- New: `MessageBox.ShowText` / `Forms.CreateTextStandard` (a window fitted to a longer text).
- New: `AboutInfo` and `VersionPanel.About` (a click on the version opens an "About" window).
- New: `AppForm.CloseConfirmation = ClickTwice`: the close button stays red until it is clicked again.
- New: `ProgressForm` shows its progress in the taskbar (`TaskbarProgress`, on by default).
- **Changed look:** the release notes of the update window are formatted.

### Second pass: DataGridView (2026-12-23)

- New: `EmptyText` of a `DataGridView`.
- New: `RememberColumnsKey` of `DataGridView` and `ListView` (widths, order, sorting; `RestoreColumns()`, `SaveColumns()`).

### Second pass: ContextMenuStrip (2026-12-23)

- New: `ContextMenuStrip.Add(text, symbol, action)` (and `Add(text, action)`): one line per entry, the symbol in the color of the text.

### Second pass: ComboBoxes (2026-12-23)

- New: `ComboBox.Placeholder`, `SearchAsYouType` and `AllowRemoveItems` (right click on an entry, events `ItemRemoving` / `ItemRemoved`).

### Second pass: CheckBoxes (2026-12-23)

- New: `CheckGroup` - "select all": one check box above several others.
- **Changed look:** the box of a check box (also in a `ListView`) follows `UIStyles.Corners` / `SetCorners`, so it is square by default. `UICorners.Slight` gives the look it had.

### Second pass: Buttons (2026-12-23)

- New: `button.RunBusy(work)` / `IsBusy()` - a turning spinner while work runs, the button cannot be clicked meanwhile.
- New: `Buttons.CreateSymbols(symbols)` - several symbols side by side on one button, each in its own font.
- New: `button.AttachMenu(menu)` - a button that opens a menu below itself, shown by a small arrow.
- New: buttons follow `UIStyles.Corners` and `SetCorners` (square by default; the buttons of a title bar stay square).

### Second pass: fixes from step 1 (2026-12-23)

- **ListView:** sorting by a click on a header keeps every row in its group (all groups were lost).
- **ListView:** `VirtualMode` no longer throws on a header click or on copying. A virtual list does not sort by itself; handle `ColumnClick` and sort your data.
- `ListView`: a list with a closed group (`CollapsedState`) no longer makes the program stand still when it is painted.

- `ListView`: group headers are drawn in the text color of the rows with a thin line; the dark blue of the system could not be read on a dark list.

- The `GroupBox`, the cards (`CardPanel`, `MultiPanel` cards), the info popup and the toast follow `UIStyles.Corners` (and `SetCorners`); they were always rounded and are square by default now. A `CornerRadius` that was set stays.

- `PropertyTable`: `RemoveRow(row)` takes out a single row or section, `MoveRow(row, before)` moves it (add and move to insert).

- `MessageBox`, `InputBox.Show`: the owner can be any `IWin32Window` (a UserControl too), not only a `Form`.

- `MessageBox`: with "Abort, Retry, Ignore" the window can only be left with its buttons (no close button, Alt+F4 or Escape), as the box of Windows; before, closing answered "Abort".

- `ComboBox`: the text field of a disabled box in the `Simple` style has the colors of the box; it was white.

- `ContextMenuStrip`: the box of a checked item is drawn in the colors of the menu, not in the light blue of the system.

- `ListView`: the background of a row (`ListViewItem.BackColor`) and the colors and font of single cells (`UseItemStyleForSubItems = false`) are shown.
- `ListView`: `GridLines` are drawn in the color of the lines (`BorderColor`) instead of the light color of the system, under the rows that are there.

- `ListView`: the pictures of `SmallImageList` (`ImageKey` / `ImageIndex`) are drawn in the first column; before, they were missing.

- `ListView`: cells and headers follow `ColumnHeader.TextAlign`; before, everything stood on the left.

- `CheckBox`, `RadioButton`: a text of several lines gets their height and is centered; before, it was cut.

- `CheckBox`, `RadioButton`: a text set later (another language) is no longer cut; the size follows it until a size is set.

### Second pass: mouse wheel in the PropertyTable (2026-12-23)

- The wheel scrolls the table also over an editor (combo box, number box, list, long text); an editor takes it only while it has the focus.

### Second pass: rounded corners, the windows (2026-12-23)

- `UIStyles.Corners` (`UICorners.Square` by default, `Slight` 4 px, `Round` 8 px) for the whole program, `control.SetCorners(...)` and
  `FormOptions.Corners` for a single control or window. Windows of the library are rounded by Windows 11 (square while maximized, and on
  Windows 10); the controls follow one by one. A rounded window has the shadow of Windows instead of the rectangular one.

### Second pass: buttons (2026-12-23)

- A disabled button keeps its `Image` (grayed) and the place of its text (`TextAlign`, `TextImageRelation`); before, the picture vanished and the
  text jumped to the middle.

### Second pass: docking to half a screen (2026-12-23)

- A resizable `AppForm` with a maximize button (and `AllowWindowSnapAndMaximize`) can be docked like a normal window: Win+Arrow, dragging to an edge
  or a corner. It still has no frame and square corners.
- On Windows 11, hovering over its maximize button opens the system's menu of window arrangements (snap layouts).
- The title bar paints at once when the window is maximized or restored, not only after the content has been laid out.

### Second pass: a size per view (2026-12-23)

- `AppForm.UseSizeFor(name, firstSize)`: the window has a size of its own for a view (a web page, a preview), remembered between runs, and gets its
  own size back with null.

### Second pass: BusyReason (2026-12-23)

- `AppForm.BusyReason`: while the program gives a reason, closing the window asks first, and an `AppUpdater` does not update but shows the reason.

### Second pass: own title bar buttons (2026-12-22)

- `AppForm.AddTitleBarButton(symbol, tooltip, click, atLeft)` and `TitleBarControl.AddButton`: own buttons next to the logo or before the minimize
  button, as big and as flat as the window buttons; the tooltip can follow the language.

### Documentation and Showcase check (2026-12-22)

- Fixed: a `TabControl` with `EqualTabWidths` in a `PropertyTable` (or another layout) could stay 50 pixels high instead of its own height.
- Fixed: `TextDragDropHelper.EnableTextDragDrop` threw in a process without a thread for drag and drop (a test host).
- Showcase: rows and switches for features that had none (combo box wheel and long entries, `EnableTextDragDrop`, `accentSelection`,
  `AskSaveChanges`, `AddHeaderButton`, `ShowVersion`, `AddUpdateButton`).
- README: sections for updates and the small helpers.

### Self-review (2026-12-22)

- Fixed: `SettingsFile` refuses keys that would break its file (empty, starting with `#`, ending in `[]`, holding `=` or a line break); an empty list stays in the file; a file that was locked while it was read is read again before `Save` instead of being written over; a half damaged file is copied to `.damaged`; `double` and `float` keep all digits on .NET Framework.
- Fixed: `WebAddress.TryNormalize` no longer takes a bare mail address (`john@example.com`) for a web page, and accepts `mailto:` addresses that start with a digit.
- Fixed: `InvokeIfRequired` / `BeginInvokeIfRequired` work for a child without a handle in a shown window, and an exception of the action is no longer swallowed.
- Fixed: the tool tip of `ComboBox.ShowClippedTooltip` is disposed with the box.
- The library's small stores (window places, appearance, update notes) are written atomically.
- `tools/Run-TestBlocks.ps1` names a test that hangs for two minutes.

### Wishes from the projects (2026-12-22)

- Note: `PromptOncePerVersion` keeps its note in `%AppData%\ErikwnkWFUI\<program>\notified-update.txt`, not in the program's own data folder: a program that noted the version in a file of its own asks once more after switching, and deleting its data folder does not reset it.
- Added: `AppUpdater.LastResult` (the newer version the last check found) and `AppUpdater.AskOnStartup` (false: the check at the start only shows the button); `VersionPanel.CheckOnStartupAsync(updater)`.
- Changed: `UIStyles.ComboBoxes.CreateStandard / CreatePrimary` return the library's `ComboBox` (a `System.Windows.Forms.ComboBox`; recompile).
- Added: `MessageBox.AskSaveChanges(..., saveText, discardText)`; `TextDragDropHelper.EnableTextDragDrop(..., includeFiles)`; `accentSelection` in `UIStyles.DataGridViews.CreateStandard / CreateReadOnlyStandard`.
- Added (ErikwnkCore): `SettingsFile.InAppData` takes a whole file name (`settings.txt`); `Get` / `Set` of number arrays (`int[]`, `double[]`); `AppLocalization.FindProblems` reports "No translations are registered."

### Fixes from the projects (2026-12-22)

- Fixed: `AppForm.FitHeightTo(table, lockHeight: true)` collapsed a window that had a `MaximumSize` (the width stayed limited, the height was taken as 0), and one without limits lost its width. A maximized window keeps its limits.
- Fixed: `AppUpdater` wrote `notified-update.txt` although `PromptOncePerVersion` was off.
- Fixed (ErikwnkCore): `WebAddress.TryNormalize` refuses control characters.

### Wave 1 from the project proposals (2026-12-21)

- Added: `TextDragDropHelper.EnableTextDragDrop(control, onDropped, acceptLinks: true)` and `GetDroppedLink(data, includeFiles)` - the address a browser gives (`UniformResourceLocatorW`, `UniformResourceLocator`), plain text, and a dropped file as its `file:///` address.

- Added: `LanguageComboBox.LanguageChosen` - the language boxes of `UIStyles.ComboBoxes.CreateLanguageStandard / CreateLanguagePrimary` now return a `LanguageComboBox` (a `ComboBox`; recompile) with the event for a language the user picked, not one the program set.

- Added: `PropertyTable.RowHeight` (the height of rows added without one; 42 by default), `PropertyTable.PreferredHeight` (what the shown rows need) and `AppForm.FitHeightTo(table, lockHeight)` (the window as high as its table needs, optionally as minimum and maximum).

- Added: `AppForm.AddUpdateButton(updater, result, currentVersion = null)` (also in an `OptionsForm`) puts the "update available" button into the version strip, replacing an earlier one; `CheckOnStartupAsync` uses it too.

- Added: `OptionsForm.AddHeaderButton(button, atLeft: true)` puts the button at the left edge of the header strip (the next one to its right), as big as the theme button.

- Added: `FormOptions.ShowVersion = true` shows the version of the program ("v1.2.3", from the entry assembly) in the strip at the bottom of any window, as `CreateSettings` does; an explicit `VersionText` wins.
  (`FormOptions.EntryVersionText` for the text itself was there already.)

- Fixed: the data grids (`DataGridView`, `ReadOnlyDataGridView`) paint no dotted focus frame around the current cell when whole rows are selected (`FullRowSelect`, `RowHeaderSelect`), and a cell tooltip that is showing
  is closed when rows are removed or the data source changes (it hung over the place before). The selection in the accent color was there already: `colors: UIStyles.Colors.Sets.Primary` of the factory (or `CreateReadOnlyPrimary`).

- Added: three ComboBox properties - `WheelChangesSelection` (false: the wheel over the closed box goes on to the window behind it, so a scrolling page does not change entries), `AutoDropDownWidth` (the list is as wide as its widest entry)
  and `ShowClippedTooltip` (a tooltip with the whole text where the closed box cuts it with "...").

- Added: the tooltip as a function in the factories - `Buttons.CreateSymbol(preset | symbol, Func<string> tooltip, ...)`, `ToggleSwitches.CreateStandard / CreatePrimary(isChecked, Func<string> tooltipChecked, Func<string> tooltipUnchecked, ...)`:
  the same as `UIStyles.LocalizeTooltip(...)` around the factory, in one call.

- Added: `control.InvokeIfRequired(action)` (runs on the thread of the window and waits) and `control.BeginInvokeIfRequired(action)` (posts) in `ErikwnkWFUI.Helpers.ControlThreading`; both run at once
  on the right thread, do nothing for a disposed control and never throw because the window closed on the way.

- Added (ErikwnkCore): `TextSimilarity` - `FoldDiacritics` (accents, also æ ø ß đ ł þ), `Normalize` (lower case, letters and digits only; a text of signs stays), `LevenshteinDistance`, `SimilarityRatio`.

- Added (ErikwnkCore): `WebAddress.TryNormalize(text, out address, allowedSchemes)` - "example.com/page" becomes "https://example.com/page"; refuses empty text, spaces inside, file paths, a host without a
  dot (`localhost` and numeric addresses are fine) and schemes that are not allowed (http and https by default; `mailto`, `ftp`, `file` on request).

- Added: `MessageBox.AskSaveChanges(owner)` - "Do you want to save your changes?" with Save / Don't save / Cancel (translated, Save is the default, closing is Cancel), the answer as `SaveChangesResult`.

- Added (ErikwnkCore): `AppLocalization.FindProblems(expectedKeys)` - the list of what is wrong with the registered translations: a key without a text in a language, an empty text, other
  placeholders ({0}, {1}) in the languages, and (with the keys of the program) a key without a text or a text without a key. A program asserts in one test that the list is empty.

- Added: `AppUpdater.CheckOnStartupAsync(owner)` - the whole check at the start in one call: silent check, the update button in the `VersionStrip` of an `AppForm` (also for a skipped version),
  the question unless the version was skipped or already shown (`PromptOncePerVersion`, kept in `notified-update.txt`); never throws (failures go to the `ErrorLog`).
  `new AppUpdater(owner, repository)` makes and owns its two `HttpClient`s (`AppUpdater` is `IDisposable` now); the constructor with clients stays.

- Added (ErikwnkCore): `SettingsFile` - a settings file of `key=value` lines: `Get<T>(key, default)` / `Set` (text, numbers, bool, enums, DateTime, TimeSpan, Guid, culture-independent),
  lists (`GetList` / `SetList`), `Changed` event, `AutoSave`, saved through `AtomicFile`; keys the program does not know are kept, a missing or damaged file gives the defaults
  (a damaged one is copied to `.damaged`). `SettingsFile.InAppData("name")` gives one shared object per file, so all windows of a program see the same settings.
- Added (ErikwnkCore): `AppData.Folder(sub)` - `%AppData%\<program>[\sub]`, made when missing (`ErrorLog` uses it too; `AppData.Root` for tests) and `KnownFolders.Downloads`.

- Added (ErikwnkCore): `AtomicFile.WriteAllText` / `WriteAllLines` / `WriteAllBytes` - the content goes to `<file>.tmp` and replaces the old file in one step, so a crash or a
  full disk never leaves half a file; the old file stays whole when the writing fails. `AtomicFile.KeepDamaged(path)` copies a file that cannot be read to
  `<file>.damaged` before anything writes over it. (LyricsSync, ReleaseUpdaterGui, WViewer, DealOrNoDeal.)

### From SmartRoutine (2026-12-21): the place memory learns only what the user does

- Changed: `RestorePlaceAfterMonitorChange` no longer learns a size or place the program sets in code (a mini player, a size per web page). It
  learns when a drag or a resize with the mouse ends, and when the user maximizes or restores the window. The place at the close is kept too, so
  the next start has the window as it was closed (as before the feature). A window can still switch the memory off.

### From WViewer (2026-12-21): the window goes back after a monitor failure

- Added: `AppForm.RestorePlaceAfterMonitorChange` (also `FormOptions`, on by default). When a monitor goes away (overheating, a cable) the system
  moves the windows to the others and leaves them there; the window now remembers its place for each constellation of monitors (exact bounds,
  then the device names, for a monitor that comes back in another resolution) and goes back to it when the constellation is as it was.
  A place is learned when a drag or a resize ends, or after maximizing / restoring (see the entry above), never right after a change of the
  monitors, in full screen, minimized, or for monitors other than those it was moved on (`WM_DISPLAYCHANGE` is the early marker). With `RememberBoundsKey` the
  places are kept in a file (`<key>.places.txt`) and win over the closing place at the next start; a window closed right after a change does not overwrite it.
  Tunable: `MonitorSettleTime` (4000 ms), `MonitorRestoreDelay` (1500 ms), `MonitorRestoreAttempts` (2). Not tried with a real failing monitor,
  nor with per-monitor DPI.

### From LyricsSync (2026-12-20)

- Added: `colorsOff` on `CreateToggleSymbolStandard` / `Primary`: the colors while the toggle is not checked (the symbol in them, instead of the
  muted gray), kept on every change of state.

- Added: `flat: true` on `Buttons.CreateSymbol` (both overloads), `CreateToggleSymbolStandard` and `CreateToggleSymbolPrimary`: a symbol
  button without outline and fill of its own, as in a player or a tool bar. It has the color of its parent (also when that changes or
  the button is moved), a muted symbol (or the color of `colors`), brighter under the mouse, clearly paler while disabled, and a quiet fill
  only under the mouse and while pressed. `SetColors` and the toggle keep it.

### Flicker check, second round (2026-12-18)

- **Fixed:** the frame of a `ListBox` was painted in its old size while the list was resized (a piece in the wrong color
  after it grew, the right line missing after it shrank).

### From ReleaseUpdaterGui (2026-12-17)

- **Changed:** a text button made without a size is as wide as its text needs and grows with a longer one.
- Added: `FlowLayoutPanels.CreateButtonRow(right, left)`, `UIStyles.Debounce`, `UIStyles.Clipboard.TryGetText` / `TrySetText`,
  `UIStyles.Shell.OpenFile`, `UIStyles.Icons.LoadEmbeddedIcon`.
- **Fixed:** a text button without a size grows also with `isIcon: true`; a short text is no longer cut.
- `CreateButtonRow`: a left control docked to fill takes all the room left of the buttons.
- A label given to a `PropertyTable` row as its editor stands in the middle of the row's height.
- **Fixed:** such a label anchored at the left is filled again, so its text is not cut (from ViewerForTelegram).

### From WViewer (2026-12-17)

- The info symbol (`Labels.CreateInfoSymbolStandard` / `Primary`) is brighter under the mouse.
- Its popup is shown also while the window is not in front (from SmartRoutine).

### From ViewerForTelegram (2026-12-17)

- Fixed: `Shell.OpenFolder` opened the root of a library for a folder under a redirected known folder; it starts the Explorer with the path now.
- Fixed: `LocalizedComboBox.Text` kept the old language after a change of the language.

### Errors, paths, system language (from SmartRoutine, 2026-12-17)

- Added: `ErikwnkCore.ErrorLog.Write(context, exception)` - `%AppData%\<program>\errors.log`, one old file above 512 KB, never throws.
- Added: `UIStyles.Errors.HandleUnhandled(beforeShow)` - unhandled exceptions are logged and told in a themed box, one at a time.
- Added: `UIStyles.TextBoxes.CreatePath` (`Controls.PathTextBox`) - a path field with a folder symbol that opens the file or folder dialog.
- Added: `UIStyles.SystemLanguage` - German where Windows is German, else English.

### List items readable on the light theme (from SmartRoutine, 2026-12-17)

- Fixed: the item texts of `ListBox` / `TitledListBox` came out heavy and smeared, above all on the light theme.

### Texts that follow the language (2026-12-17)

- Added: `UIStyles.ComboBoxes.CreateLocalizedStandard<T>()` / `CreateLocalizedPrimary<T>()` - a combo box of values
  with texts given as functions: `Add(value, () => text)`, `Value` (setting it is silent), `ValueChanged` (the user only).
- Added: `UIStyles.LocalizeTooltip(control, () => text)`, and with two texts for a toggle switch.

### Buttons (from the findings of LyricsSync, 2026-12-17)

- **Changed look:** the button presets that were blue (`Edit`, `Refresh`, `Login`, `Sync`, `Download`, `Upload`,
  `Share`, `Send`, `Info`, `Help`, `Mail`, `Calendar`, `Link`, `Globe`) are in the accent color now and follow
  `SetAccent`. For the old blue: `Presets.Info.WithColors(UIStyles.Colors.Sets.Blue)`.
- Fixed: with a bright accent the white symbol or text of a pressed button was hardly visible; the pressed fill
  of the neutral buttons is darkened as far as the text needs.
- Fixed: a button with text lower than about 26 px cut the letters with descenders (g, j, y).
- Added: `Symbols.Microphone` and `Buttons.Presets.Microphone`.

### Changed - names

- `StyledForm` -> `AppForm`, `StyledFormOptions` -> `FormOptions` (no `Type`; `CreateSettings` sets the
  version strip), `StyledFormType` is dropped, `StyledOptionsForm` -> `OptionsForm`.
- `ThemedLabel` -> `ScrollingLabel`; `Labels.CreateNormal` -> `CreateStandard`.
- `SliderBar` -> `TrackBar`; `VolumeSlider` is part of `TrackBar` now; new `VolumeControl`.
- `TextBoxes.CreateBorderstyleNone` -> `CreateBorderless`; `Buttons.CreateThemeToggle` ->
  `CreateThemeToggleStandard`; `UIColumn` -> `PropertyColumn`; `MessageBoxSize` -> `FormSize` or an own `Size`.
- Every factory follows one pattern: `CreateStandard(..., UIColorSet colors = null)` and `CreatePrimary(...)`
  (the accent); a test holds it for all 34 groups.

### Changed - behavior

- The toast "update is ready" (`UpdatePrompt`, `AppUpdater`) has the accent color of the theme instead of a fixed green.
- `ListBox` / `TitledListBox`: the frame is a quiet line (1.3:1 against the surface the list stands on, worked out from the parent color) instead of the theme border color; `BorderColor` still sets another one. `TitledListBox.ShowBorder = false` leaves it without a frame.
- `UIStyles.RememberAppearance(autoSave: true)`: after the call a change of the theme, the accent or the language is written by itself a moment after the last one (and when the program ends); an open `OptionsForm` with Save and Cancel holds it back (Save writes, Cancel writes nothing). `autoSave: false` keeps the old behavior (only Save of the options window and `SaveAppearance`).
- **MessageBox:** a box closed without a button returns the safe answer (No for Yes/No, it was Cancel;
  Abort for Abort/Retry/Ignore). The safe button has the focus and answers Enter from anywhere
  (`defaultButton: Button1` brings back Enter = Yes/OK). Escape closes a box that has only OK. The title
  follows the language live. The window grows for a long text (not when an own size is given).
- **ToggleSwitch:** `checkedState` -> `isChecked`; `CreateSmall` / `CreateLarge` -> `size:`; the colors come
  from a color set (`colors:`). `CreateStandard` is gray while on, `CreatePrimary` is the accent.
- **Language:** one setting. `UIStyles.Language` is `AppLocalization.Language`; `UIStyles.LanguageChanged`
  and `UIStyles.Localize` keep texts of the program in step.
- **Sizes:** the title bar (30 px, caption buttons 42 x 30), the ring (24), the slim bar (4) and the default
  button (30 x 30) are measures for 96 dpi and are scaled to the screen like the other controls.
- **Tab key:** `ProgressBar` and `SlimProgressBar` are no Tab stops any more.
- `TitleBarControl`: the logo is a small icon (26 px at 100 %), centered in the bar with room at the left and before the title, as in a native title bar - it was as high as the whole bar.

### Added

- `UIStyles.TextBoxes.CreateLockable(..., password: true)` / `LockableTextBox.IsPassword`: a lockable box for a password, with the eye beside the pencil.
- `UIStyles.Forms.DragToMove(control, allowSnapAndMaximize: false)`: a control moves its window like a title bar does, for a window whose title bar is hidden.
- `UIStyles.Symbols.ExitFullscreen` (`\uE73F`, arrows to the middle) and `UIStyles.Buttons.Presets.ExitFullscreen`: the counterpart of `Fullscreen` for leaving the full screen.
- A pressed standard button with a black, white or gray accent is a shade of the resting fill (darker on the light theme, lighter on the dark one) instead of a black or white block; a colored accent is the fill as before.
- Dialogs, toasts and popups over an owner that is always on top (`TopMost`) are always on top too, also when their window existed before the owner was set (`AppForm`, `PopupFormBase`).
- `AppUpdater`: an exe in a folder that cannot be written to is not downloaded for; the progress window says so and the release page opens (`SelfUpdater.CanReplaceCurrentExe()` in ErikwnkCore).
- `InfoPopupForm.StayWhileHovered` (and `stayWhileHovered:` of `UIStyles.InfoPopups`): an attached popup stays as long as the mouse rests on its control, past its `Duration`. Off by default.
- `AppUpdater.BeforeUpdate`: asked after "Update now" and before the download (ask to save there); false stops the update (`UpdateOutcome.Cancelled`).
- `SeekBar` (`UIStyles.SeekBars.CreateStandard` / `CreatePrimary`): the position in a track as a slider with the time ("0:00 / 3:07"), a time popup while dragging, keys and wheel, `Target` for an `IAudioPosition` (ErikwnkCore); `UIStyles.FormatTime(TimeSpan)`.
- `AppUpdater.RememberSkippedVersion` (opt-in), `IsSkipped(result)`, `ForgetSkippedVersion()`: the library keeps the version the user skipped (`%AppData%\ErikwnkWFUI\<program>\skipped-update.txt`) and does not ask again for it; the update button stays.
- `TextField.ThemedContextMenu` (on by default): a right click shows a menu of the library - Undo, Cut, Copy, Paste, Select all - in the theme and the language; read-only boxes: Copy and Select all; password boxes: never Cut or Copy; a `ContextMenuStrip` of your own wins.
- `PropertyColumn.CenterControl()`: the control of the column (a button, a switch, a check box) sits in the middle of its cell.
- `ComboBox.DropDownDirection` (`Down` by default, `Up`, `Auto`): where the list opens. `Auto` opens it above the box when it would not fit below inside the window of the program (and the screen); a list that opens upwards does not slide. `ComboBox.DropDownAnimation = false` opens the list at once, for this box only (the setting of the system is put aside while the list opens, in memory, and put back).
- `TextField` and `NumericUpDown`: `BorderColor` (the frame without the focus) and `FocusBorderColor` (with the focus); empty is the color the library works out. A box with a color set (`CreatePrimary`, `colors:`) has the color of its frame with the focus at about half its strength without the focus (it was the plain gray outline) and the full color with it, and a box without one has a lighter gray with the focus (it was the color of the text, nearly white in the dark theme).
- `UITesting.Render(control)` / `Render(control, path)`: a picture (or a PNG file) of a window or a control without showing it - off the screen, no activation, no message loop. A window that was never shown is made visible to the system for the moment of the print and hidden again.
- `UIStyles.Buttons.SetPreset(button, preset, tooltip)` and `SetColors(button, colors)`: an existing symbol button takes the symbol, the colors and the tooltip of another preset, or only other colors (a state color: green, orange, red) - a button that switches between two looks needs no second button.
- `FormOptions.TitleBarBackColorSource`: the background of the title bar as a function that follows the theme (`() => UIStyles.Colors.BackgroundDarkElevated` for a title bar in the dark gray of the content), where `TitleBarBackColor` (and the `backColor` of `CreateStandard`) is a fixed color.
- `ProgressForm.ButtonColors` and `ButtonPrimary`: the colors of the Cancel / Close button (it takes the color set of the window when it has one); `CancelButtonControl` gives the button.
- `UIStyles.VersionPanels.CreateElevated()`: the version strip in the dark gray of the panels of a page, not the darkest background.
- `UIStyles.ComboBoxes.CreateLanguageStandard(colors)` / `CreateLanguagePrimary()`: a choice of the language (English, Deutsch) that sets `UIStyles.Language` and follows a change of it from elsewhere.
- `InfoPopupForm.ShowAlways`: the popup is shown also while its window is not in front (like `ToolTip.ShowAlways`; without an owner, above the other windows, no focus). Off by default.
- `TextField.ErrorText` and `ClearErrorOnTyping`: a message for a wrong entry - red frame, the message as the tooltip (before the tooltip of a cut text) and as the accessible description; it goes when the text changes.
- `FormOptions.EntryVersionText`: the version text ("v1.2.3") of the program, for `options.VersionText` of a window made with `CreateStandard`.
- `AppForm.FullScreen`, `FullScreenChanged` and `ToggleFullScreen()`: the window covers the whole screen, taskbar included (the title bar is hidden); maximized stays the work area of the screen. Back gives the state from before.
- `UIStyles.Colors.IsLight`, `Follow(control, apply)`, `FollowBackColor(control, dark, light)` and `FollowForeColor(control, dark, light)`: an application colors a control per theme (an emphasised bar: dark gray in the dark theme, pale blue in the light one) and the color follows a change of the theme.
- `OptionsForm.AddHeaderButton(Button)`: a button (a help button, say) in the strip in the top right corner, left of the theme button and as big as it; the strip is made when the window has no theme button.
- `OptionsForm`: the choices (accent, language), the switches, the theme button and the reset button have the color set of the window (the accent for `CreateOptionsPrimary`, the `colors` of `CreateOptionsStandard`) instead of the gray one.
- `UIStyles.TextBoxes.CreateTransparent`: a frameless text box that has the color of the surface it stands on (first opaque parent) and follows it and the theme.
- `LockableTextBox.CanUnlock`: false takes the pencil away and stops F2/Enter/`BeginEdit`, without dimming the box.
- Color sets (`UIColorSet`) for every control; `UIStyles.Colors.Sets` and `CreateSet(color)`.
- `TextBoxes`: `CreatePrimary`, `CreateLockable`, `CreatePassword`, a painted placeholder, the full text as a
  tool tip of a cut-off text. `MessageBox`: `ShowWithCheckBox`, `RetryCancel`, `AbortRetryIgnore`, a help
  button (`HelpClicked`), details, button texts. `VersionPanel`, `MultiPanel`, `PropertyTable`,
  `TitledListBox`, `ProgressForm`, `OptionsForm`, `InputBox`, toasts and popups.
- Screen reader support (role, name, state, value) for the controls that draw themselves.
- `CS1591` is on: every public member has a comment; the XML file ships with the DLL.

### Fixed

- An info popup that does not fit into its window (a small tool window) is placed on the screen instead of over its own control, where it hid and showed itself without end under the mouse.
- The symbol of a symbol button follows a button that is resized after it was made (it kept the size of the creation).
- `UITesting.Render`: of two controls that overlap, the front one is on top in the picture, as on the screen.
- A `SeekBar` no longer cuts off the last digit of its time.
- The picture of `UITesting.Render` draws the placeholder and the button of a text box once, not twice a few pixels apart.
- The picture of `UITesting.Render` of a window that was never shown has the logo and the buttons of the title bar (they were laid out for the narrow bar of a new window and covered by the title). `TitleBar.Show...Button` answers right before the window is shown.
- Updater (ErikwnkCore): the swap of the exe is tried again for 10 seconds while the file is still locked; it gave up after the first try and started the old program.
- "What's new" of the update question: the Markdown of a GitHub release is shown as plain text (no `##` and `**`, list dashes as bullets, links as their text) instead of as it is written.
- `VolumeControl.Colors` / `CreatePrimary` color the mute button as well (it was always neutral).
- Lists and grids (`DeselectOnOutsideClick`): a click on a control that takes input (`TrackBar`, `VolumeControl`, `ToggleSwitch`, text / combo / spin boxes, check boxes, scroll bars) no longer takes the selection away; a click on a label, a panel or the empty form still does.
- Text boxes with a frame: the frame, the edge at the right and the symbol in the box are painted by a window of their own on the box (invisible to the mouse), so the system can no longer paint over them while a selection is dragged - no flicker (they were painted again after the system had painted over them, and the edge at every step of the mouse).
- `ReadOnlyDataGridView`: a column with the standard `DataGridViewColumn.Resizable = False` is not resized by the user (it was ignored, the grid has its own resizing). `AllowUserToResizeColumns` / `AllowUserToOrderColumns` stay without effect - use `AllowColumnResizing` / `AllowColumnReordering`.
- `TextField` (every text box with a hint, `Placeholder`): the hint is painted by the window above the box, which the system cannot paint over - it flashed while the box was resized (the system painted the empty field, and the text came after). While the box is empty and has not the focus the hint belongs to the region of that window.
- A box of several lines (`TextField` with `ScrollBars.Vertical`, so also `CreateLockableMultiline`) shows its vertical scroll bar only while the text has more lines than the box (the standard box shows it at once, with both arrows out of use); with the bar shown the text lines are narrower, so the bar goes only when the text fits also with the wide lines.
- `LockableTextBox` (every `CreateLockable*` box): after the text is accepted (check mark, Enter, Ctrl+Enter) or the editing is given up (Esc) the box does not keep the keyboard focus - it locked, so it must not look active; a handler of `EditAccepted` / `EditCancelled` can give the focus to another control, and a refusal in `EditAccepting` keeps the box open and focused.
- `UIStyles.TextBoxes.CreateLockableMultiline(text, placeholder, lines, locked, colors)`: a lockable box of several lines for a description - a vertical scroll bar, wrapping lines, Enter for a new line, Ctrl+Enter for the check mark; the pencil and the check mark stay at the top right corner. `PropertyTable` leaves a box that is multi-line as it is (it made every text box a single line) and gives its row the height of the box.
- `ListView`, `ReadOnlyDataGridView` and `DataGridView`: with `Enabled = false` the rows, the header and the background are darker as a whole (as the field of a disabled text box is), besides the gray text and the gray selection; enabled again, the colors are back (a background that was set by hand stays).
- `VersionPanel` (and `ProgressBar`, `CheckBox`, `RadioButton`): a change of the size paints the whole control again (`ResizeRedraw`). The strip painted its text at the right end and only the new part at the right was painted when the window was dragged wider, so the version stayed behind at every old position.
- `LockableTextBox.EditAccepting` (cancelable): a handler can refuse the text when it is accepted - the box stays open with the text as it is and the focus, say with `ErrorText` as the message; `AcceptEdit()` returns false then. `CanUnlock = false` takes the pencil away while the box stays readable and selectable.
- Symbol buttons: the dotted focus rectangle is not shown after a click with the mouse. Once a key such as Tab has been used in a window Windows shows it on every focused button, also on the one that was clicked and gets the focus back when the window it opened is closed; now a click takes it away, and a key on the button (or the focus moving on to another control) brings it back.
- `PropertyTable`: a `NumericUpDown` in a row is centered in its cell (it sat a few pixels too high: the layout placed it as if it were as high as the row asked for, and the box takes its height from its font). It is anchored at the left and keeps its own width.
- Fields with a frame (`TextField`, `NumericUpDown`, the panels with a border): the frame flashed white for a moment when the mouse crossed it - the system painted the border of the window in its own colors with the non-client area, and the frame was painted over after that. The non-client paint now leaves the line of the frame out.
- `TextField` with a frame: the frame has pixels of its own (a border of the window of one pixel, painted by the library), the client area and the scroll bars lie inside it. A multi-line box with a scroll bar had a doubled frame and a frame that flickered at the bar, because the scroll bar reached the edge of the window where the frame was painted.
- `ListBox` / `TitledListBox`: no flicker while the mouse moves over the list - the system no longer erases an item in the color of the list before it is painted again, a selected item is not painted again on hover (it looks the same), and every item is drawn into a picture of its own and put on the screen in one step (the item with the focus is drawn more than once with every paint, and its text was gone for a moment each time).
- `PropertyTable`: a row with an editor that sizes itself (`AutoSize`, say a flow panel with two switches) is as high as the editor needs, not as high as an unmeasured panel (100).
- `TitledListBox.IndexFromPoint` takes the coordinates of the `TitledListBox` (as its mouse events), not those of the inner list.
- `ListBox` / `TitledListBox`: a disabled item that is selected keeps the dimmed text.
- `ProgressForm`: the bar keeps the shade of the color set when the task has ended (no jump to the darker green or red).
- `ReadOnlyDataGridView`: a press on a column border (a resize) no longer raises `ColumnHeaderMouseClick`, so a project that sorts by itself in that event does not re-sort when a column border is let go.
- Colors: `OverlayDark/Medium/Light` were transparent (wrong order of the arguments of `FromArgb`).
- Theme: `ThemeWatcher` and `FocusReleaseWatcher` no longer fail when a window goes while a theme changes on
  another thread.
- Clipboard: a busy clipboard no longer throws in the grids and the list view, and a cut whose copy failed
  clears nothing. `RoundedRectangle` clamps a radius that is too large. `LayeredWindow` gives back its
  device contexts.
- Scroll bar sizes counted the screen scaling twice (`GetSystemMetricsForDpi` now).
- A negative dollar amount is written `-$5.00`; `UIStrings.Get(null)` is empty.
- Controls that did not look at the mouse again when they were enabled or shown (symbol button, progress
  bar text, text box button, combo box, numeric up-down, track bar thumb, tabs).
- A label whose posted frame went with its window no longer stands still; a disposed bar no longer stays on
  the animation clock (`net48`); the animation clock posts through the synchronization context (a control
  disposed meanwhile got its window made again on the wrong thread).
- The title bar no longer asks again and again for a form while it has a window but none yet.
- The labels of the check box, radio button and group box are readable on any surface.
- The designer writes colors and similar properties only where they were set (not every default), and
  properties that hold state or results are hidden from it.

### Tests and documents

- More than 4300 tests on `net8.0-windows` and `net48`, 95 % of the lines (it was 91 %); tests for the
  handles (no leak in 120 cycles of each of the 104 factories), the roles and names for a screen reader,
  500 check boxes, a list of 10 000 items, 50 toasts, and a smoke test that paints all 332 pages of the
  Showcase in both themes and languages.
- The examples of the README compile against the library. New: `docs/CONTROLS.md` (every control,
  property, default and comment, made by `tools\Update-ControlTable.ps1`), `docs/ANALYSIS.md`,
  `docs/ROUND-TWO.md`, and one HTML page of them (`tools/Export-DocsHtml.py`).

### Known limits

- Right-to-left layouts and the Windows text-size setting are not followed (README, "Known limitations").
- A look at the windows on a screen at 125, 150 and 200 % is still to be done on another PC.
- The `[Obsolete]` names stay until the projects that use them are changed; then they are removed.
