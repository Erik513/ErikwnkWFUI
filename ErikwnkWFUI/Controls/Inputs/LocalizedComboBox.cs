using System;
using System.Collections.Generic;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A themed combo box of values with texts in the language of the program: the choices are given with <see cref="Add"/> as a value and a
    /// function for its text, which is asked again when the language changes. <see cref="Value"/> is read and set without caring about positions,
    /// and <see cref="ValueChanged"/> is raised only for a choice of the user - setting the value by code, filling the list and a change of the
    /// language are silent. Made by <c>UIStyles.ComboBoxes.CreateLocalizedStandard</c>.
    /// </summary>
    /// <typeparam name="T">The type of the values, for example an enum.</typeparam>
    public sealed class LocalizedComboBox<T> : ComboBox
    {
        private sealed class Entry
        {
            public T Value;
            public Func<string> Text;

            public override string ToString()
            {
                return Text() ?? "";
            }
        }

        // What the last ValueChanged (or a setting by code) left, so that picking the chosen row again is no change.
        private int _knownIndex = -1;

        /// <summary>The user has chosen another value. Not raised by <see cref="Value"/> set by code.</summary>
        public event EventHandler ValueChanged;

        internal LocalizedComboBox()
        {
            UIStyles.Localize(this, box => ((LocalizedComboBox<T>)box).RefreshTexts());
        }

        /// <summary>
        /// The chosen value (the default of <typeparamref name="T"/> while none is chosen). Setting it chooses the row with that value without
        /// raising <see cref="ValueChanged"/>; a value that is not in the list leaves none chosen.
        /// </summary>
        public T Value
        {
            get
            {
                Entry entry = SelectedIndex >= 0 ? Items[SelectedIndex] as Entry : null;

                return entry == null ? default(T) : entry.Value;
            }
            set
            {
                SelectedIndex = IndexOfValue(value);
                _knownIndex = SelectedIndex;
            }
        }

        /// <inheritdoc />
        // (The standard one keeps the string it was told last, where the box has no window yet: a change of the language did not reach it.)
        public override string Text
        {
            get { return SelectedIndex >= 0 && Items[SelectedIndex] is Entry entry ? entry.ToString() : base.Text; }
            set { base.Text = value; }
        }

        /// <summary>Adds a choice: the value and its text. The first choice added is selected. Returns the box, to add the next one in the same line.</summary>
        public LocalizedComboBox<T> Add(T value, Func<string> text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            Items.Add(new Entry { Value = value, Text = text });

            if (SelectedIndex < 0 && Items.Count == 1)
            {
                SelectedIndex = 0;
                _knownIndex = 0;
            }

            return this;
        }

        /// <inheritdoc />
        protected override void OnSelectionChangeCommitted(EventArgs e)
        {
            base.OnSelectionChangeCommitted(e);

            if (SelectedIndex == _knownIndex)
                return;

            _knownIndex = SelectedIndex;
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        private int IndexOfValue(T value)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (Items[i] is Entry entry && EqualityComparer<T>.Default.Equals(entry.Value, value))
                    return i;
            }

            return -1;
        }

        // The native list keeps the strings it was given: each row is handed over once more.
        private void RefreshTexts()
        {
            if (Items.Count == 0)
                return;

            int chosen = SelectedIndex;
            BeginUpdate();

            try
            {
                for (int i = 0; i < Items.Count; i++)
                    Items[i] = Items[i];

                SelectedIndex = chosen;
            }
            finally
            {
                EndUpdate();
            }

            Invalidate();
        }
    }
}
