#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerScore class.
    /// </summary>

    [TestClass]
    public class OptimizerScoreTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerScore(null!, 1, 0.1, 0.2, 0.3, () => new SgdOptimizer(0.1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullCreateOptimizer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerScore("SGD", 1, 0.1, 0.2, 0.3, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // -------
            // Arrange

            var optimizer = new AdamOptimizer(0.5);

            // ---
            // Act

            var sut = new OptimizerScore("Adam", 2, 0.5, 0.2, 0.3, () => optimizer);

            // ------
            // Assert

            Assert.AreEqual("Adam", sut.Name);
            Assert.AreEqual(2, sut.MemoryPerWeight);
            Assert.AreEqual(0.5, sut.LearningRate);
            Assert.AreEqual(0.2, sut.TrainingLoss);
            Assert.AreEqual(0.3, sut.TestLoss);
            Assert.AreSame(optimizer, sut.CreateOptimizer());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoLearningRate_IsNull()
        {
            // ---
            // Act

            var sut = new OptimizerScore("Learned", 1, null, 0.2, 0.3, () => new SgdOptimizer(0.1));

            // ------
            // Assert

            Assert.IsNull(sut.LearningRate);
        }
    }
}
