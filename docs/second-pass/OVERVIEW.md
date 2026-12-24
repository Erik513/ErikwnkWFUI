# Zweite Runde - Schritt 1 für alle Controls: Gesamtübersicht (2026-12-23)

Geprüft: Was kann das Windows-Original, das hier fehlt? Sind die Namen einheitlich? **Nichts wurde repariert.** Die Einzelheiten je Control liegen
auf seinem Branch `second-pass/<control>` in `docs/second-pass/<control>.md`.

Wie geprüft: Code gelesen und viele Zustände im Hintergrund nachgezeichnet. Nichts am echten Bildschirm, keine Bedienung mit Maus und Tastatur.

## Stand 2026-12-23 abends

Die sieben Fehler der Tabelle sind behoben und einzeln committet, dazu ein achter: das weiße Textfeld der deaktivierten ComboBox im Stil `Simple`.

Am echten Fensterinhalt nachgesehen (im Hintergrund): Die helle Fläche und das weiße Stück der ListView gibt es nicht, das lag an der ersten
Aufnahmeart. Gruppenüberschriften erscheinen, aber in dem dunklen Blau des Systems und kaum lesbar (dokumentiert, offene Entscheidung). Die
ComboBox `Simple` zeichnet ihren Rahmen weiter wie das System (dokumentiert), rechts sieht das unsauber aus.

## Fehler, die ich empfehle zu beheben (erledigt)

| # | Control | Was | Aufwand |
|---|---|---|---|
| 1 | CheckBox, RadioButton | Text nachträglich geändert (z. B. Sprachwechsel): abgeschnitten | klein |
| 2 | ListView | Rechtsbündige Spalten stehen links (`ColumnHeader.TextAlign` ignoriert) | klein |
| 3 | ListView | Symbole je Zeile (`SmallImageList`) werden nicht gezeichnet | mittel |
| 4 | CheckBox, RadioButton | Zweizeiliger Text abgeschnitten | klein |
| 5 | ContextMenuStrip | Häkchen-Kästchen hellblau (Systemfarbe) | klein |
| 6 | ListView | Farbe einzelner Zellen (`UseItemStyleForSubItems = false`) wirkt nicht | klein |
| 7 | ListView | `GridLines` grellweiß im dunklen Theme | klein |

## Am Bildschirm ansehen (nur in der Hintergrundaufnahme auffällig oder dort nicht darstellbar)

- ListView deaktiviert: helle Fläche unter den Zeilen; weißes Stück rechts im Spaltenkopf; Gruppenüberschriften fehlten.
- ComboBox: Stil `Simple` und deaktiviertes `DropDown`.

## Entschieden und umgesetzt (2026-12-23)

| Control | Ergebnis |
|---|---|
| ListView | Gruppenüberschriften in der Textfarbe; eine zugeklappte Gruppe ließ das Programm hängen, behoben |
| MessageBox | "Abbrechen/Wiederholen/Ignorieren" nur noch über die Knöpfe; Besitzer auch ein Control |
| PropertyTable | `RemoveRow`, `MoveRow` |
| TrackBar | Nichts zu tun: `ValueChanged` meldet schon nur Änderungen durch den Benutzer (Fehler in der Prüfung) |
| DataGridView | Nichts zu tun: Scrollbalken sind schon dunkel (Fehler der ersten Aufnahme) |
| ComboBox `Simple`, ToggleSwitch, TrackBar senkrecht/Teilstriche | Bewusst so gelassen |

## Runde Ecken

InfoPopup, Toast, GroupBox und die Karten folgen jetzt `UIStyles.Corners`; standardmäßig sind sie eckig.

## Nichts gefunden

ComboBox (Liste), ListBox/TitledListBox, Labels, Panels, Symbols, TextBox, NumericUpDown, Spinner, ProgressBars, TabControl. Buttons: schon behoben.

## Empfohlene Reihenfolge

Zuerst die ListView (vier Punkte, betrifft deine Programme am ehesten) und CheckBox/RadioButton (ein gemeinsamer Fix), dann weiter alphabetisch mit
Schritt 2.
