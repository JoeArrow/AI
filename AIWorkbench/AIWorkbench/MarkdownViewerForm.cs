#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Layout;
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
        private readonly IWindowPlacer _placer = new WindowPlacer();
        private readonly IWindowSizeStore? _sizes;
        private readonly string? _sizeKey;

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
        /// <param name="sizes">
        ///     Where the window's size is remembered. When this and the key
        ///     are given, the window opens at the size it was last closed at,
        ///     and its size is remembered again when it closes.
        /// </param>
        /// <param name="sizeKey">
        ///     The name the window's size is remembered under.
        /// </param>

        public MarkdownViewerForm(string title, string markdown, IWindowSizeStore? sizes = null, string? sizeKey = null)
        {
            ArgumentNullException.ThrowIfNull(title);
            ArgumentNullException.ThrowIfNull(markdown);

            InitializeComponent();

            Text = title;

            _sizes = sizes;
            _sizeKey = sizeKey;

            RestoreSize();

            Render(_parser.Parse(markdown));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Remembers the window's size as it closes.
        /// </summary>
        /// <param name="e">
        ///     Passed on.
        /// </param>

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if(_sizes is not null && _sizeKey is not null && WindowState == FormWindowState.Normal)
            {
                _sizes.SetSize(_sizeKey, Width, Height);
            }

            base.OnFormClosed(e);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gives the window the size it had when it was last closed, if
        ///     one was remembered. The size is kept at least as big as the
        ///     window's minimum and no bigger than the screen.
        /// </summary>

        private void RestoreSize()
        {
            if(_sizes is null || _sizeKey is null || !_sizes.TryGetSize(_sizeKey, out var width, out var height))
            {
                return;
            }

            var screen = SystemInformation.VirtualScreen;

            Size = new Size(Math.Min(Math.Max(width, MinimumSize.Width), screen.Width), Math.Min(Math.Max(height, MinimumSize.Height), screen.Height));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Puts the window directly to the right of the main window, with
        ///     the tops level. If it will not fit on the screen there, it goes
        ///     to the left of the main window instead.
        /// </summary>
        /// <param name="e">
        ///     Not used.
        /// </param>

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if(Owner is null)
            {
                return;
            }

            var area = Screen.FromControl(Owner).WorkingArea;
            var owner = new Box(Owner.Left, Owner.Top, Owner.Width, Owner.Height);
            var placed = _placer.PlaceBeside(owner, Width, Height, new Box(area.Left, area.Top, area.Width, area.Height));

            Location = new Point(placed.Left, placed.Top);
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
