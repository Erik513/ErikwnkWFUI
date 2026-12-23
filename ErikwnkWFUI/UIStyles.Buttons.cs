using ErikwnkWFUI.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// Flat, themed <see cref="Button"/>s with a caption: <see cref="CreateStandard"/> (neutral),
        /// <see cref="CreatePrimary"/> (accent color), <see cref="CreateGreen"/> (confirm) and
        /// <see cref="CreateRed"/> (delete). The disabled, hover and pressed looks are built in.
        /// A button that carries a symbol instead of a caption always comes from
        /// <c>CreateSymbol</c>, in one of two ways: with a ready-made <see cref="Presets">preset</see>
        /// (<c>CreateSymbol(Presets.Add, "Add")</c>), or by choosing the symbol and the colors
        /// yourself (<c>CreateSymbol(Symbols.Folder, "Choose folder", size, Colors.Sets.Yellow)</c>).
        /// </summary>
        public static partial class Buttons
        {
            /// <summary>The neutral button.</summary>
            /// <param name="text">The caption.</param>
            /// <param name="tooltip">Tooltip text; empty for none.</param>
            /// <param name="size">The size; 30 x 30 when left out.</param>
            /// <param name="isIcon">A special case: the button keeps the text you give it but is drawn in the symbol font and without inner padding, for a glyph that is part of a normal button. For a button that only shows a symbol use <c>CreateSymbol</c> instead - it centers the symbol exactly, grows it with the height of the button and has ready-made designs.</param>
            /// <param name="colors">
            /// A color set to use instead of the neutral look, for a button in a color of
            /// your own: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c>,
            /// or simply a <see cref="Color"/>. Fill, hover, pressed and disabled looks and the
            /// text on each are then worked out for you, the same in Dark and Light.
            /// </param>
            public static Button CreateStandard(
                string text = "",
                string tooltip = "",
                Size? size = null,
                bool isIcon = false,
                UIColorSet colors = null)
            {
                if (colors != null)
                {
                    return UIButtonFactory.CreateColored(
                        text,
                        tooltip,
                        size,
                        isIcon,
                        colors);
                }

                return UIButtonFactory.CreateStandard(
                    text,
                    tooltip,
                    size,
                    isIcon);
            }

            /// <summary>The main button of a screen, in the current accent color.</summary>
            /// <param name="text">The caption.</param>
            /// <param name="tooltip">Tooltip text; empty for none.</param>
            /// <param name="size">The size; 30 x 30 when left out.</param>
            /// <param name="isIcon">A special case: the button keeps the text you give it but is drawn in the symbol font and without inner padding, for a glyph that is part of a normal button. For a button that only shows a symbol use <c>CreateSymbol</c> instead - it centers the symbol exactly, grows it with the height of the button and has ready-made designs.</param>
            public static Button CreatePrimary(
                string text = "",
                string tooltip = "",
                Size? size = null,
                bool isIcon = false)
            {
                return UIButtonFactory.CreatePrimary(
                    text,
                    tooltip,
                    size,
                    isIcon);
            }

            /// <summary>A green button, for confirming.</summary>
            /// <param name="text">The caption.</param>
            /// <param name="tooltip">Tooltip text; empty for none.</param>
            /// <param name="size">The size; 30 x 30 when left out.</param>
            /// <param name="isIcon">A special case: the button keeps the text you give it but is drawn in the symbol font and without inner padding, for a glyph that is part of a normal button. For a button that only shows a symbol use <c>CreateSymbol</c> instead - it centers the symbol exactly, grows it with the height of the button and has ready-made designs.</param>
            public static Button CreateGreen(
                string text = "",
                string tooltip = "",
                Size? size = null,
                bool isIcon = false)
            {
                return UIButtonFactory.CreateGreen(
                    text,
                    tooltip,
                    size,
                    isIcon);
            }

            /// <summary>A red button, for deleting or other destructive actions.</summary>
            /// <param name="text">The caption.</param>
            /// <param name="tooltip">Tooltip text; empty for none.</param>
            /// <param name="size">The size; 30 x 30 when left out.</param>
            /// <param name="isIcon">A special case: the button keeps the text you give it but is drawn in the symbol font and without inner padding, for a glyph that is part of a normal button. For a button that only shows a symbol use <c>CreateSymbol</c> instead - it centers the symbol exactly, grows it with the height of the button and has ready-made designs.</param>
            public static Button CreateRed(
                string text = "",
                string tooltip = "",
                Size? size = null,
                bool isIcon = false)
            {
                return UIButtonFactory.CreateRed(
                    text,
                    tooltip,
                    size,
                    isIcon);
            }

            /// <summary>
            /// A button with several symbols side by side, each in its own font, evenly spaced: <c>CreateSymbols(new[] { Symbols.Copy, Symbols.Delete },
            /// "Copy and delete")</c>. It is one button with one click. Without a size it is 30 high and as wide as the symbols need;
            /// colors and flat as in <c>CreateSymbol</c>.
            /// </summary>
            public static Button CreateSymbols(string[] symbols, string tooltip = "", Size? size = null, UIColorSet colors = null, bool flat = false)
            {
                if (symbols == null)
                    throw new ArgumentNullException(nameof(symbols));

                if (symbols.Length == 0 || Array.Exists(symbols, string.IsNullOrEmpty))
                    throw new ArgumentException("At least one symbol, none of them empty.", nameof(symbols));

                return UIButtonFactory.CreateSymbols(symbols, tooltip, size, colors == null ? (Func<UIColorSet>)null : () => colors, flat);
            }

            /// <summary>
            /// Makes a symbol button from a ready-made design - the simplest way. The
            /// <paramref name="preset"/> already says which symbol the button carries and in
            /// which colors; you only add what the button is for (the tooltip) and, if the
            /// standard 30 x 30 is not what you want, its size.
            /// </summary>
            /// <remarks>
            /// The ready-made presets are in <see cref="Presets"/> (Add, Delete, Save, Browse ...).
            /// Need a design they do not have? Make your own <see cref="UIButtonPreset"/> once and
            /// use it everywhere, or choose symbol and colors directly with the other
            /// <c>CreateSymbol</c> overload. A preset is nothing but a symbol and a color set, so both
            /// ways give the same button.
            /// </remarks>
            /// <example>
            /// <code>
            /// // A preset brings the symbol and the colors:
            /// var save = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Save, "Save");
            ///
            /// // The same, larger:
            /// var big = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Delete, "Delete", new Size(48, 48));
            /// </code>
            /// </example>
            /// <param name="preset">The design, for example <c>UIStyles.Buttons.Presets.Add</c>.</param>
            /// <param name="tooltip">The tooltip text (the button has no caption, so this is what tells the user what it does); empty for none.</param>
            /// <param name="size">The size of the button; 30 x 30 when left out. The symbol grows with the height.</param>
            /// <param name="flat">A flat button, as in a player or a tool bar: see the other overload.</param>
            public static Button CreateSymbol(
                UIButtonPreset preset,
                string tooltip = "",
                Size? size = null,
                bool flat = false)
            {
                if (preset == null)
                    throw new ArgumentNullException(nameof(preset));

                // A preset is only a symbol plus colors. The colors are handed over to be asked again, for those in the accent color.
                return UIButtonFactory.CreateSymbol(
                    preset.Symbol,
                    tooltip,
                    size,
                    preset.ColorSource,
                    flat);
            }

            /// <summary>
            /// Like the preset overload, with a tooltip that is asked again whenever the language changes (<see cref="UIStyles.LocalizeTooltip{T}(T, Func{string})"/>):
            /// <c>CreateSymbol(Presets.Add, () =&gt; Loc.S("add"))</c>.
            /// </summary>
            public static Button CreateSymbol(
                UIButtonPreset preset,
                Func<string> tooltip,
                Size? size = null,
                bool flat = false)
            {
                if (tooltip == null)
                    throw new ArgumentNullException(nameof(tooltip));

                return UIStyles.LocalizeTooltip(CreateSymbol(preset, tooltip(), size, flat), tooltip);
            }

            /// <summary>Like the overload with a symbol, with a tooltip that is asked again whenever the language changes.</summary>
            public static Button CreateSymbol(
                string symbol,
                Func<string> tooltip,
                Size? size = null,
                UIColorSet colors = null,
                bool flat = false)
            {
                if (tooltip == null)
                    throw new ArgumentNullException(nameof(tooltip));

                return UIStyles.LocalizeTooltip(CreateSymbol(symbol, tooltip(), size, colors, flat), tooltip);
            }

            /// <summary>
            /// Makes a symbol button when you want to choose the symbol and the colors yourself:
            /// any symbol from <see cref="Symbols"/> (or a symbol of your own), in the neutral look
            /// or in the colors of a color set.
            /// </summary>
            /// <remarks>
            /// The button draws its symbol itself, exactly in the middle, and the symbol grows with
            /// the height of the button. For that reason an image, <c>TextAlign</c>, <c>Padding</c>
            /// and the other layout properties of a button are ignored on it (a button with a caption
            /// from <c>CreateStandard</c> and the others keeps them). Hover, pressed and disabled looks and the color of the
            /// symbol in each of them come from the color set, so they are the same in Dark and
            /// Light. Without <paramref name="colors"/> the button has the neutral look and follows
            /// the theme. For a ready-made combination of symbol and colors use the
            /// <see cref="CreateSymbol(UIButtonPreset, string, Size?, bool)">preset overload</see> instead.
            /// </remarks>
            /// <example>
            /// <code>
            /// // Symbol and colors chosen by hand (this is what Presets.Browse is):
            /// var browse = UIStyles.Buttons.CreateSymbol(
            ///     UIStyles.Symbols.Folder, "Choose folder", new Size(50, 30), UIStyles.Colors.Sets.Yellow);
            ///
            /// // Neutral look, no color set:
            /// var back = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Back, "Back");
            ///
            /// // Any color works - a plain Color is turned into a color set:
            /// var heart = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "Like", colors: Color.Orange);
            /// </code>
            /// </example>
            /// <param name="symbol">The symbol, for example <c>UIStyles.Symbols.Delete</c>, or any character of your own.</param>
            /// <param name="tooltip">The tooltip text (the button has no caption, so this is what tells the user what it does); empty for none.</param>
            /// <param name="size">The size of the button; 30 x 30 when left out. The symbol grows with the height.</param>
            /// <param name="colors">
            /// The colors of the button: one of <c>UIStyles.Colors.Sets</c>, a set you made with
            /// <c>UIStyles.Colors.CreateSet(...)</c>, or simply a <see cref="Color"/>. Left out, the
            /// button has the neutral look of <see cref="CreateStandard"/>.
            /// </param>
            /// <param name="flat">
            /// A flat button, as in a player or a tool bar: no outline, no fill of its own (it has the color of what it lies on, also when that
            /// changes), the symbol muted - or in the color of <paramref name="colors"/> - and brighter under the mouse, clearly paler while the button is
            /// disabled, and a quiet fill only under the mouse and while pressed. A color or an image behind it is approximated by the background color of its parent.
            /// </param>
            public static Button CreateSymbol(
                string symbol,
                string tooltip = "",
                Size? size = null,
                UIColorSet colors = null,
                bool flat = false)
            {
                return UIButtonFactory.CreateSymbol(
                    symbol,
                    tooltip,
                    size,
                    colors,
                    flat);
            }

            /// <summary>
            /// Gives an existing symbol button (made by <c>CreateSymbol</c>) the symbol and the colors of another preset, and a new tooltip: a button
            /// that switches between two looks (sign in / sign out, edit / save) needs no second button.
            /// </summary>
            /// <param name="button">A button made by <see cref="CreateSymbol(UIButtonPreset, string, Size?, bool)"/> or the other <c>CreateSymbol</c> overload.</param>
            /// <param name="preset">The new symbol and colors, for example <c>UIStyles.Buttons.Presets.Check</c>.</param>
            /// <param name="tooltip">The new tooltip text; null leaves it as it is.</param>
            public static void SetPreset(Button button, UIButtonPreset preset, string tooltip = null)
            {
                if (preset == null)
                    throw new ArgumentNullException(nameof(preset));

                UIButtonFactory.SetSymbol(button, preset.Symbol, true, preset.ColorSource);

                if (tooltip != null)
                    UpdateTooltip(button, tooltip);
            }

            /// <summary>
            /// Gives an existing symbol button other colors - a state color: green for "ok", orange for a warning, red for an error - and keeps its
            /// symbol. The hover, pressed and disabled looks come from the new set, as they do for a button made with it. Null is the neutral look.
            /// </summary>
            /// <param name="button">A button made by <c>CreateSymbol</c>.</param>
            /// <param name="colors">One of <c>UIStyles.Colors.Sets</c>, a set of your own (<c>UIStyles.Colors.CreateSet(color)</c>) or a <see cref="Color"/>; null for the neutral look.</param>
            public static void SetColors(Button button, UIColorSet colors)
            {
                UIButtonFactory.SetSymbolColors(button, colors == null ? (Func<UIColorSet>)null : () => colors);
            }

            /// <summary>
            /// A button that switches the theme, and does all of it by itself: it shows the symbol of the theme a click leads to (the sun
            /// for the light one, the moon for the dark one), switches the theme with <c>UIColors.ApplyTheme</c> when it is clicked, and
            /// shows the new state - also when the theme is changed by anything else (the options window, your own code). Its tooltip
            /// and its name for the screen reader say what a click does, in the language of the library, and follow a change of it. It
            /// takes no focus, like a button of a tool bar. Add a handler to <c>Click</c> (it runs after the theme has been switched) to
            /// keep the choice, say <c>UIAppearance.Capture().Save(path)</c>.
            /// </summary>
            /// <param name="size">The size of the button; the usual one of a symbol button when left out.</param>
            /// <param name="colors">A color set for the look of the button instead of the neutral one: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or a <c>Color</c>.</param>
            public static Button CreateThemeToggleStandard(Size? size = null, UIColorSet colors = null)
            {
                return UIButtonFactory.CreateThemeToggle(size, ColorSetSource.Of(colors));
            }

            /// <summary>The old name of <see cref="CreateThemeToggleStandard"/>; it is removed once the projects that use it have been changed.</summary>
            [System.Obsolete("Use CreateThemeToggleStandard (the same button; the name of the standard one, as in every factory).")]
            public static Button CreateThemeToggle(Size? size = null, UIColorSet colors = null)
            {
                return CreateThemeToggleStandard(size, colors);
            }

            /// <summary>The button that switches the theme (see <see cref="CreateThemeToggleStandard"/>) in the accent color (it follows a change of the accent).</summary>
            /// <param name="size">The size of the button; the usual one of a symbol button when left out.</param>
            public static Button CreateThemeTogglePrimary(Size? size = null)
            {
                return UIButtonFactory.CreateThemeToggle(size, () => UIColors.PrimarySet);
            }

            /// <summary>
            /// Changes the tooltip text of a button made by this class, for example
            /// after a language switch. A button created without a tooltip gets one with
            /// the first text that is not empty.
            /// </summary>
            public static void UpdateTooltip(Button button, string tooltip)
            {
                UIButtonFactory.UpdateTooltip(button, tooltip);
            }

            /// <summary>
            /// A symbol button with two states (show / hide, mute, pin): a click changes <c>Checked</c> and raises <c>CheckedChanged</c>.
            /// The state is shown by the symbol alone: while checked <paramref name="symbolOn"/> in the color, while not
            /// <paramref name="symbolOff"/> muted; the button itself looks the same in both.
            /// </summary>
            /// <param name="symbolOn">The symbol while checked, for example <c>UIStyles.Symbols.Microphone</c>.</param>
            /// <param name="symbolOff">The symbol while not checked; the same one when left out.</param>
            /// <param name="tooltipOn">The tooltip while checked (say "Hide the lyrics"); asked again when the language changes.</param>
            /// <param name="tooltipOff">The tooltip while not checked.</param>
            /// <param name="isChecked">The state at the start.</param>
            /// <param name="size">The size of the button; 30 x 30 when left out.</param>
            /// <param name="colors">The color of the symbol while checked (its basic color); the accent by default.</param>
            /// <param name="flat">A flat button without outline and fill of its own (see <see cref="CreateSymbol(string, string, Size?, UIColorSet, bool)"/>); the state is shown by the symbol color.</param>
            /// <param name="colorsOff">The color of the symbol while not checked (its basic color), instead of the muted gray: say the gray of the other flat buttons around it.</param>
            public static ToggleSymbolButton CreateToggleSymbolStandard(
                string symbolOn,
                string symbolOff = null,
                Func<string> tooltipOn = null,
                Func<string> tooltipOff = null,
                bool isChecked = false,
                Size? size = null,
                UIColorSet colors = null,
                bool flat = false,
                UIColorSet colorsOff = null)
            {
                return UIButtonFactory.CreateToggleSymbol(
                    symbolOn, symbolOff, tooltipOn, tooltipOff, isChecked, size, () => colors ?? UIColors.PrimarySet, true, flat,
                    colorsOff == null ? (Func<UIColorSet>)null : () => colorsOff);
            }

            /// <summary>
            /// Like <see cref="CreateToggleSymbolStandard"/>, but the whole button is in the accent while checked (flat: the symbol). With
            /// <paramref name="colorsOff"/> the button is in those colors (flat: the symbol) while not checked, instead of the neutral look.
            /// </summary>
            public static ToggleSymbolButton CreateToggleSymbolPrimary(
                string symbolOn,
                string symbolOff = null,
                Func<string> tooltipOn = null,
                Func<string> tooltipOff = null,
                bool isChecked = false,
                Size? size = null,
                bool flat = false,
                UIColorSet colorsOff = null)
            {
                return UIButtonFactory.CreateToggleSymbol(symbolOn, symbolOff, tooltipOn, tooltipOff, isChecked, size, () => UIColors.PrimarySet, false, flat,
                    colorsOff == null ? (Func<UIColorSet>)null : () => colorsOff);
            }

            /// <summary>A button with a symbol in front of its text, such as the logout symbol and "Sign out".</summary>
            /// <param name="symbol">The symbol, for example <c>UIStyles.Symbols.Logout</c>.</param>
            /// <param name="text">The caption; for one that follows the language use <see cref="Localize{T}(T, Func{string})"/> on the button.</param>
            /// <param name="tooltip">The tooltip; empty for none.</param>
            /// <param name="size">The size of the button; that of a text button when left out.</param>
            /// <param name="colors">A color set instead of the neutral look.</param>
            public static Button CreateSymbolTextStandard(string symbol, string text, string tooltip = "", Size? size = null, UIColorSet colors = null)
            {
                Button button = CreateStandard(text, tooltip, size, false, colors);
                UIButtonFactory.ShowSymbolBeforeText(button, symbol);

                return button;
            }

            /// <summary>Like <see cref="CreateSymbolTextStandard"/> in the accent color.</summary>
            public static Button CreateSymbolTextPrimary(string symbol, string text, string tooltip = "", Size? size = null)
            {
                Button button = CreatePrimary(text, tooltip, size);
                UIButtonFactory.ShowSymbolBeforeText(button, symbol);

                return button;
            }
        }
    }
}
