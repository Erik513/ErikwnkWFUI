using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ErikwnkWFUI.Forms
{
    // The Markdown of a GitHub release, read into lines of runs: what the "What's new" box shows formatted, and what is left of it as plain text.
    internal static class ReleaseNotesText
    {
        [Flags]
        internal enum Style
        {
            None = 0,
            Bold = 1,
            Italic = 2,
            Code = 4
        }

        internal sealed class Run
        {
            public string Text;
            public Style Style;
        }

        internal sealed class Line
        {
            public int Heading;     // 0: none
            public int Indent;      // of a list entry, in levels
            public bool Bullet;
            public readonly List<Run> Runs = new List<Run>();

            public string Text
            {
                get { return (Bullet ? new string(' ', Indent * 2) + "• " : "") + string.Concat(Runs.Select(run => run.Text)); }
            }
        }

        private static readonly Regex HeadingLine = new Regex(@"^\s{0,3}(#{1,6})\s*(.*?)\s*#*\s*$");
        private static readonly Regex BulletLine = new Regex(@"^(\s*)[-*+]\s+(.*)$");
        private static readonly Regex Rule = new Regex(@"^\s{0,3}([-*_])(\s*\1){2,}\s*$");
        private static readonly Regex TableRule = new Regex(@"^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$");
        private static readonly Regex Comment = new Regex(@"<!--.*?-->", RegexOptions.Singleline);
        private static readonly Regex Picture = new Regex(@"!\[[^\]\n]*\]\([^)\n]*\)");
        private static readonly Regex Tag = new Regex(@"</?[a-zA-Z][^<>\n]*>");
        private static readonly Regex Inline = new Regex(
            @"`(?<code>[^`\n]+)`" +
            @"|\[(?<label>[^\]\n]+)\]\((?<url>[^)\s]+)[^)]*\)" +
            @"|(?<mark>\*\*|__)(?=\S)(?<bold>.+?)(?<=\S)\k<mark>" +
            @"|(?<![\w*])\*(?=\S)(?<italic>[^*\n]+?)(?<=\S)\*(?![\w*])");

        public static string ToPlainText(string markdown)
        {
            return string.Join("\n", Parse(markdown).Select(line => line.Text));
        }

        public static List<Line> Parse(string markdown)
        {
            List<Line> lines = new List<Line>();

            if (string.IsNullOrWhiteSpace(markdown))
                return lines;

            bool inCode = false;
            string source = Comment.Replace(markdown.Replace("\r\n", "\n"), "");

            foreach (string raw in source.Split('\n'))
            {
                string text = raw.TrimEnd();
                Line line = new Line();

                if (text.TrimStart().StartsWith("```"))
                {
                    inCode = !inCode;
                    continue;
                }

                if (inCode)
                {
                    if (text.Length > 0)
                        line.Runs.Add(new Run { Text = text, Style = Style.Code });
                }
                else
                {
                    if (TableRule.IsMatch(text) && text.Contains("|"))
                        continue;

                    if (Rule.IsMatch(text))
                        text = "";

                    string stripped = Tag.Replace(Picture.Replace(text, ""), "").TrimEnd();

                    // (A line that was only a picture or a tag is left out.)
                    if (stripped.Length == 0 && text.Length > 0)
                        continue;

                    text = stripped;
                    Match heading = HeadingLine.Match(text);

                    if (heading.Success)
                    {
                        line.Heading = heading.Groups[1].Value.Length;
                        text = heading.Groups[2].Value;
                    }
                    else if (text.StartsWith(">"))
                    {
                        text = text.Substring(1).TrimStart();
                    }
                    else if (text.TrimStart().StartsWith("|"))
                    {
                        text = string.Join("   ", text.Trim().Trim('|').Split('|').Select(cell => cell.Trim()));
                    }

                    Match bullet = BulletLine.Match(text);

                    if (bullet.Success)
                    {
                        line.Bullet = true;
                        line.Indent = bullet.Groups[1].Value.Length / 2;
                        text = bullet.Groups[2].Value;
                    }

                    AddRuns(line.Runs, text, Style.None);
                }

                // (Not more than one empty line in a row, none at the start.)
                if (line.Text.Length == 0 && (lines.Count == 0 || lines[lines.Count - 1].Text.Length == 0))
                    continue;

                lines.Add(line);
            }

            while (lines.Count > 0 && lines[lines.Count - 1].Text.Length == 0)
                lines.RemoveAt(lines.Count - 1);

            return lines;
        }

        private static void AddRuns(List<Run> runs, string text, Style style)
        {
            int done = 0;

            foreach (Match match in Inline.Matches(text))
            {
                Add(runs, text.Substring(done, match.Index - done), style);
                done = match.Index + match.Length;

                if (match.Groups["code"].Success)
                    Add(runs, match.Groups["code"].Value, style | Style.Code);
                else if (match.Groups["bold"].Success)
                    AddRuns(runs, match.Groups["bold"].Value, style | Style.Bold);
                else if (match.Groups["italic"].Success)
                    AddRuns(runs, match.Groups["italic"].Value, style | Style.Italic);
                else
                {
                    string label = match.Groups["label"].Value;
                    string url = match.Groups["url"].Value;
                    AddRuns(runs, label, style);

                    if (label != url)
                        Add(runs, " (" + url + ")", style);
                }
            }

            Add(runs, text.Substring(done), style);
        }

        private static void Add(List<Run> runs, string text, Style style)
        {
            if (text.Length > 0)
                runs.Add(new Run { Text = text, Style = style });
        }
    }
}
