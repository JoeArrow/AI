#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Markdown
{
    // ----------------------------------------------------
    /// <summary>
    ///     A small markdown reader. It understands headings (# to ######),
    ///     bullets (- or *), paragraphs separated by blank lines, and
    ///     **bold** text. Nothing else is interpreted.
    /// </summary>

    public class MarkdownParser : IMarkdownParser
    {
        // ------------------------------------------------
        /// <summary>
        ///     Reads markdown text.
        /// </summary>
        /// <param name="markdown">
        ///     The markdown text.
        /// </param>
        /// <returns>
        ///     The headings, bullets and paragraphs in the order they appear.
        /// </returns>

        public IReadOnlyList<MarkdownBlock> Parse(string markdown)
        {
            ArgumentNullException.ThrowIfNull(markdown);

            var retVal = new List<MarkdownBlock>();
            var paragraph = new List<string>();

            foreach(var rawLine in markdown.Split('\n'))
            {
                var line = rawLine.Trim();
                var level = HeadingLevel(line);

                if(line.Length == 0)
                {
                    EndParagraph(retVal, paragraph);
                }
                else if(level > 0)
                {
                    EndParagraph(retVal, paragraph);

                    retVal.Add(new MarkdownBlock(MarkdownBlockKind.Heading, level, ParseSpans(line[(level + 1)..].Trim())));
                }
                else if(line.StartsWith("- ") || line.StartsWith("* "))
                {
                    EndParagraph(retVal, paragraph);

                    retVal.Add(new MarkdownBlock(MarkdownBlockKind.Bullet, 0, ParseSpans(line[2..].Trim())));
                }
                else
                {
                    paragraph.Add(line);
                }
            }

            EndParagraph(retVal, paragraph);

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Turns the collected lines into one paragraph block.
        /// </summary>

        private static void EndParagraph(List<MarkdownBlock> blocks, List<string> paragraph)
        {
            if(paragraph.Count == 0)
            {
                return;
            }

            blocks.Add(new MarkdownBlock(MarkdownBlockKind.Paragraph, 0, ParseSpans(string.Join(" ", paragraph))));

            paragraph.Clear();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns 1 to 6 when the line starts with that many # characters
        ///     followed by a space, otherwise zero.
        /// </summary>

        private static int HeadingLevel(string line)
        {
            var count = 0;

            while(count < line.Length && line[count] == '#')
            {
                count++;
            }

            return count > 0 && count <= 6 && line.Length > count && line[count] == ' ' ? count : 0;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Splits text at ** markers into plain and bold runs. A marker
        ///     with no partner is left in the text as it is.
        /// </summary>

        private static List<MarkdownSpan> ParseSpans(string text)
        {
            var retVal = new List<MarkdownSpan>();
            var parts = text.Split("**");

            if(parts.Length % 2 == 0)
            {
                parts = [text];
            }

            for(var i = 0; i < parts.Length; i++)
            {
                if(parts[i].Length > 0)
                {
                    retVal.Add(new MarkdownSpan(parts[i], i % 2 == 1));
                }
            }

            return retVal;
        }
    }
}
