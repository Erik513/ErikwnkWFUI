using System;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        /// <summary>
        /// Puts an own button into the title bar of the window (<see cref="Controls.TitleBarControl.AddButton(string, string, EventHandler, bool)"/>):
        /// before the minimize button, or with <paramref name="atLeft"/> next to the logo. A window with the native frame
        /// (<see cref="FormOptions.Borderless"/> off) has no such bar, so the button is not seen there.
        /// </summary>
        /// <param name="symbol">The symbol it shows, one of <see cref="UIStyles.Symbols"/>.</param>
        /// <param name="tooltip">The tooltip, also its name for a screen reader; null for none.</param>
        /// <param name="click">What a click does; null when the handler is wired up later.</param>
        /// <param name="atLeft">Whether it stands next to the logo.</param>
        /// <returns>The button; its text, <c>Enabled</c> and <c>Visible</c> can be changed.</returns>
        public Button AddTitleBarButton(string symbol, string tooltip, EventHandler click, bool atLeft = false)
        {
            return TitleBar.AddButton(symbol, tooltip, click, atLeft);
        }

        /// <summary>The same with a tooltip that follows the language.</summary>
        /// <param name="symbol">The symbol it shows.</param>
        /// <param name="tooltip">Gives the tooltip in the current language.</param>
        /// <param name="click">What a click does; null when the handler is wired up later.</param>
        /// <param name="atLeft">Whether it stands next to the logo.</param>
        public Button AddTitleBarButton(string symbol, Func<string> tooltip, EventHandler click, bool atLeft = false)
        {
            return TitleBar.AddButton(symbol, tooltip, click, atLeft);
        }
    }
}
