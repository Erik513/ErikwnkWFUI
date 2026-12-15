using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;
using Combo = ErikwnkWFUI.Controls.ComboBox;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

/// <summary>Where the list of a combo box opens (down, up, auto) and whether it slides.</summary>
public class ComboBoxDropDownTests
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct ComboBoxInfo
    {
        public int cbSize;
        public Rect rcItem, rcButton;
        public int stateButton;
        public IntPtr hwndCombo, hwndItem, hwndList;
    }

    [DllImport("user32.dll")]
    private static extern bool GetComboBoxInfo(IntPtr handle, ref ComboBoxInfo info);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr handle, out Rect rect);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
    private static extern bool SystemParametersInfo(uint action, uint parameter, ref bool value, uint winIni);

    private static bool SystemAnimationIsOn()
    {
        bool on = false;
        SystemParametersInfo(0x1004, 0, ref on, 0);

        return on;
    }

    private static readonly Rectangle Limits = new Rectangle(0, 0, 800, 600);

    [Fact]
    public void TheDefaults_AreDownAndSliding()
    {
        using Combo box = new Combo();

        Assert.Equal(DropDownDirection.Down, box.DropDownDirection);
        Assert.True(box.DropDownAnimation);
    }

    [Fact]
    public void Down_NeverGoesUp()
    {
        Assert.False(Combo.ShouldOpenUp(DropDownDirection.Down, new Rectangle(10, 570, 100, 24), 200, Limits));
    }

    [Fact]
    public void Up_GoesUpWhenThereIsRoomAbove_AndStaysDownWhenThereIsNone()
    {
        Assert.True(Combo.ShouldOpenUp(DropDownDirection.Up, new Rectangle(10, 300, 100, 24), 200, Limits));
        Assert.False(Combo.ShouldOpenUp(DropDownDirection.Up, new Rectangle(10, 100, 100, 24), 200, Limits));
    }

    [Fact]
    public void Auto_GoesUpOnlyWhenTheListDoesNotFitBelow_AndFitsAbove()
    {
        Assert.False(Combo.ShouldOpenUp(DropDownDirection.Auto, new Rectangle(10, 100, 100, 24), 200, Limits));
        Assert.True(Combo.ShouldOpenUp(DropDownDirection.Auto, new Rectangle(10, 570, 100, 24), 200, Limits));

        // No room anywhere: below, as the system does.
        Assert.False(Combo.ShouldOpenUp(DropDownDirection.Auto, new Rectangle(10, 150, 100, 24), 500, new Rectangle(0, 0, 800, 300)));
    }

    [Fact]
    public void ABoxAtTheBottomOfItsWindow_OpensItsListAbove_WithAuto()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(300, 200), ShowInTaskbar = false };
        Combo box = new Combo { DropDownStyle = ComboBoxStyle.DropDownList, DropDownDirection = DropDownDirection.Auto, DropDownAnimation = false, Location = new Point(10, 170), Width = 120 };

        for (int i = 0; i < 3; i++)
            box.Items.Add("Item " + i);

        form.Controls.Add(box);
        form.Show();

        try
        {
            box.DroppedDown = true;

            ComboBoxInfo info = new ComboBoxInfo { cbSize = Marshal.SizeOf(typeof(ComboBoxInfo)) };
            Assert.True(GetComboBoxInfo(box.Handle, ref info));
            GetWindowRect(info.hwndList, out Rect list);
            Point boxTop = box.PointToScreen(Point.Empty);

            // (Three rows do not fit below the box inside a window of 200 high; they fit above it.)
            Assert.True(list.Bottom <= boxTop.Y + 1, "the list is above the box");
            box.DroppedDown = false;
        }
        finally
        {
            form.Close();
        }
    }

    [Fact]
    public void TheSettingOfTheSystem_IsPutBack_WhenTheListCloses()
    {
        bool before = SystemAnimationIsOn();

        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(300, 200), ShowInTaskbar = false };
        Combo box = new Combo { DropDownStyle = ComboBoxStyle.DropDownList, DropDownAnimation = false, Location = new Point(10, 10), Width = 120 };
        box.Items.Add("One");
        form.Controls.Add(box);
        form.Show();

        try
        {
            box.DroppedDown = true;
            box.DroppedDown = false;
        }
        finally
        {
            form.Close();
        }

        Assert.Equal(before, SystemAnimationIsOn());
    }
}
