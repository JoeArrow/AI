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
    ///     Tests the MarkdownParser class.
    /// </summary>

    [TestClass]
    public class MarkdownParserTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Parse_NullText_Throws()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => parser.Parse(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("\r\n\r\n")]
        public void Parse_EmptyOrBlankText_GivesNoBlocks(string markdown)
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse(markdown);

            // ------
            // Assert

            Assert.AreEqual(0, blocks.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("# A", 1, "A")]
        [DataRow("## Sub", 2, "Sub")]
        [DataRow("### Deep one", 3, "Deep one")]
        [DataRow("###### Last", 6, "Last")]
        public void Parse_Heading_GivesLevelAndText(string markdown, int level, string text)
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse(markdown);

            // ------
            // Assert

            Assert.AreEqual(1, blocks.Count);
            Assert.AreEqual(level, blocks[0].Level);
            Assert.AreEqual(text, blocks[0].Spans[0].Text);
            Assert.AreEqual(MarkdownBlockKind.Heading, blocks[0].Kind);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("#NoSpace")]
        [DataRow("####### seven")]
        [DataRow("#")]
        public void Parse_HashesThatAreNotHeadings_ArePlainParagraphs(string markdown)
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse(markdown);

            // ------
            // Assert

            Assert.AreEqual(1, blocks.Count);
            Assert.AreEqual(MarkdownBlockKind.Paragraph, blocks[0].Kind);
            Assert.AreEqual(markdown, blocks[0].Spans[0].Text);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("-")]
        [DataRow("*")]
        public void Parse_Bullets_GiveOneBlockEach(string marker)
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse($"{marker} first\n{marker} second");

            // ------
            // Assert

            Assert.AreEqual(2, blocks.Count);
            Assert.AreEqual("first", blocks[0].Spans[0].Text);
            Assert.AreEqual("second", blocks[1].Spans[0].Text);
            Assert.IsTrue(blocks.All(b => b.Kind == MarkdownBlockKind.Bullet));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_ConsecutiveLines_JoinIntoOneParagraph()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse("one\ntwo\nthree");

            // ------
            // Assert

            Assert.AreEqual(1, blocks.Count);
            Assert.AreEqual("one two three", blocks[0].Spans[0].Text);
            Assert.AreEqual(MarkdownBlockKind.Paragraph, blocks[0].Kind);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_BlankLine_SeparatesParagraphs()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse("one\n\ntwo");

            // ------
            // Assert

            Assert.AreEqual(2, blocks.Count);
            Assert.AreEqual("one", blocks[0].Spans[0].Text);
            Assert.AreEqual("two", blocks[1].Spans[0].Text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_HeadingAndBulletsEndAParagraph()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse("text\n# Title\nmore\n- item");

            // ------
            // Assert

            Assert.AreEqual(4, blocks.Count);
            Assert.AreEqual(MarkdownBlockKind.Paragraph, blocks[0].Kind);
            Assert.AreEqual(MarkdownBlockKind.Heading, blocks[1].Kind);
            Assert.AreEqual(MarkdownBlockKind.Paragraph, blocks[2].Kind);
            Assert.AreEqual(MarkdownBlockKind.Bullet, blocks[3].Kind);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_WindowsLineEndings_AreHandled()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var blocks = parser.Parse("# Title\r\n\r\nbody line\r\n- item\r\n");

            // ------
            // Assert

            Assert.AreEqual(3, blocks.Count);
            Assert.AreEqual("Title", blocks[0].Spans[0].Text);
            Assert.AreEqual("body line", blocks[1].Spans[0].Text);
            Assert.AreEqual("item", blocks[2].Spans[0].Text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_Bold_SplitsTheTextIntoSpans()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var spans = parser.Parse("a **b** c")[0].Spans;

            // ------
            // Assert

            Assert.AreEqual(3, spans.Count);
            Assert.AreEqual("a ", spans[0].Text);
            Assert.AreEqual("b", spans[1].Text);
            Assert.AreEqual(" c", spans[2].Text);
            Assert.IsFalse(spans[0].IsBold);
            Assert.IsTrue(spans[1].IsBold);
            Assert.IsFalse(spans[2].IsBold);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_BoldAtTheStartOfABullet_IsBold()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var spans = parser.Parse("- **Blue** means A")[0].Spans;

            // ------
            // Assert

            Assert.AreEqual(2, spans.Count);
            Assert.IsTrue(spans[0].IsBold);
            Assert.IsFalse(spans[1].IsBold);
            Assert.AreEqual("Blue", spans[0].Text);
            Assert.AreEqual(" means A", spans[1].Text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Parse_UnpairedBoldMarker_IsLeftInTheText()
        {
            // -------
            // Arrange

            IMarkdownParser parser = new MarkdownParser();

            // ---
            // Act

            var spans = parser.Parse("a **b c")[0].Spans;

            // ------
            // Assert

            Assert.AreEqual(1, spans.Count);
            Assert.IsFalse(spans[0].IsBold);
            Assert.AreEqual("a **b c", spans[0].Text);
        }
    }
}
