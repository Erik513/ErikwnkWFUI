using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // Sections that fold away, and the quiet line that describes a row.
    public partial class PropertyTable
    {
        private const int ChevronRight96 = 16;

        private bool _collapsibleSections;

        /// <summary>
        /// Whether the user can fold a section away and open it again: with a click on its header, or with Space, Enter or the arrow keys
        /// left and right after Tab has reached it. A small arrow at the right of the header says which it is. Off by default.
        /// </summary>
        [DefaultValue(false)]
        public bool CollapsibleSections
        {
            get { return _collapsibleSections; }
            set
            {
                if (value == _collapsibleSections)
                    return;

                _collapsibleSections = value;

                foreach (PropertyRow row in _rows.Where(row => row.IsSection))
                    SetUpHeader((ScrollingLabel)row.Parts[0]);
            }
        }

        private void SetUpHeader(ScrollingLabel header)
        {
            header.MakeSelectable(_collapsibleSections);
            header.Cursor = _collapsibleSections ? Cursors.Hand : Cursors.Default;
            header.AccessibleRole = _collapsibleSections ? AccessibleRole.PushButton : AccessibleRole.Default;
            header.Invalidate();
        }

        // The events of a header do nothing while the sections cannot be folded.
        private void ListenToHeader(ScrollingLabel header, PropertyRow section)
        {
            header.Click += (sender, e) =>
            {
                if (_collapsibleSections)
                    section.Collapsed = !section.Collapsed;
            };
            header.PreviewKeyDown += (sender, e) =>
            {
                if (_collapsibleSections && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Left || e.KeyCode == Keys.Right))
                    e.IsInputKey = true;
            };
            header.KeyDown += (sender, e) =>
            {
                if (!_collapsibleSections || e.Modifiers != Keys.None)
                    return;

                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                    section.Collapsed = !section.Collapsed;
                else if (e.KeyCode == Keys.Left)
                    section.Collapsed = true;
                else if (e.KeyCode == Keys.Right)
                    section.Collapsed = false;
                else
                    return;

                e.Handled = e.SuppressKeyPress = true;
            };
            header.GotFocus += (sender, e) => header.Invalidate();
            header.LostFocus += (sender, e) => header.Invalidate();
            header.Paint += (sender, e) => PaintChevron(header, section, e.Graphics);
        }

        private void PaintChevron(ScrollingLabel header, PropertyRow section, Graphics graphics)
        {
            if (!_collapsibleSections)
                return;

            int half = Scale(4);
            int x = header.Width - Scale(ChevronRight96);
            int y = header.Height / 2;
            var mode = graphics.SmoothingMode;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var pen = new Pen(header.ForeColor, Scale(2)))
            {
                if (section.Collapsed)
                    graphics.DrawLines(pen, new[] { new Point(x - half / 2, y - half), new Point(x + half / 2, y), new Point(x - half / 2, y + half) });
                else
                    graphics.DrawLines(pen, new[] { new Point(x - half, y - half / 2), new Point(x, y + half / 2), new Point(x + half, y - half / 2) });
            }

            graphics.SmoothingMode = mode;

            if (header.Focused)
                ControlPaint.DrawFocusRectangle(graphics, Rectangle.Inflate(header.ClientRectangle, -Scale(2), -Scale(2)), header.ForeColor, header.BackColor);
        }

        // Every row under a collapsed section (that is shown itself) is folded away.
        private void ApplySections()
        {
            bool folded = false;

            _layout.SuspendLayout();

            foreach (PropertyRow row in _rows)
            {
                if (row.IsSection)
                {
                    folded = row.Collapsed && row.Visible;
                    row.InCollapsedSection = false;
                }
                else
                {
                    // (The focus must not stay in a row that is folded away.)
                    if (folded && row.Parts.Any(part => part.ContainsFocus))
                        _rows.LastOrDefault(other => other.IsSection && _rows.IndexOf(other) < _rows.IndexOf(row))?.Parts[0].Focus();

                    row.InCollapsedSection = folded;
                }
            }

            _layout.ResumeLayout(true);
        }

        private void OnSectionChanged(PropertyRow section)
        {
            ApplySections();
            section.Parts[0].Invalidate();
        }

        // The description stands under the editors, in the area of the editors; the label of the row stays level with the editors.
        private void OnDescriptionChanged(PropertyRow row)
        {
            Control area = row.Parts[1];
            ScrollingLabel line = area.Controls.OfType<ScrollingLabel>().FirstOrDefault();

            if (line == null)
            {
                if (row.Description.Length == 0)
                    return;

                line = UIStyles.Labels.CreateMuted("");
                line.AutoEllipsis = false;
                line.Dock = DockStyle.Bottom;
                line.Height = 0;
                line.TextAlign = ContentAlignment.TopLeft;
                line.Margin = new Padding(0);
                line.Padding = new Padding(Scale(7), 0, Scale(8), Scale(4));
                ThemeWatcher.FollowBackColor(line, () => UIStyles.Colors.BackgroundMedium);

                // (Behind the editors in the order of docking: it takes the bottom, the editors the rest.)
                area.Controls.Add(line);
                line.SendToBack();
                area.Controls[0].BringToFront();
                area.SizeChanged += (sender, e) => FitDescription(row);
            }

            line.Text = row.Description;
            FitDescription(row);
        }

        private void FitDescription(PropertyRow row)
        {
            Control area = row.Parts[1];
            ScrollingLabel line = area.Controls.OfType<ScrollingLabel>().FirstOrDefault();

            if (line == null)
                return;

            int height = 0;

            if (row.Description.Length > 0)
            {
                // (Before the table has its width the text is taken as one line; it is measured again when the width is there.)
                int room = area.Width > line.Padding.Horizontal ? area.Width - line.Padding.Horizontal : int.MaxValue;
                height = TextRenderer.MeasureText(row.Description, line.Font, new Size(room, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + line.Padding.Vertical;
            }

            if (line.Height == height && row.DescriptionHeight == height)
                return;

            line.Height = height;
            row.Parts[0].Padding = new Padding(Scale(LabelLeftPadding), 0, 0, height);
            row.DescriptionHeight = height;
        }
    }
}
