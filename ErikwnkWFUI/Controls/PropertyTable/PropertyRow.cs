using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A row (or section header) of a <see cref="PropertyTable"/>, as <c>AddRow</c> and <c>AddSection</c> return it: it can be hidden or
    /// disabled later, for an option that depends on another one. After <see cref="PropertyTable.ClearRows"/> or
    /// <see cref="PropertyTable.RemoveRow"/> the row is gone and the handle does nothing any more.
    /// </summary>
    public sealed class PropertyRow
    {
        private readonly RowStyle _style;
        private readonly int _height96;
        private readonly Control[] _parts;
        private float _height;
        private System.Func<string> _textSource;

        // What the table does when the row gets a text source (it starts to listen for the language).
        internal System.Action SourceAssigned;
        private bool _visible = true;

        // The row style has the height in the pixels of the screen already; height96 is the same for 96 dpi, to scale it again when the screen changes.
        internal PropertyRow(RowStyle style, int height96, params Control[] parts)
        {
            _style = style;
            _height96 = height96;
            _height = style.Height;
            _parts = parts;
        }

        // The row in the layout of the table: its height, and what stands in it (the label, and the area of the editors).
        internal RowStyle Style
        {
            get { return _style; }
        }

        internal Control[] Parts
        {
            get { return _parts; }
        }

        internal void Rescale(System.Func<int, int> scale)
        {
            _height = scale(_height96);

            if (_visible)
                _style.Height = _height;
        }

        /// <summary>
        /// The text of the label of the row (of a section: its title), to change it later - after a switch of the language, say - without
        /// building the table anew.
        /// </summary>
        public string Text
        {
            get { return _parts.Length > 0 ? _parts[0].Text : ""; }
            set
            {
                if (_parts.Length > 0 && !IsGone)
                    _parts[0].Text = value ?? "";
            }
        }

        /// <summary>
        /// Where the text of the label comes from, when it is to follow the language: the text is asked now and again each time the language
        /// changes (the table listens for the rows that have one). <c>AddRow(() =&gt; ..., editor)</c> sets it; null ends it.
        /// </summary>
        public System.Func<string> TextSource
        {
            get { return _textSource; }
            set
            {
                _textSource = value;

                if (value != null)
                {
                    Text = value();
                    SourceAssigned?.Invoke();
                }
            }
        }

        internal void RefreshText()
        {
            if (_textSource != null && !IsGone)
                Text = _textSource() ?? "";
        }

        /// <summary>Whether the row is shown (the default). Hidden, it takes no room: the rows below move up.</summary>
        public bool Visible
        {
            get { return _visible; }
            set
            {
                if (value == _visible || IsGone)
                    return;

                _visible = value;
                _style.Height = value ? _height : 0f;

                foreach (Control part in _parts)
                    part.Visible = value;
            }
        }

        /// <summary>Whether the label and the editors of the row can be used (the default). The editors keep their own <c>Enabled</c>; they are only dimmed and locked as long as the row is not.</summary>
        public bool Enabled
        {
            get { return _parts.Length == 0 || _parts[0].Enabled; }
            set
            {
                if (IsGone)
                    return;

                foreach (Control part in _parts)
                    part.Enabled = value;
            }
        }

        private bool IsGone
        {
            get { return _parts.Length == 0 || _parts[0].IsDisposed; }
        }
    }
}
