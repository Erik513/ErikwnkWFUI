using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Forms
{
    // The notes of a release, formatted: headings, lists, bold, code, links that open in the browser. Read-only.
    internal sealed class ReleaseNotesBox : RichTextBox
    {
        private const float BaseLine = 12f;

        private readonly List<Font> _fonts = new List<Font>();
        private string _markdown = "";

        public ReleaseNotesBox()
        {
            ReadOnly = true;
            BorderStyle = BorderStyle.None;
            ScrollBars = RichTextBoxScrollBars.Vertical;
            DetectUrls = true;
            Font = UIFonts.Normal;
            LinkClicked += (sender, e) => UIStyles.Shell.OpenUrl(e.LinkText, FindForm());

            ErikwnkWFUI.Controls.ContextMenuStrip menu = UIStyles.ContextMenuStrips.CreateStandard();
            ToolStripMenuItem copy = menu.Add("", Copy);
            ToolStripMenuItem all = menu.Add("", SelectAll);
            menu.Opening += (sender, e) =>
            {
                copy.Text = UIStrings.Get("Notes.Copy");
                all.Text = UIStrings.Get("ListView.SelectAll");
                copy.Enabled = SelectionLength > 0;
            };
            ContextMenuStrip = menu;

            ThemeWatcher.Attach(this, Render);
            NativeControlTheme.Track(this, () => Handle, handle =>
            {
                if (NativeControlTheme.IsDark)
                    NativeControlTheme.ApplyToScrollBars(handle);
                else
                    SetWindowTheme(handle, "", "");
            });
        }

        public void SetMarkdown(string markdown)
        {
            _markdown = markdown ?? "";
            Render();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BeginInvoke(new MethodInvoker(Render));
        }

        private void Render()
        {
            if (IsDisposed)
                return;

            BackColor = InputField.Background;
            ForeColor = UIColors.TextPrimary;

            // (Formatting needs the window; asking for it now would make the whole dialog too early.)
            if (!IsHandleCreated)
            {
                Text = ReleaseNotesText.ToPlainText(_markdown);
                return;
            }

            Clear();
            List<ReleaseNotesText.Line> lines = ReleaseNotesText.Parse(_markdown);

            for (int i = 0; i < lines.Count; i++)
            {
                ReleaseNotesText.Line line = lines[i];

                Select(TextLength, 0);
                SelectionIndent = line.Bullet ? Dpi.Scale(this, (int)BaseLine * line.Indent) : 0;
                SelectionHangingIndent = line.Bullet ? Dpi.Scale(this, (int)BaseLine) : 0;

                if (line.Bullet)
                    Append("• ", GetFont(line.Heading, ReleaseNotesText.Style.None), UIColors.TextSecondary);

                foreach (ReleaseNotesText.Run run in line.Runs)
                    Append(run.Text, GetFont(line.Heading, run.Style), UIColors.TextPrimary);

                if (i < lines.Count - 1)
                    Append("\n", Font, UIColors.TextPrimary);
            }

            Select(0, 0);
            ScrollToCaret();
        }

        private void Append(string text, Font font, Color color)
        {
            Select(TextLength, 0);
            SelectionFont = font;
            SelectionColor = color;
            SelectedText = text;
        }

        private Font GetFont(int heading, ReleaseNotesText.Style style)
        {
            float size = Font.SizeInPoints + (heading == 1 ? 4f : heading == 2 ? 2f : 0f);
            FontStyle look = heading > 0 || (style & ReleaseNotesText.Style.Bold) != 0 ? FontStyle.Bold : FontStyle.Regular;

            if ((style & ReleaseNotesText.Style.Italic) != 0)
                look |= FontStyle.Italic;

            string family = (style & ReleaseNotesText.Style.Code) != 0 ? "Consolas" : Font.FontFamily.Name;

            foreach (Font known in _fonts)
            {
                if (known.Name == family && known.Style == look && Math.Abs(known.SizeInPoints - size) < 0.1f)
                    return known;
            }

            Font made = new Font(family, size, look);
            _fonts.Add(made);

            return made;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Font font in _fonts)
                    font.Dispose();

                ContextMenuStrip?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
