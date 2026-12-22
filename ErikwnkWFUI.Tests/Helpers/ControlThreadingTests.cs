using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Tests.Helpers;

public class ControlThreadingTests
{
    // A control whose handle lives on its own thread with a message loop, so that Invoke from another thread can be answered.
    private sealed class LoopThread : IDisposable
    {
        private readonly Thread _thread;
        private readonly ManualResetEventSlim _ready = new ManualResetEventSlim();
        public Form Form { get; private set; } = null!;
        public int ThreadId { get; private set; }

        public LoopThread()
        {
            _thread = new Thread(() =>
            {
                Form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new System.Drawing.Point(-3000, -3000) };
                Form.Load += (s, e) =>
                {
                    ThreadId = Environment.CurrentManagedThreadId;
                    _ready.Set();
                };
                Application.Run(Form);
            });
            _thread.SetApartmentState(ApartmentState.STA);
            _thread.Start();
            _ready.Wait();
        }

        public void Dispose()
        {
            try
            {
                Form.BeginInvoke(new Action(() => Form.Close()));
            }
            catch (Exception)
            {
            }

            _thread.Join(3000);
        }
    }

    [Fact]
    public void OnTheThreadOfTheControl_TheActionRunsAtOnce()
    {
        using Form form = new Form();
        form.CreateControl();
        int ran = 0;

        Assert.True(form.InvokeIfRequired(() => ran++));
        Assert.True(form.BeginInvokeIfRequired(() => ran++));
        Assert.Equal(2, ran);
    }

    [Fact]
    public void FromAnotherThread_InvokeWaits_AndBeginInvokePosts()
    {
        using LoopThread loop = new LoopThread();
        int ranOn = 0;
        using ManualResetEventSlim posted = new ManualResetEventSlim();

        Assert.True(loop.Form.InvokeIfRequired(() => ranOn = Environment.CurrentManagedThreadId));
        Assert.Equal(loop.ThreadId, ranOn);

        int postedOn = 0;
        Assert.True(loop.Form.BeginInvokeIfRequired(() =>
        {
            postedOn = Environment.CurrentManagedThreadId;
            posted.Set();
        }));
        Assert.True(posted.Wait(3000));
        Assert.Equal(loop.ThreadId, postedOn);
    }

    [Fact]
    public void ADisposedControl_DoesNothing_AndRaisesNothing()
    {
        Form form = new Form();
        form.CreateControl();
        form.Dispose();
        bool ran = false;

        Assert.False(form.InvokeIfRequired(() => ran = true));
        Assert.False(form.BeginInvokeIfRequired(() => ran = true));
        Assert.False(ran);
    }

    [Fact]
    public void AControlWithoutAHandle_CannotTellItsThread_SoTheActionRunsAtOnce()
    {
        using Form form = new Form();
        bool ran = false;

        Task.Run(() => form.InvokeIfRequired(() => ran = true)).Wait();

        Assert.True(ran);
    }

    // A child that was not shown yet (on a tab page, say) has no handle of its own; the window it is in has one, and that is the thread it belongs to.
    [Fact]
    public void AChildWithoutAHandle_InAShownWindow_GetsItsActionOnTheThreadOfTheWindow()
    {
        using LoopThread loop = new LoopThread();
        Label child = null!;
        loop.Form.Invoke(new Action(() =>
        {
            child = new Label { Visible = false };
            loop.Form.Controls.Add(child);
        }));
        Assert.False(child.IsHandleCreated);

        int invokedOn = 0;
        Assert.True(child.InvokeIfRequired(() => invokedOn = Environment.CurrentManagedThreadId));
        Assert.Equal(loop.ThreadId, invokedOn);

        int postedOn = 0;
        using ManualResetEventSlim posted = new ManualResetEventSlim();
        Assert.True(child.BeginInvokeIfRequired(() =>
        {
            postedOn = Environment.CurrentManagedThreadId;
            posted.Set();
        }));
        Assert.True(posted.Wait(3000));
        Assert.Equal(loop.ThreadId, postedOn);
    }

    [Fact]
    public void AnErrorOfTheAction_ReachesTheCaller_AlsoADisposedOne()
    {
        using LoopThread loop = new LoopThread();

        Assert.Throws<ObjectDisposedException>(() => loop.Form.InvokeIfRequired(() => throw new ObjectDisposedException("of the program")));
        Assert.Throws<InvalidOperationException>(() => loop.Form.InvokeIfRequired(() => throw new InvalidOperationException("of the program")));
    }

    [Fact]
    public void ANullControlOrAction_IsAnError()
    {
        Assert.Throws<ArgumentNullException>(() => ((Control)null!).InvokeIfRequired(() => { }));
        Assert.Throws<ArgumentNullException>(() => new Form().InvokeIfRequired(null!));
    }
}
