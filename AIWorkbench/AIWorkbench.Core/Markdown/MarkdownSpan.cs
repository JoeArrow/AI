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
    ///     A run of text inside a block, either plain or bold.
    /// </summary>

    public class MarkdownSpan
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a span.
        /// </summary>
        /// <param name="text">
        ///     The text of the span.
        /// </param>
        /// <param name="isBold">
        ///     True when the text is shown in bold.
        /// </param>

        public MarkdownSpan(string text, bool isBold)
        {
            ArgumentNullException.ThrowIfNull(text);

            Text = text;
            IsBold = isBold;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets whether the text is shown in bold.
        /// </summary>

        public bool IsBold { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the text of the span.
        /// </summary>

        public string Text { get; }
    }
}
