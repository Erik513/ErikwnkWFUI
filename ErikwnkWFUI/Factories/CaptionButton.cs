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

        // Red until the second click (AppForm.CloseConfirmation).
        internal bool Armed;

        internal static readonly System.Drawing.Color ArmedColor = System.Drawing.Color.FromArgb(196, 43, 28);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!Armed)
                return;

            e.Graphics.Clear(ArmedColor);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, System.Drawing.Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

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
