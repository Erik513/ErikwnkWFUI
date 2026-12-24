using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>UIStyles.Forms.DragToMove: a control moves its window like a title bar (the moving itself is tested with FormDragHandle).</summary>
public class DragToMoveTests
{
    [Fact]
    public void ItGivesADragHandle_WithoutSnapByDefault_AndDisposingStopsIt()
    {
        using Panel panel = new Panel();

        FormDragHandle plain = (FormDragHandle)UIStyles.Forms.DragToMove(panel);
        FormDragHandle snapping = (FormDragHandle)UIStyles.Forms.DragToMove(panel, allowSnapAndMaximize: true);

        Assert.Same(panel, plain.DragHandle);
        Assert.False(plain.AllowWindowSnapAndMaximize);
        Assert.True(snapping.AllowWindowSnapAndMaximize);

        plain.Dispose();
        snapping.Dispose();
        Assert.Null(plain.DragHandle);
    }

    [Fact]
    public void AControlIsNeeded()
    {
        Assert.Throws<ArgumentNullException>(() => UIStyles.Forms.DragToMove(null!));
    }
}
