using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.NativeCalls;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The window goes back to its place when a monitor that went away is there again.</summary>
[Collection(AccentColorTestCollection.Name)]
public class MonitorMemoryTests : IDisposable
{
    private const int WmDisplayChange = 0x007E;
    private static readonly MonitorInfo Left = new MonitorInfo { Bounds = new Rectangle(0, 0, 1920, 1080), WorkingArea = new Rectangle(0, 0, 1920, 1040), DeviceName = @"\\.\DISPLAY1" };
    private static readonly MonitorInfo Right = new MonitorInfo { Bounds = new Rectangle(1920, 0, 1920, 1080), WorkingArea = new Rectangle(1920, 0, 1920, 1040), DeviceName = @"\\.\DISPLAY2" };

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui_monitors_" + Guid.NewGuid().ToString("N"));
    private readonly AppFormHost _host = new AppFormHost();

    public MonitorMemoryTests()
    {
        WindowPlacementStore.Directory = _folder;
    }

    public void Dispose()
    {
        _host.Dispose();
        WindowPlacementStore.Directory = null;
        WindowHomeMemory.MonitorSource = null;

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    private static void Monitors(params MonitorInfo[] monitors)
    {
        WindowHomeMemory.MonitorSource = () => monitors;
    }

    private AppForm Shown(string key = null)
    {
        AppForm form = _host.Add(UIStyles.Forms.CreateStandard("Main"));
        form.RememberBoundsKey = key;
        form.StartPosition = FormStartPosition.Manual;
        form.Bounds = new Rectangle(2000, 100, 500, 300);
        form.Show();

        return form;
    }

    [Fact]
    public void TheKey_DoesNotDependOnTheOrderOfTheMonitors_NorTheDeviceKeyOnTheirBounds()
    {
        Assert.Equal(WindowHomeMemory.KeyOf(new[] { Left, Right }), WindowHomeMemory.KeyOf(new[] { Right, Left }));
        Assert.NotEqual(WindowHomeMemory.KeyOf(new[] { Left, Right }), WindowHomeMemory.KeyOf(new[] { Left }));

        MonitorInfo other = Right;
        other.Bounds = new Rectangle(1920, 0, 2560, 1440);

        Assert.NotEqual(WindowHomeMemory.KeyOf(new[] { Left, Right }), WindowHomeMemory.KeyOf(new[] { Left, other }));
        Assert.Equal(WindowHomeMemory.DeviceKeyOf(new[] { Left, Right }), WindowHomeMemory.DeviceKeyOf(new[] { Left, other }));
    }

    [Fact]
    public void APlace_IsKeptPerConstellation_AndOnlyWhenItCanBeReached()
    {
        WindowHomeMemory memory = new WindowHomeMemory();
        memory.Remember(new[] { Left, Right }, new WindowHomeMemory.Place { Bounds = new Rectangle(2000, 100, 500, 300) });
        memory.Remember(new[] { Left }, new WindowHomeMemory.Place { Bounds = new Rectangle(100, 100, 500, 300), Maximized = true });

        Assert.True(memory.TryGet(new[] { Left, Right }, out WindowHomeMemory.Place both));
        Assert.Equal(new Rectangle(2000, 100, 500, 300), both.Bounds);
        Assert.True(memory.TryGet(new[] { Left }, out WindowHomeMemory.Place one));
        Assert.True(one.Maximized);
        Assert.False(memory.TryGet(new[] { Right }, out _));

        // The right monitor is not there, the place on it cannot be reached.
        WindowHomeMemory unreachable = new WindowHomeMemory();
        unreachable.Remember(new[] { Left }, new WindowHomeMemory.Place { Bounds = new Rectangle(5000, 5000, 500, 300) });

        Assert.False(unreachable.TryGet(new[] { Left }, out _));
    }

    [Fact]
    public void AMonitorBackInAnotherResolution_IsFoundByItsDevice()
    {
        WindowHomeMemory memory = new WindowHomeMemory();
        memory.Remember(new[] { Left, Right }, new WindowHomeMemory.Place { Bounds = new Rectangle(2000, 100, 500, 300) });

        MonitorInfo smaller = Right;
        smaller.Bounds = new Rectangle(1920, 0, 1280, 1024);
        smaller.WorkingArea = smaller.Bounds;

        Assert.True(memory.TryGet(new[] { Left, smaller }, out WindowHomeMemory.Place place));
        Assert.Equal(new Rectangle(2000, 100, 500, 300), place.Bounds);
    }

    [Fact]
    public void TheMonitorOfARectangle_IsTheOneWithMostOfIt()
    {
        Assert.Equal(Right.Bounds, WindowHomeMemory.MonitorOf(new Rectangle(1800, 100, 500, 300), new[] { Left, Right }).Bounds);
        Assert.Equal(Left.Bounds, WindowHomeMemory.MonitorOf(new Rectangle(-5000, 100, 500, 300), new[] { Left, Right }).Bounds);
    }

    [Fact]
    public void TheSettleTime_BlocksLearning_AfterAChange()
    {
        WindowHomeMemory memory = new WindowHomeMemory();

        Assert.True(memory.IsSettled(0, 4000));

        memory.MarkChanged(10_000);

        Assert.False(memory.IsSettled(12_000, 4000));
        Assert.True(memory.IsSettled(14_000, 4000));
    }

    [Fact]
    public void ThePlaces_SurviveTheFile_AndABrokenLineIsSkipped()
    {
        WindowHomeMemory memory = new WindowHomeMemory();
        memory.Remember(new[] { Left, Right }, new WindowHomeMemory.Place { Bounds = new Rectangle(2000, 100, 500, 300), Maximized = true });

        WindowHomeMemory loaded = new WindowHomeMemory();
        loaded.Load("garbage\n" + memory.Serialize() + "x\ty;z\n");

        Assert.True(loaded.TryGet(new[] { Left, Right }, out WindowHomeMemory.Place place));
        Assert.True(place.Maximized);
    }

    [Fact]
    public void ASizeTheProgramSetsInCode_IsNotLearned_ButAChangeOfTheStateIs()
    {
        Monitors(Left, Right);
        AppForm form = Shown();

        form.Bounds = new Rectangle(2100, 120, 300, 44);

        Assert.False(form.IsLearningScheduled);

        form.WindowState = FormWindowState.Maximized;

        Assert.True(form.IsLearningScheduled);
    }

    [Fact]
    public void ThePlaceAtTheClose_IsThePlaceTheNextStartHas()
    {
        Monitors(Left, Right);
        AppForm first = Shown("mini");
        first.LearnPlace(true, null);
        first.Bounds = new Rectangle(2100, 120, 300, 44);
        Rectangle expected = first.Bounds;
        first.Close();

        AppForm second = _host.Add(UIStyles.Forms.CreateStandard("Main"));
        second.RememberBoundsKey = "mini";
        second.Show();

        Assert.Equal(expected, second.Bounds);
    }

    [Fact]
    public void AWindowTheSystemMoved_GoesBackWhenTheMonitorIsThere()
    {
        Monitors(Left, Right);
        AppForm form = Shown();
        form.LearnPlace(true, null);

        // The right monitor goes away, the system moves the window.
        Monitors(Left);
        form.Location = new Point(100, 100);
        Monitors(Left, Right);
        form.RestorePlace();

        Assert.Equal(new Point(2000, 100), form.Location);
    }

    [Fact]
    public void AMaximizedWindow_GoesBackMaximizedToItsMonitor()
    {
        Monitors(Left, Right);
        AppForm form = Shown();
        form.WindowState = FormWindowState.Maximized;
        form.LearnPlace(true, null);

        Assert.Equal(new Rectangle(2000, 100, 500, 300), form.RestoreBounds);

        form.WindowState = FormWindowState.Normal;
        form.Location = new Point(100, 100);
        form.RestorePlace();

        Assert.Equal(FormWindowState.Maximized, form.WindowState);
    }

    [Fact]
    public void WithoutAKnownPlace_OrWithTheOptionOff_TheWindowStaysWhereItIs()
    {
        Monitors(Left, Right);
        AppForm form = Shown();

        form.RestorePlace();

        Assert.Equal(new Point(2000, 100), form.Location);

        form.LearnPlace(true, null);
        form.RestorePlaceAfterMonitorChange = false;
        form.Location = new Point(100, 100);
        form.RestorePlace();

        Assert.Equal(new Point(100, 100), form.Location);
    }

    [Fact]
    public void APlace_IsNotLearned_ForTheMonitorsOfAnotherMoment_NorRightAfterAChange()
    {
        Monitors(Left, Right);
        AppForm form = Shown();

        // The window moved when the monitors were others: nothing is learned for the ones there are now.
        form.LearnPlace(true, WindowHomeMemory.KeyOf(new[] { Left }));
        form.Location = new Point(100, 100);
        form.RestorePlace();

        Assert.Equal(new Point(100, 100), form.Location);

        // The system moves the window right after the change: that is not learned.
        form.Location = new Point(2000, 100);
        SendMessage(form.Handle, WmDisplayChange, IntPtr.Zero, IntPtr.Zero);
        form.LearnPlace(false, null);
        form.Location = new Point(100, 100);
        form.RestorePlace();

        Assert.Equal(new Point(100, 100), form.Location);
    }

    [Fact]
    public void WithAKey_ThePlacesAreKeptBetweenRuns_AndTheHomeWinsOverWhereItWasClosed()
    {
        Monitors(Left, Right);
        AppForm first = Shown("home");
        first.LearnPlace(true, null);

        // Closed while the right monitor was away, after the system had moved it.
        Monitors(Left);
        first.Location = new Point(100, 100);
        first.Close();

        Monitors(Left, Right);
        AppForm second = _host.Add(UIStyles.Forms.CreateStandard("Main"));
        second.RememberBoundsKey = "home";
        second.Show();

        Assert.Equal(new Point(2000, 100), second.Location);
    }
}
