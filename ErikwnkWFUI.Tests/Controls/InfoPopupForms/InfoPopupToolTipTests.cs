using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.InfoPopupForms;

/// <summary>UIStyles.InfoPopups.ReplaceToolTips and TakeOver: an info popup where a tooltip was about to show.</summary>
[Collection(AccentColorTestCollection.Name)]
public class InfoPopupToolTipTests : InfoPopupTestBase
{
    private static PopupEventArgs Ask(ToolTip toolTip, Control control)
    {
        var e = new PopupEventArgs(control, control, false, new Size(50, 20));
        toolTip.InvokePrivate("OnPopup", e);

        return e;
    }

    [Fact]
    public void WithTheSwitch_AToolTipOfTheLibrary_BecomesAnInfoPopup()
    {
        var host = CreateHost();
        using ToolTip toolTip = ErikwnkWFUI.UIStyles.ToolTips.CreateToolTip();
        toolTip.SetToolTip(host.Owner, "Saves");

        try
        {
            Assert.False(Ask(toolTip, host.Owner).Cancel);

            ErikwnkWFUI.UIStyles.InfoPopups.ReplaceToolTips = true;
            Assert.True(Ask(toolTip, host.Owner).Cancel);
            Assert.True(InfoToolTips.Popup.Visible);

            host.Owner.InvokePrivate("OnMouseLeave", EventArgs.Empty);
            Assert.False(InfoToolTips.Popup.Visible);
        }
        finally
        {
            ErikwnkWFUI.UIStyles.InfoPopups.ReplaceToolTips = false;
        }
    }

    [Fact]
    public void TakeOver_ReplacesOneToolTipOfTheProgram()
    {
        var host = CreateHost();
        using var own = new ToolTip();
        using var other = new ToolTip();
        own.SetToolTip(host.Owner, "Own");
        other.SetToolTip(host.Owner, "Other");

        ErikwnkWFUI.UIStyles.InfoPopups.TakeOver(own);

        Assert.True(Ask(own, host.Owner).Cancel);
        Assert.False(Ask(other, host.Owner).Cancel);
        host.Owner.InvokePrivate("OnMouseLeave", EventArgs.Empty);
    }
}
