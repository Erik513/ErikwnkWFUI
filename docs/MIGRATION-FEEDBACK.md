# Findings of the project migrations

The chats that move a project to the new ErikwnkWFUI (see `MIGRATE-A-PROJECT.md`) write here what is wrong, missing or surprising **in the
library**: one bullet each - what, where (file:line in the project), what would help. The chat of the library reads this file, fixes the
library, updates `MIGRATION.md` and `CHANGELOG.md` and answers under the project. **This file holds only todos**: what is fixed and taken over
by the project is deleted (git keeps the history).

## Todo in the library

Decided, to build next:

- (nothing at the moment)

Wishes, design first (second round):

- **Injectable dialog service** (ReleaseUpdaterGui): `MessageBox.Show`, `ToastForm.ShowToast`, `InputBox.Show` are static and cannot be replaced in a test; a program needs an interface per window just to test its controller (about 25 forwarding members). Idea: `UIStyles.Dialogs` / `IDialogService` with a real default and a recording test double; `AppUpdater.CheckForUpdateAsync(..., Form owner)` needs a real `Form` (overload with `IWin32Window` or none).
- **Marker for library controls** (SmartRoutine): the factories hand out plain `Button`, `Label`, `Panel`, `PictureBox` ... with a look attached, so an audit by runtime type cannot tell them from hand-made ones. Idea: `IStyledControl` / `IsLibraryControl` set by every factory, or a documented list of the factories that return plain types.
- **Audio session identity** (SmartRoutine, also ViewerForTelegram / WViewer): sound from a WebView2 shows the logo of `msedgewebview2.exe` in the Windows volume mixer. Idea: `FormOptions.AudioSessionIdentity` or `UIStyles.AudioSessions.UseAppIdentity(displayName, icon)`: find the audio sessions of the program and its child processes (`IAudioSessionManager2`, `IAudioSessionNotification` or a short timer for new ones), set `SetDisplayName` / `SetIconPath`; never touch other programs. Optional: fill the media panel (`navigator.mediaSession`) when the page sets none.
- `ClearRows` could leave an editor whose drop-down is open until it is closed (needs a test on the real screen).
- `SelectAllOnClick` for a read-only text field that is there to be copied (ViewerForTelegram does it with a `Click` handler); build if wanted.
- **`PropertyTable` label column** (WViewer): about 110 px wide, a longer label does not fit (no wrap, no ellipsis) - wish: wrap or ellipsis with the full text as tooltip, or a width that follows the longest label.
- **Building blocks WViewer made itself** (candidates, not bugs; code in `WViewer/UI/Controls/Library/`): `LibraryToolbar` (search box, sort `ComboBox` and add button above a list), `ConfirmBar` (a question with Delete / Cancel inside the page), `QuickLinkRow` (list row with a grip, Ctrl+Up/Down and a fitting cursor), `PresetTile` (owner-drawn card with "active" highlight, menu, drag to sort), `LayoutPicker` (grid of small layout pictures to choose from), `ViewSlotIcon` (picture of a grid with one place marked, draggable to swap places), `SiteLogo` (logo of a site in front of a text box, drawn from the address in it), `InfoIcon` (info symbol with a popup; same as the wish "Info symbol as one control"), `AddressHighlight` / `DropCover` (frame that shows a text box or an area as the drop target while a link is dragged over it), `CellHandle` (small handle at the edge of an area that slides a panel in). Judge by general usefulness.
- **Drag a text out of a text box / swap between two boxes** (WViewer, see its section): not built.

Later (the user, 2026-12-17: "we do that some other time"), from LyricsSync - details in git (`bb5961b`):

- Settings file (ErikwnkCore): `SettingsFile.InAppData("name")` with `Get` / `Set` / `Save`, atomic, unknown keys kept. M. (ReleaseUpdaterGui needs it too, 2026-12-17: `ReleaseUpdater.Data/Storage/AtomicFile.cs`, `JsonFile.cs`, `JsonSettingsStore.cs` - typed load of a whole object, damaged file gives the defaults, snake_case names of existing files must stay possible.)
- Change a view without flashes: `UIStyles.Transitions.CrossFade(host, change)` and `UIStyles.Forms.UpdateWithoutDrawing`. M.
- Image view: fitted without distortion, the old picture fades into the new one. S-M.
- Animations and transitions as a whole (section under LyricsSync): morph, rearranging boxes, full-screen zoom, slide / ease helper.
- Compact stepper "< +0.5 s >"; themed `SplitContainer`; stat tile; accent color from a picture.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

Library state 2026-11-08 that every project may take over (nothing is required; own code can go): themed edit menu in text boxes (`ThemedContextMenu`), lists and grids keep the selection on a click on a control that takes input (a `DeselectOnOutsideClick = false` that only guarded against this can go), `PropertyColumn.CenterControl()`, the mute button of `VolumeControl` follows its colors, `AudioVolumeSnapshot` and the `IAudioVolume` rules in ErikwnkCore (commit `974abab`). Details in `CHANGELOG.md` / `MIGRATION.md`.

Library state 2026-12-17, relevant for every project (details in `CHANGELOG.md`):

- **Looks different by itself:** the formerly blue button presets (`Edit`, `Refresh`, `Login`, `Sync`, `Download`,
  `Upload`, `Share`, `Send`, `Info`, `Help`, `Mail`, `Calendar`, `Link`, `Globe`) are in the accent color; the switches
  of `CreateStandard` are light while on (dark theme).
- **Fixes without a code change:** pressed buttons with a bright accent, cut descenders on low text buttons.
- **Own code that can go:** combo box item classes with translated texts (`ComboBoxes.CreateLocalizedStandard<T>`),
  tooltip handling on a language change (`UIStyles.LocalizeTooltip`), flags against events while setting a switch
  (`SetCheckedSilently`), own info / warning symbols (`Labels.CreateInfoSymbolStandard`), toggle and symbol-and-text
  buttons (`Buttons.CreateToggleSymbolStandard`, `CreateSymbolTextStandard`), opening folders and links
  (`UIStyles.Shell`), DPI scaling (`UIStyles.Scale`), filling the last list column (`ListView.StretchLastColumn`),
  equal tab widths (`TabControl.EqualTabWidths`), bringing the running instance forward
  (`UIStyles.Forms.BringRunningInstanceForward`), F11 / Escape (`FormOptions.FullScreenKeys`).

### DealOrNoDeal

Migrated and finished.

- **Skipped update version (answered by the library 2026-11-08):** `AppUpdater.RememberSkippedVersion = true` (off by default): the combined `CheckForUpdateAsync(version, timeout, owner)` then shows "Skip this version", keeps the version in `%AppData%\ErikwnkWFUI\<program>\skipped-update.txt` and does not ask again for it (a newer one asks again). Silent flow: `updater.IsSkipped(result)`; `ForgetSkippedVersion()` takes it back; the update button of `VersionPanel` stays and always asks. In the project: delete `SkippedUpdateVersion` (`DealOrNoDeal.cs:386-394`, `GameSettings.cs:38,79,97`), set the switch, and skip your own `ShowUpdatePromptAsync(..., allowSkip: true)` when `IsSkipped(result)`.

### LyricsSync

State 2026-12-21 (library `8d5be01`). Open: the block below. The flat symbol buttons and `colorsOff` are in use on the lyrics panel.

#### Animations and transitions: take the logic of LyricsSync (2026-12-16)

On the user's todo for the library; LyricsSync is built on it and its code can be the starting point. This also moves the morph and the grid rearrangement, first rated as project-specific, into the proposal. Paths in `src/LyricsSync.WinForms/`.

- **Cross-fade on a view change** - `Transitions.cs` (`CrossFade`): picture before, change, picture after, an overlay blends and removes itself.
- **Morph with a shared element** - `Transitions.cs` (`Morph`): the old view fades out, one picture (a cover) glides to its new place and size while the new view fades in. Generic form: `Morph(host, change, picture, fromBounds, toBounds)`.
- **Rearranging boxes** - `DeckTransition.cs`: content out, boxes glide (a new one grows in from its edge, a leaving one shrinks out), content in; a box that only changes its content skips the move. Generic form: pass the child controls with their frame look.
- **Zoom to and from full screen** - `ZoomTransitionForm.cs`: content out, the empty box grows or shrinks, the real window fades in at the target.
- **Small ones** - image cross-fade (`CoverImageControl.cs`), a control gliding to a new place (`DeckLyricsPanel.cs`, `StepTimingSlide`), ease in-out (`Transitions.Ease`).

What it took to get them clean (worth building in):

- Hold drawing back (`WM_SETREDRAW`) while the view is rebuilt and paint the first overlay frame at once; a panel that becomes visible otherwise flashes its background.
- The overlay has to stay in front when the host reorders its children; on a `TableLayoutPanel` it has to live outside (on the form), or it takes a cell.
- A picture by `Control.DrawToBitmap` has overlapping children in reverse order (`ControlSnapshot.cs`; `UITesting.Render` is fixed, a snapshot for running programs is still missing).
- **Never stretch content while it moves** (the user, 2026-12-16: it looks distorted and unprofessional; holds for every animation): fade the content out, move or size the empty box, fade the content in. A single picture that keeps its aspect (the cover) may move. This also made the zoom cheap: scaling a screen-sized picture had cost over 50 ms a frame with GDI+.
- No animation for the first appearance, and a second request while one runs is ignored or finishes the first.
- Follow the Windows setting "animations off" (`AnimationSettings`); LyricsSync does, and has its own switch besides (`Transitions.Enabled`).

### ReleaseUpdaterGui

Migrated and checked on the real window (2026-11-06 / 07). Nothing open for the project; open for the library: the dialog service above.

Handled 2026-12-16 (library):

- **`UITesting.Render` left the title bar incomplete:** fixed - logo and caption buttons are in the picture of a window that was never shown.

#### Vorschläge zur Erweiterung (proposals, 2026-12-17)

Sorted by general use. Paths in `ReleaseUpdaterGui/`. Effort S / M / L.

**Answered 2026-12-17:** built are the first-fitting seven: text buttons as wide as their text, `CreateButtonRow`,
`UIStyles.Debounce`, `UIStyles.Clipboard`, `Shell.OpenFile`, `Icons.LoadEmbeddedIcon`, labels in the middle of a
`PropertyTable` row. Later: a symbol button per grid row, a table from the clipboard or CSV. Not built: the rest
(too special, or a few lines in the program).

- **A text button as wide as its text** - `SpotifyClientIdHelpForm.cs` (`CreateButtonRow`): fixed sizes, "Copy URI and open dashboard" and its German text were cut off and the width was raised by hand twice. Idea: `UIStyles.Buttons.CreateStandard(text, tooltip, size: null)` measures the text (plus padding, scaled), and follows a change of `Text`. S. Recommended.
- **Row of buttons at the foot of a window** - built five times with fixed column widths (`MainForm.Layout.cs`, `UnreleasedSongsForm.cs` `BuildUi` "count x width + 16", `LinkForm.cs`, `ImportColumnsForm.cs`, `SpotifyClientIdHelpForm.cs`). Idea: `UIStyles.FlowLayoutPanels.CreateButtonRow(right: ..., left: ...)` - height, spacing and scaling done, one button may stand at the left. S-M. Recommended.
- **One symbol button with two different actions** - `SymbolToggle.cs` (sign in / out, start / stop): two presets, two tooltips, two accessible names, on top of `SetPreset`. `ToggleSymbolButton` is one symbol on / off and does not fit. Idea: `UIStyles.Buttons.CreateSwitchSymbolStandard(first, second, Func<string> firstText, Func<string> secondText, size)` with `ShowSecond`; texts follow the language. S. Recommended.
- **Run an action once after the last call (debounce)** - `DelayedAction.cs` (settings written when a number box has settled; `Flush` on closing). Idea: `ErikwnkCore` or `UIStyles.Debounce(action, ms)` returning `Schedule` / `Flush` / `Cancel`. S. Recommended.
- **Web address from typed text** - `ReleaseUpdater.Core/Services/TrackedSongLinks.cs` (`Normalize`: adds `https://`, only http / https, rejects paths, spaces, no host). `Shell.OpenUrl` takes only a complete address. Idea: `ErikwnkCore` `WebAddress.TryNormalize(text, out address)`. S. Recommended.
- **Clipboard that does not throw** - `UnreleasedSongsForm.cs` (`PasteFromClipboard`: `ExternalException` while Excel holds it, plain text and HTML), `SpotifyClientIdHelpForm.cs` (`CopyText` with a toast). The library has this inside (grids, list view). Idea: public `UIStyles.Clipboard.TryGetText(out text, TextDataFormat)` / `TrySetText(text, owner, toast: true)`. S. Recommended.
- **Open a file with its program** - `ReportLauncher.cs` (HTML report: missing / failed). `Shell` has `OpenFolder` and `OpenUrl` only. Idea: `UIStyles.Shell.OpenFile(path, owner)`. S. Recommended.
- **Embedded window icon** - `MainForm.cs` (`LoadWindowIcon`): `Icons.LoadEmbedded` gives an `Image` only. Idea: `UIStyles.Icons.LoadEmbeddedIcon(assembly, name)`. S. Recommended.
- **Editor labels of a `PropertyTable` row centered** - `MainForm.Layout.cs` (`CenterPropertyTableText`): a `Label` given as an editor (a status text) keeps its own alignment and margin, the row label is centered. Idea: `ConfigureEditorControl` treats a `Label` like the other editors (fill, `MiddleLeft`, no margin). S. Recommended.
- **A symbol button per grid row** - `UnreleasedLinkColumn.cs` (link column: painted symbol, dim without a value, cell value stays the link for copying, tooltip per row, click / Ctrl+click, not in the new row). Idea: `DataGridView.AddSymbolColumn(symbol, property, isDimmed, tooltip, activated)` in the look of the delete column. M. Recommended.
- **`InputBoxForm` with a further button** - `LinkForm.cs` is an input box with validation plus "remove" (red trash) at the left and symbol buttons. `Validator`, `Hint` and `ErrorText` are there already. Idea: `AddButton(preset, tooltip, result)` and symbol OK / Cancel. S. Recommended.
- **Table from the clipboard or a CSV file** - `ReleaseUpdater.Core/Services/TrackedSongsTransfer.cs` (`ParseClipboardText`, `ParseClipboardHtml` with the address behind a hyperlink, CSV with quotes and delimiter detection), `ImportTable.cs`. Idea: `ErikwnkCore` `TextTable.FromClipboard(text, html)` / `FromCsv` / `ToCsv`. M. Recommended for text and CSV.
- **Dialog "which column is what"** - `ImportColumnsForm.cs`: a choice above each column over sample rows, each role once, header row dimmed. Idea: `UIStyles.Forms.CreateColumnMappingStandard(rows, roles)`. M. Worth it once a second program imports tables.
- **Read and write `.xlsx` / `.docx` tables without packages** - `TrackedSongsXlsx.cs`, `TrackedSongsDocx.cs`, `OfficeXml.cs` (no DTD, size limit, merged cells, hyperlinks). Idea: an own part of `ErikwnkCore` on the `TextTable` above. L. Not recommended until a second program needs it.

#### Taken over on 2026-12-17 (library `1c1324a`): what did not fit

**Answered 2026-12-17:** built: a button with `isIcon: true` and no size is measured too (more than one character), and a
left control of `CreateButtonRow` that is docked to fill takes the free room (`ImportColumnsForm.cs` can use it). Not
built: a quiet `Shell.OpenFile` and telling an empty clipboard from a held one.

- **A text button with `isIcon: true` and no size** comes out as a square that shows one letter ("U" of "URI kopieren ..."): only `!isIcon` buttons are measured. The program had used `isIcon` for a larger text and dropped it in that dialog. Idea: measure every button whose text is longer than one text element.
- **`Shell.OpenFile`** not used for the HTML report: it always tells in its own box; the program says "no report yet" quietly in its status line. Idea: an overload that only returns the reason.
- **`Clipboard.TryGetText`** not used for pasting: false means empty as well as held by another program; the program tells the user to try again in the second case.
- **`FlowLayoutPanels.CreateButtonRow`** not used in `ImportColumnsForm.cs`: at its left stands a hint that must fill the free width; the left control only gets its own size.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05); checked up to `8d5be01` (2026-12-21), not released since. Open for the library: the wishes above and:

- **Answered 2026-12-21:** the memory learns only what the user does (end of a drag or resize, maximize / restore); a size set in code is not learned, and the place at the close is kept too, so the next start is as before. You can try `RestorePlaceAfterMonitorChange = true` on `ExecutionForm` again. (Was: **Place memory for a window whose size the program changes itself** (`SmartRoutine/UI/Forms/ExecutionForm.cs`, `CreateOptions`): `RestorePlaceAfterMonitorChange` learns every place that stays a second, also one the program set (a mini player of 300x44 px, a size chosen per web page), and at the next start that place wins over `RememberBoundsKey`. The window sets it to `false`. Idea: ignore changes that happen in code (a flag the program sets around its own resize, or learn only after `WM_EXITSIZEMOVE`), or let the program say which places count.)

Deliberately kept as own code (nothing to do in the library, so that a later check need not ask again):

- Starting folders, documents and web pages (`Logic/Services/RoutineService.cs`): errors belong into the execution window, not into a box of the library.
- `Shell.OpenFile` for the document step: it refuses scripts and shortcuts, which a routine may open on purpose.
- `ExternalLinkPolicy`: the check has to be silent.
- `_isLoadingStep` in the editor: it guards more than the switches, so `SetCheckedSilently` does not replace it.
- The relative time (`DateTimeHelper`).

### ViewerForTelegram

Migrated, released as 1.3.0; checked up to `8d5be01` (2026-12-21), not released since. Open for the library: the audio session identity above (also WViewer) and:

- **Deferred: a color of its own per theme** (`UI/AppSurfaces.cs`): the row of the playing track has other colors on the dark and on the light theme. Wish: give one control a color for each theme that follows a change; the own class stays until then.

### WViewer

Migration in progress (WFUI `b89941a`, collected in `WViewer/LIBRARY-ISSUES.md`).

Fixed in the library 2026-12-08, for the project: ErikwnkCore - the update swap tries again while the exe is locked (`Move-Item -ErrorAction Stop`); `AppUpdater.BeforeUpdate = owner => ...` is asked after "Update now" and before the download (false: nothing happens, `UpdateOutcome.Cancelled`) - ask to save the changed preset there. Both must be in the 1.0.0 build.

Handled 2026-12-14 (library, not pushed):

- **`TextField` placeholder cut off after the box grows**: could not be reproduced in tests (widened box, width set before the handle, `TableLayoutPanel`, page shown later; net8 and net48 - the hint area and the window above the box always reached the new width). Hardened anyway: `ApplyInnerMargin` sets the margins before the window above the box measures the hint, and a size change fits that window once more when the messages are through. Four tests guard it. Keep `PlaceholderRefit` until the project checks it on screen without.
- **Dialogs and toasts behind a `TopMost` owner**: fixed. `AppForm` (in `OnLoad`) and every popup / toast (in `OnVisibleChanged`) become `TopMost` when their owner is - also when their handle existed before the owner was set. `MainForm.TopMost.cs` and the `RaiseToasts` part of `ToastNotification.cs` can go once the project has checked it.
- **`InvalidOperationException` when a `TextField` is disposed, debugger attached**: not reproduced (a box with auto-complete, removed first, form disposed first, `CheckForIllegalCrossThreadCalls = true`; the plain `TextBox` does the same without a problem). Nothing changed; probably WinForms - keep `SafeDispose`.
- **Dark box at the right edge in an `AutoScroll` panel**: not reproduced (20 boxes scrolled into view, pixels of the right edge checked). Nothing changed; keep the workaround.
- **`ComboBox.PreferredSize` smaller than its height**: not a library fault - a plain WinForms `ComboBox` reports the same sizes (the library box is the same as the standard one). Keep the minimum row height.
- **A failed update swap is silent**: fixed in ErikwnkCore - `SelfUpdater.CanReplaceCurrentExe()`; `DownloadAndPrepareUpdateAsync` does not download when the folder of the exe cannot be written to, and `AppUpdater` says so in the progress window ("...cannot update itself. Opening the release page instead.") and opens the release page.
- **`Symbols.ExitFullscreen`**: built 2026-12-15 (`\uE73F`) with `Buttons.Presets.ExitFullscreen`; the project can drop its `BackToWindowSymbol` constant in `CellToolbar.cs` and switch with `Buttons.SetPreset(Presets.Fullscreen / Presets.ExitFullscreen)`.
- **Pressed standard button with the black/white accent**: fixed 2026-12-14 - with an accent of little saturation (black, white, gray) the pressed fill is a shade of the resting fill, darker on the light theme and lighter on the dark one; a colored accent is unchanged. Nothing to do in the project.
- **Drag a text out of a text box / swap between two boxes** (wish): not built - a design decision (what is dragged, the caret in `WM_LBUTTONDOWN`); keep `LinkDrag.cs`.

Checked by the project 2026-12-16 (WFUI `e36b7d6`), no new findings: `AppUpdater.BeforeUpdate` played through ("Update now", question, cancel: `UpdateOutcome.Cancelled`, window stays open); `Buttons.Presets.Fullscreen` / `ExitFullscreen` in use; `PlaceholderRefit` removed - text fields that grew show the same pixels with and without it (offscreen renders); `MainForm.TopMost.cs` and `RaiseToasts` already removed.

- **Answered 2026-12-17:** the info symbol is brighter under the mouse. Popup transparency and delay stay fixed (nobody
  needs to choose them yet).

Checked by the project 2026-12-18 (WFUI `7ebc5f5`): tooltip of the swap symbol with `LocalizeTooltip`, the "add" buttons of the library pages with
`CreateSymbolTextStandard`. Nothing missing. Deliberately not taken over:

- `FlowLayoutPanels.CreateButtonRow`: puts Save / Cancel at the right; the editors keep them at the left, under the fields.
- Text buttons as wide as their text: the project keeps its own width (at least 100 px, more room beside the text).
- `UIStyles.SystemLanguage` (English stays the default), `FullScreenKeys` (F11 enlarges a single view), `DragToMove` (the title bar comes back at the top edge),
  `LoadEmbeddedIcon` / `UIStyles.Scale` (the existing code is enough).
- **Built 2026-12-21 (from your description):** `AppForm.RestorePlaceAfterMonitorChange` (on by default) - you can remove `WindowPlaceMemory`, the timers and the
  monitor events and keep only a call that switches it off, if you want that. Your five weak points: (1) race - `WM_DISPLAYCHANGE` in `WndProc` marks the change early, and a
  place is only learned for the monitors it was moved on; (2) the places are kept in `<key>.places.txt` next to the bounds file (with `RememberBoundsKey`) and win at the next start;
  (3) the key is the exact bounds, then the device names as a fallback (per-monitor DPI not tried); (4) `MonitorSettleTime`, `MonitorRestoreDelay`, `MonitorRestoreAttempts`;
  (5) `WM_ENTERSIZEMOVE` / `WM_EXITSIZEMOVE` - a drag is learned when it ends, also right after a change. Please try it with the real monitor and report.
- **Taken over 2026-12-21 (WFUI `c0f1351`):** `WindowPlaceMemory`, the timers and the monitor events are removed from WViewer; `RestorePlaceAfterMonitorChange` is on by
  (default). Build and 186 tests pass. **Not tried with a real monitor** (the project chat cannot switch a monitor off): please try on the machine with the failing
  monitor - off, on, also maximized and with another resolution - and report. Note: the main window uses `RememberBoundsKey = "Main"` (places kept between runs); the
  windows opened by a preset have the key set to null, so they keep their places in memory only.
- No use for now: `Debounce`, `Clipboard`, `Shell.Open...`, `CreatePath`, tab / list / progress additions, lockable password, `SeekBar`, microphone.
