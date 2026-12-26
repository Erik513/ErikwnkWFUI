# What is new, for checking the projects

The library grows step by step; this list is for going back to a project that was already worked on and checking whether
something new is of use to it. Newest day first. Details: [CHANGELOG.md](../CHANGELOG.md), [CONTROLS.md](CONTROLS.md), the
XML comments.

**Reset on 2026-12-18:** all six projects have gone through everything up to `7ebc5f5`. What was fixed after a project's
own check (see the table) acts by itself with the next build.

Days that every project is past move to [WHATS-NEW-ARCHIVE.md](WHATS-NEW-ARCHIVE.md) by themselves (`tools/check-library-news.sh`).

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

## Checked up to

| Project | Library commit | Date | Note |
|---|---|---|---|
| LyricsSync | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; square look, `SplitContainer`, `RunBusy`, About on the window; `ShowText` not used; `SettingsFile` later |
| SmartRoutine | `523462f` | 2026-12-26 | ItemPopup with ItemPopupShowAlways replaces the own hover code; popup is neutral now (wish: colors) |
| ReleaseUpdaterGui | `523462f` | 2026-12-26 | typed factories, casts removed; ErikwnkCore `a8ed78b` |
| ViewerForTelegram | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; About on the window, typed factories; chat box checked (24 px, text in line); ShowText colors not used |
| DealOrNoDeal | `523462f` | 2026-12-26 | ErikwnkCore `a8ed78b`; `FormOptions.About`, factory cast removed; BusyReason, Dialogs.Confirm; own resize workaround kept |
| WViewer | `523462f` | 2026-12-26 | typed factories, casts removed; real monitor test still open |
