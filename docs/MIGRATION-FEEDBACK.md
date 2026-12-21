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

From ReleaseUpdaterGui (2026-12-17), not built yet: a symbol button per grid row (`DataGridView.AddSymbolColumn`), a table from the clipboard or a CSV file (`ErikwnkCore` `TextTable`), a quiet `Shell.OpenFile` (only the reason back) and telling an empty clipboard from a held one (`Clipboard.TryGetText`). Not built, too special or a few lines in the program: a switch symbol with two actions, `WebAddress.TryNormalize`, `InputBoxForm.AddButton`, a column-mapping dialog, `.xlsx` / `.docx` tables.

Second round of the library itself: content jitter when the left or top edge of an `AppForm` is dragged; resize / hover flicker check of every control; 7.5 DPI check; 8.3 remove the `[Obsolete]` aliases (see the memory notes).

## Todo in the projects

What each project did with the library is in `WHATS-NEW.md` (table at its end); what was answered and taken over is deleted here (git keeps it).

### DealOrNoDeal

Migrated and finished. Nothing open.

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

Migrated and checked on the real window. Nothing open for the project; open for the library: the dialog service and the items from ReleaseUpdaterGui above.

### SmartRoutine

Migrated, released as v1.2.0 (2026-11-05); checked up to `87ef4d3` (2026-12-21), not released since. Open for the library: the wishes above.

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

Migrated, checked up to `c0f1351` (2026-12-21). Open for the project: **try the place memory with the real failing monitor** (off, on, also maximized and in another resolution) and report. The main window uses `RememberBoundsKey = "Main"`; the windows opened by a preset have the key set to null, so they keep their places in memory only.

Deliberately not taken over (so that a later check need not ask again):

- `FlowLayoutPanels.CreateButtonRow`: puts Save / Cancel at the right; the editors keep them at the left, under the fields.
- Text buttons as wide as their text: the project keeps its own width (at least 100 px, more room beside the text).
- `UIStyles.SystemLanguage` (English stays the default), `FullScreenKeys` (F11 enlarges a single view), `DragToMove` (the title bar comes back at the top edge),
  `LoadEmbeddedIcon` / `UIStyles.Scale` (the existing code is enough).
- Kept for now: `LinkDrag.cs` (dragging a text out of a text box, see the wishes above), `SafeDispose`, the workaround for the dark box at the right edge of an `AutoScroll` panel, the minimum row height for a `ComboBox`.
