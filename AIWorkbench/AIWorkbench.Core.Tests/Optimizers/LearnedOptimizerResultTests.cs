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
    ///     Tests the LearnedOptimizerResult class.
    /// </summary>

    [TestClass]
    public class LearnedOptimizerResultTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullParameters_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizerResult(null!, 0.5, new[] { 0.4 }, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullHistory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizerResult(new[] { 1.0 }, 0.5, null!, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_EmptyHistory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new List<double>(), 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NegativeBestGeneration_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.4 }, -1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BestGenerationBeyondTheHistory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.4 }, 2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ZeroBestGeneration_MeansTheStartWasBest()
        {
            // ---
            // Act

            var sut = new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.6 }, 0);

            // ------
            // Assert

            Assert.AreEqual(0, sut.BestGeneration);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // ---
            // Act

            var sut = new LearnedOptimizerResult(new[] { 1.0, 2.0 }, 0.5, new[] { 0.4, 0.3 }, 2);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 2.0 }, sut.Parameters);
            Assert.AreEqual(0.5, sut.StartLoss);
            CollectionAssert.AreEqual(new[] { 0.4, 0.3 }, sut.History.ToArray());
            Assert.AreEqual(0.3, sut.FinalLoss);
            Assert.AreEqual(2, sut.BestGeneration);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CopiesTheParameters()
        {
            // -------
            // Arrange

            var parameters = new[] { 1.0 };

            // ---
            // Act

            var sut = new LearnedOptimizerResult(parameters, 0.5, new[] { 0.4 }, 1);

            parameters[0] = 99.0;

            // ------
            // Assert

            Assert.AreEqual(1.0, sut.Parameters[0]);
        }
    }
}
