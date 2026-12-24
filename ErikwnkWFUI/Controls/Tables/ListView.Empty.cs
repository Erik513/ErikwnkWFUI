using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // The text of a list without rows.
    public partial class ListView
    {
        private const int EmptyPrintClient = 0x0318;
        private const int ItemsInsertedA = 0x1007;
        private const int ItemsInsertedW = 0x104D;
        private const int ItemDeleted = 0x1008;
        private const int ItemsAllDeleted = 0x1009;
        private const int ItemsCountSet = 0x102F;

        private string _emptyText = "";

        /// <summary>A text in the middle of the list while it has no items ("No entries"). Empty (the default) shows none.</summary>
        [DefaultValue("")]
        [Category("Appearance")]
        public string EmptyText
        {
            get { return _emptyText; }
            set
            {
                _emptyText = value ?? "";
                Invalidate();
            }
        }

        // The native list only paints what an item covers: the text is painted on top after it, and the list is painted anew
        // where the number of items changes.
        private void HandleEmptyText(ref Message m, bool painted)
        {
            if (_emptyText.Length == 0 || !IsHandleCreated)
                return;

            if (m.Msg == ItemsInsertedA || m.Msg == ItemsInsertedW || m.Msg == ItemDeleted || m.Msg == ItemsAllDeleted || m.Msg == ItemsCountSet)
            {
                Invalidate();

                return;
            }

            if (painted)
            {
                using (Graphics graphics = Graphics.FromHwnd(Handle))
                    DrawEmptyText(graphics);
            }
            else if (m.Msg == EmptyPrintClient)
            {
                using (Graphics graphics = Graphics.FromHdc(m.WParam))
                    DrawEmptyText(graphics);
            }
        }

        private void DrawEmptyText(Graphics graphics)
        {
            int count = VirtualMode ? VirtualListSize : Items.Count;

            if (count > 0)
                return;

            int top = View == View.Details && HeaderStyle != ColumnHeaderStyle.None ? _headerHeight : 0;
            var area = new Rectangle(0, top, ClientSize.Width, Math.Max(0, ClientSize.Height - top));

            TextRenderer.DrawText(graphics, _emptyText, Font, area, UIColors.EnsureContrast(UIColors.TextMuted, BackColor, 4.5),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }
    }
}
