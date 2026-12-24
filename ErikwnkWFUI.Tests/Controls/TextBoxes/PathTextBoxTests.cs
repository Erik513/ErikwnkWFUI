using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The path box: where its dialog starts, what a choice and a cancel do, F4. The dialog of Windows is replaced.</summary>
public class PathTextBoxTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-path-" + Guid.NewGuid().ToString("N"));
    private string? _askedFolder;
    private string? _askedFile;
    private string? _answer;

    public PathTextBoxTests()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(Path.Combine(_folder, "a.txt"), "");
    }

    public void Dispose()
    {
        Directory.Delete(_folder, true);
    }

    private PathTextBox Box(string text, bool selectsFolder = false)
    {
        PathTextBox box = new PathTextBox { Text = text, SelectsFolder = selectsFolder };
        box.ShowDialog = (folder, file) =>
        {
            _askedFolder = folder;
            _askedFile = file;

            return _answer!;
        };

        return box;
    }

    [Fact]
    public void TheDialog_StartsInTheFolderOfTheFile_WithTheFilePreselected_AlsoForAQuotedPath()
    {
        using PathTextBox box = Box("\"" + Path.Combine(_folder, "a.txt") + "\"");

        Assert.False(box.Browse());
        Assert.Equal(_folder, _askedFolder);
        Assert.Equal("a.txt", _askedFile);
    }

    [Fact]
    public void APathThatIsNotThere_StartsInTheNextFolderAboveIt_AndAFolderChoicePreselectsNoFile()
    {
        using PathTextBox box = Box(Path.Combine(_folder, "gone", "deeper", "b.txt"));
        box.Browse();
        Assert.Equal(_folder, _askedFolder);
        Assert.Equal("", _askedFile);

        using PathTextBox folders = Box(Path.Combine(_folder, "a.txt"), selectsFolder: true);
        folders.Browse();
        Assert.Equal(_folder, _askedFolder);
        Assert.Equal("", _askedFile);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no path at all")]
    [InlineData("a|b<c>*?")]
    public void TextThatIsNoPath_GivesNoStartFolder_AndNoError(string text)
    {
        using PathTextBox box = Box(text);

        box.Browse();

        Assert.Equal("", _askedFolder);
    }

    [Fact]
    public void AVeryLongText_IsNoError()
    {
        using PathTextBox box = Box("C:\\" + new string('x', 40000));

        box.Browse();

        Assert.NotNull(_askedFolder);
    }

    [Fact]
    public void AChoice_GoesIntoTheBox_AndIsReported_ACancelChangesNothing()
    {
        using PathTextBox box = Box("old");
        int picked = 0;
        box.PathPicked += (sender, e) => picked++;

        Assert.False(box.Browse());
        Assert.Equal("old", box.Text);

        _answer = Path.Combine(_folder, "a.txt");
        Assert.True(box.Browse());
        Assert.Equal(_answer, box.Text);
        Assert.Equal(1, picked);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    public void F4_OpensTheDialog_OnlyForABoxThatCanBeChanged(bool enabled, bool readOnly, bool opens)
    {
        using PathTextBox box = Box("");
        box.Enabled = enabled;
        box.ReadOnly = readOnly;

        box.InvokePrivate("ProcessCmdKey", new Message(), Keys.F4);

        Assert.Equal(opens, _askedFolder != null);
    }
}
