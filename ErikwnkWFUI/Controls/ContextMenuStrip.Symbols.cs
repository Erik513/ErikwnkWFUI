using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // Entries in one line: text, symbol and what a click does.
    public partial class ContextMenuStrip
    {
        /// <summary>Adds an entry that runs <paramref name="onClick"/> when clicked.</summary>
        public ToolStripMenuItem Add(string text, Action onClick)
        {
            return Add(text, null, onClick);
        }

        /// <summary>
        /// Adds an entry with a symbol of <c>UIStyles.Symbols</c> as its picture, drawn in the color of the entry's text (so it follows the theme,
        /// the hover and the disabled look). <paramref name="onClick"/> may be null, for an entry that only holds a submenu.
        /// </summary>
        public ToolStripMenuItem Add(string text, string symbol, Action onClick)
        {
            ToolStripMenuItem item = string.IsNullOrEmpty(symbol) ? new ToolStripMenuItem(text) : new SymbolMenuItem(text, symbol);

            if (onClick != null)
                item.Click += (sender, e) => onClick();

            if (!string.IsNullOrEmpty(symbol))
            {
                ShowImageMargin = true;
                item.Image = ((SymbolMenuItem)item).GetPicture(ImageScalingSize, UIColors.TextPrimary);
            }

            Items.Add(item);

            return item;
        }

        // An entry whose picture is a symbol, painted in the color that is asked for.
        private sealed class SymbolMenuItem : ToolStripMenuItem
        {
            private readonly string _symbol;
            private Bitmap _picture;
            private Bitmap _painted;
            private Color _paintedColor;

            public SymbolMenuItem(string text, string symbol) : base(text)
            {
                _symbol = symbol;
            }

            public Bitmap GetPicture(Size size, Color color)
            {
                if (_picture == null)
                    _picture = SymbolPicture.Create(_symbol, size, color);

                return _picture;
            }

            public Bitmap GetPainted(Size size, Color color)
            {
                if (_painted == null || _painted.Size != size || _paintedColor != color)
                {
                    _painted?.Dispose();
                    _painted = SymbolPicture.Create(_symbol, size, color);
                    _paintedColor = color;
                }

                return _painted;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    _picture?.Dispose();
                    _painted?.Dispose();
                }

                base.Dispose(disposing);
            }
        }
    }
}
