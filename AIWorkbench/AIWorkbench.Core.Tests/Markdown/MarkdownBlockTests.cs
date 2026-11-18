#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Markdown;

namespace AIWorkbench.Core.Tests.Markdown
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the MarkdownBlock class.
    /// </summary>

    [TestClass]
    public class MarkdownBlockTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSpans_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new MarkdownBlock(MarkdownBlockKind.Paragraph, 0, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_Values_AreKept()
        {
            // -------
            // Arrange

            var spans = new List<MarkdownSpan> { new MarkdownSpan("x", false) };

            // ---
            // Act

            var block = new MarkdownBlock(MarkdownBlockKind.Heading, 2, spans);

            // ------
            // Assert

            Assert.AreEqual(2, block.Level);
            Assert.AreSame(spans, block.Spans);
            Assert.AreEqual(MarkdownBlockKind.Heading, block.Kind);
        }
    }
}
