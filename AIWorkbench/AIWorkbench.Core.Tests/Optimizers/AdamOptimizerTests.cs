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
    ///     Tests the AdamOptimizer class.
    /// </summary>

    [TestClass]
    public class AdamOptimizerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ZeroLearningRate_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NegativeBeta1_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.1, -0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BetaOneOrMore_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.1, 1.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NegativeBeta2_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.1, 0.9, -0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_Beta2OneOrMore_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.1, 0.9, 1.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ZeroEpsilon_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AdamOptimizer(0.1, 0.9, 0.999, 0.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NameAndMemory_AreAdamAndTwoNumbersPerWeight()
        {
            // ---
            // Act

            var sut = new AdamOptimizer(0.1);

            // ------
            // Assert

            Assert.AreEqual("Adam", sut.Name);
            Assert.AreEqual(2, sut.MemoryPerWeight);
            Assert.AreEqual(0.1, sut.LearningRate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_FirstStepMovesEachWeightByTheLearningRateWhateverItsGradient()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

            // ---
            // Act

            var result = sut.Step(new[] { 1.0, 1.0 }, new[] { 0.5, -2.0 });

            // ------
            // Assert

            // Adam's step is the momentum divided by the root of the squared average, so a
            // weight with a small gradient and a weight with a large one both move by about 0.1.

            Assert.AreEqual(0.9, result[0], 0.000001);
            Assert.AreEqual(1.1, result[1], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_SecondStepWithTheSameGradientMovesTheSameAgain()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

            // ---
            // Act

            var first = sut.Step(new[] { 1.0 }, new[] { 1.0 });
            var second = sut.Step(first, new[] { 1.0 });

            // ------
            // Assert

            Assert.AreEqual(0.8, second[0], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_RemembersEarlierGradients()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

            // ---
            // Act

            sut.Step(new[] { 1.0 }, new[] { 1.0 });

            var result = sut.Step(new[] { 1.0 }, new[] { -1.0 });

            // ------
            // Assert

            // The new gradient points the other way, so the weight turns around and moves up. But the momentum
            // still remembers the first gradient, so it moves far less than the full step of 0.1.

            Assert.IsTrue(result[0] > 1.0);
            Assert.IsTrue(result[0] < 1.02);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Reset_ForgetsEverything()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

            sut.Step(new[] { 1.0 }, new[] { 1.0 });
            sut.Step(new[] { 1.0 }, new[] { 1.0 });

            // ---
            // Act

            sut.Reset();

            var result = sut.Step(new[] { 1.0 }, new[] { -1.0 });

            // ------
            // Assert

            Assert.AreEqual(1.1, result[0], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_NullWeights_Throws()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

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

            var sut = new AdamOptimizer(0.1);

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

            var sut = new AdamOptimizer(0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Step(new[] { 1.0, 2.0 }, new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_ANewNumberOfWeights_StartsAgain()
        {
            // -------
            // Arrange

            var sut = new AdamOptimizer(0.1);

            sut.Step(new[] { 1.0 }, new[] { 1.0 });

            // ---
            // Act

            var result = sut.Step(new[] { 1.0, 1.0 }, new[] { -1.0, -1.0 });

            // ------
            // Assert

            Assert.AreEqual(1.1, result[0], 0.000001);
        }
    }
}
