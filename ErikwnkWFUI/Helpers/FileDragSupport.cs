using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    // Dragging files out of a list into another program (UIStyles.FileDrag).
    internal static class FileDragSupport
    {
        // A copy that is older than this is not wanted by anyone any more.
        private static readonly TimeSpan OldCopy = TimeSpan.FromDays(1);

        private static readonly List<string> Folders = new List<string>();
        private static bool _cleanupHooked;

        // The seams of the tests: the drag itself (it waits for the mouse), and where the renamed copies are made.
        internal static Action<Control, string[]> StartDrag = (control, files) =>
            control.DoDragDrop(new DataObject(DataFormats.FileDrop, files), DragDropEffects.Copy);

        internal static string CopyRoot = Path.Combine(Path.GetTempPath(), "ErikwnkWFUI-drag");

        // The files to hand over: those that exist, under their own name or as a copy under the name that was asked for.
        internal static string[] Prepare<T>(IEnumerable<T> items, Func<T, string> path, Func<T, string> name)
        {
            var files = new List<string>();

            foreach (T item in items)
            {
                string source = path(item);

                if (string.IsNullOrEmpty(source) || !File.Exists(source))
                    continue;

                files.Add(Rename(Path.GetFullPath(source), name?.Invoke(item)));
            }

            return files.ToArray();
        }

        internal static void Drag<T>(Control control, IEnumerable<T> items, Func<T, string> path, Func<T, string> name)
        {
            string[] files = Prepare(items, path, name);

            if (files.Length > 0)
                StartDrag(control, files);
        }

        // Where the copy cannot be made the file goes under its own name.
        private static string Rename(string source, string name)
        {
            string clean = CleanName(name, source);

            if (clean == null || string.Equals(clean, Path.GetFileName(source), StringComparison.Ordinal))
                return source;

            try
            {
                RemoveOldCopies();

                string folder = Path.Combine(CopyRoot, Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(folder);
                Folders.Add(folder);
                HookCleanup();

                string copy = Path.Combine(folder, clean);
                File.Copy(source, copy);

                return copy;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Trace.TraceWarning("A file could not be copied for dragging: " + exception.Message);

                return source;
            }
        }

        // A name that Windows takes, with the extension of the file where it has none; null where nothing is left of it.
        internal static string CleanName(string name, string source)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            foreach (char invalid in Path.GetInvalidFileNameChars())
                name = name.Replace(invalid, '_');

            name = name.Trim().TrimEnd('.');

            if (name.Length == 0)
                return null;

            string extension = Path.GetExtension(source);

            // (A dot in a title - "feat. someone" - is not an extension.)
            if (extension.Length > 0 && !name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                name += extension;

            return name;
        }

        // The program that took a file may read it a while later, so the copies stay until this program ends.
        private static void HookCleanup()
        {
            if (_cleanupHooked)
                return;

            _cleanupHooked = true;
            Application.ApplicationExit += (sender, e) =>
            {
                foreach (string folder in Folders)
                    Delete(folder);

                Folders.Clear();
            };
        }

        // What an earlier run left behind.
        private static void RemoveOldCopies()
        {
            if (!Directory.Exists(CopyRoot))
                return;

            foreach (string folder in Directory.GetDirectories(CopyRoot))
            {
                if (DateTime.UtcNow - Directory.GetCreationTimeUtc(folder) > OldCopy)
                    Delete(folder);
            }
        }

        private static void Delete(string folder)
        {
            try
            {
                Directory.Delete(folder, true);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                // Still in use: the next run removes it.
                Trace.TraceWarning("A folder of dragged files could not be removed: " + exception.Message);
            }
        }
    }
}
