using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Controls.ToastForms;
using ErikwnkWFUI.Tests.Infrastructure;
using ToggleSwitch = ErikwnkWFUI.Controls.ToggleSwitch;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>Cases that the reading of the code of the second pass turned up.</summary>
[Collection(AccentColorTestCollection.Name)]
public class SecondPassBugTests : ToastTestBase
{
    public sealed class Entry
    {
        public string Name { get; set; } = "";
    }

    [Fact]
    public void TheSymbolsOfAGrid_AreNotCopied()
    {
        Form host = Host();
        var grid = (ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(new BindingList<Entry> { new() { Name = "a" } });
        host.Controls.Add(grid);
        grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open", _ => { });
        Application.DoEvents();
        grid.SelectAll();
        int selected = grid.SelectedCells.Count;

        string copied = grid.GetClipboardContent().GetText();

        Assert.Equal("a", copied.Trim());
        Assert.Equal(selected, grid.SelectedCells.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AKnobThatIsBeingPulled_GoesBack_WhenTheSwitchIsTakenAway(bool hide)
    {
        Form host = Host();
        ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(false);
        host.Controls.Add(toggle);
        toggle.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 5, 10, 0));
        toggle.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 1, 15, 10, 0));
        Assert.True(toggle.GetPrivateField<bool>("_dragging"));

        if (hide)
            toggle.Visible = false;
        else
            toggle.Enabled = false;

        for (int i = 0; i < 100 && toggle.GetPrivateField<double>("_position") != 0; i++)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }

        Assert.False(toggle.GetPrivateField<bool>("_dragging"));
        Assert.Equal(0, toggle.GetPrivateField<double>("_position"));
        Assert.False(toggle.Checked);
    }

    [Fact]
    public void ALoadingToast_IsClosed_WhenItsWindowIsDisposed()
    {
        Form host = Host();
        LoadingToast toast = UIStyles.Toasts.ShowLoading(host, "x", delay: PopupDelay.Instant);

        host.Dispose();

        Assert.True(toast.IsClosed);
    }

    [Fact]
    public void ALoadingToast_GoesAndComesWithItsWindow()
    {
        Form host = Host();
        using LoadingToast toast = UIStyles.Toasts.ShowLoading(host, "x", delay: PopupDelay.Instant);

        host.Hide();
        Assert.False(toast.IsShown);

        host.Show();
        Application.DoEvents();
        Assert.True(toast.IsShown);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AToast_DoesNotStay_WhenItsWindowIsHiddenOrDisposed(bool dispose)
    {
        Form host = Host();
        UIStyles.Toasts.ShowStandard("x", host);
        Form toast = Current()!;
        Assert.True(toast.Visible);

        if (dispose)
            host.Dispose();
        else
            host.Hide();

        Application.DoEvents();
        Assert.True(toast.IsDisposed || !toast.Visible);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnInfoPopup_DoesNotStay_WhenItsWindowIsHiddenOrDisposed(bool dispose)
    {
        Form host = Host();
        var button = new System.Windows.Forms.Button();
        host.Controls.Add(button);
        using var popup = UIStyles.InfoPopups.CreateStandard();
        popup.SetContent("x");
        popup.ShowNextTo(button);
        Application.DoEvents();
        Assert.True(popup.Visible);

        if (dispose)
            host.Dispose();
        else
            host.Hide();

        Application.DoEvents();
        Assert.True(popup.IsDisposed || !popup.Visible);
    }

    [Fact]
    public void AToast_ComesBack_WithItsHiddenWindow()
    {
        Form host = Host();
        UIStyles.Toasts.ShowStandard("x", host);
        Form toast = Current()!;

        host.Hide();
        host.Show();
        Application.DoEvents();

        Assert.False(toast.IsDisposed);
        Assert.True(toast.Visible);
    }
}
