using System.Windows.Forms;

namespace ErikwnkWFUI.Factories
{
    // A button of the title bar: it takes no focus, neither from a click nor from the Tab key, as the buttons of a native title bar.
    internal sealed class CaptionButton : Button
    {
        public CaptionButton()
        {
            SetStyle(ControlStyles.Selectable, false);
        }

        // For a button the window answers for itself (the maximize button, see TitleBarControl.SystemMaximizeButton).
        internal bool LetsTheMouseThrough;

        protected override void WndProc(ref Message m)
        {
            const int WmNcHitTest = 0x0084;

            if (m.Msg == WmNcHitTest && LetsTheMouseThrough)
            {
                m.Result = (System.IntPtr)(-1);

                return;
            }

            base.WndProc(ref m);
        }
    }
}
