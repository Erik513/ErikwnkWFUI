using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Tests.Controls.InfoPopupFormTests;

/// <summary>A popup is held back while its window is not in front, unless ShowAlways says it is wanted (as a tooltip with ShowAlways).</summary>
[Collection(AccentColorTestCollection.Name)]
public class InfoPopupShowAlwaysTests : IDisposable
{
    private readonly Func<Form, bool> _originalActiveCheck = PopupSupport.OwnerIsActive;

    public InfoPopupShowAlwaysTests()
    {
        PopupSupport.OwnerIsActive = _ => false;
    }

    public void Dispose()
    {
        PopupSupport.OwnerIsActive = _originalActiveCheck;
    }

    [Fact]
    public void WithoutShowAlways_NothingIsShownWhileTheWindowIsNotInFront_WithShowAlways_ItIsShownWithoutAnOwner()
    {
        using Form owner = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(100, 100), Size = new Size(400, 300), ShowInTaskbar = false };
        Button button = new Button { Location = new Point(20, 20), Size = new Size(120, 30) };
        owner.Controls.Add(button);
        owner.Show();
        Application.DoEvents();

        using InfoPopupForm popup = UIStyles.InfoPopups.CreatePrimary();
        popup.SetContent("Hello popup");

        Assert.False(popup.ShowAlways);
        popup.ShowNextTo(button);
        Assert.False(popup.Visible);

        popup.ShowAlways = true;
        popup.ShowNextTo(button);
        Application.DoEvents();

        Assert.True(popup.Visible);
        Assert.Null(popup.Owner);
        Assert.True(popup.TopMost);

        // Shown again (moved) it stays, and it goes when it is hidden.
        popup.ShowNextTo(button);
        Assert.True(popup.Visible);
        popup.Hide();
        Assert.False(popup.Visible);

        // A minimized window shows nothing, ShowAlways or not.
        owner.WindowState = FormWindowState.Minimized;
        Application.DoEvents();
        popup.ShowNextTo(button);
        Assert.False(popup.Visible);
    }
}
