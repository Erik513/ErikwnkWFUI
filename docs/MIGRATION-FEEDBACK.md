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
- **Tooltips that follow the language** (SmartRoutine): `CreateSymbol` / `ToggleSwitches.Create*` overloads with `Func<string>` tooltips (or `UIStyles.LocalizeTooltip(control, Func<string>)`); `ProgressForm.CancelButtonText` as `Func<string>`. (Also LyricsSync, 2026-12-16: a `UIStyles.Localize(button, b => UIStyles.Buttons.UpdateTooltip(b, Loc.S(..)))` pair at about a dozen places.)
- **Info symbol as one control** (SmartRoutine): `UIStyles.Labels.CreateInfoSymbol(Func<string> title, Func<string> text)` - popup on hover, hides on leave, follows theme, language and "another program in front". (Also LyricsSync, 2026-12-16, as a warning variant: a `PictureBox` with a drawn triangle and its own tooltip, `DeckLyricsPanel.cs`.)
- `ClearRows` could leave an editor whose drop-down is open until it is closed (needs a test on the real screen).
- `SelectAllOnClick` for a read-only text field that is there to be copied (ViewerForTelegram does it with a `Click` handler); build if wanted.
- **Switches and combo boxes set from code** (WViewer, noted 2026-12-14): `ToggleSwitches.CreateStandard` needs the tooltip twice (value and `Localize`), size 44x24 and left anchor every time - wish: an overload with `Func<string>` texts and a default size (same wish as "Tooltips that follow the language"); setting a `ToggleSwitch` / `ComboBox` from code raises the changed event - wish: `SetCheckedSilently` / `SetSelectedSilently`. (Also LyricsSync, 2026-12-16: a `refillingItems` flag in `SettingsForm.cs` only to silence the events while the lists are filled again.)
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

Migrated, committed and checked by the user on the real windows (2026-12-16, library `e36b7d6`: 0 warnings, no `CS0618`, 391 tests). Nothing open for the library.

- **Still standard controls** (no library counterpart found): `PictureBox` (small warning icon in `DeckLyricsPanel.cs`) and `SplitContainer` (`AnalysisDetailsForm.cs`).

- **Pressed neutral button with a bright accent** (2026-12-16): the pressed fill of standard and symbol buttons is the accent itself; with a light accent such as (55, 224, 139) the white symbol is hardly visible while pressed. The project uses a darker green. Idea: derive the pressed fill so that the text keeps its contrast.
- **`Presets.Help` / `Info` / `Refresh` are always blue** (2026-12-16): they do not follow `SetAccent`; the project uses `CreateSymbol(Symbols.Help, .., UIStyles.Colors.Sets.Primary)`. Idea: these presets take the primary set, or the doc says they are fixed.
- **Text buttons lower than 26 px cut the letters with descenders** (2026-12-16, `SettingsForm.cs`, sign-in button 110 x 24 in a table row): at 96 dpi with `UIFonts.Normal` the "g" of "Sign out" loses its tail at 22 and 24 px; whole from 26 px (rendered with GDI text, as the program draws). It is the text layout of the flat WinForms button. Idea: the factory keeps a least height for buttons with text, or the button draws its text itself (vertically centered in the whole client area). The project uses 28 px now.
- **Switches of `CreateStandard` are hard to read** (2026-12-16, `SettingsForm.cs`): gray while on, so on and off differ only by the position of the knob; the user took the accented ones. Idea: a clearer (lighter) "on" state in the neutral set. A matter of taste.
- **Order of use, as seen by the project and passed on by the user** (2026-12-16): first what disturbs while using - (1) pressed button with a bright accent, (2) Help / Info / Refresh always blue, (3) cut descenders, (4) gray switches (the four bullets here); then what saves code in every program - (5) combo box with localized values, (6) tooltips that follow the language (wish above under "Todo in the library"), (7) symbol button with text, (8) toggle symbol button, (9) settings file, (10) open a folder or a link, (11) change a view without flashes (5 and 7 to 11 below). Recommended first: 1-3, then 5 and 6.
- **`Symbols.Microphone`** (2026-12-16, wanted by the user, **LyricsSync waits for it**): the microphone of the Windows icon font (`\uE720`), the common sign for lyrics. The deck's "show lyrics" button shall use it: accent while the lyrics are shown, neutral while hidden. Perhaps a preset `Buttons.Presets.Microphone` with it. S.

#### Vorschläge zur Erweiterung (2026-12-16)

General building blocks LyricsSync made itself, sorted by use for other programs. Paths are in `src/LyricsSync.WinForms/`. Effort: S / M / L.

- **Combo box of values with localized texts** - `SettingsForm.cs:586` (three item classes with `ToString()`), `:231` (refill and select again on a language change), about 100 lines. Proposal: `UIStyles.ComboBoxes.CreateLocalized<T>(params (T value, Func<string> text)[] items)` with `SelectedValue` and `ValueChanged` (user only), follows the language by itself. S. Recommended.
- **Change a view without flashes, with a cross-fade** - `Transitions.cs:17` (`CrossFade(host, change)`), `:125` (`WM_SETREDRAW` around the rebuild; a panel that becomes visible otherwise flashes its background). Proposal: `UIStyles.Transitions.CrossFade(Control host, Action change, int milliseconds = 240)` and on its own `UIStyles.Forms.UpdateWithoutDrawing(control, action)`. A `TableLayoutPanel` host needs the overlay outside its cells. M (the redraw helper alone S). Recommended.
- **`UITesting.Render` and overlapping children** - confirmed and fixed 2026-12-16 (library): the front control is on top in the picture; the workaround in `ControlSnapshot.cs` can go. A public `Snapshot` helper is not built.
- **Settings file** - `AppSettings.cs:180` (write key=value lines), `:339` (read, one `if` per key), path helpers. Proposal (ErikwnkCore): `var file = SettingsFile.InAppData("LyricsSync"); file.Get("TopMost", false); file.Set(..); file.Save()` (atomic write, unknown keys kept), or a typed `SettingsStore<T>`. M. Recommended.
- **Open a folder or a link** - `SettingsForm.cs:410` and the method after it, `SpotifyClientIdHelpForm.cs:97`: `Process.Start` with `UseShellExecute`, create the folder, catch three exception types, message box. Proposal: `UIStyles.Shell.OpenFolder(path, owner)` / `OpenUrl(url, owner)` with the error box built in. S. Recommended.
- **Public DPI scaling** - `Helpers/Dpi.cs` is internal; the project's own controls and the deck layout use raw pixels (`DeckLyricsPanel.cs:621`, `TimingShiftControl.cs`). Proposal: `UIStyles.Scale(control, pixelsAt96)`. S. Recommended.
- **Image view** - `CoverImageControl.cs:8`: an image fitted into its box without distortion, high-quality scaling, the old image fades into the new one. Proposal: `UIStyles.PictureBoxes.CreateStandard(fade: true)` with `Image` and a placeholder. S-M. Recommended.
- **Toggle symbol button** - `DeckLyricsPanel.cs:710` (two images and two tooltips swapped by hand for "lyrics shown / hidden"). Proposal: `UIStyles.Buttons.CreateToggleSymbol(symbol, Func<string> tipOn, Func<string> tipOff)` with `Checked` / `CheckedChanged` and a dimmed or struck-through "off" look (mute, pin, show / hide). S. Recommended.
- **`ListView`: last column takes the rest** - `AnalysisDetailsForm.cs:1350` (`FillLastColumn` on every resize, the content width kept in `Tag`). Proposal: `ListView.StretchLastColumn = true` (also for `ReadOnlyDataGridView` if it lacks it). S. Recommended.
- **Bring the running program forward** - `Program.cs:20` only says "already running"; `MainForm.cs:468` restores a minimized window by hand before activating it. Proposal: `SingleInstanceGuard.ActivateRunningInstance()` (ErikwnkCore) and `UIStyles.Forms.BringForward(form)`. S. Recommended.
- **Full-screen keys** - `MainForm.cs:614`: F11 toggles, Esc leaves. Proposal: `FormOptions.FullScreenKeys = true` on `AppForm`. S. Recommended.
- **Compact stepper** - `TimingShiftControl.cs:13`: "< +0.5 s >" in one small control, click on the value resets, a tooltip per zone. Proposal: `UIStyles.Steppers.CreateStandard(decimal step, Func<decimal, string> format, decimal resetValue = 0)`. M. Worth it where `NumericUpDown` is too big (offset, zoom, speed); build when a second project wants it.
- **Tabs that fill the width** - `AnalysisDetailsForm.cs:800` builds tabs from buttons in equal columns; `ReadOnlyTabControl` sizes tabs to their text. Proposal: `TabControl.EqualTabWidths = true`. S. Recommended.
- **Themed `SplitContainer`** - `AnalysisDetailsForm.cs:734`, the only standard container left (noted above). Proposal: `UIStyles.SplitContainers.CreateStandard(orientation)` with a themed, visible grip. M. Worth it, low urgency.
- **Stat tile** - `AnalysisDetailsForm.cs:1591` (`AddMetric`): a muted caption over a large value in a card, value colored by state. Proposal: `UIStyles.Panels.CreateStatTile(Func<string> caption)` with `Value` and `Colors`. S. Useful for dashboards; build when a second project wants it.
- **Zoom into and out of full screen** - `ZoomTransitionForm.cs:19` (a picture grows from the control to the screen; GDI halftone, GDI+ was too slow). Proposal: `AppForm.FullScreenAnimation = true`. M. Only with the transitions above; not urgent.
- **Slide / ease helper** - `DeckLyricsPanel.cs:771` (a timer of its own to glide a control). Proposal: `UIStyles.Animations.MoveTo(control, location, milliseconds)` on the existing `AnimationClock`. S. Goes with the transitions.
- **Accent color from a picture** - `CoverAccent.cs:11`: the strongest hue of an image, lightened until it reads on the background (WCAG 4.5:1). Proposal: `UIStyles.Colors.FromImage(image, background, fallback)`. S. Special; not recommended yet.
- **Symbol button with text** (2026-12-16, wish): a button that shows a ready symbol followed by a label, such as the logout symbol and "Sign out". `SymbolButton` holds only the symbol in its `Text`, so a project has to draw its own image for a standard button. Proposal: `UIStyles.Buttons.CreateSymbolText(preset or symbol, text, tooltip, size, colors)` that draws the symbol in the symbol font and the text in `UIFonts.Normal`, with the same disabled and pressed looks. S-M. Recommended.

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
- Not done in LyricsSync yet, but the library should: follow the Windows setting "animations off" (`AnimationSettings`).

### ReleaseUpdaterGui

Migrated and checked on the real window (2026-11-06 / 07). Nothing open for the project; open for the library: the dialog service above.

Handled 2026-12-16 (library):

- **`UITesting.Render` left the title bar incomplete:** fixed - logo and caption buttons are in the picture of a window that was never shown.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05). Open for the library: the wishes above. To look at by the user: disabled items of a `ListBox` in the light theme (colors follow the theme since 2026-11-05).

Second round of the project: `FormOptions.RememberBoundsKey` for the main window.

Handled 2026-12-16 (library; findings from the mini player, `UI/Forms/ExecutionForm.Compact.cs`):

- **Popup of a small window flickered:** fixed - a popup that does not fit into its window is placed on the screen. `MovePopupOutsidePlayer` can go.
- **Symbol of a button kept its size:** fixed - the symbol follows a resized button. The own `Font` scaling in `ApplyModeToControls` can go.
- **Compact tool window:** `UIStyles.Forms.DragToMove(control)` moves the window by a control (call it for each label / panel that should drag); hiding `TitleBar` stays as it is. The own `ReleaseCapture` / `WM_NCLBUTTONDOWN` code can go.
- **Item texts of a `TitledListBox` smeared in the light theme** (seen in a picture of `UITesting.Render`): open - look at it on the real screen first and report back.

### ViewerForTelegram

Migrated, released as 1.3.0. Second round done on 2026-12-16 (library `21d086f`; `SeekBar`, `InputBoxForm`, `CreatePassword`, `RememberBoundsKey`), not committed yet. `SettingsForm` was on `OptionsForm` already. Open for the library: the audio session identity above (also WViewer) and:

- **`SeekBar` cuts its own time** (`UI/Controls/PlayerPanel.cs`, `FitTimeLabel`): at 96 dpi the time label gets 59 px and needs 60 (`PreferredWidth`), so "1:40 / 3:20" ends in "...". The same with a `SeekBar` alone, 600 px wide, `Duration` 200 s. `OnLayout` measures with `TextFormatFlags.NoPadding` plus the gap, the `ScrollingLabel` needs more. Help: take the label's `PreferredWidth` for the widest text. The project widens the label until then.
- **No locked password box** (`UI/Forms/SettingsForm.cs`, `api_hash`): `CreatePassword` has no pencil, so the field lost the protection against an accidental change that `api_id` and the phone number next to it still have; a disabled one cannot be revealed. Wish: `CreateLockable(..., password: true)` or `LockableTextBox.HidesText` with the eye beside the pencil.
- **`UITesting.Render` draws a placeholder twice**, a few pixels apart (the input box for the login code, `UI/Forms/LoginDialogs.cs`, empty `TextField` without focus): the box paints it because it is printing, and the window above the box is printed too. On the screen only one of them paints (by the code; not looked at).

Handled 2026-12-16 (library):

- **`SeekBar` cuts its own time:** fixed; the workaround (wider label) can go.
- **No locked password box:** `UIStyles.TextBoxes.CreateLockable(..., password: true)` (`LockableTextBox.IsPassword`): pencil and eye, hidden again when locked.
- **Placeholder drawn twice by `UITesting.Render`:** fixed.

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
