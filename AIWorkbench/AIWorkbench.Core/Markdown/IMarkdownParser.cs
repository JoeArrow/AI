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
    ///     Turns markdown text into blocks that a screen can draw.
    /// </summary>

    public interface IMarkdownParser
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

        IReadOnlyList<MarkdownBlock> Parse(string markdown);
    }
}
