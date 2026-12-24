using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A text box for the path of a file or a folder, with a folder symbol in it that opens the dialog of Windows (also F4). The dialog starts
    /// where the path in the box points to, the file in it preselected. Made by <c>UIStyles.TextBoxes.CreatePath</c>.
    /// </summary>
    public class PathTextBox : TextField
    {
        /// <summary>Makes a box with the folder symbol in it.</summary>
        public PathTextBox()
        {
            InnerGlyph = "\U0001F4C2";
            ShowDialog = ShowSystemDialog;
            ShowBrowseTip();
            UIStrings.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>Whether a folder is chosen instead of a file (false by default).</summary>
        [DefaultValue(false)]
        public bool SelectsFolder { get; set; }

        /// <summary>The kinds of files the dialog offers, as in <see cref="FileDialog.Filter"/> ("Text files|*.txt"); all files when empty.</summary>
        [DefaultValue("")]
        public string Filter { get; set; } = "";

        /// <summary>Raised when a path has been chosen in the dialog (typing raises <c>TextChanged</c> as usual).</summary>
        public event EventHandler PathPicked;

        /// <summary>Opens the dialog and puts the choice into the box. False where the user cancelled.</summary>
        public bool Browse()
        {
            string current = (Text ?? "").Trim().Trim('"');
            string folder = NearestFolder(current);
            string file = !SelectsFolder && File.Exists(current) ? Path.GetFileName(current) : "";
            string picked = ShowDialog(folder, file);

            if (string.IsNullOrEmpty(picked))
                return false;

            Text = picked;
            SelectionStart = TextLength;
            PathPicked?.Invoke(this, EventArgs.Empty);

            return true;
        }

        // The folder of the path, or the next one above it that exists; empty for none.
        private static string NearestFolder(string path)
        {
            try
            {
                while (!string.IsNullOrEmpty(path) && !Directory.Exists(path))
                    path = Path.GetDirectoryName(path);
            }
            catch (ArgumentException)
            {
                return "";
            }
            catch (PathTooLongException)
            {
                return "";
            }

            return path ?? "";
        }

        // The dialog of Windows: the folder to start in and the file to preselect, the choice or null. (A test puts its own in place.)
        internal Func<string, string, string> ShowDialog;

        private string ShowSystemDialog(string folder, string file)
        {
            if (SelectsFolder)
            {
                using (var dialog = new FolderBrowserDialog { SelectedPath = folder })
                    return dialog.ShowDialog(FindForm()) == DialogResult.OK ? dialog.SelectedPath : null;
            }

            using (var dialog = new OpenFileDialog { InitialDirectory = folder, FileName = file, Filter = Filter ?? "" })
                return dialog.ShowDialog(FindForm()) == DialogResult.OK ? dialog.FileName : null;
        }

        /// <inheritdoc/>
        protected override void OnInnerClick()
        {
            base.OnInnerClick();

            Browse();
        }

        /// <inheritdoc/>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F4 && Enabled && !ReadOnly)
            {
                OnInnerClick();

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowBrowseTip()
        {
            InnerToolTip = UIStrings.Get("TextBox.Browse");
            RefreshToolTip();
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            ShowBrowseTip();
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                UIStrings.LanguageChanged -= OnLanguageChanged;

            base.Dispose(disposing);
        }
    }
}
