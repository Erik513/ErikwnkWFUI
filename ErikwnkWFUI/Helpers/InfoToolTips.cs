using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;

namespace ErikwnkWFUI.Helpers
{
    // Shows an info popup where a tooltip of Windows was about to show (UIStyles.InfoPopups.ReplaceToolTips and TakeOver).
    internal static class InfoToolTips
    {
        internal static bool Everywhere;

        private static readonly ConditionalWeakTable<ToolTip, object> TakenOver = new ConditionalWeakTable<ToolTip, object>();
        private static readonly ConditionalWeakTable<Control, object> Watched = new ConditionalWeakTable<Control, object>();

        [ThreadStatic] private static InfoPopupForm _popup;
        [ThreadStatic] private static Control _shownFor;

        internal static InfoPopupForm Popup
        {
            get { return _popup; }
        }

        // For the tooltips of the library: replaced while the switch is on.
        internal static void Watch(ToolTip toolTip)
        {
            toolTip.Popup += (sender, e) =>
            {
                if (Everywhere || TakenOver.TryGetValue(toolTip, out _))
                    Replace(toolTip, e);
            };
        }

        // For one tooltip of the program: replaced from now on.
        internal static void TakeOver(ToolTip toolTip)
        {
            if (TakenOver.TryGetValue(toolTip, out _))
                return;

            TakenOver.Add(toolTip, null);
            toolTip.Popup += (sender, e) =>
            {
                // (A tooltip of the library is watched already.)
                if (!e.Cancel)
                    Replace(toolTip, e);
            };
        }

        private static void Replace(ToolTip toolTip, PopupEventArgs e)
        {
            Control control = e.AssociatedControl;

            if (control == null || control.IsDisposed)
                return;

            string text = toolTip.GetToolTip(control);

            // (A text given to Show alone is not known here: that one stays a tooltip.)
            if (string.IsNullOrEmpty(text))
                return;

            e.Cancel = true;

            // Windows asks again while the mouse moves on the control: the popup stays where it came.
            if (_shownFor == control)
                return;

            if (_popup == null || _popup.IsDisposed)
                _popup = UIStyles.InfoPopups.CreateStandard();

            Watch(control);
            _shownFor = control;
            _popup.SetContent(string.IsNullOrEmpty(toolTip.ToolTipTitle) ? null : toolTip.ToolTipTitle, text);
            _popup.ShowAtMouse(control, Control.MousePosition);
        }

        private static void Watch(Control control)
        {
            if (Watched.TryGetValue(control, out _))
                return;

            Watched.Add(control, null);
            control.MouseLeave += (sender, e) => Hide(control);
            control.MouseDown += (sender, e) => Hide(control, again: false);
            control.KeyDown += (sender, e) => Hide(control, again: false);
            control.Disposed += (sender, e) => Hide(control);
        }

        // again: the next time the mouse comes, the popup shows again (not after a click on the control, as with a tooltip).
        private static void Hide(Control control, bool again = true)
        {
            if (_shownFor != control)
                return;

            _popup?.Hide();

            if (again)
                _shownFor = null;
        }
    }
}
