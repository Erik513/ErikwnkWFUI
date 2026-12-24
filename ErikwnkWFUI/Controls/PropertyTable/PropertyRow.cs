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
        private float _descriptionHeight;
        private bool _inCollapsedSection;
        private bool _collapsed;
        private System.Func<string> _descriptionSource;
        private string _description = "";

        // What the table does when the description of the row, or whether its section is collapsed, has changed.
        internal System.Action<PropertyRow> DescriptionChanged;
        internal System.Action<PropertyRow> SectionChanged;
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
            Apply();
        }

        // A section header has one part only, the label over both columns.
        internal bool IsSection
        {
            get { return _parts.Length == 1; }
        }

        // The extra height the description under the editors needs.
        internal float DescriptionHeight
        {
            get { return _descriptionHeight; }
            set
            {
                _descriptionHeight = value;
                Apply();
            }
        }

        internal bool InCollapsedSection
        {
            set
            {
                _inCollapsedSection = value;
                Apply();
            }
        }

        // Shown means: not hidden by the program and not under a collapsed section.
        private void Apply()
        {
            bool shown = _visible && !_inCollapsedSection;
            _style.Height = shown ? _height + _descriptionHeight : 0f;

            foreach (Control part in _parts)
                part.Visible = shown;
        }

        /// <summary>
        /// Of a section: whether the rows under it (up to the next section) are folded away. The program can set it at any time; the user
        /// can too when the table has <see cref="PropertyTable.CollapsibleSections"/>. A row has no sections of its own and stays false.
        /// </summary>
        public bool Collapsed
        {
            get { return _collapsed; }
            set
            {
                if (value == _collapsed || IsGone || !IsSection)
                    return;

                _collapsed = value;
                SectionChanged?.Invoke(this);
                CollapsedChanged?.Invoke(this, System.EventArgs.Empty);
            }
        }

        /// <summary>Raised when <see cref="Collapsed"/> has changed, to remember it, say.</summary>
        public event System.EventHandler CollapsedChanged;

        /// <summary>
        /// A quiet line under the editors of the row that says what the setting does; empty (the default) is none. A long one wraps, and
        /// the row grows with it. A section has none.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set
            {
                value = value ?? "";

                if (value == _description || IsGone || IsSection)
                    return;

                _description = value;
                DescriptionChanged?.Invoke(this);
            }
        }

        /// <summary>Where the <see cref="Description"/> comes from, when it is to follow the language (as <see cref="TextSource"/>).</summary>
        public System.Func<string> DescriptionSource
        {
            get { return _descriptionSource; }
            set
            {
                _descriptionSource = value;

                if (value != null)
                {
                    Description = value();
                    SourceAssigned?.Invoke();
                }
            }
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

            if (_descriptionSource != null && !IsGone)
                Description = _descriptionSource();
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
                Apply();

                // (A section that is hidden does not fold its rows away: there would be nothing to open them with.)
                if (IsSection)
                    SectionChanged?.Invoke(this);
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
