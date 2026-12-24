using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// The radio buttons of one choice, made from their texts and laid out one under the other or side by side, with the
    /// <see cref="RadioGroup"/> that knows the choice; made by <c>UIStyles.RadioButtons.CreateGroupStandard</c> and
    /// <c>CreateGroupPrimary</c>. It is as big as its buttons need.
    /// </summary>
    public class RadioPanel : System.Windows.Forms.FlowLayoutPanel
    {
        private const int GapAfter96 = 12;
        private const int GapBetween96 = 2;

        private readonly RadioGroup _group;

        internal RadioPanel(IEnumerable<System.Windows.Forms.RadioButton> buttons, Orientation orientation)
        {
            FlowDirection = orientation == Orientation.Horizontal ? FlowDirection.LeftToRight : FlowDirection.TopDown;
            WrapContents = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Margin = new Padding(0);
            BackColor = Color.Transparent;

            System.Windows.Forms.RadioButton[] all = buttons.ToArray();

            foreach (System.Windows.Forms.RadioButton button in all)
            {
                button.AutoSize = true;
                button.Margin = orientation == Orientation.Horizontal
                    ? new Padding(0, 0, Dpi.Scale(this, GapAfter96), 0)
                    : new Padding(0, 0, 0, Dpi.Scale(this, GapBetween96));
                Controls.Add(button);
            }

            _group = new RadioGroup(all);
            _group.SelectionChanged += (sender, e) => OnSelectionChanged(EventArgs.Empty);
        }

        /// <summary>Raised when another button is chosen, or the choice is cleared.</summary>
        public event EventHandler SelectionChanged;

        /// <summary>The group behind the buttons.</summary>
        public RadioGroup Group
        {
            get { return _group; }
        }

        /// <summary>The buttons, in the order of their texts.</summary>
        public IReadOnlyList<System.Windows.Forms.RadioButton> Buttons
        {
            get { return _group.Buttons; }
        }

        /// <summary>The index of the chosen button, -1 for none.</summary>
        public int SelectedIndex
        {
            get { return _group.SelectedIndex; }
            set { _group.SelectedIndex = value; }
        }

        /// <summary>Raises <see cref="SelectionChanged"/>.</summary>
        protected virtual void OnSelectionChanged(EventArgs e)
        {
            SelectionChanged?.Invoke(this, e);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _group.Dispose();

            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// A <see cref="RadioPanel"/> with a button for every value of an enum: the program reads and sets the value itself
    /// (<see cref="SelectedValue"/>) instead of an index, which stays right when the order changes.
    /// </summary>
    /// <typeparam name="T">The enum.</typeparam>
    public sealed class EnumRadioPanel<T> : RadioPanel where T : struct, Enum
    {
        private readonly T[] _values;
        private readonly Func<T, string> _text;

        internal EnumRadioPanel(T[] values, Func<T, string> text, IEnumerable<System.Windows.Forms.RadioButton> buttons, Orientation orientation)
            : base(buttons, orientation)
        {
            _values = values;
            _text = text;

            // The texts that the program gives follow the language.
            if (_text != null)
                UIStrings.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>The chosen value; null for none. A value that has no button clears the choice.</summary>
        public T? SelectedValue
        {
            get { return SelectedIndex < 0 ? (T?)null : _values[SelectedIndex]; }
            set { SelectedIndex = value == null ? -1 : Array.IndexOf(_values, value.Value); }
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
                BeginInvoke(new Action(RefreshTexts));
            else
                RefreshTexts();
        }

        private void RefreshTexts()
        {
            for (int i = 0; i < _values.Length && i < Buttons.Count; i++)
                Buttons[i].Text = _text(_values[i]);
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
