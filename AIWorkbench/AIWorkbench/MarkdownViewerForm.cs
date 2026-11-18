#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Markdown;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows a markdown document in a read-only window. The text is read
    ///     by the library's own parser and drawn here with fonts and bullets.
    /// </summary>

    public partial class MarkdownViewerForm : Form
    {
        private const string FontName = "Segoe UI";
        private static readonly float[] _headingSizes = [22F, 16F, 13F, 12F, 11F, 11F];
        private readonly IMarkdownParser _parser = new MarkdownParser();

        // ------------------------------------------------
        /// <summary>
        ///     Creates the window and draws the document.
        /// </summary>
        /// <param name="title">
        ///     The text for the window's title bar.
        /// </param>
        /// <param name="markdown">
        ///     The markdown text to show.
        /// </param>

        public MarkdownViewerForm(string title, string markdown)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(markdown);

            InitializeComponent();

            Text = title;

            Render(_parser.Parse(markdown));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws every block, then moves back to the top.
        /// </summary>

        private void Render(IReadOnlyList<MarkdownBlock> blocks)
        {
            _viewer.Clear();

            for(var i = 0; i < blocks.Count; i++)
            {
                RenderBlock(blocks[i], i > 0 ? blocks[i - 1] : null);
            }

            _viewer.Select(0, 0);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Draws one block. Bullets and headings end with a single line
        ///     break and paragraphs with a blank line. A blank line also
        ///     follows the last bullet of a list.
        /// </summary>

        private void RenderBlock(MarkdownBlock block, MarkdownBlock? previous)
        {
            var isBullet = block.Kind == MarkdownBlockKind.Bullet;
            var isTight = isBullet || block.Kind == MarkdownBlockKind.Heading;

            _viewer.SelectionStart = _viewer.TextLength;
            _viewer.SelectionLength = 0;
            _viewer.SelectionBullet = false;

            if(previous?.Kind == MarkdownBlockKind.Bullet && !isBullet)
            {
                AppendText("\n", block, false);
            }

            _viewer.SelectionBullet = isBullet;

            foreach(var span in block.Spans)
            {
                AppendText(span.Text, block, span.IsBold);
            }

            AppendText(isTight ? "\n" : "\n\n", block, false);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds text at the end using the font that suits the block.
        /// </summary>

        private void AppendText(string text, MarkdownBlock block, bool isBold)
        {
            var isHeading = block.Kind == MarkdownBlockKind.Heading;
            var size = isHeading ? _headingSizes[block.Level - 1] : 10.5F;
            var style = isHeading || isBold ? FontStyle.Bold : FontStyle.Regular;

            using var font = new Font(FontName, size, style);

            _viewer.SelectionStart = _viewer.TextLength;
            _viewer.SelectionLength = 0;
            _viewer.SelectionFont = font;
            _viewer.SelectedText = text;
        }
    }
}
