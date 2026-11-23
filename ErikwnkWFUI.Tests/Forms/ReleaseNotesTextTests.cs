using ErikwnkWFUI.Forms;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The Markdown of a GitHub release is written as plain text for the "What's new" box.</summary>
public class ReleaseNotesTextTests
{
    [Fact]
    public void ARealRelease_LosesItsMarks_AndKeepsItsStructure()
    {
        string markdown = "## Release Updater for Spotify v1.2.1\n\n**Improvements:**\n- Much faster runs with far fewer requests\n- Notifications now use the accent color\n\n**Bug Fixes:**\n- Compilations (\"best of\" albums) are no longer added\n";

        string text = ReleaseNotesText.ToPlainText(markdown);

        Assert.Equal("Release Updater for Spotify v1.2.1\n\nImprovements:\n• Much faster runs with far fewer requests\n• Notifications now use the accent color\n\nBug Fixes:\n• Compilations (\"best of\" albums) are no longer added", text);
    }

    [Fact]
    public void CodeLinksQuotesRulesAndNestedLists_AreWrittenPlainly()
    {
        string text = ReleaseNotesText.ToPlainText("> note\n---\nUse `Foo` and [the page](https://example.com/x) or *this*.\n* top\n    * nested\n\n\n\nend");

        Assert.Equal("note\n\nUse Foo and the page (https://example.com/x) or this.\n• top\n    • nested\n\nend", text);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  \n ")]
    public void NothingIsNothing(string? markdown)
    {
        Assert.Equal("", ReleaseNotesText.ToPlainText(markdown!));
    }
}
