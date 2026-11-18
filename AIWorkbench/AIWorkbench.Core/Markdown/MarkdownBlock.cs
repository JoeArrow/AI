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
    ///     One heading, bullet or paragraph of a markdown document.
    /// </summary>

    public class MarkdownBlock
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a block.
        /// </summary>
        /// <param name="kind">
        ///     What kind of block this is.
        /// </param>
        /// <param name="level">
        ///     The heading level, from 1 (largest) to 6. Zero for other blocks.
        /// </param>
        /// <param name="spans">
        ///     The runs of text in the block, in order.
        /// </param>

        public MarkdownBlock(MarkdownBlockKind kind, int level, IReadOnlyList<MarkdownSpan> spans)
        {
            ArgumentNullException.ThrowIfNull(spans);

            Kind = kind;
            Level = level;
            Spans = spans;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the heading level, or zero when this is not a heading.
        /// </summary>

        public int Level { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets what kind of block this is.
        /// </summary>

        public MarkdownBlockKind Kind { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the runs of text in the block.
        /// </summary>

        public IReadOnlyList<MarkdownSpan> Spans { get; }
    }
}
