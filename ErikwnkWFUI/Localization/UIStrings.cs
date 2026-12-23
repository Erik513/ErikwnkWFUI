using System;
using System.Collections.Generic;
using System.Globalization;
using ErikwnkCore;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Localization
{
    /// <summary>
    /// User-facing text for the handful of built-in dialogs/controls that ship
    /// their own copy (update prompt, title bar tooltips). Defaults to English so
    /// existing consumers see no change; set <see cref="Language"/> (e.g. via
    /// UIStyles.Language) to switch everything at once, at startup or live at
    /// runtime - LanguageChanged lets already-built controls (like the title
    /// bar's own tooltips) react immediately.
    /// </summary>
    internal static class UIStrings
    {
        private static UILanguage _language = UILanguage.English;

        // The language of the library and the language of the program's own texts (AppLocalization) are ONE setting: whichever is set, the
        // other follows, so nobody has to remember to set both. The library adopts what AppLocalization already has when it is first used.
        static UIStrings()
        {
            _language = ToUILanguage(AppLocalization.Language);
            AppLocalization.LanguageChanged += (sender, e) =>
            {
                UILanguage language = ToUILanguage(AppLocalization.Language);

                if (_language != language)
                    Language = language;
            };
        }

        private static UILanguage ToUILanguage(AppLanguage language)
        {
            return language == AppLanguage.German ? UILanguage.German : UILanguage.English;
        }

        public static UILanguage Language
        {
            get { return _language; }
            set
            {
                if (_language == value)
                    return;

                _language = value;
                AppLocalization.Language = value == UILanguage.German ? AppLanguage.German : AppLanguage.English;
                LanguageChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static event EventHandler LanguageChanged;

        /// <summary>
        /// The culture a number is written in, by the language of the library (not the one of the computer): the decimal sign and the
        /// way a percentage is written ("42%" in English, "42 %" in German).
        /// </summary>
        public static CultureInfo NumberCulture
        {
            get { return CultureInfo.GetCultureInfo(_language == UILanguage.German ? "de-DE" : "en-US"); }
        }

        private static readonly Dictionary<string, string> English = new Dictionary<string, string>
        {
            ["Errors.Unexpected"] = "An unexpected error occurred.\n\n{0}\n\nDetails: {1}",
            ["TextBox.Browse"] = "Browse (F4)",
            ["TitleBar.Minimize"] = "Minimize",
            ["TitleBar.Maximize"] = "Maximize",
            ["TitleBar.Restore"] = "Restore",
            ["TitleBar.Close"] = "Close",

            ["ProgressForm.Title"] = "Please wait",
            ["ProgressForm.Cancel"] = "Cancel",
            ["Shell.OpenFailed"] = "Could not open {0}",
            ["ProgressForm.Close"] = "Close",
            ["ProgressForm.Elapsed"] = "{0} elapsed",
            ["ProgressForm.ElapsedLeft"] = "{0} elapsed \u00B7 about {1} left",
            ["InputBox.Title"] = "Input",
            ["InputBox.Ok"] = "OK",
            ["InputBox.Cancel"] = "Cancel",
            ["OptionsForm.Title"] = "Options",
            ["OptionsForm.Save"] = "Save",
            ["OptionsForm.Cancel"] = "Cancel",
            ["OptionsForm.General"] = "General",
            ["OptionsForm.SwitchToLight"] = "Switch to light theme",
            ["OptionsForm.SwitchToDark"] = "Switch to dark theme",
            ["OptionsForm.AccentColor"] = "Accent color",
            ["OptionsForm.Language"] = "Language",
            ["OptionsForm.AlwaysOnTop"] = "Always on top",
            ["OptionsForm.StartWithWindows"] = "Start with Windows",
            ["OptionsForm.ResetToDefaults"] = "Reset to defaults",
            ["OptionsForm.Saved"] = "Settings saved",
            ["OptionsForm.DefaultsRestored"] = "Defaults restored",
            ["OptionsForm.Accent.Blue"] = "Blue",
            ["OptionsForm.Accent.Red"] = "Red",
            ["OptionsForm.Accent.Orange"] = "Orange",
            ["OptionsForm.Accent.Amber"] = "Amber",
            ["OptionsForm.Accent.Yellow"] = "Yellow",
            ["OptionsForm.Accent.Green"] = "Green",
            ["OptionsForm.Accent.Teal"] = "Teal",
            ["OptionsForm.Accent.Cyan"] = "Cyan",
            ["OptionsForm.Accent.Indigo"] = "Indigo",
            ["OptionsForm.Accent.Purple"] = "Purple",
            ["OptionsForm.Accent.Magenta"] = "Magenta",
            ["OptionsForm.Accent.Pink"] = "Pink",
            ["OptionsForm.Accent.Brown"] = "Brown",
            ["OptionsForm.Accent.Gray"] = "Gray",
            ["OptionsForm.Accent.BlackOrWhite"] = "Black/White",

            ["Update.AvailableTitle"] = "Update available",
            ["Update.AvailableMessage"] = "A new version is available.",
            ["Update.Later"] = "Later",
            ["Update.Skip"] = "Skip this version",
            ["Update.DownloadFailed"] = "The update could not be downloaded.",
            ["Update.WhatsNew"] = "What's new",
            ["Update.UpdateNow"] = "Update now",
            ["Update.Downloading"] = "Downloading update...",
            ["Update.Ready"] = "Update completed successfully.",
            ["Update.ReadyClosing"] = "Update completed successfully - the program closes now.",
            ["Busy.CloseAnyway"] = "Close anyway?",
            ["Busy.UpdateLater"] = "The update can be installed when this is finished.",

            ["Update.DownloadFailedMessage"] = "The update download failed. Opening the release page instead.",
            ["Update.FolderNotWritableMessage"] = "The program's folder cannot be written to, so the program cannot update itself. Opening the release page instead.",
            ["Update.AvailableTooltip"] = "A new version is available - click to update",

            ["MessageBox.Title"] = "Notice",
            ["MessageBox.Ok"] = "OK",
            ["MessageBox.Yes"] = "Yes",
            ["MessageBox.No"] = "No",
            ["MessageBox.Details"] = "Details",
            ["MessageBox.Retry"] = "Retry",
            ["MessageBox.Abort"] = "Abort",
            ["MessageBox.Ignore"] = "Ignore",
            ["MessageBox.Help"] = "Help",
            ["MessageBox.Cancel"] = "Cancel",
            ["MessageBox.Save"] = "Save",
            ["MessageBox.Discard"] = "Don't save",
            ["MessageBox.SaveChanges"] = "Do you want to save your changes?",
            ["MessageBox.SaveChangesTitle"] = "Unsaved changes",

            ["TabControl.AddTab"] = "Add tab",
            ["TabControl.RenameTab"] = "Rename tab",
            ["TabControl.CloseTab"] = "Close tab",
            ["TabControl.SortTabs"] = "Sort tabs by name",
            ["TabControl.NewTabTitle"] = "New tab",
            ["TabControl.LockedRenameAndClose"] = "This tab cannot be renamed or closed",
            ["TabControl.LockedRename"] = "This tab cannot be renamed",
            ["TabControl.LockedClose"] = "This tab cannot be closed",
            ["MultiPanel.PreviousPage"] = "Previous page",
            ["MultiPanel.NextPage"] = "Next page",
            ["VolumeControl.Mute"] = "Mute",
            ["VolumeControl.Unmute"] = "Unmute",
            ["VolumeControl.Volume"] = "Volume",
            ["ToggleSwitch.Toggle"] = "Switch",
            ["TextBox.Edit"] = "Edit",
            ["TextBox.Accept"] = "Save",
            ["TextBox.ShowPassword"] = "Show password",
            ["TextBox.HidePassword"] = "Hide password",
            ["TabControl.ScrollLeft"] = "Scroll tabs left",
            ["TabControl.ScrollRight"] = "Scroll tabs right",
            ["TabControl.ScrollUp"] = "Scroll tabs up",
            ["TabControl.ScrollDown"] = "Scroll tabs down",

            ["ListView.CopySelection"] = "Copy",
            ["ListView.CopyAll"] = "Copy all",
            ["ListView.CopySelectionWithHeader"] = "Copy with header",
            ["ListView.CopyAllWithHeader"] = "Copy all with header",
            ["ListView.SelectAll"] = "Select all",
            ["ComboBox.Remove"] = "Remove",
            ["Close.ClickAgain"] = "Click again to close",
            ["About.Title"] = "About {0}",
            ["About.Website"] = "Website",
            ["Notes.Copy"] = "Copy",
            ["Dialogs.Info"] = "Information",
            ["Dialogs.Warning"] = "Warning",
            ["Dialogs.Error"] = "Error",
            ["Dialogs.Confirm"] = "Please confirm",
            ["ListView.RowCopied"] = "Row copied",
            ["ListView.RowsCopied"] = "{0} rows copied",
            ["ListView.WithHeaderSuffix"] = " (with header)",

            ["DataGridView.WithHeaderSuffix"] = " (with header)",
            ["DataGridView.DeleteRow"] = "Delete row",
            ["DataGridView.DeleteRowHeader"] = "Del",
            ["DataGridView.AddRow"] = "Add row",
            ["DataGridView.EnumerationHeader"] = "#",
            ["DataGridView.RowNumber"] = "Row number",
            ["DataGridView.CellCopied"] = "Cell copied",
            ["DataGridView.CellsCopied"] = "{0} cells copied",
            ["DataGridView.CellCut"] = "Cell cut",
            ["DataGridView.CellsCut"] = "{0} cells cut",
            ["DataGridView.CellCleared"] = "Cell cleared",
            ["DataGridView.CellsCleared"] = "{0} cells cleared",
            ["DataGridView.RowPasted"] = "Row pasted",
            ["DataGridView.RowsPasted"] = "{0} rows pasted",
            ["DataGridView.CellsPasted"] = "{0} cells pasted",
            ["DataGridView.RowDeleted"] = "Row deleted",
            ["DataGridView.RowsDeleted"] = "{0} rows deleted",
            ["DataGridView.RowInserted"] = "Row inserted",
            ["DataGridView.RowCut"] = "Row cut",
            ["DataGridView.RowsCut"] = "{0} rows cut",
            ["DataGridView.ContextMenuCut"] = "Cut cells",
            ["DataGridView.ContextMenuCutRows"] = "Cut rows",
            ["DataGridView.ContextMenuCopySelection"] = "Copy",
            ["DataGridView.ContextMenuCopySelectionWithHeader"] = "Copy with header",
            ["DataGridView.ContextMenuCopyAll"] = "Copy all",
            ["DataGridView.ContextMenuCopyAllWithHeader"] = "Copy all with header",
            ["DataGridView.ContextMenuSelectAll"] = "Select all",
            ["DataGridView.ContextMenuPaste"] = "Paste",
            ["DataGridView.ContextMenuClear"] = "Delete cells",
            ["DataGridView.ContextMenuDeleteRows"] = "Delete rows",
            ["DataGridView.ContextMenuInsertRowAbove"] = "Insert row above",
            ["DataGridView.ContextMenuInsertRowBelow"] = "Insert row below",
            ["TextField.Clear"] = "Clear",
            ["TextField.Search"] = "Search",
            ["TextField.Undo"] = "Undo",
            ["TextField.Cut"] = "Cut",
            ["TextField.Copy"] = "Copy",
            ["TextField.Paste"] = "Paste",
            ["TextField.SelectAll"] = "Select all",
        };

        private static readonly Dictionary<string, string> German = new Dictionary<string, string>
        {
            ["Errors.Unexpected"] = "Ein unerwarteter Fehler ist aufgetreten.\n\n{0}\n\nEinzelheiten: {1}",
            ["TextBox.Browse"] = "Durchsuchen (F4)",
            ["TitleBar.Minimize"] = "Minimieren",
            ["TitleBar.Maximize"] = "Maximieren",
            ["TitleBar.Restore"] = "Wiederherstellen",
            ["TitleBar.Close"] = "Schließen",

            ["ProgressForm.Title"] = "Bitte warten",
            ["ProgressForm.Cancel"] = "Abbrechen",
            ["Shell.OpenFailed"] = "{0} konnte nicht ge\u00F6ffnet werden",
            ["ProgressForm.Close"] = "Schlie\u00DFen",
            ["ProgressForm.Elapsed"] = "{0} vergangen",
            ["ProgressForm.ElapsedLeft"] = "{0} vergangen \u00B7 noch ca. {1}",
            ["InputBox.Title"] = "Eingabe",
            ["InputBox.Ok"] = "OK",
            ["InputBox.Cancel"] = "Abbrechen",
            ["OptionsForm.Title"] = "Optionen",
            ["OptionsForm.Save"] = "Speichern",
            ["OptionsForm.Cancel"] = "Abbrechen",
            ["OptionsForm.General"] = "Allgemein",
            ["OptionsForm.SwitchToLight"] = "Zum hellen Design wechseln",
            ["OptionsForm.SwitchToDark"] = "Zum dunklen Design wechseln",
            ["OptionsForm.AccentColor"] = "Akzentfarbe",
            ["OptionsForm.Language"] = "Sprache",
            ["OptionsForm.AlwaysOnTop"] = "Immer im Vordergrund",
            ["OptionsForm.StartWithWindows"] = "Mit Windows starten",
            ["OptionsForm.ResetToDefaults"] = "Auf Standard zurücksetzen",
            ["OptionsForm.Saved"] = "Einstellungen gespeichert",
            ["OptionsForm.DefaultsRestored"] = "Standardwerte wiederhergestellt",
            ["OptionsForm.Accent.Blue"] = "Blau",
            ["OptionsForm.Accent.Red"] = "Rot",
            ["OptionsForm.Accent.Orange"] = "Orange",
            ["OptionsForm.Accent.Amber"] = "Bernstein",
            ["OptionsForm.Accent.Yellow"] = "Gelb",
            ["OptionsForm.Accent.Green"] = "Grün",
            ["OptionsForm.Accent.Teal"] = "Blaugrün",
            ["OptionsForm.Accent.Cyan"] = "Cyan",
            ["OptionsForm.Accent.Indigo"] = "Indigo",
            ["OptionsForm.Accent.Purple"] = "Lila",
            ["OptionsForm.Accent.Magenta"] = "Magenta",
            ["OptionsForm.Accent.Pink"] = "Rosa",
            ["OptionsForm.Accent.Brown"] = "Braun",
            ["OptionsForm.Accent.Gray"] = "Grau",
            ["OptionsForm.Accent.BlackOrWhite"] = "Schwarz/Weiß",

            ["Update.AvailableTitle"] = "Update verfügbar",
            ["Update.AvailableMessage"] = "Eine neue Version ist verfügbar.",
            ["Update.Later"] = "Später",
            ["Update.Skip"] = "Diese Version überspringen",
            ["Update.DownloadFailed"] = "Das Update konnte nicht heruntergeladen werden.",
            ["Update.WhatsNew"] = "Neuigkeiten",
            ["Update.UpdateNow"] = "Jetzt aktualisieren",
            ["Update.Downloading"] = "Update wird heruntergeladen...",
            ["Update.Ready"] = "Update erfolgreich abgeschlossen.",
            ["Update.ReadyClosing"] = "Update erfolgreich abgeschlossen - das Programm wird jetzt beendet.",
            ["Busy.CloseAnyway"] = "Trotzdem schließen?",
            ["Busy.UpdateLater"] = "Das Update kann installiert werden, wenn das abgeschlossen ist.",

            ["Update.DownloadFailedMessage"] = "Der Update-Download ist fehlgeschlagen. Die Release-Seite wird stattdessen geöffnet.",
            ["Update.FolderNotWritableMessage"] = "In den Ordner des Programms kann nicht geschrieben werden, deshalb kann es sich nicht selbst aktualisieren. Die Release-Seite wird stattdessen geöffnet.",
            ["Update.AvailableTooltip"] = "Eine neue Version ist verfügbar - zum Aktualisieren klicken",

            ["MessageBox.Title"] = "Hinweis",
            ["MessageBox.Ok"] = "OK",
            ["MessageBox.Yes"] = "Ja",
            ["MessageBox.No"] = "Nein",
            ["MessageBox.Details"] = "Details",
            ["MessageBox.Retry"] = "Wiederholen",
            ["MessageBox.Abort"] = "Abbrechen",
            ["MessageBox.Ignore"] = "Ignorieren",
            ["MessageBox.Help"] = "Hilfe",
            ["MessageBox.Cancel"] = "Abbrechen",
            ["MessageBox.Save"] = "Speichern",
            ["MessageBox.Discard"] = "Nicht speichern",
            ["MessageBox.SaveChanges"] = "Möchten Sie Ihre Änderungen speichern?",
            ["MessageBox.SaveChangesTitle"] = "Nicht gespeicherte Änderungen",

            ["TabControl.AddTab"] = "Tab hinzufügen",
            ["TabControl.RenameTab"] = "Tab umbenennen",
            ["TabControl.CloseTab"] = "Tab schließen",
            ["TabControl.SortTabs"] = "Tabs nach Namen sortieren",
            ["TabControl.NewTabTitle"] = "Neuer Tab",
            ["TabControl.LockedRenameAndClose"] = "Dieser Tab kann nicht umbenannt oder geschlossen werden",
            ["TabControl.LockedRename"] = "Dieser Tab kann nicht umbenannt werden",
            ["TabControl.LockedClose"] = "Dieser Tab kann nicht geschlossen werden",
            ["MultiPanel.PreviousPage"] = "Vorherige Seite",
            ["MultiPanel.NextPage"] = "Nächste Seite",
            ["VolumeControl.Mute"] = "Stumm schalten",
            ["VolumeControl.Unmute"] = "Ton einschalten",
            ["VolumeControl.Volume"] = "Lautstärke",
            ["ToggleSwitch.Toggle"] = "Umschalten",
            ["TextBox.Edit"] = "Bearbeiten",
            ["TextBox.Accept"] = "Speichern",
            ["TextBox.ShowPassword"] = "Passwort anzeigen",
            ["TextBox.HidePassword"] = "Passwort verbergen",
            ["TabControl.ScrollLeft"] = "Tabs nach links scrollen",
            ["TabControl.ScrollRight"] = "Tabs nach rechts scrollen",
            ["TabControl.ScrollUp"] = "Tabs nach oben scrollen",
            ["TabControl.ScrollDown"] = "Tabs nach unten scrollen",

            ["ListView.CopySelection"] = "Kopieren",
            ["ListView.CopyAll"] = "Alles kopieren",
            ["ListView.CopySelectionWithHeader"] = "Kopieren mit Kopfzeile",
            ["ListView.CopyAllWithHeader"] = "Alles kopieren mit Kopfzeile",
            ["ListView.SelectAll"] = "Alles auswählen",
            ["ComboBox.Remove"] = "Entfernen",
            ["Close.ClickAgain"] = "Zum Schließen nochmal klicken",
            ["About.Title"] = "Über {0}",
            ["About.Website"] = "Webseite",
            ["Notes.Copy"] = "Kopieren",
            ["Dialogs.Info"] = "Hinweis",
            ["Dialogs.Warning"] = "Warnung",
            ["Dialogs.Error"] = "Fehler",
            ["Dialogs.Confirm"] = "Bitte bestätigen",
            ["ListView.RowCopied"] = "Zeile kopiert",
            ["ListView.RowsCopied"] = "{0} Zeilen kopiert",
            ["ListView.WithHeaderSuffix"] = " (mit Kopfzeile)",

            ["DataGridView.WithHeaderSuffix"] = " (mit Kopfzeile)",
            ["DataGridView.DeleteRow"] = "Zeile löschen",
            ["DataGridView.DeleteRowHeader"] = "Entf",
            ["DataGridView.AddRow"] = "Zeile hinzufügen",
            ["DataGridView.EnumerationHeader"] = "#",
            ["DataGridView.RowNumber"] = "Zeilennummer",
            ["DataGridView.CellCopied"] = "Zelle kopiert",
            ["DataGridView.CellsCopied"] = "{0} Zellen kopiert",
            ["DataGridView.CellCut"] = "Zelle ausgeschnitten",
            ["DataGridView.CellsCut"] = "{0} Zellen ausgeschnitten",
            ["DataGridView.CellCleared"] = "Zelle geleert",
            ["DataGridView.CellsCleared"] = "{0} Zellen geleert",
            ["DataGridView.RowPasted"] = "Zeile eingefügt",
            ["DataGridView.RowsPasted"] = "{0} Zeilen eingefügt",
            ["DataGridView.CellsPasted"] = "{0} Zellen eingefügt",
            ["DataGridView.RowDeleted"] = "Zeile gelöscht",
            ["DataGridView.RowsDeleted"] = "{0} Zeilen gelöscht",
            ["DataGridView.RowInserted"] = "Zeile eingefügt",
            ["DataGridView.RowCut"] = "Zeile ausgeschnitten",
            ["DataGridView.RowsCut"] = "{0} Zeilen ausgeschnitten",
            ["DataGridView.ContextMenuCut"] = "Zellen ausschneiden",
            ["DataGridView.ContextMenuCutRows"] = "Zeilen ausschneiden",
            ["DataGridView.ContextMenuCopySelection"] = "Kopieren",
            ["DataGridView.ContextMenuCopySelectionWithHeader"] = "Kopieren mit Kopfzeile",
            ["DataGridView.ContextMenuCopyAll"] = "Alles kopieren",
            ["DataGridView.ContextMenuCopyAllWithHeader"] = "Alles kopieren mit Kopfzeile",
            ["DataGridView.ContextMenuSelectAll"] = "Alles auswählen",
            ["DataGridView.ContextMenuPaste"] = "Einfügen",
            ["DataGridView.ContextMenuClear"] = "Zellen löschen",
            ["DataGridView.ContextMenuDeleteRows"] = "Zeilen löschen",
            ["DataGridView.ContextMenuInsertRowAbove"] = "Zeile oberhalb hinzufügen",
            ["DataGridView.ContextMenuInsertRowBelow"] = "Zeile unterhalb hinzufügen",
            ["TextField.Clear"] = "Leeren",
            ["TextField.Search"] = "Suchen",
            ["TextField.Undo"] = "Rückgängig",
            ["TextField.Cut"] = "Ausschneiden",
            ["TextField.Copy"] = "Kopieren",
            ["TextField.Paste"] = "Einfügen",
            ["TextField.SelectAll"] = "Alles auswählen",
        };

        /// <summary>The text for the key in the current language; the key itself where there is none, an empty text for no key.</summary>
        public static string Get(string key)
        {
            if (key == null)
                return string.Empty;

            Dictionary<string, string> table = Language == UILanguage.German ? German : English;

            string value;
            if (table.TryGetValue(key, out value))
            {
                return value;
            }

            return key;
        }
    }
}
