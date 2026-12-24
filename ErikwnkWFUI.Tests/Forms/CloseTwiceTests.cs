using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>AppForm.CloseConfirmation = ClickTwice: the first close leaves the button red, the second one closes.</summary>
public class CloseTwiceTests
{
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr w, IntPtr l);

    private static AppForm Shown()
    {
        AppForm form = UIStyles.Forms.CreateStandard("Twice");
        form.CloseConfirmation = CloseConfirmation.ClickTwice;
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-4000, -4000);
        form.Show();
        Application.DoEvents();

        return form;
    }

    [Fact]
    public void TheFirstClose_OnlyArms_TheSecondCloses()
    {
        using AppForm form = Shown();

        form.CloseByUser();
        Assert.True(form.Visible);
        Assert.True(form.IsCloseArmed);

        form.CloseByUser();
        Assert.False(form.Visible);
    }

    [Fact]
    public void AltF4AndTheSystemMenu_AskTwiceToo()
    {
        using AppForm form = Shown();

        SendMessage(form.Handle, 0x0112, (IntPtr)0xF060, IntPtr.Zero);
        Assert.True(form.IsCloseArmed);

        SendMessage(form.Handle, 0x0112, (IntPtr)0xF060, IntPtr.Zero);
        Assert.False(form.Visible);
    }

    [Fact]
    public void TakenBack_TheNextCloseArmsAgain()
    {
        using AppForm form = Shown();

        form.CloseByUser();
        form.DisarmClose();
        form.CloseByUser();

        Assert.True(form.Visible);
        Assert.True(form.IsCloseArmed);
    }

    [Fact]
    public void TheNote_SaysTheBusyReason_AndNoBoxAsksAfterTheSecondClick()
    {
        using AppForm form = Shown();
        form.BusyReason = () => "Uploading.";

        form.CloseByUser();
        Assert.StartsWith("Uploading.", form.CloseHintText);

        form.CloseByUser();
        Assert.False(form.Visible);
    }

    [Fact]
    public void CloseOfTheProgram_ClosesAtOnce()
    {
        using AppForm form = Shown();

        form.Close();

        Assert.False(form.Visible);
    }
}
