#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forgetting;

namespace AIWorkbench.Core.Tests.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForgettingSummary class.
    /// </summary>

    [TestClass]
    public class ForgettingSummaryTests
    {
        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForgettingSummary(5, null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NoRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForgettingSummary(5, new List<ForgettingRun>()));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_ARunWithAnotherReplayCount_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForgettingSummary(5, new[] { new ForgettingRun(5, 1, 1.0, 0.9, 1.0, 10), new ForgettingRun(6, 2, 1.0, 0.9, 1.0, 10) }));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_KeepsTheRunsAndTheReplayCount()
        {
            // -------
            // Arrange

            var runs = new[] { new ForgettingRun(5, 1, 1.0, 0.9, 1.0, 10) };

            // ---
            // Act

            var sut = new ForgettingSummary(5, runs);

            // ------
            // Assert

            Assert.AreEqual(5, sut.ReplayCount);
            Assert.AreEqual(1, sut.Runs.Count);
            Assert.AreSame(runs[0], sut.Runs[0]);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Statistics_DescribeTheRuns()
        {
            // ---
            // Act

            var sut = new ForgettingSummary(5, new[]
            {
                new ForgettingRun(5, 1, 1.0, 0.9, 1.0, 100),
                new ForgettingRun(5, 2, 0.8, 0.7, 0.8, 200)
            });

            // ------
            // Assert

            Assert.AreEqual(0.9, sut.MeanOriginalBefore, 1e-9);
            Assert.AreEqual(0.8, sut.MeanOriginalAfter, 1e-9);
            Assert.AreEqual(0.7, sut.LowestOriginalAfter);
            Assert.AreEqual(0.9, sut.HighestOriginalAfter);
            Assert.AreEqual(0.1, sut.MeanForgotten, 1e-9);
            Assert.AreEqual(0.9, sut.MeanNewTaskAccuracy, 1e-9);
            Assert.AreEqual(150.0, sut.MeanNewTaskEpochs, 1e-9);
        }
    }
}
