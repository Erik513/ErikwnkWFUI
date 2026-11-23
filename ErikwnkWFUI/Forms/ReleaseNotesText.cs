using System.Text;
using System.Text.RegularExpressions;

namespace ErikwnkWFUI.Forms
{
    // The Markdown of a GitHub release written as plain text for a text box: no "##", no "**", the list dashes as bullets.
    internal static class ReleaseNotesText
    {
        private static readonly Regex Heading = new Regex(@"^\s{0,3}#{1,6}\s*(.*?)\s*#*\s*$");
        private static readonly Regex Bullet = new Regex(@"^(\s*)[-*+]\s+(.*)$");
        private static readonly Regex Rule = new Regex(@"^\s{0,3}([-*_])(\s*\1){2,}\s*$");
        private static readonly Regex Bold = new Regex(@"(\*\*|__)(?=\S)(.+?)(?<=\S)\1");
        private static readonly Regex Italic = new Regex(@"(?<![\w*])\*(?=\S)([^*\n]+?)(?<=\S)\*(?![\w*])");
        private static readonly Regex Code = new Regex(@"`([^`\n]+)`");
        private static readonly Regex Link = new Regex(@"\[([^\]\n]+)\]\(([^)\s]+)[^)]*\)");

        public static string ToPlainText(string markdown)
        {
            if (string.IsNullOrWhiteSpace(markdown))
                return "";

            StringBuilder text = new StringBuilder();
            bool lastBlank = true;

            foreach (string raw in markdown.Replace("\r\n", "\n").Split('\n'))
            {
                string line = raw.TrimEnd();

                if (Rule.IsMatch(line))
                    line = "";

                Match heading = Heading.Match(line);

                if (heading.Success)
                    line = heading.Groups[1].Value;
                else if (line.StartsWith(">"))
                    line = line.Substring(1).TrimStart();

                Match bullet = Bullet.Match(line);

                if (bullet.Success)
                    line = new string(' ', bullet.Groups[1].Value.Length / 2 * 2) + "• " + bullet.Groups[2].Value;

                line = Link.Replace(line, m => m.Groups[1].Value == m.Groups[2].Value ? m.Groups[1].Value : m.Groups[1].Value + " (" + m.Groups[2].Value + ")");
                line = Code.Replace(line, "$1");
                line = Bold.Replace(line, "$2");
                line = Italic.Replace(line, "$1");

                // (Not more than one empty line in a row, none at the start.)
                if (line.Length == 0 && lastBlank)
                    continue;

                text.Append(line).Append('\n');
                lastBlank = line.Length == 0;
            }

            return text.ToString().TrimEnd('\n');
        }
    }
}
