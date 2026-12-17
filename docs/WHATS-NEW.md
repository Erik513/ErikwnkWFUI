# What is new, for checking the projects

Since Monday 2026-12-14. The library grows step by step; this list is for going back to a project that was already
worked on and checking whether something new is of use to it. Newest day first. Details: [CHANGELOG.md](../CHANGELOG.md),
[CONTROLS.md](CONTROLS.md), the XML comments.

## Prompt for a project chat

```text
Read C:\Users\Kosta\source\repos\ErikwnkWFUI\docs\WHATS-NEW.md. In the table at its end, look up up to which
library commit this project was last checked, and check everything that is newer (git log in the library tells
the order). Go through the points one by one: what looks or behaves differently by itself, which own code of
this project can go, and what would be of use here. Tell me the list first, then change what I agree to, build
and test. Afterwards put the library commit and the date into the table. Put only what is missing or does not
fit into docs\MIGRATION-FEEDBACK.md; change nothing else in the library.
```

## 2026-12-17 (Thursday)

### Added in the evening (from the proposals of ReleaseUpdaterGui)

- [ ] **Changes by itself:** a text button made without a size is as wide as its text; a label as editor of a
      `PropertyTable` row is in the middle of the row.
- [ ] Own row of buttons at the foot of a window: `UIStyles.FlowLayoutPanels.CreateButtonRow(right, left)` (a left control
      docked to fill takes the free room).
- [ ] Own timer that saves or searches after a pause: `UIStyles.Debounce(action, ms)`.
- [ ] Own try / catch around the clipboard: `UIStyles.Clipboard.TryGetText` / `TrySetText`.
- [ ] `Process.Start` for a report or a document: `UIStyles.Shell.OpenFile`.
- [ ] Own loading of the window icon from a resource: `UIStyles.Icons.LoadEmbeddedIcon`.

### Looks or behaves differently without a code change

- [ ] `UIStyles.Shell.OpenFolder` opens the right folder also under a moved library (OneDrive): own code for that can go.
- [ ] `LocalizedComboBox.Text` follows the language.
- [ ] The info symbol is brighter under the mouse, and its popup shows also while the window is not in front (an own info label for that can go).
- [ ] `ListBox` / `TitledListBox`: clean item texts, above all on the light theme (`6b8a062`).
- [ ] The formerly blue button presets (`Edit`, `Refresh`, `Login`, `Sync`, `Download`, `Upload`, `Share`, `Send`,
      `Info`, `Help`, `Mail`, `Calendar`, `Link`, `Globe`) are in the accent color (`d93be0a`).
- [ ] Switches of `ToggleSwitches.CreateStandard` are light while on, dark theme (`7d71253`).
- [ ] Pressed buttons stay readable with a bright accent; low text buttons (20-25 px) show g, j, y whole (`d93be0a`).

### Own code that can go

| If the project has | Use | Since |
|---|---|---|
| a log file for errors | `ErikwnkCore.ErrorLog.Write(context, exception)` | ErikwnkCore `069638f` |
| handlers for unhandled exceptions | `UIStyles.Errors.HandleUnhandled(beforeShow)` | `6b8a062` |
| a text box with a "browse" button | `UIStyles.TextBoxes.CreatePath(...)` (file or folder) | `6b8a062` |
| a choice of the language at the first start | `UIStyles.Language = UIStyles.SystemLanguage` | `6b8a062` |
| a symbol button that is switched on and off | `UIStyles.Buttons.CreateToggleSymbolStandard` / `Primary` | `b02a30b` |
| a button with a symbol and a text | `UIStyles.Buttons.CreateSymbolTextStandard` / `Primary` | `7d71253` |
| an own microphone drawing | `UIStyles.Symbols.MicrophoneHandheld` / `Buttons.Presets.MicrophoneHandheld` | `79696ce` |
| an info or warning symbol with a popup | `UIStyles.Labels.CreateInfoSymbolStandard` / `Primary` | `7d71253` |
| flags against events while a switch is set from code | `ToggleSwitch.SetCheckedSilently` | `7d71253` |
| combo box items with translated texts, refilled on a language change | `UIStyles.ComboBoxes.CreateLocalizedStandard<T>()` | `bb5961b` |
| tooltips set again on a language change | `UIStyles.LocalizeTooltip(control, () => text)` | `bb5961b` |
| a translated text on the cancel button of a progress window | `ProgressForm.LocalizeCancelButton` | `7d71253` |
| `Process.Start` for a folder or a link | `UIStyles.Shell.OpenFolder` / `OpenUrl` | `7d71253` |
| own DPI arithmetic | `UIStyles.Scale(control, pixelsAt96)` | `7d71253` |
| code that brings the running instance to the front | `UIStyles.Forms.BringRunningInstanceForward()` / `BringForward(form)` | `7d71253` |
| a last list column sized by hand | `ListView.StretchLastColumn` | `7d71253` |
| tab widths computed by hand | `TabControl.EqualTabWidths` | `7d71253` |
| own F11 / Escape handling | `FormOptions.FullScreenKeys`, `AppForm.FullScreenRequested` (cancel it to animate) | `f86623a` |

## 2026-12-16 (Wednesday)

- [ ] Own code to move a window by a control: `UIStyles.Forms.DragToMove(control)` (`21d086f`).
- [ ] Own workaround for popups in a small window or for the symbol size of a resized button: can go (`21d086f`).
- [ ] A password that should be locked against an accidental change: `UIStyles.TextBoxes.CreateLockable(..., password: true)` (`a823341`).
- [ ] A widened `SeekBar` time label: not needed any more (`a823341`).
- [ ] Tests or pictures with `UITesting.Render`: overlapping controls, placeholders and the title bar are right now (`da8af6b`, `a823341`, `2099ba5`).

## 2026-12-15 (Tuesday)

- [ ] The logo in the title bar is 26 px, centered (`d404975`); changes by itself.
- [ ] A button that leaves the full screen: `UIStyles.Symbols.ExitFullscreen` / `Buttons.Presets.ExitFullscreen` (`5f1615a`).

## 2026-12-14 (Monday)

- [ ] Windows over an always-on-top window are on top too: own code for that can go (`5c62c38`).
- [ ] The updater says when the program folder cannot be written to, instead of downloading (`5c62c38`, ErikwnkCore `8a2d2b8`).
- [ ] A pressed standard button with a black, white or gray accent is a shade of the fill, not a black or white block (`efcdf9f`).

## Checked up to

| Project | Library commit | Date | Note |
|---|---|---|---|
| LyricsSync | `1c1324a` | 2026-12-17 | |
| SmartRoutine | `cc51519` | 2026-12-17 | |
| ReleaseUpdaterGui | `ebe79f8` | 2026-12-17 | |
| ViewerForTelegram | `c4c570b` | 2026-12-17 | |
| DealOrNoDeal | `7fc9059` | 2026-12-17 | |
| WViewer | `74b6ed8` | 2026-12-17 | |
