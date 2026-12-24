using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.InfoPopupForms;

/// <summary>An attached popup comes when the keyboard brings the focus to the control, and goes with it.</summary>
[Collection(AccentColorTestCollection.Name)]
public class InfoPopupFocusTests : InfoPopupTestBase
{
    private InfoPopupForm Attached(out Button owner, bool byKeyboard)
    {
        InfoPopupForm.FocusByKeyboard = () => byKeyboard;
        var host = CreateHost();
        owner = host.Owner;
        InfoPopupForm popup = CreatePopup();
        popup.Delay = PopupDelay.Instant;
        popup.AttachTo(owner, "Help");

        return popup;
    }

    [Fact]
    public void KeyboardFocus_ShowsThePopup_LosingItHidesIt()
    {
        var before = InfoPopupForm.FocusByKeyboard;

        try
        {
            InfoPopupForm popup = Attached(out Button owner, byKeyboard: true);

            owner.InvokePrivate("OnGotFocus", EventArgs.Empty);
            Assert.True(popup.Visible);

            owner.InvokePrivate("OnLostFocus", EventArgs.Empty);
            Assert.False(popup.Visible);
        }
        finally
        {
            InfoPopupForm.FocusByKeyboard = before;
        }
    }

    [Fact]
    public void FocusByAClickOrTheProgram_ShowsNothing()
    {
        var before = InfoPopupForm.FocusByKeyboard;

        try
        {
            InfoPopupForm popup = Attached(out Button owner, byKeyboard: false);

            owner.InvokePrivate("OnGotFocus", EventArgs.Empty);

            Assert.False(popup.Visible);
        }
        finally
        {
            InfoPopupForm.FocusByKeyboard = before;
        }
    }
}
