using System;
using System.ComponentModel;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// The box of a search: a magnifier and an x at its right end, and <see cref="SearchRequested"/> once the user stops typing for a
    /// moment - not for every letter. Enter and the magnifier search at once, Escape empties the box. Made by
    /// <c>UIStyles.TextBoxes.CreateSearch</c>.
    /// </summary>
    public class SearchTextBox : TextField
    {
        private const string MagnifierGlyph = "\U0001F50D";
        private const int DefaultDelay = 300;

        private readonly Timer _pause = new Timer { Interval = DefaultDelay };
        private string _searched = "";

        /// <summary>Use <c>UIStyles.TextBoxes.CreateSearch</c>.</summary>
        public SearchTextBox()
        {
            InnerGlyph = MagnifierGlyph;
            InnerToolTip = UIStrings.Get("TextField.Search");
            ShowClearButton = true;
            _pause.Tick += (sender, e) => Search(false);
            UIStrings.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>
        /// Time to search: the user paused after typing (and the text is another than the last time), emptied the box, pressed Enter
        /// or clicked the magnifier. The text to search for is <see cref="Control.Text"/>.
        /// </summary>
        public event EventHandler SearchRequested;

        /// <summary>How long the user has to stop typing before the search starts, in milliseconds (300).</summary>
        [Category("Behavior")]
        [DefaultValue(DefaultDelay)]
        public int SearchDelay
        {
            get { return _pause.Interval; }
            set { _pause.Interval = Math.Max(1, value); }
        }

        /// <summary>Searches now for what is in the box.</summary>
        public void SearchNow()
        {
            Search(true);
        }

        private void Search(bool always)
        {
            _pause.Stop();

            if (!always && Text == _searched)
                return;

            _searched = Text;
            SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <inheritdoc/>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            _pause.Stop();

            // An emptied box shows everything again: no need to wait for that.
            if (TextLength == 0)
                Search(false);
            else
                _pause.Start();
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled)
                return;

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchNow();
            }
            else if (e.KeyCode == Keys.Escape && TextLength > 0)
            {
                e.SuppressKeyPress = true;
                Clear();
            }
        }

        // Enter and Escape are the box's while it has something to do with them, not the window's OK and Cancel buttons.
        /// <inheritdoc/>
        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Enter || (keyData == Keys.Escape && TextLength > 0))
                return true;

            return base.IsInputKey(keyData);
        }

        /// <inheritdoc/>
        protected override void OnInnerClick()
        {
            base.OnInnerClick();
            SearchNow();
            Focus();
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            InnerToolTip = UIStrings.Get("TextField.Search");
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UIStrings.LanguageChanged -= OnLanguageChanged;
                _pause.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
