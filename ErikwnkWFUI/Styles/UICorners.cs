using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Native;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    /// <summary>How round the corners of controls and windows are.</summary>
    public enum UICorners
    {
        /// <summary>Square corners (the default).</summary>
        Square = 0,

        /// <summary>A small radius, 4 px at 96 dpi.</summary>
        Slight = 4,

        /// <summary>A larger radius, 8 px at 96 dpi.</summary>
        Round = 8
    }

    public static partial class UIStyles
    {
        private static UICorners _corners = UICorners.Square;

        /// <summary>
        /// The corners of everything that has no setting of its own (<see cref="CornerSettings.SetCorners"/>). Set it once at the start of the
        /// program, or change it at any time: what is shown follows, like a change of the theme (<c>UIColors.ThemeChanged</c> is raised).
        /// Windows are rounded by Windows 11; on Windows 10 they stay square.
        /// </summary>
        public static UICorners Corners
        {
            get { return _corners; }
            set
            {
                if (_corners == value)
                    return;

                _corners = value;
                UIColors.RaiseThemeChanged();
            }
        }
    }

    /// <summary>Corners of its own for a single control or window.</summary>
    public static class CornerSettings
    {
        private const int DwmWindowCornerPreference = 33;
        private const int DwmBorderColor = 34;
        private const int DwmByDefault = 0;
        private const int DwmDoNotRound = 1;
        private const int DwmRound = 2;
        private const int DwmRoundSmall = 3;

        private sealed class Setting
        {
            public UICorners? Own;
            public bool FollowsWindow;
        }

        private static readonly ConditionalWeakTable<Control, Setting> Settings = new ConditionalWeakTable<Control, Setting>();

        /// <summary>
        /// Gives this control (or window) corners of its own, whatever <see cref="UIStyles.Corners"/> says; null makes it follow that again.
        /// A control that does not draw rounded corners ignores it.
        /// </summary>
        public static void SetCorners(this Control control, UICorners? corners)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            Settings.GetOrCreateValue(control).Own = corners;

            Form form = control as Form;

            // (The popups of the library are windows that cut their corners themselves: Windows must not round them too.)
            if (form != null && !(form is Forms.PopupFormBase))
            {
                FollowWindow(form);
                ApplyToWindow(form);
            }

            control.Invalidate(true);
        }

        /// <summary>The corners this control has: its own, or else <see cref="UIStyles.Corners"/>.</summary>
        public static UICorners GetCorners(this Control control)
        {
            Setting setting;

            if (control != null && Settings.TryGetValue(control, out setting) && setting.Own.HasValue)
                return setting.Own.Value;

            return UIStyles.Corners;
        }

        // Keeps the corners of a window up to date: the setting, the edge color, and square while it covers the screen or the work area.
        internal static void FollowWindow(Form form)
        {
            Setting setting = Settings.GetOrCreateValue(form);

            if (setting.FollowsWindow)
                return;

            setting.FollowsWindow = true;
            form.HandleCreated += (sender, e) => ApplyToWindow(form);
            form.SizeChanged += (sender, e) => ApplyToWindow(form);
            form.BackColorChanged += (sender, e) => ApplyToWindow(form);
            ThemeWatcher.Attach(form, () => ApplyToWindow(form));

            if (form.IsHandleCreated)
                ApplyToWindow(form);
        }

        // What to tell the desktop window manager for this window.
        internal static int WindowPreference(Form form)
        {
            Setting setting;
            bool hasOwn = Settings.TryGetValue(form, out setting) && setting.Own.HasValue;
            UICorners corners = form.GetCorners();

            // (A window with the frame of Windows keeps what Windows gives it while nothing is asked for.)
            if (!hasOwn && corners == UICorners.Square && form.FormBorderStyle != FormBorderStyle.None)
                return DwmByDefault;

            if (corners == UICorners.Square || form.WindowState == FormWindowState.Maximized
                || (form.TopLevel && form.Bounds == Screen.FromControl(form).Bounds))
                return DwmDoNotRound;

            return corners == UICorners.Slight ? DwmRoundSmall : DwmRound;
        }

        private static void ApplyToWindow(Form form)
        {
            if (!form.IsHandleCreated || form.IsDisposed || !form.TopLevel)
                return;

            try
            {
                int preference = WindowPreference(form);
                bool known = NativeMethods.DwmSetWindowAttribute(form.Handle, DwmWindowCornerPreference, ref preference, sizeof(int)) == 0;

                // (By the setting, not by the preference: maximizing must not switch the shadow to and fro.)
                (form as Forms.AppForm)?.FollowShadow(known && form.GetCorners() != UICorners.Square);

                // The edge that Windows draws along the rounded corner: in the color of the edge of a window of the library.
                if (form.FormBorderStyle == FormBorderStyle.None && (preference == DwmRound || preference == DwmRoundSmall))
                {
                    Color edge = form.BackColor;
                    int color = edge.R | (edge.G << 8) | (edge.B << 16);
                    NativeMethods.DwmSetWindowAttribute(form.Handle, DwmBorderColor, ref color, sizeof(int));
                }
            }
            catch (DllNotFoundException)
            {
                // no desktop window manager
            }
            catch (EntryPointNotFoundException)
            {
                // before Windows 11 there is nothing to round
            }
        }
    }
}
