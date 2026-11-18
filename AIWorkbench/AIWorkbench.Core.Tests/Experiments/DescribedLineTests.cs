#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;

namespace AIWorkbench.Core.Tests.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the DescribedLine class.
    /// </summary>

    [TestClass]
    public class DescribedLineTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresTextAndTone()
        {
            // ---
            // Act

            var line = new DescribedLine("hello", LineTone.Bad);

            // ------
            // Assert

            Assert.AreEqual("hello", line.Text);
            Assert.AreEqual(LineTone.Bad, line.Tone);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullText_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new DescribedLine(null!, LineTone.Normal));
        }
    }
}
