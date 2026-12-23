using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // What the title bar can have besides the title: the number of the items behind it and small buttons at its right end.
    public partial class TitledListBox
    {
        private const int HeaderButtonSize = 24;
        private const int HeaderButtonGap = 2;

        private readonly List<System.Windows.Forms.Button> _headerButtons = new List<System.Windows.Forms.Button>();
        private System.Windows.Forms.Panel _buttonPanel;
        private string _title = "";
        private bool _showItemCount;

        /// <summary>The number of the items behind the title, "Files (12)", kept up to date. Off by default; it needs a <see cref="Title"/>.</summary>
        [DefaultValue(false)]
        [Category("Appearance")]
        public bool ShowItemCount
        {
            get { return _showItemCount; }
            set
            {
                _showItemCount = value;
                ApplyTitle();
            }
        }

        /// <summary>
        /// Puts a small button with a symbol (<c>UIStyles.Symbols</c> or one of your own) at the right end of the title bar; further ones follow to
        /// the right. The button is returned, to disable or hide it. The title bar is shown as soon as it has a button, also without a title.
        /// </summary>
        public System.Windows.Forms.Button AddHeaderButton(string symbol, string tooltip, Action onClick)
        {
            if (onClick == null)
                throw new ArgumentNullException(nameof(onClick));

            return AddHeaderButton(UIStyles.Buttons.CreateSymbol(symbol, tooltip, flat: true), onClick);
        }

        /// <summary>Like <see cref="AddHeaderButton(string, string, Action)"/> with a tooltip that follows the language.</summary>
        public System.Windows.Forms.Button AddHeaderButton(string symbol, Func<string> tooltip, Action onClick)
        {
            if (tooltip == null)
                throw new ArgumentNullException(nameof(tooltip));

            if (onClick == null)
                throw new ArgumentNullException(nameof(onClick));

            return AddHeaderButton(UIStyles.Buttons.CreateSymbol(symbol, tooltip, flat: true), onClick);
        }

        private System.Windows.Forms.Button AddHeaderButton(System.Windows.Forms.Button button, Action onClick)
        {
            if (_buttonPanel == null)
            {
                _buttonPanel = new System.Windows.Forms.Panel { Dock = DockStyle.Right, BackColor = Color.Transparent, Margin = new Padding(0) };
                _buttonPanel.SizeChanged += (sender, e) => PlaceHeaderButtons();

                // (Added after the title: it takes its room first, the title fills the rest.)
                _headerPanel.Controls.Add(_buttonPanel);
            }

            button.Margin = new Padding(0);
            button.Click += (sender, e) => onClick();
            _headerButtons.Add(button);
            _buttonPanel.Controls.Add(button);
            PlaceHeaderButtons();
            ApplyHeaderVisibility();

            return button;
        }

        // Side by side in the middle of the height of the title bar.
        private void PlaceHeaderButtons()
        {
            if (_buttonPanel == null)
                return;

            int size = Math.Min(Px(HeaderButtonSize), Math.Max(0, _headerPanel.Height - 2));
            int gap = Px(HeaderButtonGap);
            int x = 0;

            foreach (System.Windows.Forms.Button button in _headerButtons)
            {
                button.Bounds = new Rectangle(x, (_headerPanel.Height - size) / 2, size, size);
                x += size + gap;
            }

            _buttonPanel.Width = x + Px(HeaderSidePadding) / 2;
        }

        private void ApplyHeaderVisibility()
        {
            _headerPanel.Visible = !string.IsNullOrWhiteSpace(_title) || _headerButtons.Count > 0;
        }

        private void ApplyTitle()
        {
            string text = _showItemCount && !string.IsNullOrWhiteSpace(_title) ? _title + " (" + _listBox.ItemCount + ")" : _title;

            if (_titleLabel.Text != text)
                _titleLabel.Text = text;

            ApplyHeaderVisibility();
        }
    }
}
