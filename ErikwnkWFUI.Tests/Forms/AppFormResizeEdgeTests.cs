using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>While the left (or the top) edge of a window without a frame is dragged, the old picture is kept aligned to the right (the bottom): the right part does not jitter.</summary>
public class AppFormResizeEdgeTests : IDisposable
{
    private readonly AppFormHost _host = new AppFormHost();

    public void Dispose()
    {
        _host.Dispose();
    }

    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct NcCalcSizeParams
    {
        public Rect Rect0, Rect1, Rect2;
        public IntPtr WindowPos;
    }

    private const int WM_SIZING = 0x0214;
    private const int WM_EXITSIZEMOVE = 0x0232;
    private const int WM_NCCALCSIZE = 0x0083;

    // What the window answers to the measuring of its client area while an edge is dragged.
    private static long AnswerWhileDragging(AppForm form, int edge)
    {
        Rect window = new Rect { Left = 100, Top = 100, Right = 500, Bottom = 400 };
        IntPtr sizing = Marshal.AllocHGlobal(Marshal.SizeOf<Rect>());
        Marshal.StructureToPtr(window, sizing, false);
        SendMessage(form.Handle, WM_SIZING, (IntPtr)edge, sizing);
        Marshal.FreeHGlobal(sizing);

        NcCalcSizeParams parameters = new NcCalcSizeParams { Rect0 = window, Rect1 = window, Rect2 = window };
        IntPtr memory = Marshal.AllocHGlobal(Marshal.SizeOf<NcCalcSizeParams>());
        Marshal.StructureToPtr(parameters, memory, false);

        try
        {
            return (long)SendMessage(form.Handle, WM_NCCALCSIZE, (IntPtr)1, memory);
        }
        finally
        {
            Marshal.FreeHGlobal(memory);
            SendMessage(form.Handle, WM_EXITSIZEMOVE, IntPtr.Zero, IntPtr.Zero);
        }
    }

    [Theory]
    [InlineData(1, 0x0090)]
    [InlineData(4, 0x00C0)]
    [InlineData(7, 0x0090)]
    [InlineData(3, 0x0060)]
    [InlineData(5, 0x0060)]
    public void TheLeftAndTheTopEdge_KeepTheOldPictureAtTheRightAndTheBottom(int edge, int expected)
    {
        AppForm form = _host.Show(new AppForm(FormOptions.CreateStandard("Window")));

        Assert.Equal(expected, AnswerWhileDragging(form, edge));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    [InlineData(8)]
    public void TheRightAndTheBottomEdge_LeaveItToTheSystem(int edge)
    {
        AppForm form = _host.Show(new AppForm(FormOptions.CreateStandard("Window")));

        Assert.Equal(0, AnswerWhileDragging(form, edge));
    }

    [Fact]
    public void WithoutADraggedEdge_TheMeasuringIsTheSystems()
    {
        AppForm form = _host.Show(new AppForm(FormOptions.CreateStandard("Window")));

        Assert.Equal(0, AnswerWhileDragging(form, 0));
    }

    [Fact]
    public void TheAlignmentTable_IsWhatTheSystemExpects()
    {
        Assert.Equal(0, AppForm.GetClientAlignment(0));
        Assert.Equal(0x0080 | 0x0010, AppForm.GetClientAlignment(1));
        Assert.Equal(0x0020 | 0x0040, AppForm.GetClientAlignment(3));
        Assert.Equal(0, AppForm.GetClientAlignment(8));
    }
}
