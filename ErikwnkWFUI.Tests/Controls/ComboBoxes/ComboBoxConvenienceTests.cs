using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;
using Combo = ErikwnkWFUI.Controls.ComboBox;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

/// <summary>The wheel guard, the list as wide as its widest entry and the tooltip for a cut text.</summary>
public class ComboBoxConvenienceTests
{
    private static Combo Box(params string[] items)
    {
        Combo box = new Combo { DropDownStyle = ComboBoxStyle.DropDownList, Width = 100 };
        box.Items.AddRange(items);

        return box;
    }

    [Fact]
    public void TheDefaults_AreTheOnesOfAnyComboBox()
    {
        using Combo box = Box("a");

        Assert.True(box.WheelChangesSelection);
        Assert.False(box.AutoDropDownWidth);
        Assert.False(box.ShowClippedTooltip);
    }

    [Fact]
    public void AutoDropDownWidth_MakesTheListAsWideAsTheWidestEntry_NeverNarrowerThanTheBox()
    {
        using Combo box = Box("short", "an entry that is much longer than the box itself, by far");

        int fitting = box.GetFittingDropDownWidth();

        Assert.True(fitting > box.Width);
        Assert.True(fitting <= Screen.PrimaryScreen!.WorkingArea.Width);

        using Combo narrow = Box("a", "b");
        Assert.Equal(narrow.Width, narrow.GetFittingDropDownWidth());
    }

    [Fact]
    public void ALongList_GetsRoomForItsScrollBar()
    {
        string[] many = Enumerable.Range(0, 30).Select(i => "entry number " + i).ToArray();
        using Combo scrolling = Box(many);
        using Combo whole = Box(many);
        scrolling.MaxDropDownItems = 8;
        whole.MaxDropDownItems = 30;
        scrolling.Width = whole.Width = 40;

        Assert.Equal(whole.GetFittingDropDownWidth() + SystemInformation.VerticalScrollBarWidth, scrolling.GetFittingDropDownWidth());
    }

    [Fact]
    public void ACutText_IsFoundOutFromTheTextAndTheWidth()
    {
        using Combo box = Box("tiny", "a text that cannot possibly fit into one hundred pixels");

        box.SelectedIndex = 0;
        Assert.False(box.IsTextClipped());

        box.SelectedIndex = 1;
        Assert.True(box.IsTextClipped());

        box.Width = 800;
        Assert.False(box.IsTextClipped());

        box.SelectedIndex = -1;
        Assert.False(box.IsTextClipped());
    }

    [Fact]
    public void TheWheel_GoesToTheParentWhenTheBoxDoesNotWantIt()
    {
        using Form form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000) };
        Combo box = Box("one", "two", "three");
        box.SelectedIndex = 0;
        form.Controls.Add(box);
        _ = form.Handle;
        _ = box.Handle;

        box.WheelChangesSelection = false;
        Wheel(box, -120);

        Assert.Equal(0, box.SelectedIndex);

        box.WheelChangesSelection = true;
        Wheel(box, -120);

        Assert.Equal(1, box.SelectedIndex);
    }

    [Fact]
    public void TheToolTipForACutText_IsDisposedWithTheBox()
    {
        Combo box = Box("a text that cannot possibly fit into one hundred pixels");
        box.ShowClippedTooltip = true;
        box.SelectedIndex = 0;
        using Form form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000) };
        form.Controls.Add(box);
        _ = form.Handle;
        _ = box.Handle;
        box.InvokePrivate("OnMouseHover", EventArgs.Empty);
        ToolTip tip = box.GetPrivateField<ToolTip>("_clippedToolTip")!;
        bool disposed = false;
        tip.Disposed += (sender, e) => disposed = true;

        box.Dispose();

        Assert.True(disposed);
    }

    private static void Wheel(Control control, int delta)
    {
        const int WM_MOUSEWHEEL = 0x020A;
        IntPtr wParam = (IntPtr)(delta << 16);
        SendMessage(control.Handle, WM_MOUSEWHEEL, wParam, IntPtr.Zero);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);
}
