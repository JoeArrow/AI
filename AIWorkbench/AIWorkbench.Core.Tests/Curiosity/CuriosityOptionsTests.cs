#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the CuriosityOptions class.
    /// </summary>

    [TestClass]
    public class CuriosityOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreSensible()
        {
            // ---
            // Act

            var options = new CuriosityOptions();

            // ------
            // Assert

            Assert.AreEqual(60, options.Rounds);
            Assert.AreEqual(30, options.EpochsPerBurst);
            Assert.AreEqual(0.5, options.LearningRate, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Properties_CanBeChanged()
        {
            // ---
            // Act

            var options = new CuriosityOptions { Rounds = 5, EpochsPerBurst = 2, LearningRate = 0.1 };

            // ------
            // Assert

            Assert.AreEqual(5, options.Rounds);
            Assert.AreEqual(2, options.EpochsPerBurst);
            Assert.AreEqual(0.1, options.LearningRate, 0.0000001);
        }
    }
}
