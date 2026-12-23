using System;

namespace ErikwnkWFUI.Forms
{
    /// <summary>
    /// A button in a toast, "Undo" or "Open" say: a click on it runs the action and closes the toast; a click anywhere else
    /// only closes it. A toast with a button stays at least six seconds. There is no key for it (a toast never has the focus),
    /// so it should not be the only way to do what it does.
    /// </summary>
    public sealed class ToastButton
    {
        /// <summary>A button with this text that does this.</summary>
        public ToastButton(string text, Action onClick)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("A button needs a text.", nameof(text));

            Text = text;
            OnClick = onClick ?? throw new ArgumentNullException(nameof(onClick));
        }

        /// <summary>The text of the button.</summary>
        public string Text { get; }

        /// <summary>What a click on it does, on the thread of the window.</summary>
        public Action OnClick { get; }
    }
}
