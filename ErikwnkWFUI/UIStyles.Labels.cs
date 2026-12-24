using System;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// Themed <see cref="Label"/>s: <see cref="CreateStandard"/> (body text, gray) and
        /// <see cref="CreatePrimary"/> (in the accent color), plus <see cref="CreateTitle"/>
        /// (bold, larger) and <see cref="CreateMuted"/> (de-emphasized). Each can move its text when it is
        /// too long for the label (<c>scroll</c>, see <see cref="LabelScroll"/>).
        /// </summary>
        public static class Labels
        {
            /// <summary>
            /// A small symbol that explains something: hovering shows a popup with <paramref name="title"/> and <paramref name="text"/>, which hides
            /// when the mouse leaves. Both are asked each time the popup is shown, so they follow the language. With
            /// <c>symbol: UIStyles.Symbols.Warning</c> and <c>colors: UIStyles.Colors.Sets.Orange</c> it is a warning.
            /// </summary>
            /// <param name="title">The header of the popup.</param>
            /// <param name="text">The text of the popup.</param>
            /// <param name="symbol">The symbol shown; <see cref="Symbols.Info"/> by default.</param>
            /// <param name="colors">A color set for the symbol; the gray of the text by default.</param>
            public static ScrollingLabel CreateInfoSymbolStandard(Func<string> title, Func<string> text, string symbol = null, UIColorSet colors = null)
            {
                return UILabelFactory.CreateInfoSymbol(title, text, symbol, colors, false);
            }

            /// <summary>Like <see cref="CreateInfoSymbolStandard"/> with the symbol in the current accent. Both show their popup also while the window is not in front.</summary>
            public static ScrollingLabel CreateInfoSymbolPrimary(Func<string> title, Func<string> text, string symbol = null)
            {
                return UILabelFactory.CreateInfoSymbol(title, text, symbol, null, true);
            }

            /// <summary>
            /// A link to a web page or a mail address: in the accent color, underlined under the mouse, followed with a click or with
            /// Tab and Enter. It opens as with <see cref="Shell.OpenUrl"/> (http, https and mailto only). It is as big as its text.
            /// </summary>
            /// <param name="text">The text of the link.</param>
            /// <param name="url">The address to open.</param>
            /// <param name="colors">A color set for the text instead of the accent.</param>
            public static ScrollingLabel CreateLink(string text, string url, UIColorSet colors = null)
            {
                if (string.IsNullOrWhiteSpace(url))
                    throw new ArgumentException("A link needs an address.", nameof(url));

                ScrollingLabel label = null;
                label = UILabelFactory.CreateLink(text, () => Shell.OpenUrl(url, label.FindForm()), colors);

                return label;
            }

            /// <summary>Like <see cref="CreateLink(string, string, UIColorSet)"/> with an action of your own instead of an address: a link that shows a page of the program, for example.</summary>
            /// <param name="text">The text of the link.</param>
            /// <param name="action">What a click does.</param>
            /// <param name="colors">A color set for the text instead of the accent.</param>
            public static ScrollingLabel CreateLink(string text, Action action, UIColorSet colors = null)
            {
                return UILabelFactory.CreateLink(text, action, colors);
            }

            /// <summary>
            /// A colored dot and a text that show in which state something is. Make the states known with <see cref="StatusLabel.Add"/>
            /// (a value of your own, a text, a color) and then set <see cref="StatusLabel.State"/>:
            /// <c>status.Add(Link.Online, "Connected", UIStyles.Colors.Sets.Green); status.State = Link.Online;</c>.
            /// </summary>
            /// <param name="text">The text while there is no state.</param>
            public static StatusLabel CreateStatus(string text = "")
            {
                return UILabelFactory.CreateStatus(text);
            }

            /// <summary>Body text in the neutral gray.</summary>
            /// <param name="text">The text of the label.</param>
            /// <param name="colors">
            /// A color set for the text instead of the neutral gray: one of
            /// <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a
            /// <see cref="System.Drawing.Color"/>. The text takes the main color of the set,
            /// lightened or darkened where the page behind it needs that to read.
            /// </param>
            /// <param name="scroll">How the text moves when it is too long for the label: <c>LabelScroll.BackAndForth()</c> or <c>LabelScroll.Endless()</c>, each with its own settings. Null (the default) means it does not move, the text ends in an ellipsis.</param>
            public static ScrollingLabel CreateStandard(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
            {
                return UILabelFactory.CreateStandard(text, colors, scroll);
            }

            /// <summary>Like <see cref="CreateStandard"/> but in the current accent color instead of the neutral gray - mirrors <see cref="Buttons.CreatePrimary"/>.</summary>
            /// <param name="text">The text of the label.</param>
            /// <param name="scroll">How the text moves when it is too long for the label: <c>LabelScroll.BackAndForth()</c> or <c>LabelScroll.Endless()</c>, each with its own settings. Null (the default) means it does not move, the text ends in an ellipsis.</param>
            public static ScrollingLabel CreatePrimary(string text = "", LabelScroll scroll = null)
            {
                return UILabelFactory.CreatePrimary(text, scroll);
            }

            /// <summary>A heading: bold and larger, centered, on the background it sits on (transparent).</summary>
            /// <param name="text">The text of the label.</param>
            /// <param name="colors">A color set for the text instead of the usual color of this label: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>; as for <see cref="CreateStandard"/>.</param>
            /// <param name="scroll">How the text moves when it is too long for the label: <c>LabelScroll.BackAndForth()</c> or <c>LabelScroll.Endless()</c>, each with its own settings. Null (the default) means it does not move, the text ends in an ellipsis.</param>
            public static ScrollingLabel CreateTitle(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
            {
                return UILabelFactory.CreateTitle(text, colors, scroll);
            }

            /// <summary>De-emphasized text: smaller and dimmer than the standard one. With a color set the text takes its main color, dimmed toward the page behind it, so it stays quiet.</summary>
            /// <param name="text">The text of the label.</param>
            /// <param name="colors">A color set for the text: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>. The text takes the main color of the set but dimmed toward the page behind it (and never below a contrast of 3:1), so it stays muted.</param>
            /// <param name="scroll">How the text moves when it is too long for the label: <c>LabelScroll.BackAndForth()</c> or <c>LabelScroll.Endless()</c>, each with its own settings. Null (the default) means it does not move, the text ends in an ellipsis.</param>
            public static ScrollingLabel CreateMuted(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
            {
                return UILabelFactory.CreateMuted(text, colors, scroll);
            }
        }
    }
}
