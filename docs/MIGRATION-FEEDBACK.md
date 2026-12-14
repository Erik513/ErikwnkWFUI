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
- **Tooltips that follow the language** (SmartRoutine): `CreateSymbol` / `ToggleSwitches.Create*` overloads with `Func<string>` tooltips (or `UIStyles.LocalizeTooltip(control, Func<string>)`); `ProgressForm.CancelButtonText` as `Func<string>`.
- **Info symbol as one control** (SmartRoutine): `UIStyles.Labels.CreateInfoSymbol(Func<string> title, Func<string> text)` - popup on hover, hides on leave, follows theme, language and "another program in front".
- `ClearRows` could leave an editor whose drop-down is open until it is closed (needs a test on the real screen).
- `SelectAllOnClick` for a read-only text field that is there to be copied (ViewerForTelegram does it with a `Click` handler); build if wanted.
- **Switches and combo boxes set from code** (WViewer, noted 2026-12-14): `ToggleSwitches.CreateStandard` needs the tooltip twice (value and `Localize`), size 44x24 and left anchor every time - wish: an overload with `Func<string>` texts and a default size (same wish as "Tooltips that follow the language"); setting a `ToggleSwitch` / `ComboBox` from code raises the changed event - wish: `SetCheckedSilently` / `SetSelectedSilently`.
- **`PropertyTable` label column** (WViewer): about 110 px wide, a longer label does not fit (no wrap, no ellipsis) - wish: wrap or ellipsis with the full text as tooltip, or a width that follows the longest label.
- **Building blocks WViewer made itself** (candidates, not bugs; code in `WViewer/UI/Controls/Library/`): `LibraryToolbar` (search box, sort `ComboBox` and add button above a list), `ConfirmBar` (a question with Delete / Cancel inside the page), `QuickLinkRow` (list row with a grip, Ctrl+Up/Down and a fitting cursor), `PresetTile` (owner-drawn card with "active" highlight, menu, drag to sort), `LayoutPicker` (grid of small layout pictures to choose from), `ViewSlotIcon` (picture of a grid with one place marked, draggable to swap places), `SiteLogo` (logo of a site in front of a text box, drawn from the address in it), `InfoIcon` (info symbol with a popup; same as the wish "Info symbol as one control"), `AddressHighlight` / `DropCover` (frame that shows a text box or an area as the drop target while a link is dragged over it), `CellHandle` (small handle at the edge of an area that slides a panel in). Judge by general usefulness.
- **Drag a text out of a text box / swap between two boxes** (WViewer, see its section): not built.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

Library state 2026-11-08 that every project may take over (nothing is required; own code can go): themed edit menu in text boxes (`ThemedContextMenu`), lists and grids keep the selection on a click on a control that takes input (a `DeselectOnOutsideClick = false` that only guarded against this can go), `PropertyColumn.CenterControl()`, the mute button of `VolumeControl` follows its colors, `AudioVolumeSnapshot` and the `IAudioVolume` rules in ErikwnkCore (commit `974abab`). Details in `CHANGELOG.md` / `MIGRATION.md`.

### DealOrNoDeal

Migrated and finished.

- **Skipped update version (answered by the library 2026-11-08):** `AppUpdater.RememberSkippedVersion = true` (off by default): the combined `CheckForUpdateAsync(version, timeout, owner)` then shows "Skip this version", keeps the version in `%AppData%\ErikwnkWFUI\<program>\skipped-update.txt` and does not ask again for it (a newer one asks again). Silent flow: `updater.IsSkipped(result)`; `ForgetSkippedVersion()` takes it back; the update button of `VersionPanel` stays and always asks. In the project: delete `SkippedUpdateVersion` (`DealOrNoDeal.cs:386-394`, `GameSettings.cs:38,79,97`), set the switch, and skip your own `ShowUpdatePromptAsync(..., allowSkip: true)` when `IsSkipped(result)`.

### LyricsSync

Migrated (2026-11-10): builds with 0 errors and 0 `CS0618` warnings, 283 tests green. Waiting for the user to look at the three windows (main, settings, analysis) and for the commit.

- **`UIStyles.Buttons.CreateBrowse` is gone and not listed in `MIGRATION.md`** (`SettingsForm.cs:117`, `CreateBrowse("Open lyrics cache folder", new Size(30, 24), true)`): the project replaced it with `CreateSymbol(Presets.Browse, tooltip, size)`. What would help: add `CreateBrowse` to the "Gone (no alias)" table with this replacement. The old call also took a `bool` (third argument); it is not clear what it did.
- **Aliases for the clashing names (`Panel`, `TableLayoutPanel`, `ComboBox`, `CheckBox`) are easy to get wrong:** a first fix in the project pointed them at `ErikwnkWFUI.Controls` (CS0029/CS0266 followed); the factories return the `System.Windows.Forms` types. Section 1 of `MIGRATION.md` is correct, but it is easy to read only the first half ("write the full name or an alias"). What would help: one sentence in "Names that clash" - "point the alias at `System.Windows.Forms` when the value comes from a `UIStyles....Create...` factory".
- **`StyledFormType.Settings` -> `CreateSettings` also turns on `CloseOnEscape`** (`SettingsForm.cs:32`): the settings window of the project now closes on Esc. Fine for the project, but `MIGRATION.md` section 2 does not mention it.
- **Second round (2026-11-11), library controls everywhere:** labels, panels, table layouts, buttons, text boxes and list views of all three windows now come from `UIStyles`; `MarqueeLabel` became a `ScrollingLabel` with `LabelScroll.BackAndForth()`, the own progress strip a `SlimProgressBar` (text above the strip, own colors). Checked by rendering the windows off-screen in both languages. Still standard controls, no library counterpart found: `PictureBox` (small warning icon in `DeckLyricsPanel.cs`) and `SplitContainer` (`AnalysisDetailsForm.cs`). Also: `UIStyles.Panels.Create...` and `UIStyles.Labels.Create...` fill or size themselves by default, so a project that positions controls by `Bounds` has to reset `Dock`/`AutoSize` after the call; one sentence in `MIGRATION.md` would help.

### ReleaseUpdaterGui

Migrated and checked on the real window (2026-11-06 / 07). Nothing open for the project; open for the library: the dialog service above.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05). Open for the library: the wishes above. To look at by the user: disabled items of a `ListBox` in the light theme (colors follow the theme since 2026-11-05).

Second round of the project: `FormOptions.RememberBoundsKey` for the main window.

### ViewerForTelegram

Migrated, released as 1.3.0. Open for the library: the audio session identity above (also WViewer).

- **Seek control and time display (answered by the library 2026-11-08):** `UIStyles.SeekBars.CreateStandard(colors, size, showTime, target)` / `CreatePrimary(size, showTime, target)` make a `SeekBar`: a `TrackBar` over `Duration` with the time beside it ("0:00 / 3:07", "1:03:05" from one hour on, "-:- / -:-" and a disabled bar while the length is unknown). `Position` from code (timer) moves it, is ignored while the user drags (`IsDragging`) and raises nothing; `PositionChanged` only from the user (drag with a time popup, click, arrow keys by `SeekStep` = 10 s, Page keys 30 s, wheel). `Target = player` couples an `IAudioPosition` (new in ErikwnkCore: `Position`, `Duration`, `PositionChanged`; ready-made `AudioPositionState`). `UIStyles.FormatTime(TimeSpan)` for the duration column of a list. In the project: replace `_seek` + `_time` + `Fmt` / `UpdateTime` / `SetPosition` in `PlayerPanel.cs` by one `SeekBar`, let `AudioPlayer` implement `IAudioPosition` (or hold an `AudioPositionState`), use `UIStyles.FormatTime` for `TrackFormat.Duration`. `UI/AppSurfaces.cs` stays (colors per theme).

Second round of the project: `CodeInputForm` / `CloudPasswordForm` -> `InputBox`; `SettingsForm` -> `OptionsForm`; `CreatePassword` for `api_hash`; `RememberBoundsKey`; `RememberAppearance`.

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
