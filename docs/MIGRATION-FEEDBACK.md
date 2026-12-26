# Findings of the project migrations

The chats that move a project to the new ErikwnkWFUI (see `MIGRATE-A-PROJECT.md`) write here what is wrong, missing or surprising **in the
library**: one bullet each - what, where (file:line in the project), what would help. The chat of the library reads this file, fixes the
library, updates `MIGRATION.md` and `CHANGELOG.md` and answers under the project. **This file holds only todos**: what is fixed and taken over
by the project is deleted (git keeps the history).

## Todo in the library

Decided, to build next:

- (nothing at the moment)

Wishes, design first (second round):

Sorted by control, with what is planned when: [SECOND-PASS.md](SECOND-PASS.md).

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

From ReleaseUpdaterGui (2026-12-17); a symbol per grid row is built (2026-12-24, `AddSymbolColumn`, see WHATS-NEW). Not built yet: a table from the clipboard or a CSV file (`ErikwnkCore` `TextTable`), a quiet `Shell.OpenFile` (only the reason back) and telling an empty clipboard from a held one (`Clipboard.TryGetText`). Not built, too special or a few lines in the program: a switch symbol with two actions, `WebAddress.TryNormalize`, `InputBoxForm.AddButton`, a column-mapping dialog, `.xlsx` / `.docx` tables.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

What each project did with the library is in `WHATS-NEW.md` (table at its end); what was answered and taken over is deleted here (git keeps it).

### DealOrNoDeal



#### Taken over on 2026-12-22 (library `e91f0cd`)

**Removed from the project:** `AppDataStore.cs` (`AtomicFile`, `AppData.Folder`, `AppData.Root` in the tests); the reading and writing of `settings.txt` by hand (`SettingsFile`; the old files are read as they are);
the version text of `CreateOptions` (`FormOptions.ShowVersion`); the own update check with its two `HttpClient`s (`new AppUpdater(owner, repo)` + `CheckOnStartupAsync`); the language box with its index mapping
(`CreateLanguageStandard` + `LanguageChosen`); two translation tests (`AppLocalization.FindProblems`) and the tests of the removed store. `RememberBoundsKey` was in use already.
With the 2026-12-22 additions also the own `SettingsFile` object (`SettingsFile.InAppData("settings.txt")`).

**Does not fit, or differs:**

- **The default timeout of `CheckOnStartupAsync` is 10 s** (the project had 5 s); no difference in use, the check does not block.

#### Taken over on 2026-12-26 (library `1add6b0`, ErikwnkCore `a8ed78b`)

**In use now:** `AppForm.BusyReason` (a game in progress), `AboutInfo` (click on the version), `UIStyles.Dialogs.Confirm`.

**Does not fit, or is missing:**

- **`HideContentWhileResizing` not used:** hiding raises `VisibleChanged`, and views of the game stop their running count-up there; the own
  `OnResizeBegin` / `OnResizeEnd` stays (the content stays visible while dragging).
  **2026-12-26:** as intended: hiding raises `VisibleChanged` (the comment of the property says it). Nothing changed.
- **No About hook on the version strip of `AppForm`:** `About` exists on `VersionPanel` only; with `FormOptions.ShowVersion` the program sets the
  **Done 2026-12-26:** `FormOptions.About` / `AppForm.About`.
  hand cursor and the `Click` of `VersionLabel` itself. Wish: `FormOptions.About`. S.
- `CreateCentered` not used: the two views keep their tables (the confetti is painted on one of them).

### LyricsSync

State 2026-12-22 (library `6d254d0`). Open: the block below.

Adopted on 2026-12-22, own code removed: `TextSimilarity.cs` (`SimilarityRatio(..., normalize: false)`), the four `InvokeRequired` blocks (`BeginInvokeIfRequired`), the own update check with its "once per version" setting (`PromptOncePerVersion`, `CheckOnStartupAsync`, `LastResult`, `AddUpdateButton`), the own window sizing of the settings window (`FitHeightTo(table, lockHeight: true)`), `table.RowHeight`, the temp-file code of `WriteAtomic` (`AtomicFile`, now also for blocklist, timing store and lyrics cache), the separate `LocalizeTooltip` calls (tooltip as a function in `CreateSymbol`). Not adopted: `SettingsFile` for `AppSettings` (the existing settings file would have to be carried over; later). Nothing does not fit or is missing from the 2026-12-22 entries.

- **About window from the version strip of an `AppForm`** (2026-12-26): only `VersionPanel` has `About`; the version number in the strip of an `AppForm` (the settings window, `LyricsSync.WinForms/SettingsForm.cs` `AddAboutButton`) cannot open it, so LyricsSync puts its own info button beside the number. Idea: `AppForm.About` (or `FormOptions.About`).
  **Done 2026-12-26:** `FormOptions.About` / `AppForm.About`.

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

Migrated and checked on the real window. Nothing open for the project.

#### Simplifications the library could take over (2026-12-21)

Paths in `ReleaseUpdaterGui/` unless stated. Effort S / M / L. Where another program has the same code, its file is named (seen, not compared line by line).

- **Later: sign-in with PKCE and a loopback callback in `ErikwnkCore`** - `ReleaseUpdater.Spotify/Auth/SpotifyAuthService.cs`, `ReleaseUpdater.Data/Storage/FileTokenStore.cs`: code challenge, a local listener for the one redirect, exchange and renewal of the token, the token file. LyricsSync does the same in `LyricsSync.Spotify/SpotifyAuth.cs`. Only the provider-independent part. M-L.
- **Not proposed, only so that nobody asks again:** a request pacer with a budget per window and a slow mode after a 429 (`ReleaseUpdater.Spotify/Api/SpotifyApiRateLimiter.cs`), a label for the elapsed time of a run (`MainForm.cs`, `elapsedTimeTimer`), a log text box (`MainForm.Layout.cs`, `txtOutput`), file dialogs with filters (`UnreleasedFileDialogs.cs`), an HTML report writer (`HtmlReportWriter.cs`, `ReportTheme.cs`) - one program needs each of them. `VersionRules.cs` (remixes), `PlaylistValidator` and the Spotify calls are knowledge of this program and stay.

#### Taken over on 2026-12-22 (library `6d254d0`, ErikwnkCore `b8ee3cb`)

**Removed from the program:** `AtomicFile.cs` (`ErikwnkCore.AtomicFile`, `KeepDamaged`); the own text comparison in `TextNormalization.cs` (`TextSimilarity`); the address parsing and the control-character check in `TrackedSongLinks.cs` (`WebAddress.TryNormalize`); the two `HttpClient`s of the updater; the silent update check (`VersionPanel.CheckOnStartupAsync` with `AskOnStartup = false`); the flag for the user's language (`LanguageChosen`); `LocalizeTooltip` after two symbol buttons; the row height per `AddRow` (`RowHeight`); the try / catch around `BeginInvoke`; five tests of the translation tables (`FindProblems`).

**Stays different, nothing to do unless the library wants it:** `WebAddress.TryNormalize` accepts `localhost` and hosts without a dot, so the program checks the host itself; `SettingsFile` / `AppData.Folder` do not fit the typed settings object and the existing folder name. `TextSimilarity.Normalize` keeps the inner spaces of a text of signs only (accepted).

**Not checked by eye:** the computer-use tools block the program by policy; windows were compared as `UITesting.Render` pictures, the program was started and closed without an error.

#### Taken over on 2026-12-26 (library `1add6b0`, ErikwnkCore `a8ed78b`)

**Removed from the program:** `ConfirmCloseWhileRunning` and the box in `PrepareForUpdate` (`AppForm.BusyReason`); `Dialogs.cs` (`UIStyles.Dialogs`). Also in use now: `ToastButton`, `ProgressBar.State`, `VersionPanel.About`.

**Does not fit:**

- **`AddSymbolColumn` not used** for the link column: it acts on a single click and has one tooltip for the whole column; the program opens on a double click, changes on Ctrl + double click, says in each row what that does, dims the symbol of a row without a link and keeps the link as the value of the cell (copying).
- **`RememberColumnsKey` not used:** the widths of this list are fixed, the order of its two columns is a setting of the program, and sorting reorders the songs themselves, which are saved.
- **`UIStyles.ProgressBars.CreateGreen()` is typed as the system `ProgressBar`:** `State` needs a cast to `ErikwnkWFUI.Controls.ProgressBar` (as the combo boxes did). Wish: return the library type. S.
  **Done 2026-12-26:** the factories return the library types.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05); checked up to `1add6b0` (2026-12-26, ErikwnkCore `a8ed78b`), not released since. Open for the library: the wishes above and the points below.

Taken over from the 2026-12-21 list (own code deleted; build 0 warnings, 246 tests, lists and editor rendered off-screen, no real mouse test):

- Tooltips as functions: `UIStyles.Buttons.CreateSymbol(preset, Loc.F(key), size)` and `UIStyles.ToggleSwitches.CreatePrimary(on, Loc.F(..), Loc.F(..))`. Deleted `UI/Helpers/LocalizedControls.cs` (symbol button, toggle, yes/no toggle) and the `UIStyles.Localize(button, ... UpdateTooltip ...)` in `RoutinesViewUC.CreateRoutineButton`.
- `MessageBox.AskSaveChanges(owner, message, title)`: both own YesNoCancel boxes in `RoutineEditorUC` (`ConfirmSaveStepChangesIfNeeded`, `AskToSaveChanges`) now use it; the `DialogResult` switch became `SaveChangesResult`.
- `AppLocalization.FindProblems()`: three own tests (both languages, no empty text, same placeholders) became one; the test that scans the source for used keys stays (see below).
- `AppData.Folder(...)`: database path (`RoutineRepository`) and the WebView2 data folder (`EmbeddedBrowser`) no longer build `%AppData%\SmartRoutine` by hand. `PageSizeStore` now uses `SettingsFile.InAppData("page-sizes")` (atomic write, damaged file handled); the test seam is `AppData.Root`.
- `AppUpdater(owner, repo)` with its own clients: the two `HttpClient`s and their disposal are gone from `MainForm.Update.cs`.
- `CreateLanguagePrimary` gives a `LanguageComboBox`: recompiled, the cast to the library `ComboBox` for `DropDownDirection` is gone. Works.

Taken over from the 2026-12-22 list (build 0 warnings, 246 tests, looked at in a window without focus, the GitHub answer stubbed):

- `VersionPanel.CheckOnStartupAsync(updater, timeout)` with `AskOnStartup = false`: the own `try` / `catch` / log around `CheckForUpdateAsync` is gone from `MainForm.Update.cs`; the button shows in the bar, no question.
- `SettingsFile` number arrays: `PageSizeStore` no longer splits and parses its `"w;h;max"` text; an old line is read as it is (checked).
- `FindProblems` with no tables is a problem now: nothing to remove (the test touches `Loc` first anyway).

Taken over on 2026-12-26 (build 0 warnings, 242 tests, empty lists rendered off-screen):

- `AppForm.UseSizeFor`: `PageSizeStore.cs`, `ExecutionForm.PageSize.cs` and their tests are deleted, also the own save-on-close. Works (own size and page size come back, checked).
- `UIStyles.Dialogs.Confirm` / `Warning` for the delete questions and the validation warnings; the test switch `AutoConfirmDialogs` is gone, tests use `RecordingDialogService`.
- `TitledListBox.EmptyText` in the routine and the step list.
- `VersionPanel.About` with license and link (the window itself not looked at).
- Corners stay square (the default).

Does not fit / missing / different from the description:

- **`WebAddress.TryNormalize` does not replace `UrlValidationService`, so it stays.** The note says it replaces it, but the service also: repairs typos of the scheme (`htps://`, `http//`, `ttp://`), strips quotes and `<...>`, turns a bare e-mail address into `mailto:`, turns a local path into `file:///`, accepts a bare IP with port as `http://`, and says why an address is wrong (spaces / e-mail / Windows path) in the message. `TryNormalize` gives only true/false, takes `https` for a typed IP, and refuses a path. Idea: `WebAddress.Repair(text)` for the typo and quote cases and a reason (`out WebAddressProblem`) instead of only false. S / M.
- **`FindProblems` cannot see keys that are used but missing**: it checks what the tables hold. `EveryKeyUsedInTheCodeExists` (scan of `Loc.S("...")` / `Loc.F("...")` in the source) stays as own test. Idea: a helper that gives the keys a source folder uses, or a Roslyn-free scan in `ErikwnkCore.Tests` helpers.
- Not verified: a real mouse test, the update check against GitHub, the new `ToggleSwitches` tooltips on hover.

Proposals (2026-12-21, from a search of the project for code the library could offer; paths in `SmartRoutine/`). Effort S / M.

- **`ListBox.ItemPopup` does not show while another program is in front** - `ItemPopup` uses a popup without `ShowAlways`, and there is no way to set it. `UI/Controls/RoutinesViewUC.cs` needs that (hover in a background window), so its own hover code stays. Wish: `ListBox.ItemPopupShowAlways` (or `ItemPopup` doing what `InfoPopupForm.ShowAlways` does). S.
  **Done 2026-12-26:** `ItemPopupShowAlways = true`.

Deliberately kept as own code (nothing to do in the library, so that a later check need not ask again):

- Starting folders, documents and web pages (`Logic/Services/RoutineService.cs`): errors belong into the execution window, not into a box of the library.
- `Shell.OpenFile` for the document step: it refuses scripts and shortcuts, which a routine may open on purpose.
- `ExternalLinkPolicy`: the check has to be silent.
- `_isLoadingStep` in the editor: it guards more than the switches, so `SetCheckedSilently` does not replace it.
- The relative time (`DateTimeHelper`).

### ViewerForTelegram

Migrated, released as 1.3.0; checked up to `1add6b0` (2026-12-26); 1.4.0 released, what came after is not. Open for the library: the audio session identity above (also WViewer) and:

- **Taken over on 2026-12-22, own code removed:** language choice (`CreateLanguagePrimary`), `PropertyTable.RowHeight`, `AddHeaderButton(atLeft: true)`, `AddUpdateButton`, tooltips as functions, grid focus frame and hanging tooltip, `AutoDropDownWidth` / `ShowClippedTooltip`, `BeginInvokeIfRequired`, `KnownFolders.Downloads`, `AtomicFile` (with `KeepDamaged` for the config), `AppLocalization.FindProblems`; then the own start check and `UpdateNotificationStore` (`CheckOnStartupAsync`, `PromptOncePerVersion`, `LastResult`), the combo box cast and the own `SelectionBackColor` line (`accentSelection`).
- **`SettingsFile` and `AppData.Folder` not used** (`Data/`): the stores hold whole typed objects in files that users already have, and `AppData.Folder` takes the name of the entry assembly, which is the test host when a test touches `AppPaths`.
- **Taken over on 2026-12-26, own code removed:** `UIStyles.FileDrag` (own drag code and temporary copies), `FitColumn` (three width measurements), `MessageBox.ShowText` (`TelegramApiHelpForm`), `CreateSearch` (own debouncer), `SelectAllOnClick`, the own tooltip of a cut label; new in use: `EmptyText`, `SearchAsYouType`, `BusyReason`.
- **`ComboBox.SearchAsYouType` changes the look of a drop-down list box**: it turns it into an editable one, which is a little lower than the list boxes beside it and has its text higher up (main window, chat box next to the range box). Wish: the same height and text position. S.
  **2026-12-26:** the text now stands where a list box has it. A difference in height could not be reproduced (both 24 px at 100 %); if it is still there, say the DPI scale and how the two boxes are placed.
- **A button of `MessageBox.ShowText` that leaves the window open**: the guide has "Open my.telegram.org" and should stay while the user follows the steps; the program shows the box again in a loop. Idea: a link or action button that does not close. S.
  **Later:** one program needs it so far.
- **The buttons of `MessageBox.ShowText` are green / red** like those of a message box, `colors` only colors the title bar: a guide is no confirmation, and the program's own buttons are in the accent. Wish: `colors` also for the buttons of a text dialog. S.
  **Done 2026-12-26:** `colors` colors the button that goes on, the others are neutral.
- **`BusyReason` and a `FormClosing` handler**: the event is raised also when the user answered "No", so a handler that cleans up there has to look at `e.Cancel`. Worth a sentence at `BusyReason` (it says so for `OnFormClosing` only).
  **Done 2026-12-26:** the comment of `BusyReason` says it.
- **Retry with a pause and a general failure classifier** (`MainForm.RunWithRetryAsync`, `Logic/FailureClassifier.cs`, `UI/FailureText.cs`): a few tries with a growing pause on a transient error, not on a rate limit or a cancel; and the sorting of an exception into file missing / access denied / disk full / network with a text in the language of the UI (the exception text is English). The Telegram parts stay in the project. Idea: `ErikwnkCore` `Retry.RunAsync(op, tries, isTransient)` and a classifier of the general kinds. M.
- **Follow the theme** (`UI/AppSurfaces.cs`, `Follow`): set a color now and again at every theme change while the control lives; `ThemeWatcher.Attach` does the same. Idea: make it reachable, e.g. `UIStyles.Colors.Follow(control, apply)`. S.
- **Deferred: a color of its own per theme** (`UI/AppSurfaces.cs`): the row of the playing track has other colors on the dark and on the light theme. Wish: give one control a color for each theme that follows a change; the own class stays until then.

### WViewer

Migrated, checked up to `1add6b0` (2026-12-26). Open for the project: **try the place memory with the real failing monitor** (off, on, also maximized and in another resolution) and report. The main window uses `RememberBoundsKey = "Main"`; the windows opened by a preset have the key set to null, so they keep their places in memory only.

Deliberately not taken over (so that a later check need not ask again):

- `FlowLayoutPanels.CreateButtonRow`: puts Save / Cancel at the right; the editors keep them at the left, under the fields.
- Text buttons as wide as their text: the project keeps its own width (at least 100 px, more room beside the text).
- `UIStyles.SystemLanguage` (English stays the default), `FullScreenKeys` (F11 enlarges a single view), `DragToMove` (the title bar comes back at the top edge),
  `LoadEmbeddedIcon` / `UIStyles.Scale` (the existing code is enough).
- Kept for now: `LinkDrag.cs` (dragging a text out of a text box, see the wishes above), `SafeDispose`, the workaround for the dark box at the right edge of an `AutoScroll` panel, the minimum row height for a `ComboBox`.

Simplifications found in WViewer (2026-12-21, confirmed by the user; project code in `WViewer/`):

1. **Pointer probe for foreign windows** (`UI/Controls/PointerProbe.cs`): a WebView2 reports no mouse or drag events to WinForms. Wish: `UIStyles.Pointer.IsOver(control)` (`WindowFromPoint`, not covered), `IsOverOwnProcess(point)`, `IsMenuOpen()` (also the edit menu of a library text field), `IsPrimaryButtonDown()` (honors swapped buttons). S-M; only if the library wants to support WebView2 hosts.
2. **Messages** (`UI/Notifications/ErrorNotification.cs`): a toast over the window when a visible one exists, else a message box; a Yes/No confirmation with a default title. S.
3. **Settings sidebar** (`UI/Forms/SettingsSidebar.cs`): every program starts the same - section "Appearance" with language box and theme button, a scrolling `PropertyTable`, a close button in a header, the version bar below; plus a row with a switch and an info symbol, and a switch with three texts (tooltip on, tooltip off, label). Wish: a `SettingsSidebar` control or a `FormOptions` option. M.

Kept as own code for now (so that a later check need not ask again): `StartQueue` (staggered start of views), `TitleBarAutoHide` (only if a second program needs it), `BrowserEnvironment` (the library has no WebView2 dependency), `SiteIconProvider` (with `SiteLogo` above), `QuietChange` (a second user of `UpdateWithoutDrawing`, nothing to add).

Taken over 2026-12-22 (WFUI `e91f0cd`; build and 184 tests pass, windows checked in offscreen renders):

- **Removed:** `DroppedTextReader` (-> `TextDragDropHelper`, `acceptLinks` / `GetDroppedLink`), `WheelGuard` (-> `WheelChangesSelection = false`), the writing code of `XmlFile`
  (-> `AtomicFile`, `KeepDamaged`; the XML serialization stays), the line-by-line file of `ViewSettingsStore` (-> `SettingsFile`, the old `view-settings.txt` is read once and
  left in place), `WebsiteAddress.TryParse` (-> `WebAddress.TryNormalize`), the "create, then `LocalizeTooltip`" pairs, the `%AppData%\WViewer` paths (-> `AppData.Folder`).

Does not fit / missing:

- `WebAddress.TryNormalize` refuses a host without a dot (`http://intranet/`), which WViewer accepted before; taken as it is.
- Windows opened by a preset keep `RememberBoundsKey = null` on purpose (the preset decides their size; one key per window would override it).

Taken over 2026-12-22, second round (WFUI `6d254d0`; build and 184 tests pass, the pages and the save question checked in offscreen renders, English and German):

- **Removed:** the own update check (`pendingUpdateResult`, ask / skip logic -> `CheckOnStartupAsync` and `LastResult`; the button stays in the sidebar's `VersionPanel`), the casts to
  the library `ComboBox`, the own Yes/No/Cancel box of `ErrorNotification.AskToSave` (-> `AskSaveChanges` with `saveText` / `discardText`); the address box of a view takes no files
  again (`includeFiles: false`).

Taken over 2026-12-26 (WFUI `1add6b0`; build and 184 tests pass, the changes checked in offscreen renders):

- **Removed:** the own gear button in the title bar (-> `AddTitleBarButton(..., atLeft: true)`), the prompt as first entry of the quick-link list of a view (-> `ComboBox.Placeholder`).
  **Added:** the About window behind the version number (`VersionPanel.About`), a loading toast while the ad blocker is downloaded (`ShowLoading`), `ShowClearButton` on the search fields.
  The square default corners are taken as they are.
- **Does not fit:** `UIStyles.TextBoxes.CreateStandard` is declared as `TextBox`, so `ShowClearButton` and `Placeholder` need a cast to `TextField` (as the combo box factories did
  before `f30eeab`). Wish: return the library type. S.
  **Done 2026-12-26:** the factories return the library types.
