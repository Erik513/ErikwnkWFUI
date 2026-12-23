using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UILabelFactory
    {
        private const AnchorStyles AllSides = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        public static ScrollingLabel CreateTitle(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
        {
            return Create(text, () => UIColors.TextPrimary, ColorSetSource.Of(colors), UIFonts.Title, ContentAlignment.MiddleCenter, false, scroll);
        }

        public static ScrollingLabel CreateStandard(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
        {
            return Standard(text, ColorSetSource.Of(colors), scroll);
        }

        // The Standard one in the current accent - the primary color set.
        public static ScrollingLabel CreatePrimary(string text = "", LabelScroll scroll = null)
        {
            return Standard(text, () => UIColors.PrimarySet, scroll);
        }

        public static ScrollingLabel CreateMuted(string text = "", UIColorSet colors = null, LabelScroll scroll = null)
        {
            return Create(text, () => UIColors.TextMuted, ColorSetSource.Of(colors), UIFonts.Small, ContentAlignment.MiddleLeft, true, scroll);
        }

        public static StatusLabel CreateStatus(string text)
        {
            return new StatusLabel(text)
            {
                Font = UIFonts.Normal,
                Anchor = AllSides
            };
        }

        // A link: as big as its text, so that only the text is clickable.
        public static ScrollingLabel CreateLink(string text, Action action, UIColorSet colors)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            Func<UIColorSet> linkColors = colors == null ? () => UIColors.PrimarySet : ColorSetSource.Of(colors);
            ScrollingLabel label = Standard(text, linkColors, null);
            label.Anchor = AnchorStyles.Left;
            label.AutoSize = true;
            label.MakeLink(action);

            return label;
        }

        public static ScrollingLabel CreateInfoSymbol(Func<string> title, Func<string> text, string symbol, UIColorSet colors, bool primary)
        {
            if (title == null)
                throw new ArgumentNullException(nameof(title));

            if (text == null)
                throw new ArgumentNullException(nameof(text));

            symbol = string.IsNullOrEmpty(symbol) ? UIStyles.Symbols.Info : symbol;

            ScrollingLabel label = primary ? CreatePrimary(symbol) : CreateStandard(symbol, colors);
            Font font = new Font(UIStyles.Symbols.GetFontName(symbol), 11f);
            label.Font = font;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.AutoEllipsis = false;
            label.Anchor = AnchorStyles.Left;
            label.Size = new Size(Dpi.Scale(label, 24), Dpi.Scale(label, 24));

            InfoPopupForm popup = UIInfoPopupFactory.CreateStandard(stayWhileHovered: true);
            // (Also while the window is not in front: a small window that stays on top is read while another program has the focus.)
            popup.ShowAlways = true;
            popup.AttachTo(label, () => new[] { new InfoPopupSection(title() ?? "", text() ?? "") });

            UIStyles.Localize(label, c => c.AccessibleName = title() ?? "");

            label.MouseEnter += (sender, e) => label.IsHighlighted = true;
            label.MouseLeave += (sender, e) => label.IsHighlighted = false;

            label.Disposed += (sender, e) =>
            {
                popup.Dispose();
                font.Dispose();
            };

            return label;
        }

        private static ScrollingLabel Standard(string text, Func<UIColorSet> colors, LabelScroll scroll)
        {
            return Create(text, () => UIColors.TextSecondary, colors, UIFonts.Normal, ContentAlignment.MiddleLeft, false, scroll);
        }

        // What the kinds have in common; they differ in the color of their kind, the font, the alignment
        // and whether they are the muted kind.
        private static ScrollingLabel Create(
            string text,
            Func<Color> enabledForeColor,
            Func<UIColorSet> colors,
            Font font,
            ContentAlignment textAlign,
            bool muted,
            LabelScroll scroll)
        {
            ScrollingLabel label = new ScrollingLabel(enabledForeColor, colors, muted)
            {
                Text = text ?? "",
                Font = font,
                BackColor = Color.Transparent,
                TextAlign = textAlign,
                AutoEllipsis = true,
                AutoSize = false,
                Anchor = AllSides,
                UseMnemonic = false,
                // The text is drawn with GDI, as in every other control of the library - the
                // disabled and the moving text are drawn that way too - whatever the application chose.
                UseCompatibleTextRendering = false
            };

            // Last: the movement needs the text, the font and the size to be there.
            label.Scroll = scroll;

            return label;
        }
    }
}
