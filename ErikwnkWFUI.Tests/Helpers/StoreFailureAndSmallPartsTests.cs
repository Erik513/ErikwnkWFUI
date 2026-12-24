using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Helpers;

/// <summary>Small parts no other test reached: the window places where nothing can be kept, the third click of a sort, the running instance.</summary>
public class StoreFailureAndSmallPartsTests
{
    [Fact]
    public void WindowPlaces_WhereNothingCanBeKept_AreNoError()
    {
        string file = Path.GetTempFileName();
        string? before = WindowPlacementStore.Directory;

        try
        {
            // A file where the folder should be.
            WindowPlacementStore.Directory = file;

            WindowPlacementStore.Save("w", new Rectangle(0, 0, 300, 200), false);
            WindowPlacementStore.SavePlaces("w", "x");

            Assert.False(WindowPlacementStore.TryLoad("w", new[] { new Rectangle(0, 0, 800, 600) }, out _));
            Assert.Equal("", WindowPlacementStore.LoadPlaces("w"));
        }
        finally
        {
            WindowPlacementStore.Directory = before;
            File.Delete(file);
        }
    }

    [Fact]
    public void ALockedPlacesFile_ReadsAsEmpty()
    {
        string folder = Path.Combine(Path.GetTempPath(), "wfui-places-" + Guid.NewGuid().ToString("N"));
        string? before = WindowPlacementStore.Directory;

        try
        {
            WindowPlacementStore.Directory = folder;
            WindowPlacementStore.SavePlaces("w", "kept");

            using (new FileStream(Path.Combine(folder, "w.places.txt"), FileMode.Open, FileAccess.Read, FileShare.None))
                Assert.Equal("", WindowPlacementStore.LoadPlaces("w"));

            Assert.Equal("kept", WindowPlacementStore.LoadPlaces("w"));
        }
        finally
        {
            WindowPlacementStore.Directory = before;
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void ASortWithoutADirection_StartsAscendingAgain()
    {
        int column = 2;
        SortOrder order = SortOrder.None;

        SortCycle.Advance(2, ref column, ref order);

        Assert.Equal(SortOrder.Ascending, order);
    }

    [Fact]
    public void BringForward_ShowsAHiddenWindow_AndRestoresAMinimizedOne()
    {
        using Form form = new Form { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000) };

        RunningInstance.BringForward(form);
        Assert.True(form.Visible);

        form.WindowState = FormWindowState.Minimized;
        RunningInstance.BringForward(form);
        Assert.NotEqual(FormWindowState.Minimized, form.WindowState);
    }

    [Fact]
    public void WithoutAnotherInstance_ThereIsNoneToBringForward()
    {
        Assert.False(RunningInstance.BringOtherForward());
    }
}
