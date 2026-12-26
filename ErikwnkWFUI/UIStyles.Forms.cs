using ErikwnkWFUI.Helpers;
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
        /// Windows with the title bar of the library, ready to use: <c>UIStyles.Forms.CreateStandard("My app")</c>, then put the content into
        /// its <c>ContentPanel</c>. A window of your own derives from <see cref="ErikwnkWFUI.Forms.AppForm"/> and takes the same options
        /// (<see cref="ErikwnkWFUI.Forms.FormOptions"/>) in its constructor. Standard windows can be resized, minimized and maximized; a dialog has only the
        /// close button and a fixed size; a settings window is a dialog with the version of the program in a strip at the bottom (a darker gray
        /// than the content, in every window). The title bar is the darkest background of the theme, in the basic color of a color set
        /// (<c>colors:</c>) or, with <c>CreatePrimary...</c>, in a very dark shade of the accent that follows a change of the accent; its three buttons
        /// have the colors of the set (the symbols look as in every window). The thin edge around the window is black in all of them
        /// (<c>AppForm.BorderColor</c> changes it). A window that can be resized has a least size (<c>FormOptions.MinimumSize</c>).
        /// </summary>
        public static class Forms
        {
            /// <summary>Shows a window to the user: restores it where it is minimized and activates it.</summary>
            public static void BringForward(Form form)
            {
                if (form == null)
                    throw new ArgumentNullException(nameof(form));

                RunningInstance.BringForward(form);
            }

            /// <summary>
            /// For the second start of a program that runs once (see <c>SingleInstanceGuard</c> of ErikwnkCore): brings the window of the
            /// running one forward. False where none was found.
            /// </summary>
            public static bool BringRunningInstanceForward()
            {
                return RunningInstance.BringOtherForward();
            }

            /// <summary>
            /// Lets the user move a window by pressing <paramref name="control"/> and dragging, the way a title bar does: for a window whose title
            /// bar is hidden or has none (a small tool window, a mini player). Controls on top of <paramref name="control"/> take their own clicks,
            /// so pass every label or panel that should move the window too. Disposing the result stops it.
            /// </summary>
            /// <param name="control">What is pressed to move the window it is on.</param>
            /// <param name="allowSnapAndMaximize">True: a double click maximizes and dragging to the top edge of the screen does too, as with a title bar.</param>
            public static IDisposable DragToMove(Control control, bool allowSnapAndMaximize = false)
            {
                return new ErikwnkWFUI.Helpers.FormDragHandle(control, allowSnapAndMaximize);
            }

            /// <summary>A resizable window with minimize, maximize and close.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="colors">A color set for the title bar: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="Color"/>; null (the default) is the normal dark frame.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreateStandard(string title = "", UIColorSet colors = null, ContentAlignment titleTextAlign = ContentAlignment.MiddleCenter, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreateStandard(title, titleTextAlign, null, icon, windowIcon), colors, size, ErikwnkWFUI.Forms.FormKind.Window);
            }

            /// <summary>A resizable window with the title bar in a very dark shade of the accent.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreatePrimary(string title = "", ContentAlignment titleTextAlign = ContentAlignment.MiddleCenter, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreatePrimary(title, titleTextAlign, icon, windowIcon), null, size, ErikwnkWFUI.Forms.FormKind.Window);
            }

            /// <summary>A fixed-size dialog: only the close button, and it cannot be maximized by dragging.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreateDialogStandard(string title = "", UIColorSet colors = null, ContentAlignment titleTextAlign = ContentAlignment.MiddleCenter, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreateDialog(title, titleTextAlign, null, icon, windowIcon), colors, size, ErikwnkWFUI.Forms.FormKind.Dialog);
            }

            /// <summary>A fixed-size dialog with the title bar in a very dark shade of the accent.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreateDialogPrimary(string title = "", ContentAlignment titleTextAlign = ContentAlignment.MiddleCenter, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreateDialogPrimary(title, titleTextAlign, icon, windowIcon), null, size, ErikwnkWFUI.Forms.FormKind.Dialog);
            }

            /// <summary>A dialog like <see cref="CreateDialogStandard"/> with the version of the program (the entry assembly) in a strip at the bottom.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreateSettingsStandard(string title = "", UIColorSet colors = null, ContentAlignment titleTextAlign = ContentAlignment.MiddleLeft, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreateSettings(title, titleTextAlign, null, icon, windowIcon), colors, size, ErikwnkWFUI.Forms.FormKind.Settings);
            }

            /// <summary>A settings window with the title bar in a very dark shade of the accent.</summary>
            /// <param name="title">The title of the window.</param>
            /// <param name="titleTextAlign">Where the title stands in the title bar.</param>
            /// <param name="icon">The small logo at the left of the title bar (null: none).</param>
            /// <param name="windowIcon">The icon of the window in the taskbar and Alt-Tab (null: the icon of the program).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the size a window has by itself.</param>
            public static ErikwnkWFUI.Forms.AppForm CreateSettingsPrimary(string title = "", ContentAlignment titleTextAlign = ContentAlignment.MiddleLeft, Image icon = null, Icon windowIcon = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.Create(ErikwnkWFUI.Forms.FormOptions.CreateSettingsPrimary(title, titleTextAlign, icon, windowIcon), null, size, ErikwnkWFUI.Forms.FormKind.Settings);
            }

            /// <summary>
            /// An input box (<see cref="ErikwnkWFUI.Forms.InputBoxForm"/>): a small dialog with a prompt, one text box and OK / Cancel. Show it with
            /// <c>ShowDialog</c>; after OK the text is in <c>Value</c>. <see cref="ErikwnkWFUI.Forms.InputBox.Show"/> does all of it in one call.
            /// </summary>
            /// <param name="prompt">The text above the box.</param>
            /// <param name="title">The title of the window ("Input" or "Eingabe" when none is given).</param>
            /// <param name="text">The text the box starts with (selected).</param>
            /// <param name="password">Whether what is typed is hidden (with an eye to show it).</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="placeholder">A hint in the empty box that has not the focus.</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the usual width and the height that the content needs.</param>
            public static ErikwnkWFUI.Forms.InputBoxForm CreateInputStandard(string prompt, string title = null, string text = "", bool password = false, UIColorSet colors = null, string placeholder = "", ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateInput(ErikwnkWFUI.Forms.FormOptions.CreateDialog(title ?? Localization.UIStrings.Get("InputBox.Title"), ContentAlignment.MiddleLeft), colors, prompt, text, password, placeholder, size);
            }

            /// <summary>An input box with the title bar in a very dark shade of the accent.</summary>
            /// <param name="prompt">The text above the box.</param>
            /// <param name="title">The title of the window ("Input" or "Eingabe" when none is given).</param>
            /// <param name="text">The text the box starts with (selected).</param>
            /// <param name="password">Whether what is typed is hidden (with an eye to show it).</param>
            /// <param name="placeholder">A hint in the empty box that has not the focus.</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the usual width and the height that the content needs.</param>
            public static ErikwnkWFUI.Forms.InputBoxForm CreateInputPrimary(string prompt, string title = null, string text = "", bool password = false, string placeholder = "", ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateInput(ErikwnkWFUI.Forms.FormOptions.CreateDialogPrimary(title ?? Localization.UIStrings.Get("InputBox.Title"), ContentAlignment.MiddleLeft), null, prompt, text, password, placeholder, size);
            }

            /// <summary>
            /// A message box (<see cref="ErikwnkWFUI.Forms.MessageBoxForm"/>): a dialog with a text, an icon in the title bar and buttons. Show it
            /// with <c>ShowDialog</c> and read <c>DialogResult</c>; <c>MessageBox.Show</c> does all of it in one call.
            /// </summary>
            /// <param name="message">The text of the dialog.</param>
            /// <param name="title">The title of the window ("Notice" or "Hinweis" when none is given).</param>
            /// <param name="buttons">Which buttons it has.</param>
            /// <param name="icon">The icon in the title bar.</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="size">One of the three sizes (<c>FormSize.Medium</c> by default) or an own <c>Size</c>, in pixels as they are.</param>
            /// <param name="details">A text the user can open under the message with a "Details" button (null: none).</param>
            /// <param name="defaultButton">Which button has the focus first and answers Enter (the safe one, No or Cancel, by default).</param>
            /// <param name="buttonTexts">Own texts for the buttons, in their order (a null entry keeps the usual one).</param>
            /// <param name="playSound">Whether the sound of the icon is played when the box opens (off by default).</param>
            public static ErikwnkWFUI.Forms.MessageBoxForm CreateMessageStandard(string message, string title = null, ErikwnkWFUI.Forms.MessageBoxButtons buttons = ErikwnkWFUI.Forms.MessageBoxButtons.OK, ErikwnkWFUI.Forms.MessageBoxIcon icon = ErikwnkWFUI.Forms.MessageBoxIcon.Info, UIColorSet colors = null, ErikwnkWFUI.Forms.FormSizeOption? size = null, string details = null, ErikwnkWFUI.Forms.MessageBoxDefault defaultButton = ErikwnkWFUI.Forms.MessageBoxDefault.Safe, string[] buttonTexts = null, bool playSound = false)
            {
                ErikwnkWFUI.Forms.MessageBoxForm form = UIFormFactory.CreateMessage(MessageOptions(title, icon, false), colors, message, buttons, size, details, defaultButton, icon, buttonTexts, playSound);
                form.UsesDefaultTitle = title == null;

                return form;
            }

            /// <summary>A message box with the title bar in a very dark shade of the accent.</summary>
            /// <param name="message">The text of the dialog.</param>
            /// <param name="title">The title of the window ("Notice" or "Hinweis" when none is given).</param>
            /// <param name="buttons">Which buttons it has.</param>
            /// <param name="icon">The icon in the title bar.</param>
            /// <param name="size">One of the three sizes (<c>FormSize.Medium</c> by default) or an own <c>Size</c>, in pixels as they are.</param>
            /// <param name="details">A text the user can open under the message with a "Details" button (null: none).</param>
            /// <param name="defaultButton">Which button has the focus first and answers Enter (the safe one by default).</param>
            /// <param name="buttonTexts">Own texts for the buttons, in their order (a null entry keeps the usual one).</param>
            /// <param name="playSound">Whether the sound of the icon is played when the box opens (off by default).</param>
            public static ErikwnkWFUI.Forms.MessageBoxForm CreateMessagePrimary(string message, string title = null, ErikwnkWFUI.Forms.MessageBoxButtons buttons = ErikwnkWFUI.Forms.MessageBoxButtons.OK, ErikwnkWFUI.Forms.MessageBoxIcon icon = ErikwnkWFUI.Forms.MessageBoxIcon.Info, ErikwnkWFUI.Forms.FormSizeOption? size = null, string details = null, ErikwnkWFUI.Forms.MessageBoxDefault defaultButton = ErikwnkWFUI.Forms.MessageBoxDefault.Safe, string[] buttonTexts = null, bool playSound = false)
            {
                ErikwnkWFUI.Forms.MessageBoxForm form = UIFormFactory.CreateMessage(MessageOptions(title, icon, true), null, message, buttons, size, details, defaultButton, icon, buttonTexts, playSound);
                form.UsesDefaultTitle = title == null;

                return form;
            }

            /// <summary>The window of <c>MessageBox.ShowText</c>: a text to read, left-aligned, the window fitted to it.</summary>
            public static ErikwnkWFUI.Forms.MessageBoxForm CreateTextStandard(string text, string title = null, ErikwnkWFUI.Forms.MessageBoxButtons buttons = ErikwnkWFUI.Forms.MessageBoxButtons.OK, string[] buttonTexts = null, UIColorSet colors = null)
            {
                ErikwnkWFUI.Forms.MessageBoxForm form = CreateMessageStandard(text, title, buttons, ErikwnkWFUI.Forms.MessageBoxIcon.None, colors, buttonTexts: buttonTexts);
                form.FitText = true;

                if (colors != null)
                    form.UseButtonColors(() => colors);

                return form;
            }

            /// <summary>The same with the accent in the title bar and on the button that goes on.</summary>
            public static ErikwnkWFUI.Forms.MessageBoxForm CreateTextPrimary(string text, string title = null, ErikwnkWFUI.Forms.MessageBoxButtons buttons = ErikwnkWFUI.Forms.MessageBoxButtons.OK, string[] buttonTexts = null)
            {
                ErikwnkWFUI.Forms.MessageBoxForm form = CreateMessagePrimary(text, title, buttons, ErikwnkWFUI.Forms.MessageBoxIcon.None, buttonTexts: buttonTexts);
                form.FitText = true;
                form.UseButtonColors(() => Styles.UIColors.PrimarySet);

                return form;
            }

            // The options of a message box: a dialog (the Primary one with the accent in the title bar), the icon of the kind of message in the bar.
            private static ErikwnkWFUI.Forms.FormOptions MessageOptions(string title, ErikwnkWFUI.Forms.MessageBoxIcon icon, bool primary)
            {
                string text = title ?? Localization.UIStrings.Get("MessageBox.Title");
                System.Drawing.Image barIcon = ErikwnkWFUI.Forms.MessageBoxForm.GetTitleBarIcon(icon);

                return primary
                    ? ErikwnkWFUI.Forms.FormOptions.CreateDialogPrimary(text, ContentAlignment.MiddleLeft, barIcon)
                    : ErikwnkWFUI.Forms.FormOptions.CreateDialog(text, ContentAlignment.MiddleLeft, null, barIcon);
            }

            /// <summary>
            /// The window that tells the user a new version is there (<see cref="ErikwnkWFUI.Forms.UpdateAvailableForm"/>): the two versions and the buttons
            /// "Later" and "Update now". Show it with <c>ShowDialog</c>; <c>UpdateChosen</c> says whether "Update now" was clicked.
            /// <c>UpdatePrompt.ShowUpdateAvailableAsync</c> does all of it, with the download that follows.
            /// </summary>
            /// <param name="currentVersion">The version that runs now, as it is shown ("1.2.0").</param>
            /// <param name="latestVersion">The new version.</param>
            /// <param name="title">The title of the window ("Update available" or "Update verfügbar" when none is given).</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="size">One of the three sizes (<c>FormSize.Medium</c> by default) or an own <c>Size</c>, in pixels as they are.</param>
            /// <param name="releaseNotes">The text of the release: it gives the window a "What's new" button that opens it (null or empty: none).</param>
            /// <param name="allowSkip">Whether the window has a "Skip this version" button (off by default).</param>
            public static ErikwnkWFUI.Forms.UpdateAvailableForm CreateUpdateAvailableStandard(string currentVersion, string latestVersion, string title = null, UIColorSet colors = null, ErikwnkWFUI.Forms.FormSizeOption? size = null, string releaseNotes = null, bool allowSkip = false)
            {
                return UIFormFactory.CreateUpdateAvailable(UpdateOptions(title, false), colors, currentVersion, latestVersion, size, releaseNotes, allowSkip);
            }

            /// <summary>The window that tells the user a new version is there, with the title bar in a very dark shade of the accent.</summary>
            /// <param name="currentVersion">The version that runs now, as it is shown ("1.2.0").</param>
            /// <param name="latestVersion">The new version.</param>
            /// <param name="title">The title of the window ("Update available" or "Update verfügbar" when none is given).</param>
            /// <param name="size">One of the three sizes (<c>FormSize.Medium</c> by default) or an own <c>Size</c>, in pixels as they are.</param>
            /// <param name="releaseNotes">The text of the release: it gives the window a "What's new" button that opens it (null or empty: none).</param>
            /// <param name="allowSkip">Whether the window has a "Skip this version" button (off by default).</param>
            public static ErikwnkWFUI.Forms.UpdateAvailableForm CreateUpdateAvailablePrimary(string currentVersion, string latestVersion, string title = null, ErikwnkWFUI.Forms.FormSizeOption? size = null, string releaseNotes = null, bool allowSkip = false)
            {
                return UIFormFactory.CreateUpdateAvailable(UpdateOptions(title, true), null, currentVersion, latestVersion, size, releaseNotes, allowSkip);
            }

            // The options of the update window: a dialog (the Primary one with the accent in the title bar) with the information icon in the bar.
            private static ErikwnkWFUI.Forms.FormOptions UpdateOptions(string title, bool primary)
            {
                string text = title ?? Localization.UIStrings.Get("Update.AvailableTitle");
                System.Drawing.Image barIcon = ErikwnkWFUI.Forms.MessageBoxForm.GetTitleBarIcon(ErikwnkWFUI.Forms.MessageBoxIcon.Info);

                return primary
                    ? ErikwnkWFUI.Forms.FormOptions.CreateDialogPrimary(text, ContentAlignment.MiddleLeft, barIcon)
                    : ErikwnkWFUI.Forms.FormOptions.CreateDialog(text, ContentAlignment.MiddleLeft, null, barIcon);
            }
            /// <summary>
            /// A progress dialog (<see cref="ErikwnkWFUI.Forms.ProgressForm"/>): a text and a progress bar, which the task fills with <c>Report</c> (from
            /// any thread). The user cannot close it; the program does, when the task is done. <see cref="ErikwnkWFUI.Forms.ProgressBox.Run"/> does all
            /// of it in one call.
            /// </summary>
            /// <param name="status">The text above the bar.</param>
            /// <param name="title">The title of the window ("Please wait" or "Bitte warten" when none is given).</param>
            /// <param name="cancelable">Whether the window has a Cancel button (Escape too), which asks the task to stop through <c>CancellationToken</c>.</param>
            /// <param name="colors">A color set for the title bar and the bar; null (the default) is the normal dark title bar and a bar in the accent.</param>
            /// <param name="size">One of the three widths (<c>FormSize.Medium</c> by default) or an own <c>Size</c> (its width, and its height as the least height).</param>
            public static ErikwnkWFUI.Forms.ProgressForm CreateProgressStandard(string status = "", string title = null, bool cancelable = false, UIColorSet colors = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateProgress(ErikwnkWFUI.Forms.FormOptions.CreateDialog(title ?? Localization.UIStrings.Get("ProgressForm.Title"), ContentAlignment.MiddleLeft), colors, status, cancelable, size);
            }

            /// <summary>A progress dialog with the title bar in a very dark shade of the accent.</summary>
            /// <param name="status">The text above the bar.</param>
            /// <param name="title">The title of the window ("Please wait" or "Bitte warten" when none is given).</param>
            /// <param name="cancelable">Whether the window has a Cancel button (Escape too).</param>
            /// <param name="size">One of the three widths (<c>FormSize.Medium</c> by default) or an own <c>Size</c> (its width, and its height as the least height).</param>
            public static ErikwnkWFUI.Forms.ProgressForm CreateProgressPrimary(string status = "", string title = null, bool cancelable = false, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateProgress(ErikwnkWFUI.Forms.FormOptions.CreateDialogPrimary(title ?? Localization.UIStrings.Get("ProgressForm.Title"), ContentAlignment.MiddleLeft), null, status, cancelable, size);
            }

            /// <summary>
            /// A settings window around a property table, with the buttons Save and Cancel and the version of the program at the bottom
            /// (<see cref="ErikwnkWFUI.Forms.OptionsForm"/>): it starts with the ready-made options of the library (theme, accent color, language,
            /// always on top), then add rows to its <c>PropertyTable</c> and call <c>FitToContent()</c>.
            /// </summary>
            /// <param name="title">The title of the window ("Options" or "Optionen" when none is given).</param>
            /// <param name="colors">A color set for the title bar; null (the default) is the normal dark one.</param>
            /// <param name="presets">The ready-made options to start with, in this order; null (the default) is all four, an empty array none (<c>AddOption</c> adds them later).</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the usual width and the height that the content needs.</param>
            public static ErikwnkWFUI.Forms.OptionsForm CreateOptionsStandard(string title = null, UIColorSet colors = null, ErikwnkWFUI.Forms.OptionsPreset[] presets = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateOptions(ErikwnkWFUI.Forms.FormOptions.CreateSettings(title ?? Localization.UIStrings.Get("OptionsForm.Title")), colors, presets, size);
            }

            /// <summary>An options window with the title bar in a very dark shade of the accent.</summary>
            /// <param name="title">The title of the window ("Options" or "Optionen" when none is given).</param>
            /// <param name="presets">The ready-made options to start with; null (the default) is all four, an empty array none.</param>
            /// <param name="size">The size: one of the three (<c>FormSize.Small</c>, <c>Medium</c>, <c>Large</c>) or an own <c>Size</c> (for 96 dpi); each kind of window has sizes of its own. Null (the default) leaves the usual width and the height that the content needs.</param>
            public static ErikwnkWFUI.Forms.OptionsForm CreateOptionsPrimary(string title = null, ErikwnkWFUI.Forms.OptionsPreset[] presets = null, ErikwnkWFUI.Forms.FormSizeOption? size = null)
            {
                return UIFormFactory.CreateOptions(ErikwnkWFUI.Forms.FormOptions.CreateSettingsPrimary(title ?? Localization.UIStrings.Get("OptionsForm.Title")), null, presets, size);
            }
        }
    }
}
