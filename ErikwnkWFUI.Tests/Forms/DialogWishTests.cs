using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;
using Label = System.Windows.Forms.Label;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>Progress in the taskbar, the text dialog, the dialog service, formatted release notes and the About window.</summary>
[Collection(AccentColorTestCollection.Name)]
public class DialogWishTests
{
    private static T Shown<T>(T form) where T : Form
    {
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-4000, -4000);
        form.Show();
        Application.DoEvents();

        return form;
    }

    [Fact]
    public void TheProgress_IsShownOnTheTaskbarOfTheOwner_AndTakenAway()
    {
        var states = new System.Collections.Generic.List<string>();
        var before = TaskbarProgress.Sink;

        try
        {
            using Form main = Shown(new Form());
            IntPtr window = main.Handle;
            TaskbarProgress.Sink = (handle, state, percent) =>
            {
                if (handle == window)
                    states.Add(state + " " + percent);
            };

            ProgressForm progress = UIStyles.Forms.CreateProgressStandard("Working");
            progress.StartPosition = FormStartPosition.Manual;
            progress.Location = new Point(-4000, -4000);
            progress.Show(main);
            Application.DoEvents();
            progress.Percent = 40;
            progress.IsIndeterminate = true;
            progress.Fail("No");
            progress.Close();

            Assert.Contains("Normal 40", states);
            Assert.Contains(states, state => state.StartsWith("Indeterminate"));
            Assert.Contains("Error 40", states);
            Assert.Equal("None 0", states[states.Count - 1]);
        }
        finally
        {
            TaskbarProgress.Sink = before;
        }
    }

    [Fact]
    public void ATextDialog_IsAsWideAndHighAsItsText()
    {
        using MessageBoxForm little = Shown(UIStyles.Forms.CreateTextStandard("Short."));
        using MessageBoxForm much = Shown(UIStyles.Forms.CreateTextStandard(string.Join("\n", System.Linq.Enumerable.Repeat("A line of a help text that is fairly long, as help texts are, and it goes on for quite a while.", 12))));

        Assert.True(much.Width > little.Width);
        Assert.True(much.Height > little.Height + 100);
        Assert.Equal(ContentAlignment.TopLeft, much.GetPrivateField<Label>("_messageLabel")!.TextAlign);
    }

    [Fact]
    public void ATestService_NotesTheDialogs_AndAnswers()
    {
        var recorder = new RecordingDialogService { ConfirmAnswer = true, InputAnswer = "name" };

        try
        {
            UIStyles.Dialogs.Service = recorder;

            UIStyles.Dialogs.Error("Broken");
            Assert.True(UIStyles.Dialogs.Confirm("Delete?"));
            Assert.Equal(DialogResult.No, UIStyles.Dialogs.AskYesNoCancel("Save?"));
            UIStyles.Dialogs.Notify("Done");
            Assert.Equal("name", UIStyles.Dialogs.Input("Name?"));

            Assert.Equal(new[] { "Error: Broken", "Confirm: Delete?", "AskYesNoCancel: Save?", "Notify: Done", "Input: Name?" }, recorder.Shown);
        }
        finally
        {
            UIStyles.Dialogs.Service = null!;
        }

        Assert.IsType<DialogService>(UIStyles.Dialogs.Service);
    }

    [Fact]
    public void Notify_TakesAWindowThatIsOnTheScreen_NotAMinimizedOne()
    {
        using Form window = Shown(new Form());

        Assert.Same(window, DialogService.FindVisibleWindow(window));

        window.WindowState = FormWindowState.Minimized;
        Assert.Null(DialogService.FindVisibleWindow(window));
    }

    [Fact]
    public void ReleaseNotes_ReadHeadingsListsAndStyles_AndDropWhatCannotBeShown()
    {
        var lines = ReleaseNotesText.Parse("## New\n<!-- hidden -->\n![shot](x.png)\n- **fast** and `code`\n  - [page](https://x.test)\n\n| a | b |\n|---|---|\n| 1 | 2 |\n```\nvar x;\n```\n<br/>");

        Assert.Equal(2, lines[0].Heading);
        Assert.True(lines[2].Bullet);
        Assert.Equal(ReleaseNotesText.Style.Bold, lines[2].Runs[0].Style);
        Assert.Equal(1, lines[3].Indent);
        Assert.Equal("New\n\n• fast and code\n  • page (https://x.test)\n\na   b\n1   2\nvar x;", ReleaseNotesText.ToPlainText("## New\n<!-- hidden -->\n![shot](x.png)\n- **fast** and `code`\n  - [page](https://x.test)\n\n| a | b |\n|---|---|\n| 1 | 2 |\n```\nvar x;\n```\n<br/>"));
    }

    [Fact]
    public void TheNotesBox_WritesHeadingsBold()
    {
        using UpdateAvailableForm form = Shown(new UpdateAvailableForm("1", "2"));
        form.ReleaseNotes = "# Title\nplain";
        form.NotesExpanded = true;
        Application.DoEvents();

        RichTextBox box = form.GetPrivateField<RichTextBox>("_notesBox")!;
        box.Select(0, 5);
        Assert.True(box.SelectionFont!.Bold);
        box.Select(6, 5);
        Assert.False(box.SelectionFont!.Bold);
    }

    [Fact]
    public void TheAboutText_TakesTheVersionOfTheStrip()
    {
        var panel = new VersionPanel { VersionText = "v1.2.3", Width = 300 };
        panel.About = new AboutInfo { Name = "Tool", Copyright = "(c) Someone", License = "MIT License", Link = "https://x.test" };

        Assert.Equal("Tool\nVersion 1.2.3\n\n(c) Someone\nMIT License\n\nhttps://x.test", panel.AboutShown().BuildText());
        Assert.True(panel.VersionBounds.Width > 0);
        panel.Dispose();
    }
}
