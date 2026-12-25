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
    ///     Tests the SgdOptimizer class.
    /// </summary>

    [TestClass]
    public class SgdOptimizerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ZeroLearningRate_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SgdOptimizer(0.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NameAndMemory_AreSgdAndNothing()
        {
            // ---
            // Act

            var sut = new SgdOptimizer(0.1);

            // ------
            // Assert

            Assert.AreEqual("SGD", sut.Name);
            Assert.AreEqual(0, sut.MemoryPerWeight);
            Assert.AreEqual(0.1, sut.LearningRate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_MovesEachWeightAgainstItsGradient()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);

            // ---
            // Act

            var result = sut.Step(new[] { 1.0, 2.0 }, new[] { 0.5, -1.0 });

            // ------
            // Assert

            Assert.AreEqual(0.95, result[0], 0.0000001);
            Assert.AreEqual(2.1, result[1], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_DoesNotChangeTheArraysItWasGiven()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);
            var weights = new[] { 1.0 };

            // ---
            // Act

            sut.Step(weights, new[] { 0.5 });

            // ------
            // Assert

            Assert.AreEqual(1.0, weights[0]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Reset_IsHarmless()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);

            // ---
            // Act

            sut.Reset();

            var result = sut.Step(new[] { 1.0 }, new[] { 1.0 });

            // ------
            // Assert

            Assert.AreEqual(0.9, result[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_NullWeights_Throws()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Step(null!, new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_NullGradient_Throws()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Step(new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_DifferentLengths_Throws()
        {
            // -------
            // Arrange

            var sut = new SgdOptimizer(0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Step(new[] { 1.0, 2.0 }, new[] { 1.0 }));
        }
    }
}
