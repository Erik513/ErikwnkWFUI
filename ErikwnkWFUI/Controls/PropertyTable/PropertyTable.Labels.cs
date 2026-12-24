using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Native;

namespace ErikwnkWFUI.Controls
{
    // The labels of the rows can be selected and copied: a read-only text box without a frame stands in each label and shows its text.
    // The label stays what the table works with (its text, its size, its tooltip).
    public partial class PropertyTable
    {
        private bool _selectableLabels = true;

        /// <summary>
        /// Whether the texts of the left column can be selected with the mouse and copied (Ctrl+C or the right-click menu); they cannot be
        /// changed. On by default. The Tab key does not stop on them. The titles of the sections are not affected.
        /// </summary>
        [DefaultValue(true)]
        public bool SelectableLabels
        {
            get { return _selectableLabels; }
            set
            {
                if (value == _selectableLabels)
                    return;

                _selectableLabels = value;

                foreach (PropertyRow row in _rows.Where(row => !row.IsSection))
                    PlaceText((ScrollingLabel)row.Parts[0]);
            }
        }

        private void MakeTextSelectable(ScrollingLabel label)
        {
            var text = new SelectableText
            {
                ReadOnly = true,
                Multiline = true,
                WordWrap = true,
                BorderStyle = BorderStyle.None,
                TabStop = false,
                Cursor = Cursors.IBeam
            };

            label.Controls.Add(text);

            FullTextToolTip toolTip = new FullTextToolTip(text);
            text.MouseEnter += (sender, e) => toolTip.Update(label.Text, IsCut(label));
            text.Disposed += (sender, e) => toolTip.Dispose();

            ContextMenuStrip menu = CreateCopyMenu(text);
            text.ContextMenuStrip = menu;
            text.Disposed += (sender, e) => menu.Dispose();

            EventHandler place = (sender, e) => PlaceText(label);
            label.TextChanged += place;
            label.SizeChanged += place;
            label.PaddingChanged += place;
            label.FontChanged += place;
            label.EnabledChanged += place;
            label.BackColorChanged += place;

            // (A change of the theme only paints the label again.)
            label.Invalidated += (sender, e) => ColorText(label, text);

            PlaceText(label);
        }

        private static void ColorText(ScrollingLabel label, TextBox text)
        {
            Color fore = label.GetTextColor();

            if (text.BackColor != label.BackColor)
                text.BackColor = label.BackColor;

            if (text.ForeColor != fore)
                text.ForeColor = fore;
        }

        // Where the label draws its text: left of its area, in the middle of its height, whole lines only. A disabled label draws its
        // text itself (a disabled text box would be in the gray of Windows).
        private void PlaceText(ScrollingLabel label)
        {
            SelectableText text = label.Controls.OfType<SelectableText>().FirstOrDefault();

            if (text == null)
                return;

            bool shown = _selectableLabels && label.Enabled;
            label.TextIsShownByChild = shown;
            text.Visible = shown;
            label.Invalidate();

            if (!shown)
                return;

            string value = label.Text.Replace("\r\n", "\n").Replace("\n", "\r\n");

            if (text.Text != value)
                text.Text = value;

            text.Font = label.Font;
            ColorText(label, text);

            Padding padding = label.Padding;
            int left = padding.Left;   // (the text box has a margin of its own, about the room the label leaves)
            int width = Math.Max(0, label.ClientSize.Width - padding.Right - left);
            int room = Math.Max(0, label.ClientSize.Height - padding.Vertical);
            TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
            int line = TextRenderer.MeasureText("Ag", label.Font, new Size(int.MaxValue, int.MaxValue), flags).Height;
            int height = TextRenderer.MeasureText(label.Text, label.Font, new Size(width, int.MaxValue), flags).Height;
            height = Math.Max(line, height);

            if (height > room)
                height = Math.Max(1, room / line) * line;

            text.SetBounds(left, padding.Top + Math.Max(0, (room - height) / 2), width, height);
        }

        private static ContextMenuStrip CreateCopyMenu(TextBox text)
        {
            var menu = (ContextMenuStrip)UIStyles.ContextMenuStrips.CreateStandard();
            var copy = new ToolStripMenuItem();
            var all = new ToolStripMenuItem();

            copy.Click += (sender, e) => text.Copy();
            all.Click += (sender, e) =>
            {
                text.Focus();
                text.SelectAll();
            };
            menu.Items.AddRange(new ToolStripItem[] { copy, all });
            menu.Opening += (sender, e) =>
            {
                copy.Text = UIStrings.Get("ListView.CopySelection");
                all.Text = UIStrings.Get("ListView.SelectAll");
                copy.Enabled = text.SelectionLength > 0;
                e.Cancel = false;
            };

            return menu;
        }

        // A text to read and copy: no caret, and Ctrl+A also where the text has more than one line.
        private sealed class SelectableText : TextBox
        {
            protected override void OnKeyDown(KeyEventArgs e)
            {
                if (e.KeyData == (Keys.Control | Keys.A))
                {
                    SelectAll();
                    e.Handled = e.SuppressKeyPress = true;
                }

                base.OnKeyDown(e);
            }

            protected override void OnGotFocus(EventArgs e)
            {
                base.OnGotFocus(e);
                NativeMethods.HideCaret(Handle);
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                NativeMethods.HideCaret(Handle);
            }
        }
    }
}
