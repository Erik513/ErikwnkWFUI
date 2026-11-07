using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.TestPictures;
using TextBox = System.Windows.Forms.TextBox;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The text boxes with a button in the box: the one that is locked until the pencil is used, and the one for a password with an eye; and the tooltip with the whole text when it is cut.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TextBoxInnerButtonTests : IDisposable
{
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_MOUSEMOVE = 0x0200;

    private readonly TextBoxHost _host = new TextBoxHost();

    public void Dispose()
    {
        _host.Dispose();

        UIColors.ApplyTheme(UIThemes.Dark);
    }

    private static IntPtr At(int x, int y) => (IntPtr)((y << 16) | (x & 0xFFFF));

    private static Point Middle(Rectangle bounds) => new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);

    private static Rectangle InnerBounds(TextBox box) => (Rectangle)box.GetType().GetProperty("InnerBounds", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(box)!;

    // A real click on the button in the box: the messages that Windows sends.
    private static void ClickInner(TextBox box)
    {
        Point point = Middle(InnerBounds(box));
        SendMessage(box.Handle, WM_LBUTTONDOWN, IntPtr.Zero, At(point.X, point.Y));
        SendMessage(box.Handle, WM_LBUTTONUP, IntPtr.Zero, At(point.X, point.Y));
    }

    private static bool Key(TextBox box, Keys keys)
    {
        Message message = new Message();
        object[] args = { message, keys };

        return (bool)typeof(Control).GetMethod("ProcessCmdKey", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(box, args)!;
    }

    private static string ToolTipOf(TextBox box)
    {
        // What the tooltips say now (the button in the box, or the cut text).
        return ((ErikwnkWFUI.Controls.TextField)box).ToolTipTextNow;
    }

    // ---- the symbol has a window of its own (no flicker while a selection is dragged) ----

    [Fact]
    public void TheFrameAndTheSymbol_HaveAWindowOnTheBox_ThatTakesNoMouse_AndGoesWithBoth()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("name", "hint"));
        Control shield = box.Controls.Cast<Control>().Single();

        // As big as the client area, its region is the lines of the frame, the edge and the symbol: the box can never paint over them.
        Assert.Equal(box.ClientRectangle, shield.Bounds);
        Assert.NotNull(shield.Region);
        Assert.True(shield.Region!.IsVisible(InnerBounds(box).Location + new Size(2, 2)), "the symbol is in the region");
        Assert.False(shield.Region.IsVisible(new Point(box.ClientSize.Width / 3, box.ClientSize.Height / 2)), "the text is not");
        Assert.True(shield.IsHandleCreated);

        // The mouse goes through to the box (the hit test of the window says "transparent").
        Message hit = Message.Create(shield.Handle, 0x0084, IntPtr.Zero, IntPtr.Zero);
        object[] args = { hit };
        shield.GetType().GetMethod("WndProc", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(shield, args);
        Assert.Equal(-1, (int)((Message)args[0]).Result);

        // Wider box: the window follows.
        box.Width += 50;
        Assert.Equal(box.ClientRectangle, shield.Bounds);

        // No frame and no symbol, no window.
        box.BorderStyle = BorderStyle.None;
        box.GetType().GetProperty("InnerGlyph", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(box, null);
        Assert.Empty(box.Controls);
    }

    // ---- the box that is locked ----

    [Fact]
    public void ALockableBox_StartsLocked_WithAPencil_AndCanStartUnlocked()
    {
        LockableTextBox locked = _host.Show(UIStyles.TextBoxes.CreateLockable("name", "hint"));
        LockableTextBox open = _host.Show(UIStyles.TextBoxes.CreateLockable("name", locked: false));

        Assert.True(locked.IsLocked);
        Assert.True(locked.ReadOnly);
        Assert.Equal("name", locked.Text);
        Assert.Equal("✎", locked.GetPrivateField<string>("_innerGlyph"));

        Assert.False(open.IsLocked);
        Assert.False(open.ReadOnly);
        Assert.Equal("✔", open.GetPrivateField<string>("_innerGlyph"));
    }

    [Fact]
    public void CanUnlockFalse_TakesThePencilAway_AndTheKeysAndBeginEditDoNothing()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("name"));

        Assert.True(box.CanUnlock);

        box.CanUnlock = false;

        Assert.Null(box.GetPrivateField<string>("_innerGlyph"));
        Assert.True(box.Enabled);
        Assert.False(Key(box, Keys.F2));
        Assert.False(Key(box, Keys.Enter));
        box.BeginEdit();
        Assert.True(box.IsLocked);

        // The code can still unlock it, and an editing in progress ends with the check mark, then no pencil.
        box.IsLocked = false;
        Assert.Equal("✔", box.GetPrivateField<string>("_innerGlyph"));
        box.AcceptEdit();
        Assert.Null(box.GetPrivateField<string>("_innerGlyph"));

        box.CanUnlock = true;
        Assert.Equal("✎", box.GetPrivateField<string>("_innerGlyph"));
        box.BeginEdit();
        Assert.False(box.IsLocked);
    }

    [Fact]
    public void TheButtonInTheBox_IsPainted_AtTheRightEnd_AndTheTextKeepsAwayFromIt()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        LockableTextBox plain = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        typeof(TextField).GetProperty("InnerGlyph", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(plain, null);
        Rectangle bounds = InnerBounds(box);

        Assert.True(bounds.Right <= box.ClientSize.Width);
        Assert.True(bounds.Width > 10, "no room for the button");
        Assert.Equal(box.ClientSize.Width, bounds.Right);

        // Something is painted there that is not the background; without the button nothing is.
        using Bitmap with = Draw(box);
        using Bitmap without = Draw(plain);
        bool ink = false;

        for (int x = bounds.Left + 2; x < bounds.Right - 2 && !ink; x++)
        {
            for (int y = bounds.Top + 3; y < bounds.Bottom - 3; y++)
            {
                if (with.GetPixel(x, y).ToArgb() != box.BackColor.ToArgb())
                {
                    ink = true;
                    break;
                }
            }
        }

        Assert.True(ink, "the pencil is not painted");
        Assert.False(SamePixels(with, without));
    }

    [Fact]
    public void ThePencil_UnlocksTheBox_GivesItTheFocusAndSelectsItsText_AndTheCheckMarkAcceptsIt()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("old name"));
            int unlocked = 0;
            int accepted = 0;
            box.LockedChanged += (s, e) => unlocked++;
            box.EditAccepted += (s, e) => accepted++;

            ClickInner(box);

            Assert.False(box.IsLocked);
            Assert.False(box.ReadOnly);
            Assert.Equal("old name", box.SelectedText);
            Assert.Equal("✔", box.GetPrivateField<string>("_innerGlyph"));
            Assert.Equal(1, unlocked);
            Assert.Equal(0, accepted);

            box.Text = "new name";
            ClickInner(box);

            Assert.True(box.IsLocked);
            Assert.True(box.ReadOnly);
            Assert.Equal("new name", box.Text);
            Assert.Equal(1, accepted);
            Assert.Equal(2, unlocked);
            Assert.Equal("✎", box.GetPrivateField<string>("_innerGlyph"));
        });
    }

    [Fact]
    public void AHandlerOfEditAccepting_CanRefuseTheText_TheBoxStaysOpen_AndAcceptsOnceTheTextIsRight()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("old name"));
            int accepted = 0;
            box.EditAccepted += (s, e) => accepted++;
            box.EditAccepting += (s, e) =>
            {
                if (box.Text.Length == 0)
                {
                    box.ErrorText = "A name is needed.";
                    e.Cancel = true;
                }
            };

            box.BeginEdit();
            box.Text = "";

            Assert.False(box.AcceptEdit());
            Assert.False(box.IsLocked);
            Assert.Equal(0, accepted);
            Assert.Equal("A name is needed.", box.ErrorText);

            // The user types: the message goes, and the text is accepted.
            box.Text = "new name";
            Assert.Null(box.ErrorText);
            Assert.True(box.AcceptEdit());
            Assert.True(box.IsLocked);
            Assert.Equal(1, accepted);
            Assert.Equal("new name", box.Text);

            // A box that is locked already has nothing to accept.
            Assert.True(box.AcceptEdit());
            Assert.Equal(1, accepted);
        });
    }

    [Fact]
    public void TheMultilineLockableBox_HasLinesAndABar_AndTheButtonStaysAtTheTopRight()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = UIStyles.TextBoxes.CreateLockableMultiline("one" + Environment.NewLine + "two", "Description", lines: 5);
            box = _host.Show(box);

            Assert.True(box.Multiline);
            Assert.True(box.WordWrap);
            Assert.True(box.AcceptsReturn);
            Assert.Equal(ScrollBars.Vertical, box.ScrollBars);
            Assert.True(box.IsLocked);
            Assert.True(box.Height >= 5 * box.Font.Height);

            // The pencil is a square of its own at the top right, not as high as the box.
            Rectangle button = InnerBounds(box);
            Assert.Equal(0, button.Top);
            Assert.True(button.Height < box.ClientSize.Height / 2, "the button is one line high, not the whole box");
            Assert.True(button.Right >= box.ClientSize.Width - 1);

            // Unlocked, the check mark is there, Enter is a new line and Ctrl+Enter accepts.
            box.BeginEdit();
            Assert.Equal(button, InnerBounds(box));
            Assert.False(Key(box, Keys.Enter), "Enter is left to the box: a new line");
            Assert.True(Key(box, Keys.Enter | Keys.Control));
            Assert.True(box.IsLocked);
        });
    }

    [Fact]
    public void AfterTheTextIsAccepted_OrTheEditingGivenUp_TheBoxDoesNotKeepTheFocus()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("old"));
            LockableTextBox multi = _host.Show(UIStyles.TextBoxes.CreateLockableMultiline("old", lines: 3));

            foreach (LockableTextBox each in new[] { box, multi })
            {
                // Accepted (the check mark, Enter or Ctrl+Enter all end in AcceptEdit): locked, and the focus is gone.
                each.BeginEdit();
                Assert.True(each.Focused, "the pencil gives the focus");
                each.Text = "new";
                Assert.True(each.AcceptEdit());
                Assert.True(each.IsLocked);
                Assert.False(each.Focused, "the focus is not kept");
                Assert.Null(each.FindForm()!.ActiveControl);

                // Given up with Escape: the same.
                each.BeginEdit();
                Assert.True(each.Focused);
                each.CancelEdit();
                Assert.True(each.IsLocked);
                Assert.False(each.Focused);
            }

            // A refusal keeps the box open and focused (the user has to correct the text).
            box.EditAccepting += (s, e) => e.Cancel = true;
            box.BeginEdit();
            Assert.False(box.AcceptEdit());
            Assert.True(box.Focused);
        });
    }

    [Fact]
    public void AHandlerOfEditAccepted_CanGiveTheFocusToAnotherControl()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("old"));
            TextBox other = _host.Show(UIStyles.TextBoxes.CreateStandard("x"));
            box.EditAccepted += (s, e) => other.Focus();

            box.BeginEdit();
            box.AcceptEdit();

            Assert.False(box.Focused);
            Assert.True(other.Focused);
        });
    }

    [Fact]
    public void AClickOnTheTextOfALockedBox_DoesNotUnlockIt()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));

        SendMessage(box.Handle, WM_LBUTTONDOWN, IntPtr.Zero, At(10, 8));
        SendMessage(box.Handle, WM_LBUTTONUP, IntPtr.Zero, At(10, 8));

        Assert.True(box.IsLocked);
    }

    [Fact]
    public void APressOnTheButton_LetGoElsewhere_DoesNothing()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        Point point = Middle(InnerBounds(box));

        SendMessage(box.Handle, WM_LBUTTONDOWN, IntPtr.Zero, At(point.X, point.Y));
        SendMessage(box.Handle, WM_LBUTTONUP, IntPtr.Zero, At(5, 8));

        Assert.True(box.IsLocked);
        Assert.False(box.GetPrivateField<bool>("_innerPressed"));
    }

    [Fact]
    public void TheEscapeKey_GivesTheOldTextBack_AndLocksTheBox_EnterAcceptsIt()
    {
        StaThread.Run(() =>
        {
            LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("old"));
            int cancelled = 0;
            int accepted = 0;
            box.EditCancelled += (s, e) => cancelled++;
            box.EditAccepted += (s, e) => accepted++;

            box.BeginEdit();
            box.Text = "typed";
            Assert.True(Key(box, Keys.Escape));

            Assert.True(box.IsLocked);
            Assert.Equal("old", box.Text);
            Assert.Equal(1, cancelled);

            box.BeginEdit();
            box.Text = "typed";
            Assert.True(Key(box, Keys.Enter));

            Assert.True(box.IsLocked);
            Assert.Equal("typed", box.Text);
            Assert.Equal(1, accepted);
        });
    }

    [Fact]
    public void TheKeysF2AndEnter_StartTheEditingOfALockedBox()
    {
        StaThread.Run(() =>
        {
            LockableTextBox first = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
            LockableTextBox second = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));

            Assert.True(Key(first, Keys.F2));
            Assert.False(first.IsLocked);

            Assert.True(Key(second, Keys.Enter));
            Assert.False(second.IsLocked);
        });
    }

    [Fact]
    public void OtherKeys_AreNotTaken_AndEnterInAMultilineBoxIsANewLine_CtrlEnterAccepts()
    {
        StaThread.Run(() =>
        {
            LockableTextBox locked = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
            Assert.False(Key(locked, Keys.A));
            Assert.False(Key(locked, Keys.Escape));
            Assert.True(locked.IsLocked);

            LockableTextBox multi = UIStyles.TextBoxes.CreateLockable("abc", locked: false);
            multi.Multiline = true;
            _host.Show(multi);

            Assert.False(Key(multi, Keys.Enter));
            Assert.False(multi.IsLocked);
            Assert.True(Key(multi, Keys.Enter | Keys.Control));
            Assert.True(multi.IsLocked);
        });
    }

    [Fact]
    public void SettingIsLockedFromCode_LocksOrUnlocks_RaisesOnlyLockedChanged_AndKeepsTheText()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        int changed = 0;
        int accepted = 0;
        int cancelled = 0;
        box.LockedChanged += (s, e) => changed++;
        box.EditAccepted += (s, e) => accepted++;
        box.EditCancelled += (s, e) => cancelled++;

        box.IsLocked = false;
        box.Text = "other";
        box.IsLocked = true;
        box.IsLocked = true;

        Assert.Equal(2, changed);
        Assert.Equal(0, accepted);
        Assert.Equal(0, cancelled);
        Assert.Equal("other", box.Text);
        Assert.False(box.Focused);
    }

    [Fact]
    public void ADisabledLockableBox_CannotBeUnlocked()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        box.Enabled = false;

        ClickInner(box);
        box.BeginEdit();
        Key(box, Keys.F2);

        Assert.True(box.IsLocked);
    }

    [Fact]
    public void ALockedBox_LooksSetApart_AndLocksBackToTheOrdinaryLookWhenUnlocked()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockable("abc"));
        Color locked = box.BackColor;

        box.IsLocked = false;

        Assert.NotEqual(locked, box.BackColor);
        Assert.Equal(UIColors.BackgroundLight, box.BackColor);
    }

    // ---- the box for a password ----

    [Fact]
    public void APasswordBox_HidesWhatIsTyped_AndTheEyeShowsItAndHidesItAgain()
    {
        TextBox box = _host.Show(UIStyles.TextBoxes.CreatePassword("secret"));

        Assert.True(PasswordProbe.Hides(box));
        Assert.Equal("secret", box.Text);
        Assert.Equal("\U0001F441", box.GetPrivateField<string>("_innerGlyph"));
        Assert.False(box.GetPrivateField<bool>("_innerActive"));

        ClickInner(box);
        Assert.False(PasswordProbe.Hides(box));
        Assert.True(box.GetPrivateField<bool>("_innerActive"));
        Assert.Equal("secret", box.Text);

        ClickInner(box);
        Assert.True(PasswordProbe.Hides(box));
        Assert.False(box.GetPrivateField<bool>("_innerActive"));
    }

    [Fact]
    public void TheKeysAltF8_ShowAndHideThePassword_OtherKeysDoNot_AndADisabledBoxIgnoresThem()
    {
        TextBox box = _host.Show(UIStyles.TextBoxes.CreatePassword("abc"));

        Assert.True(Key(box, Keys.Alt | Keys.F8));
        Assert.False(PasswordProbe.Hides(box));
        Assert.True(box.GetPrivateField<bool>("_innerActive"));

        Assert.False(Key(box, Keys.F8));
        Assert.False(Key(box, Keys.Alt | Keys.F7));
        Assert.False(PasswordProbe.Hides(box));

        Assert.True(Key(box, Keys.Alt | Keys.F8));
        Assert.True(PasswordProbe.Hides(box));

        box.Enabled = false;
        Key(box, Keys.Alt | Keys.F8);
        Assert.True(PasswordProbe.Hides(box));
    }

    [Fact]
    public void APasswordBox_ShowsItsTextInATooltipOnlyWhileThePasswordIsShown()
    {
        TextBox box = _host.Show(UIStyles.TextBoxes.CreatePassword(), 70);
        string password = "a very long password that does not fit into the box";

        box.Text = password;
        Assert.Equal(string.Empty, ToolTipOf(box));

        ClickInner(box);
        Assert.Equal(password, ToolTipOf(box));

        ClickInner(box);
        Assert.Equal(string.Empty, ToolTipOf(box));
    }

    // ---- the tooltip with the whole text ----

    [Fact]
    public void ATextThatIsCut_IsTheTooltipOfTheBox_AndATextThatFitsIsNot()
    {
        TextBox box = _host.Show(UIStyles.TextBoxes.CreateStandard(), 80);

        box.Text = "short";
        Assert.Equal(string.Empty, ToolTipOf(box));

        box.Text = "a text that is much wider than this little box";
        Assert.Equal("a text that is much wider than this little box", ToolTipOf(box));

        box.Text = "ok";
        Assert.Equal(string.Empty, ToolTipOf(box));
    }

    [Fact]
    public void TheTooltipOfACutText_FollowsTheWidthOfTheBox_AndCanBeSwitchedOff()
    {
        TextField box = _host.Show((TextField)UIStyles.TextBoxes.CreateStandard(), 80);
        box.Text = "a text that is wider than eighty pixels";
        Assert.NotEqual(string.Empty, ToolTipOf(box));

        box.Width = 400;
        Assert.Equal(string.Empty, ToolTipOf(box));

        box.Width = 80;
        Assert.NotEqual(string.Empty, ToolTipOf(box));

        box.ToolTipWhenCut = false;
        Assert.Equal(string.Empty, ToolTipOf(box));
        Assert.True(UIStyles.TextBoxes.CreateStandard() is TextField { ToolTipWhenCut: true });
    }

    [Fact]
    public void AMultilineBox_HasNoTooltipForItsText()
    {
        TextBox box = UIStyles.TextBoxes.CreateStandard();
        box.Multiline = true;
        _host.Show(box, 60);

        box.Text = "a long text in a narrow box that wraps";

        Assert.Equal(string.Empty, ToolTipOf(box));
    }
}
