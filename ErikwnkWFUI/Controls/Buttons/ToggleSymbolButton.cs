using System;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A symbol button with two states - show / hide, mute, pin: a click changes <see cref="Checked"/>, and each state has its symbol, its
    /// tooltip and its look. Made by <c>UIStyles.Buttons.CreateToggleSymbolStandard</c> (the symbol in color or muted) or
    /// <c>CreateToggleSymbolPrimary</c> (the whole button in the accent while checked).
    /// </summary>
    public sealed class ToggleSymbolButton : SymbolButton
    {
        private bool _checked;
        private bool _isReady;
        private string _symbolOn = "";
        private string _symbolOff = "";
        private Func<string> _tooltipOn;
        private Func<string> _tooltipOff;
        private Func<UIColorSet> _colors;
        private Func<UIColorSet> _colorsOff;

        /// <summary>The state changed, by a click or by <see cref="Checked"/>.</summary>
        public event EventHandler CheckedChanged;

        /// <summary>Whether the button is on. Setting it raises <see cref="CheckedChanged"/>; <see cref="SetCheckedSilently"/> does not.</summary>
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (SetState(value))
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Sets the state without raising <see cref="CheckedChanged"/>.</summary>
        public void SetCheckedSilently(bool isChecked)
        {
            SetState(isChecked);
        }

        internal void Setup(string symbolOn, string symbolOff, Func<string> tooltipOn, Func<string> tooltipOff, Func<UIColorSet> colors, bool isChecked,
            Func<UIColorSet> colorsOff = null)
        {
            _colorsOff = colorsOff;
            _symbolOn = symbolOn;
            _symbolOff = symbolOff;
            _tooltipOn = tooltipOn;
            _tooltipOff = tooltipOff;
            _colors = colors;
            _checked = isChecked;
            _isReady = true;

            UIStyles.Localize(this, button => ((ToggleSymbolButton)button).ShowState());
        }

        /// <inheritdoc />
        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        private bool SetState(bool value)
        {
            if (_checked == value)
                return false;

            _checked = value;
            ShowState();

            return true;
        }

        private void ShowState()
        {
            if (!_isReady)
                return;

            UIButtonFactory.SetSymbol(this, _checked ? _symbolOn : _symbolOff, true, _checked ? _colors : _colorsOff);

            Func<string> tooltip = _checked ? _tooltipOn : _tooltipOff;

            if (tooltip != null)
                UIButtonFactory.UpdateTooltip(this, tooltip() ?? "");
        }
    }
}
