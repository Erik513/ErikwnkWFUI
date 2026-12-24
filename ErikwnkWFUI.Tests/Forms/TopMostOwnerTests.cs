using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>A window over an owner that is always on top is always on top too, also one whose handle was there before the owner was set.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TopMostOwnerTests : IDisposable
{
    private readonly List<Form> _forms = new List<Form>();
    private readonly Func<Form, bool> _originalActiveCheck = PopupSupport.OwnerIsActive;

    public TopMostOwnerTests()
    {
        PopupSupport.OwnerIsActive = _ => true;
    }

    public void Dispose()
    {
        PopupSupport.OwnerIsActive = _originalActiveCheck;

        foreach (Form form in _forms)
            form.Dispose();
    }

    private Form Owner(bool topMost)
    {
        Form owner = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false, ClientSize = new Size(300, 200), TopMost = topMost };
        _forms.Add(owner);
        owner.Show();

        return owner;
    }

    [Fact]
    public void ADialogWithAHandleBeforeItsOwner_IsAlwaysOnTopOverAnOwnerThatIs()
    {
        Form owner = Owner(true);
        AppForm dialog = new AppForm { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
        _forms.Add(dialog);
        _ = dialog.Handle;

        dialog.Show(owner);

        Assert.True(dialog.TopMost);
    }

    [Fact]
    public void OverAnOwnerThatIsNot_TheDialogIsNot()
    {
        Form owner = Owner(false);
        AppForm dialog = new AppForm { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
        _forms.Add(dialog);
        _ = dialog.Handle;

        dialog.Show(owner);

        Assert.False(dialog.TopMost);
    }

    [Fact]
    public void ThePopupOverAnOwnerThatIsAlwaysOnTop_IsAlwaysOnTop()
    {
        Form owner = Owner(true);
        InfoPopupForm popup = ErikwnkWFUI.UIStyles.InfoPopups.CreateStandard(delay: PopupDelay.Instant);
        _forms.Add(popup);
        popup.SetContent("Text");

        popup.ShowNextTo(owner);

        Assert.True(popup.Visible);
        Assert.True(popup.TopMost);
    }
}
