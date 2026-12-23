using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.VolumeControls;

[Collection(AccentColorTestCollection.Name)]
public class VolumeHoverTests : IDisposable
{
    private readonly Form _form = new Form { ShowInTaskbar = false, ClientSize = new Size(300, 100) };
    private readonly VolumeControl _control = UIStyles.VolumeControls.CreateStandard(0.4);
    private readonly Func<Form, bool> _activeCheck = PopupSupport.OwnerIsActive;
    private Point _mouse;

    public VolumeHoverTests()
    {
        PopupSupport.OwnerIsActive = _ => true;
        _control.Location = new Point(20, 40);
        _form.Controls.Add(_control);
        _form.Show();
        _control.Slider.CursorPosition = () => _mouse;
    }

    public void Dispose()
    {
        PopupSupport.OwnerIsActive = _activeCheck;
        _form.Dispose();
    }

    private InfoPopupPart Popup => new InfoPopupPart(_control.Slider.GetPrivateField<object>("_valuePopup")!);

    private sealed record InfoPopupPart(object Holder)
    {
        public bool Visible => Holder.GetPrivateField<Form>("_popup") is { IsDisposed: false, Visible: true };
    }

    private void MoveTo(Control part) => _mouse = part.PointToScreen(new Point(part.Width / 2, part.Height / 2));

    private static void Raise(Control control, string method) => control.InvokePrivate(method, EventArgs.Empty);

    [Fact]
    public void TheMouseOnTheMuteButton_ShowsThePopupOfTheSlider()
    {
        MoveTo(_control.MuteButton);

        Raise(_control.MuteButton, "OnMouseEnter");

        Assert.True(Popup.Visible);
    }

    [Fact]
    public void ItStaysFromTheButtonToTheSlider_AndGoesWhenTheControlIsLeft()
    {
        MoveTo(_control.MuteButton);
        Raise(_control.MuteButton, "OnMouseEnter");

        MoveTo(_control.Slider);
        Raise(_control.MuteButton, "OnMouseLeave");
        Assert.True(Popup.Visible);

        MoveTo(_control.MuteButton);
        Raise(_control.Slider, "OnMouseLeave");
        Assert.True(Popup.Visible);

        _mouse = new Point(-100, -100);
        Raise(_control.MuteButton, "OnMouseLeave");
        Assert.False(Popup.Visible);
    }

    [Fact]
    public void AClickOnTheButton_KeepsThePopup()
    {
        MoveTo(_control.MuteButton);
        Raise(_control.MuteButton, "OnMouseEnter");

        Raise(_control.MuteButton, "OnClick");

        Assert.True(_control.IsMuted);
        Assert.True(Popup.Visible);
    }

    [Fact]
    public void WithoutTheMouse_AChangeFromCodeShowsNothing()
    {
        _mouse = new Point(-100, -100);

        _control.Volume = 0.8;

        Assert.False(Popup.Visible);
    }
}
