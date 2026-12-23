using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using Tabs = ErikwnkWFUI.Controls.TabControl;

namespace ErikwnkWFUI.Tests.Controls.TabControl;

/// <summary>A page that the user switches to comes up in one piece: nothing is drawn while it is put together.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TabControlSwitchingTests : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    private readonly Form _form;
    private readonly Tabs _tabs;

    public TabControlSwitchingTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 300)
        };
        _tabs = UIStyles.TabControls.CreateStandard();
        _tabs.Dock = DockStyle.Fill;
        var second = new TabPage("Two");
        second.Controls.Add(new Button());
        _tabs.TabPages.AddRange(new[] { new TabPage("One"), second });
        _form.Controls.Add(_tabs);
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    [Fact]
    public void WithTheArrowKey_DrawingIsHeldBack_AndComesBack()
    {
        const int KeyDown = 0x0100;
        bool? visibleDuring = null;
        _tabs.SelectedIndexChanged += (s, e) => { visibleDuring = IsWindowVisible(_tabs.Handle); };

        SendMessage(_tabs.Handle, KeyDown, (IntPtr)(int)Keys.Right, IntPtr.Zero);

        Assert.Equal(1, _tabs.SelectedIndex);
        Assert.False(visibleDuring);
        Assert.True(IsWindowVisible(_tabs.Handle));
        Assert.True(_tabs.TabPages[1].Controls[0].IsHandleCreated);
    }

    [Fact]
    public void AHiddenControl_StaysHidden()
    {
        _tabs.Visible = false;

        SendMessage(_tabs.Handle, 0x0100, (IntPtr)(int)Keys.Right, IntPtr.Zero);

        Assert.False(IsWindowVisible(_tabs.Handle));
    }
}
