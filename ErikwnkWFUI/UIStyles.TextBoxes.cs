using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>Themed <see cref="TextBox"/>es.</summary>
        public static class TextBoxes
        {
            /// <summary>A text box with a quiet frame that has the text color while the box has the focus, or the color of a color set.</summary>
            /// <param name="text">The text it starts with.</param>
            /// <param name="placeholder">A hint that is shown, in the muted color, while the box is empty and has not the focus (a text that is given stays).</param>
            /// <param name="colors">The color of the frame while the box has the focus: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>; its <c>Hover</c> color is the main color. Null (the default) is the text color. The fill and the text stay those of the theme.</param>
            public static ErikwnkWFUI.Controls.TextField CreateStandard(
                string text = "",
                string placeholder = "",
                UIColorSet colors = null)
            {
                return UITextBoxFactory.CreateStandard(
                    text,
                    placeholder,
                    colors);
            }

            /// <summary>
            /// A text box for the path of a file or a folder: the folder symbol in it (or F4) opens the dialog of Windows, which starts where the path points to.
            /// </summary>
            /// <param name="path">The path it starts with.</param>
            /// <param name="placeholder">A hint that is shown while the box is empty and has not the focus.</param>
            /// <param name="folder">True: a folder is chosen instead of a file.</param>
            /// <param name="filter">The kinds of files, as in <see cref="System.Windows.Forms.FileDialog.Filter"/>; all files when empty.</param>
            /// <param name="colors">The color of the frame while the box has the focus, as on <see cref="CreateStandard"/>.</param>
            public static PathTextBox CreatePath(
                string path = "",
                string placeholder = "",
                bool folder = false,
                string filter = "",
                UIColorSet colors = null)
            {
                return UITextBoxFactory.CreatePath(path, placeholder, folder, filter, colors);
            }

            /// <summary>Same, but the frame has the theme accent while the box has the focus (the other parameters as there).</summary>
            public static ErikwnkWFUI.Controls.TextField CreatePrimary(
                string text = "",
                string placeholder = "")
            {
                return UITextBoxFactory.CreatePrimary(
                    text,
                    placeholder);
            }

            /// <summary>A text box without a frame (the fill and the text follow the theme as on <see cref="CreateStandard"/>).</summary>
            public static ErikwnkWFUI.Controls.TextField CreateBorderless(
                string text = "",
                string placeholder = "",
                UIColorSet colors = null)
            {
                return UITextBoxFactory.CreateBorderless(
                    text,
                    placeholder,
                    colors);
            }

            /// <summary>
            /// The box of a search: a magnifier and an x at its right end; <see cref="SearchTextBox.SearchRequested"/> comes once the
            /// user stops typing for a moment, at once with Enter or the magnifier.
            /// </summary>
            /// <param name="placeholder">The hint in the empty box.</param>
            /// <param name="colors">A color set for the frame with the focus; left out, the neutral look.</param>
            public static SearchTextBox CreateSearch(string placeholder = "", UIColorSet colors = null)
            {
                return UITextBoxFactory.CreateSearch(placeholder, colors);
            }

            /// <summary>
            /// A text box without a frame and without a fill of its own: it has the color of the surface it stands on (a cell of a
            /// <see cref="PropertyTable"/>, a card, a bar of another color), in every theme, and follows it when that changes. A text box cannot be
            /// transparent, so it takes the color of the first opaque parent. A box that is read-only or disabled is dimmed a little from there.
            /// </summary>
            public static ErikwnkWFUI.Controls.TextField CreateTransparent(
                string text = "",
                string placeholder = "")
            {
                return UITextBoxFactory.CreateTransparent(
                    text,
                    placeholder);
            }

            /// <summary>
            /// A text box that is locked (read-only) until the user unlocks it with the pencil in the box: the pencil starts the editing (the box is
            /// unlocked, has the focus and has its text selected), the check mark or the Enter key accepts the text and locks it again, the Escape
            /// key gives the old text back; F2 or Enter on the locked box start the editing too. <see cref="LockableTextBox.IsLocked"/>,
            /// <see cref="LockableTextBox.LockedChanged"/>, <see cref="LockableTextBox.EditAccepted"/> and <see cref="LockableTextBox.EditCancelled"/>
            /// tell the application what happens.
            /// </summary>
            /// <param name="text">The text it starts with.</param>
            /// <param name="placeholder">A hint that is shown while the box is empty and has not the focus.</param>
            /// <param name="locked">Whether it starts locked (true by default).</param>
            /// <param name="colors">The color of the frame while the box has the focus, as on <see cref="CreateStandard"/>.</param>
            /// <param name="password">True: the box holds a password - hidden, with an eye left of the pencil that shows it (<see cref="LockableTextBox.IsPassword"/>).</param>
            public static LockableTextBox CreateLockable(
                string text = "",
                string placeholder = "",
                bool locked = true,
                UIColorSet colors = null,
                bool password = false)
            {
                return UITextBoxFactory.CreateLockable(
                    text,
                    placeholder,
                    locked,
                    colors,
                    password);
            }

            /// <summary>
            /// A <see cref="CreateLockable">lockable text box</see> of several lines, for a description or a note: a vertical scroll bar, lines that wrap,
            /// Enter for a new line, Ctrl+Enter for the check mark. The pencil and the check mark stay at the top right corner, however high the box is.
            /// In a <c>PropertyTable</c> row it keeps its lines (a box that is multi-line is left as it is there).
            /// </summary>
            /// <param name="text">The text it starts with.</param>
            /// <param name="placeholder">A hint that is shown while the box is empty and has not the focus.</param>
            /// <param name="lines">How many lines high the box is (3 by default); the height of the control, the text scrolls beyond them.</param>
            /// <param name="locked">Whether it starts locked (true by default).</param>
            /// <param name="colors">The color of the frame while the box has the focus, as on <see cref="CreateStandard"/>.</param>
            public static LockableTextBox CreateLockableMultiline(
                string text = "",
                string placeholder = "",
                int lines = 3,
                bool locked = true,
                UIColorSet colors = null)
            {
                return UITextBoxFactory.CreateLockableMultiline(
                    text,
                    placeholder,
                    lines,
                    locked,
                    colors);
            }

            /// <summary>
            /// A text box for a password: what is typed is hidden, and an eye in the box (or the keys Alt+F8) shows it with a click and hides it again with the next one
            /// (the tooltip with the whole text of a box that is too narrow only appears while the password is shown).
            /// </summary>
            /// <param name="text">The text it starts with.</param>
            /// <param name="placeholder">A hint that is shown while the box is empty and has not the focus.</param>
            /// <param name="colors">The color of the frame while the box has the focus, as on <see cref="CreateStandard"/>.</param>
            public static ErikwnkWFUI.Controls.TextField CreatePassword(
                string text = "",
                string placeholder = "",
                UIColorSet colors = null)
            {
                return UITextBoxFactory.CreatePassword(
                    text,
                    placeholder,
                    colors);
            }

            /// <summary>The old name of <see cref="CreateBorderless"/>; it is removed once the projects that use it have been changed.</summary>
            [System.Obsolete("Use CreateBorderless (the same text box, a name that says what it is).")]
            public static ErikwnkWFUI.Controls.TextField CreateBorderstyleNone(
                string text = "",
                string placeholder = "")
            {
                return CreateBorderless(
                    text,
                    placeholder);
            }
        }
    }
}
