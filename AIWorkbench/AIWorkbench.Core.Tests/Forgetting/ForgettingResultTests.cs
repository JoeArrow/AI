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
    ///     Tests the ForgettingResult class.
    /// </summary>

    [TestClass]
    public class ForgettingResultTests
    {
        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForgettingResult(null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NoRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForgettingResult(new List<ForgettingRun>()));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_KeepsEveryRun()
        {
            // -------
            // Arrange

            var runs = new[] { new ForgettingRun(5, 1, 1.0, 0.9, 1.0, 10), new ForgettingRun(0, 1, 1.0, 0.1, 1.0, 10) };

            // ---
            // Act

            var sut = new ForgettingResult(runs);

            // ------
            // Assert

            Assert.AreEqual(2, sut.Runs.Count);
            Assert.AreSame(runs[0], sut.Runs[0]);
            Assert.AreSame(runs[1], sut.Runs[1]);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Summaries_GroupTheRunsByReplayCount_LowestFirst()
        {
            // ---
            // Act

            var sut = new ForgettingResult(new[]
            {
                new ForgettingRun(5, 1, 1.0, 0.9, 1.0, 10),
                new ForgettingRun(0, 1, 1.0, 0.1, 1.0, 10),
                new ForgettingRun(5, 2, 1.0, 0.7, 1.0, 10),
                new ForgettingRun(0, 2, 1.0, 0.3, 1.0, 10)
            });

            // ------
            // Assert

            Assert.AreEqual(2, sut.Summaries.Count);
            Assert.AreEqual(0, sut.Summaries[0].ReplayCount);
            Assert.AreEqual(5, sut.Summaries[1].ReplayCount);
            Assert.AreEqual(2, sut.Summaries[0].Runs.Count);
            Assert.AreEqual(0.2, sut.Summaries[0].MeanOriginalAfter, 1e-9);
            Assert.AreEqual(0.8, sut.Summaries[1].MeanOriginalAfter, 1e-9);
        }
    }
}
