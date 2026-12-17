using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Helpers;

/// <summary>Tests of the library: text button width, button row, debounce, clipboard, opening a file, embedded icon, label in a property row.</summary>
public class ButtonRowAndHelperTests
{
    private const string LongText = "Copy the address and open the dashboard of the account";

    [Fact]
    public void ATextButtonWithoutASize_GrowsWithItsText_AndNeverShrinks()
    {
        using Button button = UIStyles.Buttons.CreateStandard("OK");
        int small = button.Width;

        button.Text = LongText;
        int wide = button.Width;
        Assert.True(wide > small && wide >= TextRenderer.MeasureText(LongText, button.Font).Width, wide + " px");

        button.Text = "OK";
        Assert.Equal(wide, button.Width);

        using Button sized = UIStyles.Buttons.CreatePrimary(LongText, "", new Size(60, 30));
        Assert.Equal(60, sized.Width);
    }

    [Theory]
    [InlineData("Schließen")]
    [InlineData("Save")]
    [InlineData("Abbrechen")]
    [InlineData(LongText)]
    public void ATextButtonWithoutASize_HasRoomForItsTextInOneLine(string text)
    {
        using Button button = UIStyles.Buttons.CreateStandard(text);

        Assert.True(button.Width >= button.GetPreferredSize(Size.Empty).Width, button.Width + " px");
    }

    [Fact]
    public void AButtonRow_PutsTheButtonsAtTheRightInOrder_AndOneAtTheLeft()
    {
        Button left = UIStyles.Buttons.CreateStandard("Remove");
        Button cancel = UIStyles.Buttons.CreateStandard("Cancel", size: new Size(80, 30));
        Button ok = UIStyles.Buttons.CreatePrimary("OK", size: new Size(80, 30));
        using TableLayoutPanel row = UIStyles.FlowLayoutPanels.CreateButtonRow(new Control[] { cancel, ok }, left);
        row.Width = 500;
        row.CreateControl();
        row.PerformLayout();

        Assert.True(left.Left < cancel.Left && cancel.Right < ok.Left);
        Assert.InRange(ok.Right, row.Width - row.Padding.Right - 1, row.Width - row.Padding.Right + 1);
        Assert.True(row.Height >= ok.Height + row.Padding.Vertical);
    }

    [Fact]
    public void AButtonRow_GivesAFillingLeftControl_AllTheRoomLeftOfTheButtons()
    {
        Label hint = new Label { Text = "Choose a column above", Dock = DockStyle.Fill };
        Button ok = UIStyles.Buttons.CreatePrimary("OK", size: new Size(80, 30));
        using TableLayoutPanel row = UIStyles.FlowLayoutPanels.CreateButtonRow(new Control[] { ok }, hint);
        row.Width = 500;
        row.CreateControl();
        row.PerformLayout();

        Assert.Equal(row.Padding.Left, hint.Left);
        Assert.InRange(ok.Left - hint.Right, 0, ok.Margin.Left + 1);
    }

    [Fact]
    public void ATextButtonWithTheIconFont_AndNoSize_GrowsWithItsText_ASingleSignDoesNot()
    {
        using Button text = UIStyles.Buttons.CreateStandard(LongText, isIcon: true);
        using Button sign = UIStyles.Buttons.CreateStandard("⌂", isIcon: true);

        Assert.True(text.Width >= text.GetPreferredSize(Size.Empty).Width, text.Width + " px");
        Assert.Equal(sign.Height, sign.Width);
    }

    [Fact]
    public void ALabelAsEditorOfAPropertyRow_StandsInTheMiddle_AnInfoSymbolKeepsItsSize()
    {
        using var table = UIStyles.PropertyTables.CreateStandard();
        Label status = new Label { Text = "Ready", TextAlign = ContentAlignment.TopRight };
        var info = UIStyles.Labels.CreateInfoSymbolStandard(() => "Title", () => "Text");
        table.InvokePrivate("ConfigureEditorControl", status);
        table.InvokePrivate("ConfigureEditorControl", info);

        Assert.Equal(DockStyle.Fill, status.Dock);
        Assert.Equal(ContentAlignment.MiddleRight, status.TextAlign);
        Assert.Equal(DockStyle.None, info.Dock);
        status.Dispose();
        info.Dispose();
    }

    [Fact]
    public void ATextLabelAnchoredAtTheLeft_IsFilled_UnlessItSizesItself()
    {
        using var table = UIStyles.PropertyTables.CreateStandard();
        using Label text = new Label { Text = "Delete the data and sign out", Anchor = AnchorStyles.Left };
        using Label sizing = new Label { Text = "Ready", Anchor = AnchorStyles.Left, AutoSize = true };
        table.InvokePrivate("ConfigureEditorControl", text);
        table.InvokePrivate("ConfigureEditorControl", sizing);

        Assert.Equal(DockStyle.Fill, text.Dock);
        Assert.Equal(DockStyle.None, sizing.Dock);
    }

    [Fact]
    public void ADebouncedAction_RunsOnce_OnFlush_AndNotAfterCancel()
    {
        int runs = 0;
        using Debouncer debouncer = UIStyles.Debounce(() => runs++, 60000);

        debouncer.Flush();
        debouncer.Schedule();
        debouncer.Schedule();
        Assert.True(debouncer.IsPending);
        debouncer.Flush();
        debouncer.Flush();
        debouncer.Schedule();
        debouncer.Cancel();
        debouncer.Flush();

        Assert.Equal(1, runs);
    }

    [Fact]
    public void ReadingTheClipboard_DoesNotThrow_WhileAnotherProgramHoldsIt()
    {
        var before = ClipboardAccess.ReadFormat;

        try
        {
            ClipboardAccess.ReadFormat = format => throw new System.Runtime.InteropServices.ExternalException("held");
            Assert.False(UIStyles.Clipboard.TryGetText(out string text));
            Assert.Equal("", text);

            ClipboardAccess.ReadFormat = format => "<b>x</b>";
            Assert.True(UIStyles.Clipboard.TryGetText(out text, TextDataFormat.Html));
            Assert.Equal("<b>x</b>", text);
        }
        finally
        {
            ClipboardAccess.ReadFormat = before;
        }
    }

    [Fact]
    public void OpenFile_OpensDocuments_ButNothingWindowsWouldRun()
    {
        Action<string, string> start = UIStyles.Shell.Start;
        Action<string, Form> report = UIStyles.Shell.Report;
        List<string> started = new List<string>();
        int reported = 0;
        string report1 = Path.Combine(Path.GetTempPath(), "ErikwnkWFUI-" + Guid.NewGuid().ToString("N") + ".html");

        try
        {
            File.WriteAllText(report1, "<p/>");
            UIStyles.Shell.Start = (target, arguments) => started.Add(target);
            UIStyles.Shell.Report = (message, owner) => reported++;

            Assert.True(UIStyles.Shell.OpenFile(report1));
            Assert.False(UIStyles.Shell.OpenFile(report1 + ".missing.txt"));
            Assert.False(UIStyles.Shell.OpenFile(@"C:\Windows\notepad.exe"));
            Assert.False(UIStyles.Shell.OpenFile(@"C:\Windows\notepad.EXE. "));

            Assert.Equal(new[] { report1 }, started);
            Assert.Equal(3, reported);
        }
        finally
        {
            UIStyles.Shell.Start = start;
            UIStyles.Shell.Report = report;
            File.Delete(report1);
        }
    }

    [Fact]
    public void AMissingIconResource_SaysWhichThereAre()
    {
        Assert.Throws<InvalidOperationException>(() => UIStyles.Icons.LoadEmbeddedIcon(typeof(UIStyles).Assembly, "nothing.ico"));
    }
}
