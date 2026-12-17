using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>The clipboard without exceptions: another program (a spreadsheet, a clipboard manager) may hold it for a moment.</summary>
        public static class Clipboard
        {
            /// <summary>The text on the clipboard. False where there is none, or the clipboard is held by another program.</summary>
            /// <param name="text">The text; empty when false.</param>
            /// <param name="format">The kind of text, for example <see cref="TextDataFormat.Html"/>.</param>
            public static bool TryGetText(out string text, TextDataFormat format = TextDataFormat.UnicodeText)
            {
                text = ClipboardAccess.GetText(format);

                return text.Length > 0;
            }

            /// <summary>Puts text on the clipboard, to stay there after the program ends. False where it did not work.</summary>
            /// <param name="text">The text; nothing is done for none.</param>
            public static bool TrySetText(string text)
            {
                if (string.IsNullOrEmpty(text))
                    return false;

                DataObject data = new DataObject();
                data.SetText(text, TextDataFormat.UnicodeText);

                return ClipboardAccess.TrySetDataObject(data, true);
            }
        }
    }
}
