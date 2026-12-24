# Zweite Runde - Schritt 2: meine Vorschläge und gefundene Fehler (2026-12-23)

Reihenfolge wie im Showcase. **Nichts davon ist gebaut.** Schritt 2 bleibt offen: Danach kommen die Notizen des Benutzers, Control für Control.
Die schon notierten Wünsche aus [SECOND-PASS.md](../SECOND-PASS.md) stehen hier nicht noch einmal.

"Empfohlen" heißt: allgemein nützlich und den Aufwand wert. Aufwand: klein, mittel, groß.

Geprüft: öffentliche Schnittstelle durchsucht und wenige riskante Fälle der Listen und Tabellen ausprobiert. Keine vollständige Fehlersuche (das ist Schritt 6).

## Buttons

Gebaut am 2026-12-23: Beschäftigt-Zustand (`RunBusy`), Button mit Menü (`AttachMenu`), runde Ecken. Offen: deine Notizen und die übrigen Vorschläge.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Beschäftigt-Zustand: Der Button zeigt einen Spinner und sperrt sich, solange eine Aufgabe läuft (z. B. `button.RunBusy(async () => ...)`). | mittel | ja |
| Runde Ecken (0 / 4 / 8 px), Teil dieses Schritts laut Plan. | mittel | ja |
| Button mit Menü: Ein Pfeil öffnet ein ContextMenuStrip. | mittel | ja |
| Farbe beim Überfahren sanft wechseln (Animation, vorher zu besprechen). | mittel |  |
| Zahl-Abzeichen an einem Symbol-Button (z. B. neue Meldungen). | klein |  |
| Symbol-Button zeigt auch ein `Image`. | klein |  |

## CheckBoxes

Gebaut am 2026-12-23: "Alle auswählen" (`CheckGroup`), Ecken folgen der Einstellung. Die Beschreibungszeile nicht.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| "Alle auswählen": Eine übergeordnete CheckBox steuert eine Gruppe und zeigt den dritten Zustand (Gegenstück zur RadioGroup). | klein | ja |
| Die Ecken des Kästchens folgen `UIStyles.Corners`. Achtung: Standard ist eckig, heute ist es leicht rund. | klein |  |
| Zweite, gedämpfte Beschreibungszeile unter dem Text. | mittel |  |

## ComboBoxes

Gebaut am 2026-12-23: Platzhaltertext, Suche beim Tippen und (eigene Notiz) Entfernen per Rechtsklick; freie Eingabe gab es schon. Offen: die runden Ecken, zusammen mit TextBox und NumericUpDown.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Platzhaltertext, solange nichts gewählt ist (das Original kann das bei `DropDownList` nicht). | klein | ja |
| Suche beim Tippen: die Liste zeigt alle Einträge, die den Text irgendwo enthalten. | mittel | ja |
| Mehrfachauswahl mit Häkchen. | mittel |  |
| Symbole und Trennlinien/Überschriften in der Liste. | mittel |  |

## ContextMenuStrip

Gebaut am 2026-12-23: die Kurzschreibweise (`menu.Add(Text, Symbol, Aktion)`). Rote Einträge nicht.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Kurzschreibweise für Einträge: `menu.Add("Löschen", UIStyles.Symbols.Delete, Delete)` mit Symbol in Theme-Farbe. | klein | ja |
| Gefährliche Einträge rot. | klein |  |

## DataGridView

Gebaut am 2026-12-23: Hinweistext (`EmptyText`), Spalten merken (`RememberColumnsKey`, auch ListView). Filtern nicht.

Gebaut am 2026-12-24: `FitColumn` (Spaltenbreite) und `AddSymbolColumn` (Symbol-Knopf pro Zeile).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Hinweistext in der leeren Tabelle. | klein | ja |
| Spaltenbreiten, Reihenfolge und Sortierung über Programmstarts merken (gemeinsam mit der ListView). | mittel | ja |
| Filtern nach einem Suchtext. | mittel |  |

## FlowLayoutPanel

(Nachgeholt am 2026-12-23; steht in der Showcase auf der Seite "Panels".)

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Gleicher Abstand zwischen den Controls (`Spacing`). | klein | ja |
| `CreateDark`, wie bei Panel und TableLayoutPanel. | klein | ja |
| Controls durch Ziehen umsortieren. | mittel | nein |

Gebaut am 2026-12-23: `SetSpacing`, `CreateDark`.

## Forms (Dialoge)

Gebaut am 2026-12-23: Fortschritt in der Taskleiste und die Wünsche aus SECOND-PASS.md (Dialogdienst, Toast oder Box, Textdialog, formatierte Release-Notes, "Über"-Fenster). Countdown-MessageBox und InputBox mit mehreren Feldern nicht.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Fortschritt auch in der Taskleiste (ProgressForm). | klein | ja |
| MessageBox, die sich nach Ablauf selbst mit der sicheren Antwort schließt (Countdown im Knopf). | klein |  |
| InputBox mit mehreren Feldern (ein kleines Formular). | mittel |  |

## GroupBoxes

Gebaut am 2026-12-23: Häkchen im Titel (ShowCheckBox).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Häkchen im Titel, das den ganzen Inhalt sperrt oder freigibt. | klein | ja |

## InfoPopupForm

Gebaut am 2026-12-23: Anzeige auch beim Tastaturfokus; auf Wunsch statt der Tooltips (ReplaceToolTips, TakeOver).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Auch beim Tastaturfokus erscheinen, nicht nur mit der Maus. | klein | ja |

## Labels

Gebaut am 2026-12-23: CreateLink; Tooltip der Bibliothek bei abgeschnittenem Text; Wunsch des Nutzers: CreateStatus (eigene Zustände mit Text und Farbe).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Link-Label (Ersatz für `LinkLabel`, gibt es nicht). | klein | ja |
| Text mit "Kopieren" per Rechtsklick. | klein |  |

## ListBox

Gebaut am 2026-12-23: EmptyText, ShowCheckBoxes, ItemPopup (auch auf TitledListBox).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Hinweistext in der leeren Liste ("Keine Einträge"). | klein | ja |
| Liste mit Häkchen (Ersatz für `CheckedListBox`, den es in der Bibliothek nicht gibt). | mittel | ja |
| Filtern von außen (Suchtext), ohne die Einträge neu zu füllen. | mittel |  |

## ListView

Gebaut am 2026-12-23: EmptyText; UIStyles.FileDrag (ListView, ListBox, DataGridView).

Behoben am 2026-12-23: Sortieren zerstörte die Gruppen; im virtuellen Modus stürzten Spaltenklick und Strg+C ab (sortiert wird dort jetzt nicht, das macht das Programm).

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Hinweistext in der leeren Liste. | klein | ja |
| Spaltenbreiten, Reihenfolge und Sortierung über Programmstarts merken. | mittel | ja |
| Häkchen im Spaltenkopf für "alle". | klein |  |

## NumericUpDown

Gebaut am 2026-12-23: leeres Feld (CreateOptional, NullableValue), Umschalt = 10er-Schritte.

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Leerer Zustand (kein Wert), z. B. für "beliebig". | mittel | ja |
| Umschalt + Pfeil/Mausrad in 10er-Schritten. | klein | ja |
| Kompakte Form mit - und + links und rechts (steht schon unter "später"). | mittel |  |

## Panels

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Geteilte Ansicht mit ziehbarem Trenner (`SplitContainer` im Look, steht schon unter "später"). | mittel | ja |
| Aufklappbare Karte (Überschrift anklicken). | mittel |  |

Gebaut am 2026-12-23: geteilte Ansicht (`UIStyles.SplitContainers`, Stelle wird mit `rememberKey` behalten) und mittiger Block (`CreateCentered`, `CreateCenteredRow`); aufklappbare Karte nicht.

## ProgressBars

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Gleitende Bewegung zum neuen Wert (Animation, vorher zu besprechen). | klein | ja |
| Zustände Fehler / Pause als Farbe auf Knopfdruck. | klein |  |
| Kreisförmiger Fortschritt mit Prozent (zusammen mit dem Spinner). | mittel |  |

Gebaut am 2026-12-23: `Animated` und `State` (Fehler/Pause) an beiden Balken und am Ring. Den Kreis mit Prozent gab es schon (`Spinners.CreateProgress…`).

## PropertyTable

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Einklappbare Abschnitte. | mittel | ja |
| Eine gedämpfte Erklärungszeile je Eintrag. | klein | ja |
| Zeilen aus einem Objekt erzeugen (Eigenschaften mit passendem Editor). | groß |  |

Gebaut am 2026-12-23: einklappbare Abschnitte und Erklärungszeile. Eigener Punkt, gebaut: Text der linken Spalte auswählbar und kopierbar.
Für später empfohlen: fertige Seitenleiste für Einstellungen (Wunsch WViewer), Zeilen aus einem Objekt.

## RadioButtons

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Eine Factory, die aus Texten gleich die ganze Gruppe samt Anordnung und `RadioGroup` baut. | klein | ja |
| Gruppe an ein enum binden (ausgewählter Wert statt Index). | klein | ja |

Gebaut am 2026-12-23: beides (`CreateGroupStandard`/`CreateGroupPrimary`, auch für ein enum).

## Spinner

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Überlagerung "lädt": Spinner über einem beliebigen Control, das solange gesperrt ist. | mittel | ja |

Gebaut am 2026-12-23: `UIStyles.Spinners.ShowOverlay`.

## Symbols

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| `UIStyles.Symbols.ToImage(symbol, Größe, Farbe)`: ein Symbol als Bild, für Menüs, Listen-Symbole und eigene Zeichnungen. | klein | ja |

Gebaut am 2026-12-23.

## TableLayoutPanel

(Nachgeholt am 2026-12-23; steht in der Showcase auf der Seite "Panels".)

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Spalten und Zeilen in einer Zeile angeben (`SetColumns` / `SetRows`). | klein | ja |
| Steuerelement mit Zelle und Spannweite in einem Aufruf hinzufügen. | klein | ja |
| Gleicher Abstand zwischen den Zellen (`Spacing`). | mittel | später |

Gebaut am 2026-12-23: `SetColumns` / `SetRows` mit `TableSize`, `Add` mit Zelle und Spannweite.

## TabControl

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Reiter per Ziehen umsortieren. | mittel | ja |
| Mittelklick schließt den Reiter. | klein | ja |
| Zahl-Abzeichen oder Punkt "geändert" am Reiter. | klein |  |

Gebaut am 2026-12-23: Ziehen und Mittelklick, dazu der Seitenwechsel in einem Stück (Wunschliste). Abzeichen am Reiter: für später.

## TextBoxes

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Löschen-Knopf (x) im Feld. | klein | ja |
| Suchfeld: Lupe, x und ein Ereignis, das erst nach einer Tipp-Pause kommt. | klein | ja |
| Eingabe prüfen: nur Zahlen bzw. eigene Regel, mit der vorhandenen Fehleranzeige. | mittel |  |
| Zeichenzähler bei `MaxLength`. | klein |  |

Gebaut am 2026-12-23: Löschen-Knopf und Suchfeld, dazu `SelectAllOnClick` und `CreateBorderless(colors:)`. Prüfen und Zeichenzähler: für später.
Runde Ecken für TextBox, ComboBox und NumericUpDown: gebaut am 2026-12-23.

## TitledListBox

(Nachgeholt am 2026-12-23; steht in der Showcase auf der Seite "ListBox". Die öffentlichen Member der ListBox reicht sie durch.)

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Anzahl der Einträge in der Überschrift ("Dateien (12)"). | klein | ja |
| Kleine Symbol-Knöpfe rechts in der Überschrift (z. B. Hinzufügen, Löschen). | mittel | ja |
| Liste durch Klick auf die Überschrift einklappen. | mittel | später |

Gebaut am 2026-12-23: `ShowItemCount`, `AddHeaderButton`; Einklappen nicht.

## ToastForm

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Ein Knopf im Toast, z. B. "Rückgängig" (deckt die Idee nach dem Löschen ab). | mittel | ja |
| Fortschritts-Toast, der sich aktualisieren lässt. | mittel |  |
| Ein- und Ausblenden (Animation, vorher zu besprechen). | klein |  |

Gebaut am 2026-12-23: der Knopf (`ToastButton`); Fortschritts-Toast und Animation nicht.

Gebaut am 2026-12-24 (eigener Punkt): Lade-Toast (`ShowLoading`) - Ring allein, kompakt, groß. Ein Ring, der sich auch bei beschäftigter Oberfläche dreht (eigener Thread), wurde nicht gebaut.

## ToggleSwitches

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Den Knopf mit der Maus ziehen, wie beim Schalter von Windows 11. | klein | ja |
| Wahlweise "An / Aus" neben dem Schalter (übersetzt). | klein |  |
| Bei eckiger Einstellung auch ein eckiger Schalter. | klein | ja |

Gebaut am 2026-12-23: Ziehen, Form nach `UIStyles.Corners` (standardmäßig eckig); "An / Aus" nicht.

## TrackBar (mit VolumeControl)

| Vorschlag | Aufwand | Empfohlen |
|---|---|---|
| Feste Schritte (z. B. in 5er-Schritten); eigene Notiz vom 2026-10-19. | klein | ja |
| Griff folgt `UIStyles.Corners`. | klein | ja |
| VolumeControl: Lautsprecher-Symbol je nach Lautstärke. | klein | ja |
| Teilstriche oder Markierungen (z. B. Kapitel beim SeekBar). | mittel | später |
| Senkrechter Schieberegler. | mittel | später |
| Zwei Griffe für einen Bereich (von-bis). | mittel | später |

Gebaut am 2026-12-24: Schritte (`Step`), Griffform nach `UIStyles.Corners`, Lautsprecher-Symbole.
