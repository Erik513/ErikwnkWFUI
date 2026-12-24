using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.NativeCalls;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The lockable box for a password: hidden text, the eye left of the pencil, also while the box is locked.</summary>
[Collection(FocusTestCollection.Name)]
public class TextBoxLockablePasswordTests : IDisposable
{
    private readonly List<Form> _forms = new List<Form>();

    public void Dispose()
    {
        foreach (Form form in _forms)
            form.Dispose();
    }

    private LockableTextBox Show()
    {
        LockableTextBox box = UIStyles.TextBoxes.CreateLockable("secret", "Password", password: true);
        Form form = OffscreenForm.Create(new Size(320, 60), UIColors.BackgroundMedium);
        box.SetBounds(10, 10, 280, box.Height);
        form.Controls.Add(box);
        _forms.Add(form);
        form.Show();
        Application.DoEvents();

        return box;
    }

    // A click at so many pixels from the right edge, the way the mouse sends it.
    private static void Click(TextBox box, int fromRight)
    {
        IntPtr position = (IntPtr)((box.ClientSize.Height / 2 << 16) | (box.ClientSize.Width - fromRight));
        PostMessage(box.Handle, 0x0201, (IntPtr)1, position);
        PostMessage(box.Handle, 0x0202, IntPtr.Zero, position);

        for (int i = 0; i < 6; i++)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
    }

    [Fact]
    public void TheEye_ShowsAndHidesThePassword_WhileTheBoxStaysLocked()
    {
        LockableTextBox box = Show();

        Assert.NotEqual('\0', box.PasswordChar);

        Click(box, 30);
        Assert.True(box.IsPasswordShown);
        Assert.Equal('\0', box.PasswordChar);
        Assert.True(box.IsLocked);

        Click(box, 30);
        Assert.False(box.IsPasswordShown);
        Assert.True(box.IsLocked);
    }

    [Fact]
    public void ThePencil_Unlocks_AndLockingAgainHidesThePassword()
    {
        LockableTextBox box = Show();

        Click(box, 10);
        Assert.False(box.IsLocked);

        box.IsPasswordShown = true;
        Click(box, 10);

        Assert.True(box.IsLocked);
        Assert.False(box.IsPasswordShown);
    }

    [Fact]
    public void WithoutAPencil_TheEyeIsStillAtItsPlace_AndAPlainBoxHasNone()
    {
        LockableTextBox box = Show();
        box.CanUnlock = false;

        Click(box, 10);
        Assert.True(box.IsPasswordShown);
        Assert.True(box.IsLocked);

        box.IsPassword = false;
        Assert.Equal('\0', box.PasswordChar);
        Assert.False(box.IsPasswordShown);
    }
}
