using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>Hands a folder or a link to Windows, with a themed error box where that fails.</summary>
        public static class Shell
        {
            /// <summary>Opens a folder in the Explorer, creating it first where it is missing. False where it could not be opened (the user has been told).</summary>
            /// <param name="path">The folder.</param>
            /// <param name="owner">The window the error box belongs to; none by default.</param>
            public static bool OpenFolder(string path, Form owner = null)
            {
                return Open(path, owner, () =>
                {
                    Directory.CreateDirectory(path);

                    // The Explorer with the path, not the folder itself: Windows resolves a folder under a redirected known folder (the music
                    // library moved into OneDrive) to the library's own entry and opens its root instead.
                    Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "\"" + Path.GetFullPath(path) + "\"");
                });
            }

            /// <summary>Opens a web address (http, https) or a mail address (mailto) with the program of the user. False for anything else or where it fails.</summary>
            /// <param name="url">The address.</param>
            /// <param name="owner">The window the error box belongs to; none by default.</param>
            public static bool OpenUrl(string url, Form owner = null)
            {
                return Open(url, owner, () =>
                {
                    // Only addresses: a path or a command line that came from outside must not be run.
                    Uri uri;

                    if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeMailto))
                        throw new ArgumentException("Not a web or mail address.");

                    Start(uri.AbsoluteUri, "");
                });
            }

            // What Windows runs when it is opened: never started for a file name that came from somewhere.
            private static readonly string[] RunnableExtensions =
            {
                ".exe", ".com", ".bat", ".cmd", ".ps1", ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh", ".msi", ".msp", ".scr", ".pif",
                ".hta", ".cpl", ".jar", ".lnk", ".reg", ".url", ".appref-ms", ".application", ".msc", ".scf", ".inf"
            };

            /// <summary>
            /// Opens a file with the program that belongs to its kind (a report, a picture, a table). False where it is missing, is something Windows
            /// would run (a program, a script, a shortcut) or cannot be opened; the user has been told.
            /// </summary>
            /// <param name="path">The file.</param>
            /// <param name="owner">The window the error box belongs to; none by default.</param>
            public static bool OpenFile(string path, Form owner = null)
            {
                return Open(path, owner, () =>
                {
                    // (Windows drops dots and blanks at the end of a name: "tool.exe." runs like "tool.exe".)
                    string full = Path.GetFullPath(path).TrimEnd('.', ' ');

                    if (Array.IndexOf(RunnableExtensions, Path.GetExtension(full).ToLowerInvariant()) >= 0)
                        throw new ArgumentException("Programs and scripts are not opened.");

                    if (!File.Exists(full))
                        throw new FileNotFoundException("The file does not exist.", full);

                    Start(full, "");
                });
            }

            // The start itself; a test puts its own in place.
            internal static Action<string, string> Start = (target, arguments) =>
                Process.Start(new ProcessStartInfo(target, arguments) { UseShellExecute = true })?.Dispose();

            internal static Action<string, Form> Report = (message, owner) =>
                ErikwnkWFUI.Forms.MessageBox.Show(message, null, ErikwnkWFUI.Forms.MessageBoxButtons.OK, ErikwnkWFUI.Forms.MessageBoxIcon.Error, owner);

            private static bool Open(string what, Form owner, Action start)
            {
                try
                {
                    start();

                    return true;
                }
                catch (Exception error) when (error is Win32Exception || error is IOException || error is UnauthorizedAccessException
                    || error is ArgumentException || error is NotSupportedException || error is InvalidOperationException)
                {
                    Report(string.Format(UIStrings.Get("Shell.OpenFailed"), what) + Environment.NewLine + error.Message, owner);

                    return false;
                }
            }
        }
    }
}
