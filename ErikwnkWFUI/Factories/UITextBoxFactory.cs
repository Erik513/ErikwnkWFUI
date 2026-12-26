using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UITextBoxFactory
    {
        public static ErikwnkWFUI.Controls.TextField CreateStandard(
            string text = "",
            string placeholder = "",
            UIColorSet colors = null)
        {
            TextField textBox = Create<TextField>(text, placeholder, BorderStyle.FixedSingle);
            textBox.Colors = colors;

            return textBox;
        }

        // The set is asked for again each time: the primary set follows the accent.
        public static ErikwnkWFUI.Controls.TextField CreatePrimary(
            string text = "",
            string placeholder = "")
        {
            TextField textBox = Create<TextField>(text, placeholder, BorderStyle.FixedSingle);
            textBox.FollowColors(() => UIColors.PrimarySet);

            return textBox;
        }

        // A box without a frame has nothing but its text to carry a color set.
        public static ErikwnkWFUI.Controls.TextField CreateBorderless(
            string text = "",
            string placeholder = "",
            UIColorSet colors = null)
        {
            TextField textBox = Create<TextField>(text, placeholder, BorderStyle.None);

            if (colors != null)
                ColorText(textBox, colors);

            return textBox;
        }

        private static void ColorText(TextField textBox, UIColorSet colors)
        {
            textBox.Colors = colors;

            System.Drawing.Color given = UIColors.EnsureContrast(colors.Basic, textBox.BackColor, 4.5);
            textBox.ForeColor = given;

            // (Another theme has another background: readable on that one too, unless a color was set since.)
            Controls.ThemeWatcher.Attach(textBox, () =>
            {
                bool untouched = textBox.ForeColor == given || textBox.ForeColor == UIColors.TextPrimary;

                if (untouched)
                {
                    given = UIColors.EnsureContrast(colors.Basic, Controls.InputField.Background, 4.5);
                    textBox.ForeColor = given;
                }
            });
        }

        public static SearchTextBox CreateSearch(string placeholder = "", UIColorSet colors = null)
        {
            SearchTextBox textBox = Create<SearchTextBox>("", placeholder, BorderStyle.FixedSingle);
            textBox.Colors = colors;

            return textBox;
        }

        // Without a frame, and with the color of the page it stands on instead of the field color.
        public static ErikwnkWFUI.Controls.TextField CreateTransparent(
            string text = "",
            string placeholder = "")
        {
            return Create<TextField>(text, placeholder, BorderStyle.None, true);
        }

        // Locked (read-only) until the pencil in the box is used.
        public static LockableTextBox CreateLockable(
            string text = "",
            string placeholder = "",
            bool locked = true,
            UIColorSet colors = null,
            bool password = false)
        {
            LockableTextBox textBox = Create<LockableTextBox>(text, placeholder, BorderStyle.FixedSingle);
            textBox.Colors = colors;
            textBox.IsPassword = password;
            textBox.IsLocked = locked;

            return textBox;
        }

        // A locked box of several lines (a description): a vertical scroll bar, lines that wrap, Enter for a new line.
        public static LockableTextBox CreateLockableMultiline(
            string text = "",
            string placeholder = "",
            int lines = 3,
            bool locked = true,
            UIColorSet colors = null)
        {
            LockableTextBox textBox = Create<LockableTextBox>(text, placeholder, BorderStyle.FixedSingle);
            textBox.Multiline = true;
            textBox.WordWrap = true;
            textBox.AcceptsReturn = true;
            textBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // The room of the lines and of the frame and the margins around them.
            textBox.Height = System.Math.Max(1, lines) * textBox.Font.Height + Helpers.Dpi.Scale(textBox, 10);
            textBox.Colors = colors;
            textBox.IsLocked = locked;

            return textBox;
        }

        // A path with a folder symbol in the box that opens the dialog.
        public static PathTextBox CreatePath(
            string path = "",
            string placeholder = "",
            bool folder = false,
            string filter = "",
            UIColorSet colors = null)
        {
            PathTextBox textBox = Create<PathTextBox>(path, placeholder, BorderStyle.FixedSingle);
            textBox.SelectsFolder = folder;
            textBox.Filter = filter;
            textBox.Colors = colors;

            return textBox;
        }

        // What is typed is hidden; the eye in the box shows it.
        public static ErikwnkWFUI.Controls.TextField CreatePassword(
            string text = "",
            string placeholder = "",
            UIColorSet colors = null)
        {
            PasswordTextBox textBox = Create<PasswordTextBox>(text, placeholder, BorderStyle.FixedSingle);
            textBox.Colors = colors;

            return textBox;
        }

        private static T Create<T>(string text, string placeholder, BorderStyle borderStyle, bool onPage = false) where T : TextField, new()
        {
            T textBox = new T
            {
                Text = text ?? "",
                BorderStyle = borderStyle,
                Font = UIFonts.Normal
            };

            Follow(textBox, onPage);

            if (!string.IsNullOrWhiteSpace(placeholder))
                textBox.Placeholder = placeholder;

            return textBox;
        }

        // The fill and the text follow the theme as long as they still are the colors the factory gave.
        private static void Follow(TextField textBox, bool onPage)
        {
            System.Drawing.Color primary = UIColors.TextPrimary;
            textBox.ForeColor = primary;

            if (onPage)
                Controls.InputField.FollowPage(textBox);
            else
                Controls.InputField.FollowBackground(textBox);

            // Scroll bars of a multi-line box: the system's dark ones on a dark theme.
            Helpers.NativeControlTheme.Track(textBox);

            Controls.ThemeWatcher.Attach(textBox, () =>
            {
                if (textBox.ForeColor == primary)
                    textBox.ForeColor = UIColors.TextPrimary;

                primary = UIColors.TextPrimary;
            });
        }
    }
}
