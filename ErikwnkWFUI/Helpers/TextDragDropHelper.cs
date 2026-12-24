using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Helpers
{
    /// <summary>
    /// Helper for adding drag and drop support to controls.
    /// 
    /// TextDragDropHelper.EnableTextDragDrop(
    ///     txtPath,
    ///     text => txtPath.Text = text);
    /// </summary>
    public static class TextDragDropHelper
    {
        /// <summary>Wires up drag/drop of plain text onto <paramref name="control"/>, calling <paramref name="onTextDropped"/> with whatever text was dropped. Sets <see cref="Control.AllowDrop"/> and swaps the cursor to indicate whether the current drag target has droppable text.</summary>
        public static void EnableTextDragDrop(
            Control control,
            Action<string> onTextDropped)
        {
            EnableTextDragDrop(control, onTextDropped, false);
        }

        /// <summary>
        /// The same, with the choice to accept links as well (<paramref name="acceptLinks"/> true): the address a browser gives when its address or a link is
        /// dragged (the formats <c>UniformResourceLocatorW</c> and <c>UniformResourceLocator</c>), and a file from the file manager, given as its
        /// <c>file:///</c> address. Plain text still counts, and wins over a file. <see cref="GetDroppedLink"/> reads the same from a drop of your own.
        /// </summary>
        /// <param name="control">The control that takes the drop.</param>
        /// <param name="onTextDropped">Called with the text or address that was dropped.</param>
        /// <param name="acceptLinks">Whether links count besides plain text.</param>
        /// <param name="includeFiles">With <paramref name="acceptLinks"/>: whether a dropped file counts too (true by default).</param>
        public static void EnableTextDragDrop(
            Control control,
            Action<string> onTextDropped,
            bool acceptLinks,
            bool includeFiles = true)
        {
            if (control == null)
                return;

            // (Without a thread for drag and drop - a test host - registering fails; nothing could be dropped there anyway.)
            DragDropSupport.EnableDropIfSta(control);

            control.DragEnter += delegate (object sender, DragEventArgs e)
            {
                HandleDragEnter(control, e, acceptLinks, includeFiles);
            };

            control.DragOver += delegate (object sender, DragEventArgs e)
            {
                HandleDragOver(e, acceptLinks, includeFiles);
            };

            control.DragLeave += delegate (object sender, EventArgs e)
            {
                ResetCursor(control);
            };

            control.DragDrop += delegate (object sender, DragEventArgs e)
            {
                HandleDragDrop(control, e, onTextDropped, acceptLinks, includeFiles);
            };
        }

        /// <summary>
        /// The text or the link in a drop: a browser address (<c>UniformResourceLocatorW</c>, then <c>UniformResourceLocator</c>), else plain text, else
        /// (with <paramref name="includeFiles"/>) the first dropped file as its <c>file:///</c> address. Null when the drop has none of them.
        /// </summary>
        public static string GetDroppedLink(IDataObject data, bool includeFiles = true)
        {
            if (data == null)
                return null;

            string address = ReadAddress(data, "UniformResourceLocatorW", Encoding.Unicode)
                ?? ReadAddress(data, "UniformResourceLocator", Encoding.Default);

            if (!string.IsNullOrWhiteSpace(address))
                return address;

            if (data.GetDataPresent(DataFormats.UnicodeText) && data.GetData(DataFormats.UnicodeText) is string unicode && !string.IsNullOrWhiteSpace(unicode))
                return unicode;

            if (data.GetDataPresent(DataFormats.Text) && data.GetData(DataFormats.Text) is string text && !string.IsNullOrWhiteSpace(text))
                return text;

            if (includeFiles && data.GetDataPresent(DataFormats.FileDrop) && data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                try
                {
                    return new Uri(files[0]).AbsoluteUri;
                }
                catch (UriFormatException)
                {
                    return null;
                }
            }

            return null;
        }

        // The formats of an address are streams of a null-terminated string (the first null ends it).
        private static string ReadAddress(IDataObject data, string format, Encoding encoding)
        {
            if (!data.GetDataPresent(format))
                return null;

            object content = data.GetData(format);
            string text = null;

            if (content is MemoryStream stream)
                text = encoding.GetString(stream.ToArray());
            else if (content is string plain)
                text = plain;

            if (text == null)
                return null;

            int end = text.IndexOf('\0');

            return (end >= 0 ? text.Substring(0, end) : text).Trim();
        }

        private static void HandleDragEnter(Control control, DragEventArgs e, bool acceptLinks, bool includeFiles)
        {
            if (HasDroppable(e, acceptLinks, includeFiles))
            {
                e.Effect = DragDropEffects.Copy;
                control.Cursor = Cursors.Hand;
                return;
            }

            e.Effect = DragDropEffects.None;
            control.Cursor = Cursors.No;
        }

        private static void HandleDragOver(DragEventArgs e, bool acceptLinks, bool includeFiles)
        {
            e.Effect = HasDroppable(e, acceptLinks, includeFiles)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private static void HandleDragDrop(
            Control control,
            DragEventArgs e,
            Action<string> onTextDropped,
            bool acceptLinks,
            bool includeFiles)
        {
            try
            {
                string droppedText = acceptLinks ? GetDroppedLink(e?.Data, includeFiles) : GetDroppedText(e);

                if (!string.IsNullOrWhiteSpace(droppedText) && onTextDropped != null)
                    onTextDropped(droppedText);
            }
            finally
            {
                ResetCursor(control);
            }
        }

        private static bool HasDroppable(DragEventArgs e, bool acceptLinks, bool includeFiles)
        {
            if (HasTextData(e))
                return true;

            return acceptLinks && e != null && e.Data != null
                && (e.Data.GetDataPresent("UniformResourceLocatorW") || e.Data.GetDataPresent("UniformResourceLocator")
                    || e.Data.GetDataPresent(DataFormats.UnicodeText) || (includeFiles && e.Data.GetDataPresent(DataFormats.FileDrop)));
        }

        private static bool HasTextData(DragEventArgs e)
        {
            return e != null &&
                   e.Data != null &&
                   e.Data.GetDataPresent(DataFormats.Text);
        }

        private static string GetDroppedText(DragEventArgs e)
        {
            if (!HasTextData(e))
                return null;

            return e.Data.GetData(DataFormats.Text) as string;
        }

        private static void ResetCursor(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            control.Cursor = Cursors.Default;
        }
    }
}
