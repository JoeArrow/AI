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
    ///     Tests the MarkdownSpan class.
    /// </summary>

    [TestClass]
    public class MarkdownSpanTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullText_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new MarkdownSpan(null!, false));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_Values_AreKept()
        {
            // ---
            // Act

            var span = new MarkdownSpan("hello", true);

            // ------
            // Assert

            Assert.IsTrue(span.IsBold);
            Assert.AreEqual("hello", span.Text);
        }
    }
}
