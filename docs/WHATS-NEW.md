# What is new, for checking the projects

The library grows step by step; this list is for going back to a project that was already worked on and checking whether
something new is of use to it. Newest day first. Details: [CHANGELOG.md](../CHANGELOG.md), [CONTROLS.md](CONTROLS.md), the
XML comments.

**Reset on 2026-12-18:** all six projects have gone through everything up to `7ebc5f5`. What was fixed after a project's
own check (see the table) acts by itself with the next build.

## Prompt for a project chat

```text
Read C:\Users\Kosta\source\repos\ErikwnkWFUI\docs\WHATS-NEW.md. In the table at its end, look up up to which
library commit this project was last checked, and check everything that is newer (git log in the library tells
the order). Go through the points one by one: what looks or behaves differently by itself, which own code of
this project can go, and what would be of use here. Tell me the list first, then change what I agree to, build
and test. Afterwards put the library commit and the date into the table. Put only what is missing or does not
fit into docs\MIGRATION-FEEDBACK.md; change nothing else in the library.
```

## Since the reset

### 2026-12-26 (Saturday)

- **`ListBox.ItemPopupColors = UIStyles.Colors.Sets.Primary`:** the popup of an item in the accent again (SmartRoutine).
- **`MessageBox.ShowText(..., actionText: "Open web page", action: ...)`:** a button that leaves the text open; own help forms can go (LyricsSync, ViewerForTelegram).
- **About on the window:** `options.About = new AboutInfo { License = "...", Link = "..." }` (or `window.About`) makes the version at the bottom a link; own info buttons and `VersionLabel.Click` code can go (LyricsSync, DealOrNoDeal).
- **Factories return the library types** (text boxes, progress bars, number fields, check boxes, radio buttons, group boxes, grids, list views): casts such as `(TextField)` or `(ErikwnkWFUI.Controls.ProgressBar)` can go (ReleaseUpdaterGui, WViewer).
- **`ListBox.ItemPopupShowAlways = true`:** the popup of an item also while another program is in front; own hover code can go (SmartRoutine).
- **`MessageBox.ShowText(..., colors: ...)`:** the button that goes on has the color, the others are neutral (ViewerForTelegram).
- **Editable combo boxes** (also `SearchAsYouType`): the text stands where a drop-down list has it; nothing to change (ViewerForTelegram).

### 2026-12-24 (Thursday)

- **Version 2.0.0:** a program that copies the DLLs instead of referencing the project takes the whole output folder of the library (`ErikwnkCore.dll` belongs to it).
- **Toasts and info popups** now hide with their window (a program that goes to the tray); a toast comes back with it. Nothing to change; own code that closed them before hiding can go.
- **Fixed (seen with visual styles, so in every program):** numbers in number boxes sat 1-2 px high; a list with `FixedRowCount` showed scroll bars over its last row. Nothing to change.
- **Fixed:** message boxes with very long `details` and text boxes with very long text no longer take seconds to show; nothing to change.
- **Grids:** `FitColumn(column, "00:00:00")` replaces measured column widths, `AddSymbolColumn(symbol, tooltip, row => ..., isEnabled)` replaces own button columns (ReleaseUpdaterGui, ViewerForTelegram).
- **Loading toasts:** `using (var loading = UIStyles.Toasts.ShowLoading(this, "Loading...")) { await LoadAsync(); loading.Done("Loaded"); }` - own "please wait" labels and boxes can go. `position: ToastPosition.Center`, `size:` for the ring alone.
- **Sliders:** `trackBar.Step = 5` makes fixed steps. The thumb follows `UIStyles.Corners` - **square by default now**, also in `SeekBar` and `VolumeControl` (`bar.Slider.SetCorners(UICorners.Round)` looks as before).
- **VolumeControl:** hovering the mute button shows the slider's popup too; the symbol shows quiet, medium and loud (`Symbols.VolumeLow`, `VolumeMedium`).

### 2026-12-23 (Wednesday)

- **Titled lists:** `ShowItemCount` ("Files (12)") and `AddHeaderButton(UIStyles.Symbols.Add, "Add", action)` in the title bar - own rows of buttons above such a list can go.
- **ToggleSwitches:** the knob can be pulled with the mouse; the shape follows `UIStyles.Corners` - **square by default now** (`SetCorners(UICorners.Round)` looks as before).
- **Flow panels:** `panel.SetSpacing(8)` replaces the `Margin` on every control; `FlowLayoutPanels.CreateDark()`.
- **Tables (layout):** `table.SetColumns(TableSize.Percent(100), TableSize.Pixels(200), TableSize.Auto)`, `SetRows(...)` and `table.Add(control, column, row, columnSpan: 2)` replace the `ColumnStyles.Clear()` / `Add` lines.
- **Toasts:** `button: new ToastButton("Undo", () => ...)` puts a button into a toast - "Undo" after deleting, "Open" after saving.
- **Buttons:** `button.RunBusy(async () => ...)` shows a spinner while work runs; `button.AttachMenu(menu)` makes a menu button; buttons follow `UIStyles.Corners`; `Buttons.CreateSymbols(...)` puts several symbols on one button.
- **CheckBoxes:** `new CheckGroup(all, a, b)` is "select all". The box follows `UIStyles.Corners`: **square by default now** (`Slight` looks as before).
- **ComboBoxes:** `Placeholder`, `SearchAsYouType` (finds the text anywhere) and `AllowRemoveItems` (right click in the open list; save in `ItemRemoved`).
- **ContextMenuStrip:** `menu.Add("Delete", UIStyles.Symbols.Delete, Delete)` - entry, symbol in the theme color and action in one line.
- **Tables:** `grid.EmptyText`; `RememberColumnsKey` (DataGridView and ListView) keeps widths, order and sorting over restarts - call `RestoreColumns()` after filling rows that arrive later.
- **Dialogs:** `UIStyles.Dialogs.Confirm/Info/Warning/Error/AskYesNoCancel/Notify/Input` (replaceable in tests by `RecordingDialogService`), `MessageBox.ShowText`, `versionPanel.About = new AboutInfo { License, Link }`. `ProgressForm` shows in the taskbar; release notes are formatted. `window.CloseConfirmation = CloseConfirmation.ClickTwice` closes on the second click (instead of a question box).
- **GroupBox:** `ShowCheckBox` puts a check box in the title that locks the contents (`Checked`, `CheckedChanged`).
- **Number fields:** `UIStyles.NumericUpDowns.CreateOptional("any", min, max)` with `NullableValue` instead of a check box or a magic number for "none". Shift steps by ten.
- **Number fields, compact:** `UIStyles.NumericUpDowns.CreateStepper(min, max, increment, value)` shows "-", the number and "+" - instead of own pairs of buttons around a label.
- **Panels:** `UIStyles.Panels.CreateCentered(a, b)` / `CreateCenteredRow(a, b)` instead of a table of three rows and columns to center something.
- **Progress bars and rings:** `State = ProgressFillState.Error` / `Paused` instead of changing colors by hand and back; `Animated = true` lets the fill glide. (The ring with a percentage is `UIStyles.Spinners.CreateProgress…` with `IsIndeterminate = false`.)
- **Settings tables:** `table.CollapsibleSections = true` folds sections away; `row.Description = "..."` explains a setting in a quiet line under it - instead of own hint labels in extra rows.
- **Settings tables:** the texts of the left column can now be selected and copied, without any change in the program.
- **Radio buttons:** `UIStyles.RadioButtons.CreateGroupStandard(texts)` or `CreateGroupStandard<MyEnum>()` with `SelectedValue` - instead of creating, placing and connecting the buttons one by one and translating indexes into values.
- **Loading:** `using (UIStyles.Spinners.ShowOverlay(list, "Loading...")) { await ...; }` covers and locks a control, a page or the window - instead of own overlay panels and switching `Enabled` by hand.
- **Symbols as pictures:** `UIStyles.Symbols.ToImage(symbol, 16, color)` - instead of own icon files or drawing a character into a bitmap.
- **Tabs:** they can be dragged into another order (`TabMoved` to save it, `MoveTab` to restore it) and closed with a middle click - both on by default, so check where the order or the number of tabs matters. `SortTabs()` / `AllowUserToSortTabs` sorts them by name.
- **Search box and clear button:** `UIStyles.TextBoxes.CreateSearch(...)` with `SearchRequested` - instead of an own timer, magnifier and clear button around a text box; `ShowClearButton` on any box.
- **Read-only fields to copy from:** `SelectAllOnClick`.
- **Rounded fields:** text boxes, combo boxes and number fields are rounded with `UIStyles.Corners` like the buttons - check a program that already sets corners.
- **Divided view:** `UIStyles.SplitContainers.CreateStandard(rememberKey: "main.split")` instead of the standard `SplitContainer` or fixed columns; the user can drag the divider and it stays there.
- **ListView:** `EmptyText`. **Files out of lists:** `UIStyles.FileDrag.Enable(list, item => path, item => cleanName)` (ListView, ListBox, DataGridView) instead of own drag code with a temporary copy.
- **ListBox / TitledListBox:** `EmptyText`; `ShowCheckBoxes` (with `CheckedItems`, `ItemCheckedChanged`) instead of a `CheckedListBox`; `ItemPopup = item => new[] { new InfoPopupSection(title, text) }` instead of own hover code.
- **Status label:** `UIStyles.Labels.CreateStatus()`, then `status.Add(myValue, "Connected", UIStyles.Colors.Sets.Green)` and `status.State = myValue` - instead of an own colored label or dot.
- **Labels:** `UIStyles.Labels.CreateLink("Web page", url)` (or with an action) instead of `LinkLabel`. Cut label texts show the tooltip of the library by themselves.
- **Info popups** attached with `AttachTo` now also show when Tab brings the focus to the control. `UIStyles.InfoPopups.ReplaceToolTips = true` (in Program.cs) shows them in place of the tooltips; `TakeOver(myToolTip)` for your own ones.
- [ ] **ListView:** sorting keeps the groups; in `VirtualMode` header clicks and Ctrl+C no longer crash (sorting is the program's job there).
- [ ] `ListView`: group headers are readable on the dark theme; it acts by itself.
- [ ] **Look changes:** group boxes, cards, popups and toasts are square by default now. For the old rounded look set `UIStyles.Corners = UICorners.Round;` once at the start (windows are rounded then too).
- [ ] `PropertyTable`: single rows can be removed (`RemoveRow`) and inserted (`MoveRow(table.AddRow(...), before)`); code that rebuilds the whole table for one row can be simplified.
- [ ] `MessageBox` / `InputBox`: `owner` can be a UserControl; `FindForm()` calls made only for that can go.
- [ ] `MessageBox` with "Abort, Retry, Ignore" can no longer be closed with X or Escape. Code that counted on `Abort` from closing now gets it from the button only.
- [ ] `ListView`: rows and single cells show their own colors and fonts, and `GridLines` fit the theme. Check lists that set `ForeColor` / `BackColor` on cells and never saw it.
- [ ] `ListView`: rows can show icons (`SmallImageList` + `ImageKey` / `ImageIndex`, as in the standard list). Own drawing of icons in a `ListView` could be dropped.
- [ ] `ListView`: a right-aligned or centered column is now drawn that way (cells and header); it acts by itself. Check columns whose `TextAlign` was set and never seen.
- [ ] `CheckBox` / `RadioButton`: the size follows a text set later; it acts by itself. Own widths set again after a language switch can go.
- [ ] `PropertyTable`: the mouse wheel scrolls the table, an editor takes it only with the focus; it acts by itself. Own workarounds
  (ViewerForTelegram: combo boxes without the wheel) can go.
- [ ] Rounded windows: `UIStyles.Corners = UICorners.Slight` or `Round` once at the start (default square); `FormOptions.Corners` for one
  window. The controls follow later.
- [ ] Disabled buttons keep their picture and alignment; it acts by itself. A workaround of a program (an own paint handler, the image set again)
  can go.
- [ ] Windows can be docked to half a screen (Win+Arrow, drag to an edge), and Windows 11 offers its snap layouts over the maximize button; it acts by itself. Worth a try where a program sets `MaximumSize` or handles
  `WM_NCCALCSIZE` itself.
- [ ] `window.UseSizeFor("name", firstSize)` / `UseSizeFor(null)`: a size of its own per view. SmartRoutine can drop `PageSizeStore` and `ExecutionForm.PageSize.cs` (sizes saved
  there so far are lost once).
- [ ] `window.BusyReason = () => running ? "..." : null;` - one text for both places: closing asks "Close anyway?", and the updater does not update but shows the reason.
  ReleaseUpdaterGui can drop `ConfirmCloseWhileRunning` and the box in `PrepareForUpdate` (keep the saving there); its `OnFormClosing` calls the base first and returns on `e.Cancel`.

### 2026-12-22 (Tuesday)

- [ ] Own buttons in the title bar: `window.AddTitleBarButton(symbol, tooltip, click, atLeft: true)`. WViewer can drop `CreateTitleSettingsButton`.
- [ ] Fixed: a tab control with `EqualTabWidths` in a property table could be only 50 pixels high. If a project set a height or a
  work-around for this, it can go.
- [ ] A window that stutters or jitters while an edge is dragged: `options.HideContentWhileResizing = true` (or the property of the `AppForm`). The content is hidden while dragging and comes back when the mouse is let go. DealOrNoDeal can drop its `OnResizeBegin` / `OnResizeEnd` workaround.
- [ ] Self-review fixes, they act by themselves. Worth a look only where a program relied on the old behavior: `SettingsFile.Set` throws for a key holding `=` or a line break (or starting with `#`, ending in `[]`); `WebAddress.TryNormalize` refuses `john@example.com` without `mailto:`; an exception inside `InvokeIfRequired` now reaches the caller.
- [ ] Update check at the start: `updater.LastResult` for a button elsewhere (`window.AddUpdateButton(updater, updater.LastResult)`), `updater.AskOnStartup = false` for the button without the question, `versionPanel.CheckOnStartupAsync(updater)` for a `VersionPanel`. Replaces the own checks in LyricsSync, ViewerForTelegram, WViewer, SmartRoutine, ReleaseUpdaterGui.
- [ ] Casts of `UIStyles.ComboBoxes.CreateStandard / CreatePrimary` to the library `ComboBox` can go (ViewerForTelegram, WViewer); recompile.
- [ ] `MessageBox.AskSaveChanges(owner, message, title, saveText: ..., discardText: ...)` for own button texts (WViewer `ErrorNotification.AskToSave`).
- [ ] `EnableTextDragDrop(control, onDropped, acceptLinks: true, includeFiles: false)` where a box should not take files (WViewer address box).
- [ ] Selection in the accent without colored frame and header: `CreateReadOnlyStandard(accentSelection: true)` (ViewerForTelegram, own `SelectionBackColor` line).
- [ ] `SettingsFile.InAppData("settings.txt")` for a file that exists already (DealOrNoDeal); `Get("size", new int[0])` / `Set("size", new[] { w, h })` (SmartRoutine `PageSizeStore`, the old "w;h;max" text is read as `int[]` as it is).
- [ ] `AppForm.FitHeightTo(table, lockHeight: true)` is fixed: the own window sizing can go now (LyricsSync, `SettingsForm.ApplySourceRows`).

### 2026-12-21 (Monday)

- [ ] Own reader for dropped text, links and files (`DroppedTextReader`): `TextDragDropHelper.EnableTextDragDrop(control, onDropped, acceptLinks: true)` or `GetDroppedLink(e.Data)`.

- [ ] Own flag `isLoadingSettings` to tell the choice of the user from a language set while loading (`AppLocalization_LanguageChanged` in ReleaseUpdaterGui): `languageBox.LanguageChosen += ...`.

- [ ] Own `AddRow(..., 38, ...)` in every row: `table.RowHeight = 38` once. Own "table height plus 92 px" window sizing (`ApplySourceRows` in SettingsForm of ViewerForTelegram): `FitHeightTo(table, lockHeight: true)` after rows were shown or hidden.

- [ ] Own `dlg.VersionStrip.Controls.Add(updateButton)` / `SetChildIndex` / `Padding` code in the options window (`OpenSettingsAsync` in ViewerForTelegram): `dlg.AddUpdateButton(updater, pendingResult)`.

- [ ] Own search for the header strip and moving of a help button to the left (`PlaceHelpNextToThemeButton` in SettingsForm of ViewerForTelegram): `form.AddHeaderButton(help, atLeft: true)`.

- [ ] Own version text built from the assembly for a plain `AppForm` (`CreateOptions` in DealOrNoDeal): `options.ShowVersion = true`.

- [ ] Own `CellPainting` handler that removes `DataGridViewPaintParts.Focus` for a full-row selection, and own `ShowCellToolTips = false; = true` workaround before rows are removed: delete both, the grid does it.
      Own `SelectionBackColor = UIStyles.Colors.Primary`: use `UIStyles.DataGridViews.CreateReadOnlyStandard(colors: UIStyles.Colors.Sets.Primary)` - it follows the accent (it colors the frame and the header lines too).

- [ ] Own wheel-guard code on combo boxes in a scrolling page, own `DropDownWidth` measuring, own tooltip for a cut text: `WheelChangesSelection = false`, `AutoDropDownWidth = true`, `ShowClippedTooltip = true`
      (set them on any `UIStyles.ComboBoxes` box; they work on `LocalizedComboBox` too).

- [ ] Own "create, then attach the tooltip that follows the language": `UIStyles.Buttons.CreateSymbol(preset, () => Loc.S("add"))` and `UIStyles.ToggleSwitches.CreatePrimary(isChecked, () => ..., () => ...)`.
      Replaces `LocalizedControls.CreateSymbolButton` / `CreateToggle` and `CreateRoutineButton` (SmartRoutine).

- [ ] Own `if (InvokeRequired) { BeginInvoke(new Action(...)); return; }` blocks: `using ErikwnkWFUI.Helpers;` then `control.BeginInvokeIfRequired(() => ...)` or `InvokeIfRequired` (also safe when the window is disposed).
      Replaces the nine places in `MainForm.cs`, `DeckLyricsPanel.cs`, `AnalysisDetailsForm.cs` (LyricsSync); other projects have the same pattern.

- [ ] Own text comparison (accents, Levenshtein distance, similarity): `TextSimilarity.FoldDiacritics / Normalize / LevenshteinDistance / SimilarityRatio`.
      Replaces `TextNormalization.cs` (ReleaseUpdaterGui) and `TextSimilarity.cs` (LyricsSync).

- [ ] Own web address from typed text (adds https://, only http / https, refuses paths): `WebAddress.TryNormalize(text, out address)`, other schemes as further arguments.
      Replaces `TrackedSongLinks.Normalize` (ReleaseUpdaterGui) and `UrlValidationService` (SmartRoutine, ask for `"mailto", "ftp", "file"` where it takes them).

- [ ] Own "save changes?" question (Yes/No/Cancel with own texts and translation): `MessageBox.AskSaveChanges(owner)` returns `SaveChangesResult.Save / Discard / Cancel`.
      Replaces `ConfirmSaveStepChangesIfNeeded` / `AskToSaveChanges` (SmartRoutine) and the three-button question of `ErrorNotification.cs` (WViewer).

- [ ] Own tests of the translation tables (same keys in both languages, nothing empty, same placeholders, every key constant has a text): `Assert.Empty(AppLocalization.FindProblems(keys))` in one test.
      Replaces `LocalizationTests.cs` (SmartRoutine), `GameStringsTests.cs` (DealOrNoDeal).

- [ ] Own update check at the start (two `HttpClient`s, `AppUpdater`, button in the strip, `IsSkipped`, prompt, `ErrorLog`; "show only once per version"): `new AppUpdater(owner, repo) { RememberSkippedVersion = true,
      PromptOncePerVersion = true }` and `await updater.CheckOnStartupAsync(this)`; `updater.Dispose()` at the end. Replaces `CheckForUpdatesAsync` (DealOrNoDeal), `MainForm.Update.cs` (SmartRoutine),
      `CheckForUpdatesOnStartupAsync` + `LastNotifiedUpdateVersion` (LyricsSync), `CheckForUpdatesAsync` + `UpdateNotificationStore` (ViewerForTelegram).

- [ ] Own settings files and `%AppData%\<program>` folders: `ErikwnkCore.SettingsFile.InAppData("name")` (`Get<T>` / `Set` / `GetList` / `Changed` / `Save`, atomic, unknown keys kept),
      `AppData.Folder(sub)`, `KnownFolders.Downloads`. Replaces `AppDataStore` / `GameSettings` / `GameHistory` (DealOrNoDeal), `ViewSettingsStore` (WViewer: a new setting is a key now, not a line number),
      `AppSettings` (LyricsSync), the JSON/line stores of ReleaseUpdaterGui where a flat file is enough, `RoutineRepository` / `PageSizeStore` / `EmbeddedBrowser` folders (SmartRoutine), `AppPaths` (ViewerForTelegram).

- [ ] Own atomic writing (temp file, then move; `.damaged` copy of an unreadable file): `ErikwnkCore.AtomicFile.WriteAllText` / `WriteAllLines` / `WriteAllBytes`, `KeepDamaged`.
      Replaces `AtomicFile.cs` (ReleaseUpdaterGui), `WriteAtomic` (LyricsSync), `XmlFile.cs` (WViewer), the temp-file code of `AppDataStore` (DealOrNoDeal).

- [ ] Windows go back to their place when a monitor that failed is there again: `AppForm` does it by itself (`FormOptions.RestorePlaceAfterMonitorChange`,
      on by default; with `RememberBoundsKey` also between runs). To do in every project: give each long-lived window (main window, tool windows) a
      `RememberBoundsKey` (one name per window) if it has none, and remove own code for it (WViewer: `WindowPlaceMemory` and the timers); a window that is
      not an `AppForm` gets nothing by itself. Check with a real monitor that goes off and on.

### 2026-12-20 (Sunday)

- [ ] Own flat symbol buttons (no outline, no fill, quiet fill under the mouse; look re-applied on a theme or state change):
      `UIStyles.Buttons.CreateSymbol(..., flat: true)`, `CreateToggleSymbolStandard(..., flat: true)`, `CreateToggleSymbolPrimary(..., flat: true)`. A toggle whose unchecked state needs its
      own color (`ShowState` fought it): `colorsOff`.

### 2026-12-18 (Friday)

- [ ] **Changes by itself:** the frame of a `ListBox` stays right while the list is resized.

## Checked up to

| Project | Library commit | Date | Note |
|---|---|---|---|
| LyricsSync | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; square look, `SplitContainer`, `RunBusy`, About on the window; `ShowText` not used; `SettingsFile` later |
| SmartRoutine | `523462f` | 2026-12-26 | ItemPopup with ItemPopupShowAlways replaces the own hover code; popup is neutral now (wish: colors) |
| ReleaseUpdaterGui | `523462f` | 2026-12-26 | typed factories, casts removed; ErikwnkCore `a8ed78b` |
| ViewerForTelegram | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; About on the window, typed factories; chat box checked (24 px, text in line); ShowText colors not used |
| DealOrNoDeal | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; `FormOptions.About`, factory cast removed; BusyReason, Dialogs.Confirm; own resize workaround kept |
| WViewer | `523462f` | 2026-12-26 | typed factories, casts removed; real monitor test still open |
