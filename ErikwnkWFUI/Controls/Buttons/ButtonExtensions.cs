using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI
{
    /// <summary>What a button can do besides being clicked: show that it is busy, and open a menu.</summary>
    public static class ButtonExtensions
    {
        /// <summary>
        /// Runs <paramref name="work"/> while the button shows a turning spinner and cannot be clicked. The spinner stands left of the text where there
        /// is room for both, else alone in the middle; the button keeps its size. Afterwards the button is enabled again (or stays disabled if it was
        /// before), also when the work fails - the exception reaches the caller. A call while the button is busy does nothing.
        /// Call it from the thread of the window: <c>save.Click += async (s, e) =&gt; await save.RunBusy(SaveAsync);</c>
        /// </summary>
        public static Task RunBusy(this Button button, Func<Task> work)
        {
            if (button == null)
                throw new ArgumentNullException(nameof(button));

            if (work == null)
                throw new ArgumentNullException(nameof(work));

            return ButtonDecorations.RunBusy(button, work);
        }

        /// <summary>Whether <see cref="RunBusy"/> is running on this button.</summary>
        public static bool IsBusy(this Button button)
        {
            if (button == null)
                throw new ArgumentNullException(nameof(button));

            return ButtonDecorations.IsBusy(button);
        }

        /// <summary>
        /// Makes the button open <paramref name="menu"/> below itself: on a click, and with F4 or Alt+Down. A small arrow shows it; a second click
        /// closes the menu again. Null takes the menu away. The menu stays yours (it is not disposed with the button).
        /// </summary>
        public static void AttachMenu(this Button button, System.Windows.Forms.ContextMenuStrip menu)
        {
            if (button == null)
                throw new ArgumentNullException(nameof(button));

            ButtonDecorations.AttachMenu(button, menu);
        }
    }
}
