# Second pass over the controls - checklist

Agreed on 2026-12-22. One control after the other: first the checks, then the wishes listed for that control (design is
agreed with the user before anything is built). The details of a wish are in [MIGRATION-FEEDBACK.md](MIGRATION-FEEDBACK.md),
under the project named in brackets.

## Order (decided 2026-12-23)

As in the first round, control by control in the alphabetical order of the Showcase pages. The wishes below are built when their control is reached;
`AppForm` is done.

Buttons (next), CheckBoxes, ComboBoxes, ContextMenuStrip, DataGridView, Forms (the dialogs), GroupBoxes, InfoPopupForm, Labels, ListBox, ListView,
NumericUpDown, Panels, ProgressBars, PropertyTable, RadioButtons, Spinner, Symbols, TabControl, TextBoxes, ToastForm, ToggleSwitches, TrackBar
(with VolumeControl).

## Steps per control (decided 2026-12-23)

Report after each step and wait for the user's word.

1. Original control: anything the Windows control can that is missing? New names consistent?
2. Features and bugs: own proposals first, then the user's notes, the wishes below, and animation where the control needs one (discussed first).
   Rounded corners (see below) are built here too, where the control has a box of its own.
3. Tests, with edge cases.
4. Looks: light and dark, every single color selectable, square / 4 px / 8 px corners, the checks below.
5. Showcase and language (German, English), comments.
6. Refactoring and bug hunt.
7. A second, final check with fresh eyes.

The whole-project analysis (report only) after about every fifth control and at the end.

One branch per control (`second-pass/<control>`, from `Erikwnk`), one control at a time; when all steps are done it is merged back with a merge
commit and deleted. Small fixes in between go on `Erikwnk` directly.

## Rounded corners (decided 2026-12-23, for every control)

Three levels: square (0 px, the default, as before), 4 px, 8 px. A program picks one once; every single control (and window) can be set
differently, so some stay square while the rest are round. Considered with each control when it is reached.

- [x] The setting (`UIStyles.Corners`, `SetCorners`, `FormOptions.Corners`) and the windows, 2026-12-23. To check by hand.
- [x] Text boxes, combo boxes and number fields, 2026-12-23. To check by hand.

## Checks for every control

- [ ] No flicker while resized (slowly, fast), hovered, scrolled, typed into, enabled / disabled.
- [ ] Looks right at 125, 150 and 200 % (needs a per-monitor DPI mode in the Showcase first).
- [ ] Disabled text readable in the Light theme (`TextDisabled` is faint).

## Animations (noted 2026-12-22)

One general part in the library, each control only says what moves. How it is built (above all for performance) is
discussed with the user before the first line.

1. Engine: duration and easing give a progress from 0 to 1 (see `FrameTicker`; `AnimationSettings` switches all off).
2. Values: number, color or position from that progress.
3. View transitions: picture before, picture after, an overlay (`CrossFade`, later morph and zoom, from LyricsSync).

Order: engine, tried out on `ToggleSwitch`; then the small effects when their control is reached (hover color of
`Button` and `CheckBox`, gliding `ProgressBar`, ...); view transitions (`TabControl`, `MultiPanel`, views) last.

The user's way in LyricsSync, to take over: while a box grows or shrinks, the controls in it are hidden and come back
when the movement has ended. Never stretch content while it moves.

## Wishes per control

### TabControl

- [ ] Round the frame of the page together with what lies in it (the panel inside stays square otherwise).
- [x] Switching tabs: while the page is being built, the area is one flat color with only a scrollbar showing; the page should appear in one piece. (2026-12-23; to be checked on the screen.)

### AppForm, title bar (done 2026-12-23)

- [x] Content jitters while the left or top edge is dragged: for windows with `HideContentWhileResizing` (2026-12-22).
  Measured 2026-12-22 (Release, hidden desktop, noisy by about half): an empty `AppForm` takes 6-7 ms per resize step,
  a Showcase page 29-330 ms (TextBoxes worst, 174 controls), of that 70-80 % layout and the rest painting. 30 library
  controls of a kind cost about as much as 30 Windows originals (`ListBox`, `ListView` up to twice). So the lever is
  not the single control but how much is laid out while dragging.
  Tried and decided (the user, hide the content; built as `HideContentWhileResizing`): layout held while dragging 47-104 ms per step,
  content hidden while dragging 12-23 ms (today 97-292), with one layout of 70-260 ms on release.
- [x] Own buttons in the title bar (WViewer): `AddTitleBarButton` (2026-12-22).
- [x] Keep the layout still while an edge is dragged (DealOrNoDeal): `HideContentWhileResizing` (2026-12-22).
- [x] One `BusyReason` for closing and for updating (ReleaseUpdaterGui): `AppForm.BusyReason` (2026-12-23).
- [x] A remembered size per name that changes while the window lives (SmartRoutine): `AppForm.UseSizeFor` (2026-12-23).
- [x] Snapping to half the screen (Win+Arrow, drag to the edge), 2026-12-23. To check by hand.
- [x] The snap layouts of Windows 11 (the fly-out over the maximize button), 2026-12-23. To check by hand.
- Only on request: maximize button choosing work area or full screen.

### Panels

- [x] A block of controls centered in the middle (DealOrNoDeal). Built 2026-12-23: `UIStyles.Panels.CreateCentered` / `CreateCenteredRow`.

### PropertyTable

- [x] 2026-12-23: the mouse wheel over a combo box in a row changes its entry instead of scrolling the table (ViewerForTelegram switches it off itself). Check the
  other editors too (`NumericUpDown`, `TrackBar`).
- [x] Long labels wrap or end in an ellipsis with a tool tip (WViewer). Already so: two lines, then a tool tip; `LabelWidth`.
- [ ] Settings sidebar: appearance section, scrolling table, close button, version bar (WViewer).
- [x] `ClearRows` may leave an editor whose drop-down is open. 2026-12-23: the list is closed first (tested in a hidden window, not by hand).

### TextBox

- [x] `CreateBorderless(colors:)`. (2026-12-23)
- [x] `SelectAllOnClick` for a read-only field that is there to be copied (ViewerForTelegram).
- [ ] Drag a text out of a box, swap two boxes (WViewer).

### ListBox

- [x] A popup per item on hover (SmartRoutine): `ItemPopup` (2026-12-23).

### ListView, DataGridView

- [x] Drag a file out of a list (ViewerForTelegram): `UIStyles.FileDrag` (2026-12-23). To check by hand.
- [x] Grid columns with a width that fits header or widest text (ViewerForTelegram).
- [x] A symbol button per grid row (ReleaseUpdaterGui).
- Only on request: toggle the mark of whole rows; undo button in the toast after a delete.

### Dialogs (MessageBox, InputBox, toast) (done 2026-12-23, to check by hand)

- [x] Replaceable dialog service for tests, with `Info` / `Warning` / `Error` / `AskYesNoCancel` (ReleaseUpdaterGui).
- [x] Toast when a window is visible, else a box; Yes / No with a default title (WViewer).
- [x] A text dialog that fits its text (ViewerForTelegram, ReleaseUpdaterGui).
- [x] The release notes of the update window do not look nice (the user, 2026-12-23): show them as formatted text (headings larger and bold,
  indented lists, clickable links). Today `ReleaseNotesText` only strips the Markdown marks to plain text (since 2026-11-23); check also what is
  left raw (tables, code blocks, pictures, HTML) and whether the program where it was seen has the current library.
- [x] A small "About" window (name, version, "© 2026 Erik Wink", license, link to GitHub), optionally opened by a click on the version number of the
  `VersionPanel`; the strip itself looks as before (the user, 2026-12-23).

### Colors and theme (with whichever control needs it first)

- [ ] A public way to follow the theme (ViewerForTelegram).
- [ ] One control with a color of its own per theme (ViewerForTelegram).

### At the end of the pass

- [ ] Remove the `[Obsolete]` names (first check that no project uses them).

## Without a control - separately, whenever it fits

- [ ] `WebAddress.Repair` and a reason why an address is wrong (SmartRoutine).
- [ ] Find translation keys that are used but missing (SmartRoutine).
- [ ] Retry with a pause, classifier of failures (ViewerForTelegram).
- [ ] Download a file, atomic and with progress (LyricsSync).
- [ ] Sign-in with PKCE (LyricsSync, ReleaseUpdaterGui).
- [ ] Name and logo in the Windows volume mixer (SmartRoutine, ViewerForTelegram, WViewer).
- [ ] Tell library controls from hand-made ones (SmartRoutine).
- [ ] Table from clipboard or CSV, quiet `Shell.OpenFile`, `Clipboard.TryGetText` (ReleaseUpdaterGui).
- [ ] WViewer's building blocks: toolbar above a list, confirm bar, link row, preset tile, layout picker.

## Later (LyricsSync, "some other time")

Image view with cross-fade, compact stepper, `SplitContainer`, stat tile, accent color from a picture.
