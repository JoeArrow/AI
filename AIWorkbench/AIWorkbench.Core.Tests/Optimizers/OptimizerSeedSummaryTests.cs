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
    ///     Tests the OptimizerSeedSummary class.
    /// </summary>

    [TestClass]
    public class OptimizerSeedSummaryTests
    {
        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerSeedSummary(null!, new[] { 0.1 }, 0));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullLosses_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerSeedSummary("A", null!, 0));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NoLosses_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new OptimizerSeedSummary("A", new List<double>(), 0));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NegativeWins_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new OptimizerSeedSummary("A", new[] { 0.1 }, -1));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_MoreWinsThanRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new OptimizerSeedSummary("A", new[] { 0.1, 0.2 }, 3));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // ---
            // Act

            var sut = new OptimizerSeedSummary("A", new[] { 0.2, 0.4, 0.6 }, 2);

            // ------
            // Assert

            Assert.AreEqual("A", sut.Name);
            CollectionAssert.AreEqual(new[] { 0.2, 0.4, 0.6 }, sut.TestLosses.ToArray());
            Assert.AreEqual(2, sut.Wins);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_CopiesTheLosses()
        {
            // -------
            // Arrange

            var losses = new List<double> { 0.2 };

            // ---
            // Act

            var sut = new OptimizerSeedSummary("A", losses, 0);

            losses[0] = 9.0;

            // ------
            // Assert

            Assert.AreEqual(0.2, sut.TestLosses[0]);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Statistics_DescribeTheRuns()
        {
            // ---
            // Act

            var sut = new OptimizerSeedSummary("A", new[] { 0.2, 0.4, 0.6 }, 0);

            // ------
            // Assert

            Assert.AreEqual(0.4, sut.Mean, 1e-9);
            Assert.AreEqual(0.2, sut.StandardDeviation, 1e-9);
            Assert.AreEqual(0.2, sut.Lowest);
            Assert.AreEqual(0.6, sut.Highest);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void StandardDeviation_OneRun_IsZero()
        {
            // ---
            // Act

            var sut = new OptimizerSeedSummary("A", new[] { 0.3 }, 1);

            // ------
            // Assert

            Assert.AreEqual(0.0, sut.StandardDeviation);
            Assert.AreEqual(0.3, sut.Mean);
        }
    }
}
