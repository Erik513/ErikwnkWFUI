using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>A small message that closes itself, shown in a window (below the middle by default). It belongs to that window (moves with it, never takes the focus) and is shown only while the window is in front; a toast that cannot be shown waits for it. See <see cref="ToastForm"/>.</summary>
        public static class Toasts
        {
            /// <summary>
            /// A toast with a turning ring while something is loaded; it stays until the returned <see cref="LoadingToast"/> is closed:
            /// <c>using (var loading = UIStyles.Toasts.ShowLoading(this, "Loading...")) { await LoadAsync(); loading.Done("Loaded"); }</c>.
            /// Without <paramref name="text"/> it is only the ring, with a text a low line, with a <paramref name="title"/> as large as a toast.
            /// It has a place of its own (bottom right), appears only when the work takes longer than the <paramref name="delay"/> and waits for
            /// its window to be in front. The ring stands still while the thread of the window itself is busy.
            /// </summary>
            /// <param name="owner">The window it belongs to.</param>
            /// <param name="text">What is being done; none for the ring alone.</param>
            /// <param name="title">A title above the text.</param>
            /// <param name="colors">A color set for it; the neutral gray when left out.</param>
            /// <param name="position">Where in the window.</param>
            /// <param name="delay">How long the work has to take before it is shown.</param>
            /// <param name="size">The edge of the square of the ring alone, in pixels at 96 dpi; 56 when left out, at least 24. With a text or a title it has no effect.</param>
            public static LoadingToast ShowLoading(
                Form owner,
                string text = null,
                string title = null,
                UIColorSet colors = null,
                ToastPosition position = ToastPosition.BottomRight,
                PopupDelay delay = PopupDelay.Short,
                int size = 0)
            {
                if (owner == null)
                    throw new System.ArgumentNullException(nameof(owner));

                if (size < 0 || (size > 0 && size < 24))
                    throw new System.ArgumentOutOfRangeException(nameof(size));

                return new LoadingToast(owner, text, title, colors, position, delay, size);
            }

            /// <summary>Creates the settings of a toast as properties, to show toasts with them again and again (<see cref="Toaster.Show(string, Form, ToastButton)"/>); in the neutral gray unless <paramref name="colors"/> says otherwise.</summary>
            /// <param name="colors">A color set for the background instead of the neutral gray: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>.</param>
            /// <param name="transparency">How see-through the toasts are; medium by default.</param>
            /// <param name="duration">How long they stay (1.5, 2.5 or 4 seconds); medium by default.</param>
            /// <param name="delay">How long to wait before one is shown; not at all by default.</param>
            /// <param name="icon">The symbol for the kind of message: none (the default), a check mark, an info, a warning or an error.</param>
            /// <param name="symbol">Any other symbol instead of <paramref name="icon"/>, one of <c>UIStyles.Symbols</c> (<c>UIStyles.Symbols.Copy</c>, say); null (the default) uses <paramref name="icon"/>.</param>
            /// <param name="position">Where the toast is shown in the window: below the middle (centered, in the lower part; the default), the middle, above the middle, or at the top or bottom, centered or in a corner; the corners and edges keep a fixed distance from the window's edge.</param>
            public static Toaster CreateStandard(
                UIColorSet colors = null,
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter)
            {
                return UIToastFactory.CreateStandard(colors, transparency, duration, delay, icon, symbol, position);
            }

            /// <summary>Like <see cref="CreateStandard"/> but in the current accent color - mirrors <see cref="Buttons.CreatePrimary"/>.</summary>
            public static Toaster CreatePrimary(
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter)
            {
                return UIToastFactory.CreatePrimary(transparency, duration, delay, icon, symbol, position);
            }

            /// <summary>Shows a toast in the neutral gray.</summary>
            /// <param name="message">The text of the toast.</param>
            /// <param name="owner">The window the toast belongs to and is shown over.</param>
            /// <param name="colors">
            /// A color set for the background (the text is white or black) instead of the neutral gray:
            /// one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a
            /// <see cref="System.Drawing.Color"/>.
            /// </param>
            /// <param name="transparency">How see-through the toast is; medium by default.</param>
            /// <param name="duration">How long it stays (1.5, 2.5 or 4 seconds); medium by default.</param>
            /// <param name="delay">How long to wait before it is shown; not at all by default.</param>
            /// <param name="icon">The symbol for the kind of message: none (the default), a check mark, an info, a warning or an error.</param>
            /// <param name="symbol">Any other symbol instead of <paramref name="icon"/>, one of <c>UIStyles.Symbols</c> (<c>UIStyles.Symbols.Copy</c>, say); null (the default) uses <paramref name="icon"/>.</param>
            /// <param name="position">Where the toast is shown in the window: below the middle (centered, in the lower part; the default), the middle, above the middle, or at the top or bottom, centered or in a corner; the corners and edges keep a fixed distance from the window's edge.</param>
            /// <param name="button">A button in the toast (<c>new ToastButton("Undo", ...)</c>); none by default.</param>
            public static void ShowStandard(
                string message,
                Form owner,
                UIColorSet colors = null,
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter,
                ToastButton button = null)
            {
                UIToastFactory.ShowStandard(message, owner, colors, transparency, duration, delay, icon, symbol, position, button);
            }

            /// <summary>Shows a toast in the neutral gray with a title above the message and, if wanted, own colors for each (see <see cref="InfoPopupSection"/>).</summary>
            /// <param name="content">The title (<see cref="InfoPopupSection.Header"/>) and the message (<see cref="InfoPopupSection.Text"/>).</param>
            /// <param name="owner">The window the toast belongs to and is shown over.</param>
            /// <param name="colors">A color set for the background instead of the neutral gray.</param>
            /// <param name="transparency">How see-through the toast is; medium by default.</param>
            /// <param name="duration">How long it stays (1.5, 2.5 or 4 seconds); medium by default.</param>
            /// <param name="delay">How long to wait before it is shown; not at all by default.</param>
            /// <param name="icon">The symbol for the kind of message: none (the default), a check mark, an info, a warning or an error.</param>
            /// <param name="symbol">Any other symbol instead of <paramref name="icon"/>, one of <c>UIStyles.Symbols</c> (<c>UIStyles.Symbols.Copy</c>, say); null (the default) uses <paramref name="icon"/>.</param>
            /// <param name="position">Where the toast is shown in the window: below the middle (centered, in the lower part; the default), the middle, above the middle, or at the top or bottom, centered or in a corner; the corners and edges keep a fixed distance from the window's edge.</param>
            /// <param name="button">A button in the toast (<c>new ToastButton("Undo", ...)</c>); none by default.</param>
            public static void ShowStandard(
                InfoPopupSection content,
                Form owner,
                UIColorSet colors = null,
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter,
                ToastButton button = null)
            {
                UIToastFactory.ShowStandard(content, owner, colors, transparency, duration, delay, icon, symbol, position, button);
            }

            /// <summary>Like <see cref="ShowStandard(string, Form, UIColorSet, PopupTransparency, PopupDuration, PopupDelay, ToastIcon, string, ToastPosition, ToastButton)"/> but in the current accent color instead of the neutral gray - mirrors <see cref="Buttons.CreatePrimary"/>.</summary>
            public static void ShowPrimary(
                string message,
                Form owner,
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter,
                ToastButton button = null)
            {
                UIToastFactory.ShowPrimary(message, owner, transparency, duration, delay, icon, symbol, position, button);
            }

            /// <summary>Like <see cref="ShowPrimary(string, Form, PopupTransparency, PopupDuration, PopupDelay, ToastIcon, string, ToastPosition, ToastButton)"/>, with a title and, if wanted, own colors for the title and the message.</summary>
            public static void ShowPrimary(
                InfoPopupSection content,
                Form owner,
                PopupTransparency transparency = PopupTransparency.Medium,
                PopupDuration duration = PopupDuration.Medium,
                PopupDelay delay = PopupDelay.Instant,
                ToastIcon icon = ToastIcon.None,
                string symbol = null,
                ToastPosition position = ToastPosition.BelowCenter,
                ToastButton button = null)
            {
                UIToastFactory.ShowPrimary(content, owner, transparency, duration, delay, icon, symbol, position, button);
            }
        }
    }
}
