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

- Change a view without flashes: `UIStyles.Transitions.CrossFade(host, change)` and `UIStyles.Forms.UpdateWithoutDrawing`. M. (ViewerForTelegram has the small part already: `UI/RedrawSuspender.cs`, `WithRedrawSuspended(control, action)` via `WM_SETREDRAW`, used when a window re-localizes.)
- Image view: fitted without distortion, the old picture fades into the new one. S-M.
- Animations and transitions as a whole (section under LyricsSync): morph, rearranging boxes, full-screen zoom, slide / ease helper.
- Compact stepper "< +0.5 s >"; themed `SplitContainer`; stat tile; accent color from a picture.

From ReleaseUpdaterGui (2026-12-17), not built yet: a symbol button per grid row (`DataGridView.AddSymbolColumn`), a table from the clipboard or a CSV file (`ErikwnkCore` `TextTable`), a quiet `Shell.OpenFile` (only the reason back) and telling an empty clipboard from a held one (`Clipboard.TryGetText`). Not built, too special or a few lines in the program: a switch symbol with two actions, `WebAddress.TryNormalize`, `InputBoxForm.AddButton`, a column-mapping dialog, `.xlsx` / `.docx` tables.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

What each project did with the library is in `WHATS-NEW.md` (table at its end); what was answered and taken over is deleted here (git keeps it).

### DealOrNoDeal

**Library (2026-12-22, see WHATS-NEW):** `InAppData("settings.txt")` works now; nothing is written while `PromptOncePerVersion` is off.

Migrated and finished. Proposals for the library from a look at the project (2026-12-21; none is needed for the project to work):

- **Keep the layout still while an edge is dragged** (S): `DealOrNoDeal.cs:375-401` (`OnResizeBegin` / `OnResizeEnd`, a recursive `SetLayoutSuspended`, `PerformLayout`, `Invalidate`) is the workaround for a heavy stutter: about 90 controls in nested tables were laid out again on every `WM_SIZE`. Evidence for the "resize flicker" round; idea: `FormOptions.SuspendLayoutWhileResizing` (or on by default for a window with many controls).
- **A content block centered in the middle** (S): the same table of rows 100 % / auto / 100 % with `Anchor = None` children, four times: `ucGameOver.cs:42-53`, `ucBankerOffer.cs:111-121` and `:168-176`, and the `Anchor = None` flow panels for the button pairs (`ucGameOver.cs:91-93`, `ucFinalChoice.cs:48-50`). Idea: `UIStyles.Panels.CreateCenteredStack(params Control[])` (vertical, horizontal or both).

#### Taken over on 2026-12-22 (library `e91f0cd`)

**Removed from the project:** `AppDataStore.cs` (`AtomicFile`, `AppData.Folder`, `AppData.Root` in the tests); the reading and writing of `settings.txt` by hand (`SettingsFile`; the old files are read as they are);
the version text of `CreateOptions` (`FormOptions.ShowVersion`); the own update check with its two `HttpClient`s (`new AppUpdater(owner, repo)` + `CheckOnStartupAsync`); the language box with its index mapping
(`CreateLanguageStandard` + `LanguageChosen`); two translation tests (`AppLocalization.FindProblems`) and the tests of the removed store. `RememberBoundsKey` was in use already.

**Does not fit, or differs:**

- **`SettingsFile.InAppData` always means `<name>.ini`:** the released versions have `settings.txt`, so the project makes its own `new SettingsFile(path)` and keeps the one object itself. A full file name
  in `InAppData` would remove that.
- **`CheckOnStartupAsync` writes `notified-update.txt` also with `PromptOncePerVersion = false`** (`AppUpdater.RememberNotified` has no check; only the reading has one). Harmless, but a file nobody asked for,
  and switching the option on later counts the versions seen before.
  **Library (2026-12-22):** fixed: nothing is written while the option is off.
- **The default timeout of `CheckOnStartupAsync` is 10 s** (the project had 5 s); no difference in use, the check does not block.

### LyricsSync

**Library (2026-12-22, see WHATS-NEW):** `FitHeightTo` fixed; `AppUpdater.LastResult` hands out what the start check found.

State 2026-12-22 (library `e91f0cd`). Open: the two blocks below.

#### Found while adopting the entries of 2026-12-21

- **`FitHeightTo(table, lockHeight: true)` collapses the window** - `Forms/AppForm.FitHeight.cs`. To lift the old limits it sets `MaximumSize = new Size(MaximumSize.Width, 0)`; with a width that is not 0, Windows takes the height 0 literally. A window with `MinimumSize = MaximumSize = 600x638` ends at 600x39 and the table at 1 px (measured in the settings window of LyricsSync; without `lockHeight` nothing moves, because of the old `MaximumSize`). LyricsSync keeps its own sizing (`SettingsForm.ApplySourceRows`, now with `PreferredHeight`) until this is fixed.
  **Library (2026-12-22):** fixed (also without limits, where the width went to 0); take it into use and delete this.
- **`CheckOnStartupAsync` does not hand back the release** - it returns `bool`, and it puts the update button only into the strip of the owner. A program whose button sits in the options window (LyricsSync: the main window shows no version) needs the `UpdateCheckResult` for `AddUpdateButton`, so it asks GitHub a second time, and only after the question was answered. Wish: a property such as `AppUpdater.LastResult`, set before the question opens.

Adopted on 2026-12-22, own code removed: `TextSimilarity.cs` (`SimilarityRatio(..., normalize: false)`), the four `InvokeRequired` blocks (`BeginInvokeIfRequired`; the entry says nine, there were four left), the own "once per version" notice and its setting (`PromptOncePerVersion`, `CheckOnStartupAsync`), `AddUpdateButton`, `table.RowHeight`, the temp-file code of `WriteAtomic` (`AtomicFile`, now also for blocklist, timing store and lyrics cache), the separate `LocalizeTooltip` calls (tooltip as a function in `CreateSymbol`). Not adopted: `SettingsFile` for `AppSettings` (the existing settings file would have to be carried over; later).

#### Proposals for simplifications (2026-12-21)

Sorted by the order LyricsSync would take them in. Paths in `src/`. Effort S / M / L. Not proposed on purpose: the translation of the engine's status texts (`Loc.Status`), the cover reading of `CoverArtProvider.cs`, a tab strip without pages (`AnalysisDetailsForm.cs`, wait for a second program), one shared `LimitSingleLine` (`MainForm.cs` / `DeckLyricsPanel.cs`).

- **Download a file** - `LyricsSync.AudioAnalysis/CtcForcedAligner.cs`, `SileroVadDetector.cs`, `WhisperAudioTranscriber.cs`, `YamnetVocalActivityScanner.cs`: four times the same flow (download to a `.download` file, delete the old one, move, clean up on failure, set the user agent). Idea: `ErikwnkCore` `FileDownloader.DownloadAsync(url, path, userAgent, progress, cancellationToken)`, atomic, with progress. S.
- **Spotify sign-in** - `LyricsSync.Spotify/SpotifyAuth.cs`, `SpotifyTokenStore.cs`: PKCE sign-in with a listener on the loopback address, token refresh, token file protected by DPAPI. ReleaseUpdaterGui has the same (`ReleaseUpdater.Spotify/Auth/SpotifyAuthService.cs`). Idea: the general part in `ErikwnkCore` (`OAuthPkceClient`, `ProtectedFile` for DPAPI), the Spotify part (scopes, endpoints) in a small project that both programs use. M-L.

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

**Library (2026-12-22, see WHATS-NEW):** `updater.AskOnStartup = false` shows only the button; control characters are refused by `TryNormalize`. "Public hosts only" is not built.

Migrated and checked on the real window. Nothing open for the project; open for the library: the dialog service and the items from ReleaseUpdaterGui above.

#### Simplifications the library could take over (2026-12-21)

Paths in `ReleaseUpdaterGui/` unless stated. Effort S / M / L. Where another program has the same code, its file is named (seen, not compared line by line).

- **A reason from `AppUpdater.BeforeUpdate`** - `MainForm.cs` (`PrepareForUpdate`): the hook returns `bool`, so the program shows its own box and has its own translation (`MainFormUpdateNotNow`). Idea: `Func<Form, string>` that returns the reason (null: go on), shown by the updater in its themed box and its language. S. Recommended.
- **One "busy" for closing and for updating** - `MainForm.cs` (`OnFormClosing` with `ConfirmCloseWhileRunning`, and `PrepareForUpdate`): the same condition (a run, an open edit) is wired twice by hand, and the question of `OnFormClosing` does not work at the end of an update. Idea: `AppForm.BusyReason` (a `Func<string>`): the window asks before closing, and the updater refuses by itself with the same text. Would replace the point above in part. S-M. Recommended together with it.
- **Detail for the dialog service above** - `Dialogs.cs`: the program wraps `MessageBox.Show` in `Info` / `Warning` / `Error(owner, message, title)` (fixed `FormSize`) and `AskYesNoCancel` (Enter answers No, the button that loses nothing). `UIStyles.Dialogs` should offer these shapes with a default button.
- **Later: sign-in with PKCE and a loopback callback in `ErikwnkCore`** - `ReleaseUpdater.Spotify/Auth/SpotifyAuthService.cs`, `ReleaseUpdater.Data/Storage/FileTokenStore.cs`: code challenge, a local listener for the one redirect, exchange and renewal of the token, the token file. LyricsSync does the same in `LyricsSync.Spotify/SpotifyAuth.cs`. Only the provider-independent part. M-L.
- **Not proposed, only so that nobody asks again:** a request pacer with a budget per window and a slow mode after a 429 (`ReleaseUpdater.Spotify/Api/SpotifyApiRateLimiter.cs`), a label for the elapsed time of a run (`MainForm.cs`, `elapsedTimeTimer`), a log text box (`MainForm.Layout.cs`, `txtOutput`), file dialogs with filters (`UnreleasedFileDialogs.cs`), an HTML report writer (`HtmlReportWriter.cs`, `ReportTheme.cs`) - one program needs each of them. `VersionRules.cs` (remixes), `PlaylistValidator` and the Spotify calls are knowledge of this program and stay.

#### Taken over on 2026-12-22 (library `e91f0cd`, ErikwnkCore `f890675`)

**Removed from the program:** `AtomicFile.cs` (`ErikwnkCore.AtomicFile`, and `KeepDamaged` for a damaged settings file); `FoldDiacritics`, `Normalize`, `LevenshteinDistance` and `SimilarityRatio` in `TextNormalization.cs` (`TextSimilarity`); the address parsing in `TrackedSongLinks.cs` (`WebAddress.TryNormalize`); the two `HttpClient`s of the updater (`new AppUpdater(owner, repo)`); the flag that told the user's language from a loaded one (`LanguageChosen`); `LocalizeTooltip` after two symbol buttons (tooltip as a function); the row height in every `AddRow` (`RowHeight`); the try / catch around `BeginInvoke` (`BeginInvokeIfRequired`); five tests of the translation tables (`AppLocalization.FindProblems`).

**Does not fit, or differs:**

- **`CheckOnStartupAsync` not used:** it always asks at the start. The program only shows the button (silent check, `VersionPanel.CheckForUpdateAsync`). Wish: an option for the button without the question.
- **`WebAddress.TryNormalize` accepts `localhost` and addresses of a host without a dot:** a song is never there, so the program checks the host itself. It also still refuses control characters itself (not checked whether the library does). Wish: an argument "public hosts only".
- **`TextSimilarity.Normalize` of a text of signs only** keeps its inner spaces; the own code dropped them ("! ! !" and "!!!" were the same, now they are not). Accepted.
- **`SettingsFile` / `AppData.Folder` not used:** the settings are one typed object with snake_case names in the files users already have, in a folder (`SpotifyReleaseUpdater`) that is not the name of the entry assembly.
- **WHATS-NEW names `PlaceHelpNextToThemeButton` in a `SettingsForm` of ReleaseUpdaterGui:** this program has neither.
- **Real window:** the computer-use tools block the program by policy, so it was looked at with `UITesting.Render` only (pictures unchanged); it was started and closed once without an error.

### SmartRoutine

**Library (2026-12-22, see WHATS-NEW):** `VersionPanel.CheckOnStartupAsync`, `int[]` in `SettingsFile`, `FindProblems` with no tables. `WebAddress.Repair` and a scan for used keys: open (second wave).

Migrated, released as v1.2.0 (2026-11-05); checked up to `e91f0cd` (2026-12-21), not released since. Open for the library: the wishes above and the points below.

Taken over from the 2026-12-21 list (own code deleted; build 0 warnings, 246 tests, lists and editor rendered off-screen, no real mouse test):

- Tooltips as functions: `UIStyles.Buttons.CreateSymbol(preset, Loc.F(key), size)` and `UIStyles.ToggleSwitches.CreatePrimary(on, Loc.F(..), Loc.F(..))`. Deleted `UI/Helpers/LocalizedControls.cs` (symbol button, toggle, yes/no toggle) and the `UIStyles.Localize(button, ... UpdateTooltip ...)` in `RoutinesViewUC.CreateRoutineButton`.
- `MessageBox.AskSaveChanges(owner, message, title)`: both own YesNoCancel boxes in `RoutineEditorUC` (`ConfirmSaveStepChangesIfNeeded`, `AskToSaveChanges`) now use it; the `DialogResult` switch became `SaveChangesResult`.
- `AppLocalization.FindProblems()`: three own tests (both languages, no empty text, same placeholders) became one; the test that scans the source for used keys stays (see below).
- `AppData.Folder(...)`: database path (`RoutineRepository`) and the WebView2 data folder (`EmbeddedBrowser`) no longer build `%AppData%\SmartRoutine` by hand. `PageSizeStore` now uses `SettingsFile.InAppData("page-sizes")` (atomic write, damaged file handled); the test seam is `AppData.Root`.
- `AppUpdater(owner, repo)` with its own clients: the two `HttpClient`s and their disposal are gone from `MainForm.Update.cs`.
- `CreateLanguagePrimary` gives a `LanguageComboBox`: recompiled, the cast to the library `ComboBox` for `DropDownDirection` is gone. Works.

Does not fit / missing / different from the description:

- **`WebAddress.TryNormalize` does not replace `UrlValidationService`, so it stays.** The note says it replaces it, but the service also: repairs typos of the scheme (`htps://`, `http//`, `ttp://`), strips quotes and `<...>`, turns a bare e-mail address into `mailto:`, turns a local path into `file:///`, accepts a bare IP with port as `http://`, and says why an address is wrong (spaces / e-mail / Windows path) in the message. `TryNormalize` gives only true/false, takes `https` for a typed IP, and refuses a path. Idea: `WebAddress.Repair(text)` for the typo and quote cases and a reason (`out WebAddressProblem`) instead of only false. S / M.
- **`AppUpdater.CheckOnStartupAsync(owner)` is not used.** It needs an `AppForm` with a `VersionStrip`; SmartRoutine shows version and update button in a `VersionPanel` inside a view (the bottom bar of the routine list, not of the window), so it still calls `VersionPanel.CheckForUpdateAsync(updater, timeout)`. Also the question window (`RememberSkippedVersion`, `PromptOncePerVersion`) is not wanted there: only the quiet button. Wish: `VersionPanel.CheckOnStartupAsync(updater)` with the same options.
- **`SettingsFile` has no typed `Size` / `int[]`**: `PageSizeStore` writes `"w;h;max"` as a text and parses it. A `Get<Size>` (or `Get<int[]>`) would remove that code. The old `page-sizes.json` is not read (never released, so no migration).
- **`FindProblems` cannot see keys that are used but missing**: it checks what the tables hold. `EveryKeyUsedInTheCodeExists` (scan of `Loc.S("...")` / `Loc.F("...")` in the source) stays as own test. Idea: a helper that gives the keys a source folder uses, or a Roslyn-free scan in `ErikwnkCore.Tests` helpers.
- `FindProblems` throws no error when no language is registered yet (empty list = all fine); the test had to touch `Loc` first. A "no language registered" problem would be safer.
- Not verified: a real mouse test, the update check against GitHub, the new `ToggleSwitches` tooltips on hover.

Proposals (2026-12-21, from a search of the project for code the library could offer; paths in `SmartRoutine/`). Effort S / M.

- **A popup per list item on hover** - `UI/Controls/RoutinesViewUC.cs` (`LstRoutines_MouseMove`, `_lastHoveredRoutineIndex`, delayed show, `CancelPendingShow`): details of the item under the mouse. Idea: `ListBox.ItemPopup = index => (title, text)` with delay and hiding built in. S-M. Recommended.
- **A size per name that changes while the window lives** - `UI/Forms/ExecutionForm.PageSize.cs`, `Logic/Services/PageSizeStore.cs`: the window has its own size for each web page step, kept in a second store because `WindowPlacementStore` is internal. Idea: `AppForm.SwitchBoundsKey(key)` - saves under the old key, restores under the new. M. Only if the store is opened anyway; otherwise the second store stays.

Deliberately kept as own code (nothing to do in the library, so that a later check need not ask again):

- Starting folders, documents and web pages (`Logic/Services/RoutineService.cs`): errors belong into the execution window, not into a box of the library.
- `Shell.OpenFile` for the document step: it refuses scripts and shortcuts, which a routine may open on purpose.
- `ExternalLinkPolicy`: the check has to be silent.
- `_isLoadingStep` in the editor: it guards more than the switches, so `SetCheckedSilently` does not replace it.
- The relative time (`DateTimeHelper`).

### ViewerForTelegram

**Library (2026-12-22, see WHATS-NEW):** `LastResult`, library type from the combo box factories, `accentSelection` for the grid.

Migrated, released as 1.3.0; checked up to `e91f0cd` (2026-12-22), not released since. Open for the library: the audio session identity above (also WViewer) and:

- **Taken over on 2026-12-22, own code removed:** language choice (`CreateLanguagePrimary`), `PropertyTable.RowHeight`, `AddHeaderButton(atLeft: true)`, `AddUpdateButton`, tooltips as functions, grid focus frame and hanging tooltip, `AutoDropDownWidth` / `ShowClippedTooltip`, `BeginInvokeIfRequired`, `KnownFolders.Downloads`, `AtomicFile` (with `KeepDamaged` for the config), `AppLocalization.FindProblems`.
- **`CheckOnStartupAsync` not used** (`MainForm.CheckForUpdatesAsync`, `UpdateNotificationStore` stay): it returns only a bool, and its button goes into the owner's version strip. The main window has none, the button belongs in the options window opened later, so the program needs the `UpdateCheckResult`. Idea: hand the result back, or a property such as `AppUpdater.Pending`.
- **Grid selection in the accent** (`MainForm`): `CreateReadOnlyStandard(colors: Sets.Primary)`, as WHATS-NEW says, colors the frame and the lines of the header too, not only the selection. The own `SelectionBackColor` line stays. Idea: an option for the selection only.
- **`UIStyles.ComboBoxes.CreatePrimary()` is typed as the system `ComboBox`**: `AutoDropDownWidth` / `ShowClippedTooltip` need a cast to `ErikwnkWFUI.Controls.ComboBox`. Idea: return the library type, as `CreateLanguagePrimary` does.
- **`SettingsFile` and `AppData.Folder` not used** (`Data/`): the stores hold whole typed objects in files that users already have, and `AppData.Folder` takes the name of the entry assembly, which is the test host when a test touches `AppPaths`.
- **A text dialog that fits its text** (`UI/Forms/TelegramApiHelpForm.cs`): a guess in the constructor, measuring in `OnLoad`, growing the window, centering again on the owner, a button row. The same pattern in ReleaseUpdaterGui (`SpotifyClientIdHelpForm`). Idea: `UIStyles.Forms.CreateTextDialog(title, text, buttons)`. M.
- **Retry with a pause and a general failure classifier** (`MainForm.RunWithRetryAsync`, `Logic/FailureClassifier.cs`, `UI/FailureText.cs`): a few tries with a growing pause on a transient error, not on a rate limit or a cancel; and the sorting of an exception into file missing / access denied / disk full / network with a text in the language of the UI (the exception text is English). The Telegram parts stay in the project. Idea: `ErikwnkCore` `Retry.RunAsync(op, tries, isTransient)` and a classifier of the general kinds. M.
- **Drag a file out of a list** (`MainForm.OnListMouseDown` / `OnListMouseMove`, `PrepareDragFile`, `CleanFileName`): drag threshold, a copy under a clean name in `%TEMP%`, wiped when the window closes. Idea: `UIStyles.Files.BeginFileDrag(control, path, cleanName)`. S-M. (Related: the wish to drag a text out of a text box.)
- **Fixed columns of the grid** (`MainForm.AddColumn`, `HeaderWidth`, `FormatColumnWidth`, `SizeColumnWidth`): a width from the header with room for the sort arrow, or from the widest text the column can show (measured, follows font and DPI), fill weights, right alignment with padding. Idea: `StyledGrid.AddTextColumn(header, fill / width / fitHeader / fitText, alignRight)`. M.
- **Follow the theme** (`UI/AppSurfaces.cs`, `Follow`): set a color now and again at every theme change while the control lives; `ThemeWatcher.Attach` does the same. Idea: make it reachable, e.g. `UIStyles.Colors.Follow(control, apply)`. S.
- **Deferred: a color of its own per theme** (`UI/AppSurfaces.cs`): the row of the playing track has other colors on the dark and on the light theme. Wish: give one control a color for each theme that follows a change; the own class stays until then.

### WViewer

**Library (2026-12-22, see WHATS-NEW):** library type from the combo box factories, `includeFiles`, `AskSaveChanges` texts, `VersionPanel.CheckOnStartupAsync` / `LastResult`. Title bar buttons: open (second wave).

Migrated, checked up to `c0f1351` (2026-12-21). Open for the project: **try the place memory with the real failing monitor** (off, on, also maximized and in another resolution) and report. The main window uses `RememberBoundsKey = "Main"`; the windows opened by a preset have the key set to null, so they keep their places in memory only.

Deliberately not taken over (so that a later check need not ask again):

- `FlowLayoutPanels.CreateButtonRow`: puts Save / Cancel at the right; the editors keep them at the left, under the fields.
- Text buttons as wide as their text: the project keeps its own width (at least 100 px, more room beside the text).
- `UIStyles.SystemLanguage` (English stays the default), `FullScreenKeys` (F11 enlarges a single view), `DragToMove` (the title bar comes back at the top edge),
  `LoadEmbeddedIcon` / `UIStyles.Scale` (the existing code is enough).
- Kept for now: `LinkDrag.cs` (dragging a text out of a text box, see the wishes above), `SafeDispose`, the workaround for the dark box at the right edge of an `AutoScroll` panel, the minimum row height for a `ComboBox`.

Simplifications found in WViewer (2026-12-21, confirmed by the user; project code in `WViewer/`):

1. **Pointer probe for foreign windows** (`UI/Controls/PointerProbe.cs`): a WebView2 reports no mouse or drag events to WinForms. Wish: `UIStyles.Pointer.IsOver(control)` (`WindowFromPoint`, not covered), `IsOverOwnProcess(point)`, `IsMenuOpen()` (also the edit menu of a library text field), `IsPrimaryButtonDown()` (honors swapped buttons). S-M; only if the library wants to support WebView2 hosts.
2. **Messages** (`UI/Notifications/ErrorNotification.cs`): a toast over the window when a visible one exists, else a message box; the "save changes?" question with three buttons (save and close / close without saving / cancel, texts changeable, result `true` / `false` / `null`); a Yes/No confirmation with a default title. S.
3. **Settings sidebar** (`UI/Forms/SettingsSidebar.cs`): every program starts the same - section "Appearance" with language box and theme button, a scrolling `PropertyTable`, a close button in a header, the version bar below; plus a row with a switch and an info symbol, and a switch with three texts (tooltip on, tooltip off, label). Wish: a `SettingsSidebar` control or a `FormOptions` option. M.

Kept as own code for now (so that a later check need not ask again): `StartQueue` (staggered start of views), `TitleBarAutoHide` (only if a second program needs it), `BrowserEnvironment` (the library has no WebView2 dependency), `SiteIconProvider` (with `SiteLogo` above), `QuietChange` (a second user of `UpdateWithoutDrawing`, nothing to add).

Taken over 2026-12-22 (WFUI `e91f0cd`; build and 184 tests pass, windows checked in offscreen renders):

- **Removed:** `DroppedTextReader` (-> `TextDragDropHelper`, `acceptLinks` / `GetDroppedLink`), `WheelGuard` (-> `WheelChangesSelection = false`), the writing code of `XmlFile`
  (-> `AtomicFile`, `KeepDamaged`; the XML serialization stays), the line-by-line file of `ViewSettingsStore` (-> `SettingsFile`, the old `view-settings.txt` is read once and
  left in place), `WebsiteAddress.TryParse` (-> `WebAddress.TryNormalize`), the "create, then `LocalizeTooltip`" pairs, the `%AppData%\WViewer` paths (-> `AppData.Folder`).

Does not fit / missing:

- **`WheelChangesSelection`, `AutoDropDownWidth`, `ShowClippedTooltip` are not reachable on the factory's boxes:** `UIStyles.ComboBoxes.CreateStandard` / `CreatePrimary`
  are declared as `System.Windows.Forms.ComboBox`, so the project casts to `ErikwnkWFUI.Controls.ComboBox` (`LibraryToolbar.cs`, `LinkCard.cs`, `WorkspaceSettingsSidebar.cs`).
  Wish: declare the library type as return type, as the language box does. S.
- `EnableTextDragDrop(..., acceptLinks: true)` always takes dropped files; `includeFiles` exists only on `GetDroppedLink`. The address box of a view did not take files
  before, it does now.
- `WebAddress.TryNormalize` refuses a host without a dot (`http://intranet/`), which WViewer accepted before; taken as it is.
- `MessageBox.AskSaveChanges` has no own button texts: WViewer says "Save and close / Close without saving" and "Save and switch / Switch without saving", so
  `ErrorNotification.AskToSave` stays. Wish: optional `buttonTexts`. S.
- `AppUpdater.CheckOnStartupAsync` does not hand out the found update: WViewer shows the button in a `VersionPanel` of its settings sidebar, not in the strip of the
  `AppForm`, so its own check stays. Wish: return the `UpdateCheckResult` (null: none). S.
- `AppForm.AddHeaderButton` does not exist (it is on `OptionsForm`): the gear in WViewer's title bar stays own code. Wish: a place for own buttons in the title bar. S-M.
- Windows opened by a preset keep `RememberBoundsKey = null` on purpose (the preset decides their size; one key per window would override it).
