using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Forms
{
    // The button of a toast: at the right, in the middle of its height, the text keeps clear of it.
    public partial class ToastForm
    {
        private const int ButtonHeight96 = 28;
        private const int ButtonPadding96 = 12;
        private const int ButtonMaxWidth96 = 130;
        private const int ButtonRight96 = 12;
        private const int ShortestWithButtonMilliseconds = 6000;

        private ToastButton _button;
        private Label _buttonLabel;
        private bool _buttonHot;

        internal ToastButton Button
        {
            get { return _button; }
            set
            {
                _button = value;

                if (IsDisposed || (value == null && _buttonLabel == null))
                    return;

                if (_buttonLabel == null)
                    CreateButtonLabel();

                _buttonLabel.Text = value?.Text ?? "";
                _buttonLabel.Visible = value != null;
                ApplyColors();
                ApplyTextPadding();
                FitToMessage();
            }
        }

        private void CreateButtonLabel()
        {
            _buttonLabel = new Label
            {
                Font = UIFonts.Normal,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            _buttonLabel.Click += OnButtonClick;
            _buttonLabel.MouseEnter += (sender, e) => SetButtonHot(true);
            _buttonLabel.MouseLeave += (sender, e) => SetButtonHot(false);
            _contentPanel.Controls.Add(_buttonLabel);
            _buttonLabel.BringToFront();
        }

        private void SetButtonHot(bool hot)
        {
            _buttonHot = hot;
            ApplyColors();

            // (The picture of the window is made again.)
            Invalidate();
        }

        private void ApplyButtonColors(Color text)
        {
            if (_buttonLabel == null)
                return;

            _buttonLabel.ForeColor = text;
            _buttonLabel.BackColor = UIColors.BlendToward(BackColor, text, _buttonHot ? 0.30 : 0.16);
        }

        // The width the button takes, its distance to the text included; 0 without one.
        private int ButtonRoom
        {
            get { return _button == null ? 0 : ButtonWidth + Dpi.Scale(ButtonRight96, _dpi); }
        }

        private int ButtonWidth
        {
            get
            {
                int text = TextRenderer.MeasureText(_button.Text, _buttonLabel.Font, Size.Empty, TextFormatFlags.NoPrefix).Width;

                return Math.Min(Dpi.Scale(ButtonMaxWidth96, _dpi), text + 2 * Dpi.Scale(ButtonPadding96, _dpi));
            }
        }

        private void PlaceButton(int width, int height)
        {
            if (_button == null)
                return;

            int cross = _duration == PopupDuration.UntilClicked ? Dpi.Scale(CloseSpace96, _dpi) : 0;
            var size = new Size(ButtonWidth, Dpi.Scale(ButtonHeight96, _dpi));

            _buttonLabel.Bounds = new Rectangle(
                width - size.Width - Dpi.Scale(ButtonRight96, _dpi) - cross, (height - size.Height) / 2, size.Width, size.Height);
        }

        // The toast closes first, so that the action may show another one ("Restored").
        private void OnButtonClick(object sender, EventArgs e)
        {
            if (IsDisposed || _button == null)
                return;

            ToastButton button = _button;
            Form owner = _ownerForm;
            _closeTimer.Stop();
            Close();

            try
            {
                button.OnClick();
            }
            finally
            {
                if (_currentToast == null)
                    ShowNextPending(owner);
            }
        }
    }
}
