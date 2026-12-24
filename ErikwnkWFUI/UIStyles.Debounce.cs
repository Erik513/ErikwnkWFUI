using System;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>An action that runs once, <paramref name="milliseconds"/> after the last <see cref="Debouncer.Schedule"/>.</summary>
        /// <param name="action">What is run.</param>
        /// <param name="milliseconds">How long it must be quiet first.</param>
        public static Debouncer Debounce(Action action, int milliseconds = 400)
        {
            return new Debouncer(action, milliseconds);
        }
    }
}
