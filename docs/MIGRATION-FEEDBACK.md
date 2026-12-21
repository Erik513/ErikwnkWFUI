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

- Settings file (ErikwnkCore): `SettingsFile.InAppData("name")` with `Get` / `Set` / `Save`, atomic, unknown keys kept. M. (ReleaseUpdaterGui needs it too, 2026-12-17: `ReleaseUpdater.Data/Storage/AtomicFile.cs`, `JsonFile.cs`, `JsonSettingsStore.cs` - typed load of a whole object, damaged file gives the defaults, snake_case names of existing files must stay possible.) ViewerForTelegram has four such stores too (`Data/JsonConfigStore.cs`, `JsonUiStateStore.cs`, `JsonFeedCacheStore.cs`, `UpdateNotificationStore.cs`): load a whole object, a damaged or locked file gives the defaults, IO errors are swallowed; its config `Save` is not atomic.
- Change a view without flashes: `UIStyles.Transitions.CrossFade(host, change)` and `UIStyles.Forms.UpdateWithoutDrawing`. M. (ViewerForTelegram has the small part already: `UI/RedrawSuspender.cs`, `WithRedrawSuspended(control, action)` via `WM_SETREDRAW`, used when a window re-localizes.)
- Image view: fitted without distortion, the old picture fades into the new one. S-M.
- Animations and transitions as a whole (section under LyricsSync): morph, rearranging boxes, full-screen zoom, slide / ease helper.
- Compact stepper "< +0.5 s >"; themed `SplitContainer`; stat tile; accent color from a picture.

From ReleaseUpdaterGui (2026-12-17), not built yet: a symbol button per grid row (`DataGridView.AddSymbolColumn`), a table from the clipboard or a CSV file (`ErikwnkCore` `TextTable`), a quiet `Shell.OpenFile` (only the reason back) and telling an empty clipboard from a held one (`Clipboard.TryGetText`). Not built, too special or a few lines in the program: a switch symbol with two actions, `WebAddress.TryNormalize`, `InputBoxForm.AddButton`, a column-mapping dialog, `.xlsx` / `.docx` tables.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

What each project did with the library is in `WHATS-NEW.md` (table at its end); what was answered and taken over is deleted here (git keeps it).

### DealOrNoDeal

Migrated and finished. Proposals for the library from a look at the project (2026-12-21; none is needed for the project to work):

- **Update check at the start in one call** (S-M): `DealOrNoDeal.cs:361-406` (`CheckForUpdatesAsync`, `OnFormClosed`) is about 50 lines every program with updates has in some form: two `HttpClient`s kept for the whole run and disposed at the end, `AppUpdater` with `RememberSkippedVersion`, the update button added to `VersionStrip`, `IsSkipped`, the prompt with `allowSkip: true`, failures into `ErrorLog`. Idea: `UIStyles.Updates.CheckOnStartup(form, owner, repository)` (or the same on `AppForm`) that does all of it.
- **Version text for a plain `AppForm`** (S): `DealOrNoDeal.cs:110-122` (`CreateOptions`) builds "v1.2.0" from the assembly version itself, because `EntryAssemblyVersion` is internal and only `CreateSettings` fills `VersionText`. Idea: `FormOptions.ShowVersion = true` (or a public way to get the default text) for any form made with `CreateStandard`.
- **Settings file in ErikwnkCore - one more user** (M, adds to the "Later" entry `SettingsFile`): `AppDataStore.cs`, `GameSettings.cs:16-92`, `GameHistory.cs:18-62` keep `key=value` lines and `date|amount|label` lines in `%AppData%\DealOrNoDeal`: atomic write through a temporary file, a missing or damaged file gives the defaults, and the folder can be changed for tests (`AppDataStore.AppFolder`, as `ErrorLog.Folder` can). A `SettingsFile` should have the same three things (and a line-based list next to the key/value part).
- **Keep the layout still while an edge is dragged** (S): `DealOrNoDeal.cs:414-440` (`OnResizeBegin` / `OnResizeEnd`, a recursive `SetLayoutSuspended`, `PerformLayout`, `Invalidate`) is the workaround for a heavy stutter: about 90 controls in nested tables were laid out again on every `WM_SIZE`. Evidence for the "resize flicker" round; idea: `FormOptions.SuspendLayoutWhileResizing` (or on by default for a window with many controls).
- **A content block centered in the middle** (S): the same table of rows 100 % / auto / 100 % with `Anchor = None` children, four times: `ucGameOver.cs:42-53`, `ucBankerOffer.cs:111-121` and `:168-176`, and the `Anchor = None` flow panels for the button pairs (`ucGameOver.cs:91-93`, `ucFinalChoice.cs:48-50`). Idea: `UIStyles.Panels.CreateCenteredStack(params Control[])` (vertical, horizontal or both).
- **A check for translated texts** (S-M, ErikwnkCore): `DealOrNoDeal.Tests/GameStringsTests.cs` (65 lines) checks that both languages have the same keys, that no text is empty, that the placeholders `{0}` match, and that every constant of the keys class (`TextKeys.cs`) has a text and every text a constant. Idea: a helper that takes the registered dictionaries (`LocalizationChecks.AssertComplete(...)`) so a program only writes the call.

### LyricsSync

State 2026-12-21 (library `8d5be01`). Open: the block below. The flat symbol buttons and `colorsOff` are in use on the lyrics panel.

#### Proposals for simplifications (2026-12-21)

Sorted by the order LyricsSync would take them in. Paths in `src/`. Effort S / M / L. Not proposed on purpose: the translation of the engine's status texts (`Loc.Status`), the cover reading of `CoverArtProvider.cs`, a tab strip without pages (`AnalysisDetailsForm.cs`, wait for a second program), one shared `LimitSingleLine` (`MainForm.cs` / `DeckLyricsPanel.cs`).

- **Write a file atomically** - `LyricsSync.Data/FileLyricsBlocklist.cs`, `FileLyricsTimingStore.cs`, `FileLyricsCache.cs`, `LyricsSync.WinForms/AppSettings.cs` write straight over the file (a crash in the middle destroys the corrections, the blocklist or the settings); only `FileLyricsAnalysisArtifactStore.cs` goes through `.tmp` and a move. ReleaseUpdaterGui has the same (`AtomicFile.cs`). Idea: `ErikwnkCore` `AtomicFile.WriteAllText` / `WriteAllLines` (temp file next to it, then replace), smaller than the settings file wish and can come first. With it, the two tab-separated stores (`FileLyricsBlocklist.cs`, `FileLyricsTimingStore.cs`: the same load / save of "key, tab, value" lines with the same error handling) could share a `TsvFile.Read` / `Write`. S (the TSV part S-M).
- **Download a file** - `LyricsSync.AudioAnalysis/CtcForcedAligner.cs`, `SileroVadDetector.cs`, `WhisperAudioTranscriber.cs`, `YamnetVocalActivityScanner.cs`: four times the same flow (download to a `.download` file, delete the old one, move, clean up on failure, set the user agent). Idea: `ErikwnkCore` `FileDownloader.DownloadAsync(url, path, userAgent, progress, cancellationToken)`, atomic, with progress. S.
- **Switch to the UI thread** - `LyricsSync.WinForms/MainForm.cs` (nine times `if (InvokeRequired) { BeginInvoke(new Action(...)); return; }`, also in `DeckLyricsPanel.cs`, `AnalysisDetailsForm.cs`). The library has nothing like it. Idea: `control.InvokeIfRequired(action)` that also checks that the control is not disposed. S.
- **A window that fits a `PropertyTable`** - `SettingsForm.cs` (`ApplySourceRows`): rows are shown and hidden by the chosen source, then the table height plus 92 px is worked out by hand and set as size, minimum and maximum size. Idea: `PropertyTable.PreferredHeight` / `AppForm.FitToContent(table)` that keeps the window as high as the visible rows need. S. Along with it: **`PropertyTable.RowHeight`** - the program uses 38 px in all 15 rows (`AddRow(..., 38, ...)`), the default is 42; a property for the default would save the argument. S.
- **Show the update once per version** - `MainForm.cs` (`CheckForUpdatesOnStartupAsync`, `AppSettings.LastNotifiedUpdateVersion`): the library skips a version (`RememberSkippedVersion`), but cannot "show the prompt at the start only once for each version, the button stays". Idea: an option of `AppUpdater` (remember the notified version, ask again for a newer one) or one call for the whole start-up flow. S.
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

Migrated and checked on the real window. Nothing open for the project; open for the library: the dialog service and the items from ReleaseUpdaterGui above.

#### Simplifications the library could take over (2026-12-21)

Paths in `ReleaseUpdaterGui/` unless stated. Effort S / M / L. Where another program has the same code, its file is named (seen, not compared line by line).

- **`AtomicFile.WriteAllText(path, text)` in `ErikwnkCore`** - `ReleaseUpdater.Data/Storage/AtomicFile.cs`: temp file, then replace or move, the temp file removed again when it fails. The same in LyricsSync (`FileLyricsAnalysisArtifactStore.WriteAtomic`) and WViewer (`XmlFile.cs`). It is the piece under the `SettingsFile` wish and useful without it. S. Recommended.
- **Text comparison helpers in `ErikwnkCore`** - `ReleaseUpdater.Core/Services/TextNormalization.cs`: `FoldDiacritics` (accents and the letters that are none: ae, o, ss, d, l, th), `LevenshteinDistance`, `SimilarityRatio`, `Normalize` (letters and digits only, a text of symbols only stays). LyricsSync has `TextSimilarity.cs` with the same distance. S. Recommended.
- **A reason from `AppUpdater.BeforeUpdate`** - `MainForm.cs` (`PrepareForUpdate`): the hook returns `bool`, so the program shows its own box and has its own translation (`MainFormUpdateNotNow`). Idea: `Func<Form, string>` that returns the reason (null: go on), shown by the updater in its themed box and its language. S. Recommended.
- **One "busy" for closing and for updating** - `MainForm.cs` (`OnFormClosing` with `ConfirmCloseWhileRunning`, and `PrepareForUpdate`): the same condition (a run, an open edit) is wired twice by hand, and the question of `OnFormClosing` does not work at the end of an update. Idea: `AppForm.BusyReason` (a `Func<string>`): the window asks before closing, and the updater refuses by itself with the same text. Would replace the point above in part. S-M. Recommended together with it.
- **A language event for the user's choice** - `MainForm.cs` (`AppLocalization_LanguageChanged` with the flag `isLoadingSettings`): the event also fires when the program sets the language while loading its settings, so the choice must be told apart by hand. Idea: `LanguageChosen` on the language combo box, fired only for a choice of the user. S. Recommended.
- **Detail for the dialog service above** - `Dialogs.cs`: the program wraps `MessageBox.Show` in `Info` / `Warning` / `Error(owner, message, title)` (fixed `FormSize`) and `AskYesNoCancel` (Enter answers No, the button that loses nothing). `UIStyles.Dialogs` should offer these shapes with a default button.
- **Later: sign-in with PKCE and a loopback callback in `ErikwnkCore`** - `ReleaseUpdater.Spotify/Auth/SpotifyAuthService.cs`, `ReleaseUpdater.Data/Storage/FileTokenStore.cs`: code challenge, a local listener for the one redirect, exchange and renewal of the token, the token file. LyricsSync does the same in `LyricsSync.Spotify/SpotifyAuth.cs`. Only the provider-independent part. M-L.
- **Not proposed, only so that nobody asks again:** a request pacer with a budget per window and a slow mode after a 429 (`ReleaseUpdater.Spotify/Api/SpotifyApiRateLimiter.cs`), a label for the elapsed time of a run (`MainForm.cs`, `elapsedTimeTimer`), a log text box (`MainForm.Layout.cs`, `txtOutput`), file dialogs with filters (`UnreleasedFileDialogs.cs`), an HTML report writer (`HtmlReportWriter.cs`, `ReportTheme.cs`) - one program needs each of them. `VersionRules.cs` (remixes), `PlaylistValidator` and the Spotify calls are knowledge of this program and stay.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05); checked up to `87ef4d3` (2026-12-21), not released since. Open for the library: the wishes above.

Proposals (2026-12-21, from a search of the project for code the library could offer; paths in `SmartRoutine/`). Effort S / M.

- **Tooltips as functions in the factories** - `UI/Helpers/LocalizedControls.cs` (`CreateSymbolButton`, `CreateToggle`), `UI/Controls/RoutinesViewUC.cs` (`CreateRoutineButton`): the same "create, then attach the tooltip that follows the language" is built twice by hand. Idea: `Buttons.CreateSymbol(preset, Func<string> tooltip, size)`, `ToggleSwitches.CreatePrimary(isChecked, Func<string> checkedTip, Func<string> uncheckedTip)`. S. Recommended.
- **The program folder in `%AppData%`** - `Data/RoutineRepository.cs`, `Logic/Services/PageSizeStore.cs`, `UI/Helpers/EmbeddedBrowser.cs`: `%AppData%\<program>` is built three times (`ErrorLog` has it inside already). Idea: `ErikwnkCore` `AppData.Folder(sub)` - created when missing, the name of the program from the entry assembly. S. Recommended.
- **Update check without the boilerplate** - `UI/Forms/MainForm.Update.cs`: two `HttpClient`s kept and disposed by hand, owner / repository constants, a silent try / catch around an `async void`. Idea: `VersionPanel.CheckForUpdateAsync(owner, repository)` that makes and disposes the clients itself and never throws. S. Recommended.
- **Web address from typed text, second program** - `Logic/Services/UrlValidationService.cs` (227 lines: adds `https://`, guesses from a list of endings, allowed schemes incl. mailto / ftp / file). The same wish as `WebAddress.TryNormalize` of ReleaseUpdaterGui, which was not built with one program; now two have it. S-M. Recommended to look at again.
- **A popup per list item on hover** - `UI/Controls/RoutinesViewUC.cs` (`LstRoutines_MouseMove`, `_lastHoveredRoutineIndex`, delayed show, `CancelPendingShow`): details of the item under the mouse. Idea: `ListBox.ItemPopup = index => (title, text)` with delay and hiding built in. S-M. Recommended.
- **Checks for translation tables** - `SmartRoutine.Tests/LocalizationTests.cs`: every key in both languages, no empty text, the same placeholders - each bilingual program writes these three tests. Idea: `AppLocalization.FindProblems()` that lists what is missing, empty or different. S. Recommended.
- **"Save changes?" question** - `UI/Controls/RoutineEditorUC.cs` (`ConfirmSaveStepChangesIfNeeded`, `AskToSaveChanges`: Yes / No / Cancel with own texts). Idea: `MessageBox.AskSaveChanges(owner)` with translated texts, returning save / discard / cancel. S. Recommended.
- **A size per name that changes while the window lives** - `UI/Forms/ExecutionForm.PageSize.cs`, `Logic/Services/PageSizeStore.cs`: the window has its own size for each web page step, kept in a second store because `WindowPlacementStore` is internal. Idea: `AppForm.SwitchBoundsKey(key)` - saves under the old key, restores under the new. M. Only if the store is opened anyway; otherwise the second store stays.

Deliberately kept as own code (nothing to do in the library, so that a later check need not ask again):

- Starting folders, documents and web pages (`Logic/Services/RoutineService.cs`): errors belong into the execution window, not into a box of the library.
- `Shell.OpenFile` for the document step: it refuses scripts and shortcuts, which a routine may open on purpose.
- `ExternalLinkPolicy`: the check has to be silent.
- `_isLoadingStep` in the editor: it guards more than the switches, so `SetCheckedSilently` does not replace it.
- The relative time (`DateTimeHelper`).

### ViewerForTelegram

Migrated, released as 1.3.0; checked up to `8d5be01` (2026-12-21), not released since. Open for the library: the audio session identity above (also WViewer) and:

- **Header button at the left** (`UI/Forms/SettingsForm.cs`, `PlaceHelpNextToThemeButton`): `AddHeaderButton` puts a button only left of the theme button at the right edge; the help button sits at the left edge, mirrored, so the project searches `ContentPanel` for the strip and moves the button itself. Idea: `AddHeaderButton(button, atLeft: true)`. S.
- **Update button in the options window** (`UI/Forms/MainForm.cs`, `OpenSettingsAsync`): the button of `CreateUpdateAvailableButton` is put into `VersionStrip` by hand (`Controls.Add`, `SetChildIndex`, padding). Idea: `OptionsForm.AddUpdateButton(updater, result, version)`. S.
- **Show the update prompt once per version** (`MainForm.CheckForUpdatesAsync`, `Data/UpdateNotificationStore.cs`): own file with the last version told; the library only knows "skip this version" (`RememberSkippedVersion`), which is the user's choice, not "already shown". Idea: `AppUpdater.PromptOncePerVersion` kept in AppData. S-M.
- **A text dialog that fits its text** (`UI/Forms/TelegramApiHelpForm.cs`): a guess in the constructor, measuring in `OnLoad`, growing the window, centering again on the owner, a button row. The same pattern in ReleaseUpdaterGui (`SpotifyClientIdHelpForm`). Idea: `UIStyles.Forms.CreateTextDialog(title, text, buttons)`. M.
- **Known folders and the AppData folder** (`Data/AppPaths.cs`): `SHGetKnownFolderPath` by P/Invoke for the Downloads folder (with a fallback), the program's AppData folder made by hand. Idea: `ErikwnkCore` `KnownFolders.Downloads` and `AppDataFolder.For(name)`. S.
- **Retry with a pause and a general failure classifier** (`MainForm.RunWithRetryAsync`, `Logic/FailureClassifier.cs`, `UI/FailureText.cs`): a few tries with a growing pause on a transient error, not on a rate limit or a cancel; and the sorting of an exception into file missing / access denied / disk full / network with a text in the language of the UI (the exception text is English). The Telegram parts stay in the project. Idea: `ErikwnkCore` `Retry.RunAsync(op, tries, isTransient)` and a classifier of the general kinds. M.
- **Drag a file out of a list** (`MainForm.OnListMouseDown` / `OnListMouseMove`, `PrepareDragFile`, `CleanFileName`): drag threshold, a copy under a clean name in `%TEMP%`, wiped when the window closes. Idea: `UIStyles.Files.BeginFileDrag(control, path, cleanName)`. S-M. (Related: the wish to drag a text out of a text box.)
- **Fixed columns of the grid** (`MainForm.AddColumn`, `HeaderWidth`, `FormatColumnWidth`, `SizeColumnWidth`): a width from the header with room for the sort arrow, or from the widest text the column can show (measured, follows font and DPI), fill weights, right alignment with padding. Idea: `StyledGrid.AddTextColumn(header, fill / width / fitHeader / fitText, alignRight)`. M.
- **Three workarounds at the grid** (`MainForm`, `CellPainting`, `DismissHangingCellTooltip`, `SelectionBackColor`): (1) the dotted focus frame shows on a full-row selection and is painted away; (2) a cell tooltip stays over a row that is removed, so `ShowCellToolTips` is switched off and on; (3) the selection color is set to the accent by hand. Idea: no focus frame with `FullRowSelect`, close the tooltip when rows go, a selection in the accent color as an option of the factory. S each.
- **Drop-down as wide as its longest entry, tooltip when the closed box cuts the text** (`MainForm.RefreshGroupComboHints`, `UpdateGroupComboTooltip`): measured by hand. Idea: `AutoDropDownWidth` and `ShowClippedTooltip` on the library combo box. S.
- **Follow the theme** (`UI/AppSurfaces.cs`, `Follow`): set a color now and again at every theme change while the control lives; `ThemeWatcher.Attach` does the same. Idea: make it reachable, e.g. `UIStyles.Colors.Follow(control, apply)`. S.
- **Deferred: a color of its own per theme** (`UI/AppSurfaces.cs`): the row of the playing track has other colors on the dark and on the light theme. Wish: give one control a color for each theme that follows a change; the own class stays until then.

### WViewer

Migrated, checked up to `c0f1351` (2026-12-21). Open for the project: **try the place memory with the real failing monitor** (off, on, also maximized and in another resolution) and report. The main window uses `RememberBoundsKey = "Main"`; the windows opened by a preset have the key set to null, so they keep their places in memory only.

Deliberately not taken over (so that a later check need not ask again):

- `FlowLayoutPanels.CreateButtonRow`: puts Save / Cancel at the right; the editors keep them at the left, under the fields.
- Text buttons as wide as their text: the project keeps its own width (at least 100 px, more room beside the text).
- `UIStyles.SystemLanguage` (English stays the default), `FullScreenKeys` (F11 enlarges a single view), `DragToMove` (the title bar comes back at the top edge),
  `LoadEmbeddedIcon` / `UIStyles.Scale` (the existing code is enough).
- Kept for now: `LinkDrag.cs` (dragging a text out of a text box, see the wishes above), `SafeDispose`, the workaround for the dark box at the right edge of an `AutoScroll` panel, the minimum row height for a `ComboBox`.

Simplifications found in WViewer (2026-12-21, confirmed by the user; project code in `WViewer/`):

1. **Atomic file writing** (`Data/Repositories/XmlFile.cs`, ErikwnkCore): write `<file>.tmp`, then `File.Move(overwrite)`; a file that cannot be parsed is copied to `<file>.damaged` before anything overwrites it. Third user of the "Settings file" wish (with LyricsSync and `AtomicFile` of ReleaseUpdaterGui). S-M.
2. **Typed settings file** (`Data/Repositories/ViewSettingsStore.cs`): one value per line read by index, `Save(...)` with nine optional parameters, not atomic, a new setting means a new line number. Wish: `Get<T>(key, default)` / `Set` and a `Changed` event for the windows of one program; same wish as the "Settings file". M.
3. **A closed `ComboBox` must not change its entry on the wheel** (`UI/Controls/WheelGuard.cs`, installed in `Program.Main`): option of the library box - the wheel goes to the panel behind it, an open list scrolls as usual. The project does it with a global message filter. S.
4. **Pointer probe for foreign windows** (`UI/Controls/PointerProbe.cs`): a WebView2 reports no mouse or drag events to WinForms. Wish: `UIStyles.Pointer.IsOver(control)` (`WindowFromPoint`, not covered), `IsOverOwnProcess(point)`, `IsMenuOpen()` (also the edit menu of a library text field), `IsPrimaryButtonDown()` (honors swapped buttons). S-M; only if the library wants to support WebView2 hosts.
5. **Messages** (`UI/Notifications/ErrorNotification.cs`): a toast over the window when a visible one exists, else a message box; the "save changes?" question with three buttons (save and close / close without saving / cancel, texts changeable, result `true` / `false` / `null`); a Yes/No confirmation with a default title. S.
6. **Settings sidebar** (`UI/Forms/SettingsSidebar.cs`): every program starts the same - section "Appearance" with language box and theme button, a scrolling `PropertyTable`, a close button in a header, the version bar below; plus a row with a switch and an info symbol, and a switch with three texts (tooltip on, tooltip off, label). Wish: a `SettingsSidebar` control or a `FormOptions` option. M.
7. **Link out of a drop** (`UI/Controls/DroppedTextReader.cs`): browser address formats (`UniformResourceLocatorW`, `UniformResourceLocator`), text, a dropped file as `file:///...`; `TextDragDropHelper.EnableTextDragDrop` handles only the text. Wish: the formats in the helper. S.

Kept as own code for now (so that a later check need not ask again): `StartQueue` (staggered start of views), `TitleBarAutoHide` (only if a second program needs it), `BrowserEnvironment` (the library has no WebView2 dependency), `SiteIconProvider` (with `SiteLogo` above), `QuietChange` (a second user of `UpdateWithoutDrawing`, nothing to add).
