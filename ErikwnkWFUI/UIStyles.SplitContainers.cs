using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// Two areas with a divider the user can drag, for a list beside its details and the like. The parts are <c>Panel1</c> and
        /// <c>Panel2</c> as in the standard <see cref="System.Windows.Forms.SplitContainer"/>; set <c>FixedPanel</c> for a part that keeps its
        /// size while the window grows.
        /// </summary>
        public static class SplitContainers
        {
            /// <summary>A divided view that fills its parent, with a neutral divider.</summary>
            /// <param name="orientation">Vertical (the default): the parts side by side; Horizontal: one above the other.</param>
            /// <param name="rememberKey">A name under which the place of the divider is kept over restarts; null keeps nothing.</param>
            /// <param name="colors">A color set for the divider under the mouse.</param>
            public static Controls.SplitContainer CreateStandard(Orientation orientation = Orientation.Vertical, string rememberKey = null, UIColorSet colors = null)
            {
                Controls.SplitContainer view = Create(orientation, rememberKey);
                view.FollowColors(Factories.ColorSetSource.Of(colors));

                return view;
            }

            /// <summary>Like <see cref="CreateStandard"/> with the divider in the current accent under the mouse.</summary>
            public static Controls.SplitContainer CreatePrimary(Orientation orientation = Orientation.Vertical, string rememberKey = null)
            {
                Controls.SplitContainer view = Create(orientation, rememberKey);
                view.FollowColors(() => Styles.UIColors.PrimarySet);

                return view;
            }

            private static Controls.SplitContainer Create(Orientation orientation, string rememberKey)
            {
                var view = new Controls.SplitContainer
                {
                    Orientation = orientation,
                    Dock = DockStyle.Fill,
                    RememberKey = rememberKey
                };

                ThemeWatcher.FollowBackColor(view, () => Styles.UIColors.BackgroundMedium);

                return view;
            }
        }
    }
}
