using System;
using System.ComponentModel;
using System.Drawing;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // A message for a wrong entry: a red frame, and the message as the tooltip (before the tooltip of a cut text), and as the description for a screen reader.
    public partial class TextField
    {
        private string _errorText = "";
        private bool _clearErrorOnTyping = true;

        /// <summary>
        /// The message for a wrong entry, null or empty (the default) when there is none: the frame turns red (of a box with a frame), the message
        /// is the tooltip while the mouse is over the box - instead of the whole text of a text that is cut - and a screen reader reads it as the
        /// description of the box. It goes when the program sets it to null, and when the text changes (<see cref="ClearErrorOnTyping"/>).
        /// </summary>
        [DefaultValue(null)]
        public string ErrorText
        {
            get { return _errorText.Length == 0 ? null : _errorText; }
            set
            {
                string text = value ?? "";

                if (text == _errorText)
                    return;

                _errorText = text;
                AccessibleDescription = text.Length == 0 ? null : text;
                _redrawFrame();
                Invalidate();
                UpdateToolTip(_innerHot);
            }
        }

        /// <summary>Whether <see cref="ErrorText"/> goes when the text of the box changes (true by default: the user is correcting it).</summary>
        [DefaultValue(true)]
        public bool ClearErrorOnTyping
        {
            get { return _clearErrorOnTyping; }
            set { _clearErrorOnTyping = value; }
        }

        private bool HasError
        {
            get { return _errorText.Length > 0; }
        }

        // The red of the frame: the red of the library, moved to where it is seen against the field.
        private Color GetErrorFrameColor()
        {
            return UIColors.EnsureContrast(UIColors.Red, BackColor, 3.0);
        }
    }
}
