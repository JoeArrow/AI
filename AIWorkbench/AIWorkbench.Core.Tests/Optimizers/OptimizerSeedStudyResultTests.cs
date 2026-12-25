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
    ///     Tests the OptimizerSeedStudyResult class.
    /// </summary>

    [TestClass]
    public class OptimizerSeedStudyResultTests
    {
        private static OptimizerExperimentResult Run(params double[] testLosses)
        {
            var scores = testLosses
                .Select((loss, i) => new OptimizerScore(((char)('A' + i)).ToString(), 0, null, 0.0, loss, () => new SgdOptimizer(0.1)))
                .ToList();

            return new OptimizerExperimentResult(scores, new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.4 }, 1), new List<OptimizerTask>());
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerSeedStudyResult(1, null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NoRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new OptimizerSeedStudyResult(1, new List<OptimizerExperimentResult>()));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_RunsThatScoreDifferentOptimizers_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new OptimizerSeedStudyResult(1, new[] { Run(0.1, 0.2), Run(0.1) }));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_KeepsTheRunsAndTheFirstSeed()
        {
            // -------
            // Arrange

            var runs = new[] { Run(0.1, 0.2), Run(0.3, 0.4) };

            // ---
            // Act

            var sut = new OptimizerSeedStudyResult(5, runs);

            // ------
            // Assert

            Assert.AreEqual(5, sut.FirstSeed);
            Assert.AreEqual(2, sut.Runs.Count);
            Assert.AreSame(runs[0], sut.Runs[0]);
            Assert.AreSame(runs[1], sut.Runs[1]);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Summaries_AverageEachOptimizerAndCountItsWins()
        {
            // ---
            // Act

            var sut = new OptimizerSeedStudyResult(1, new[] { Run(0.3, 0.1), Run(0.2, 0.4) });

            // ------
            // Assert

            Assert.AreEqual(2, sut.Summaries.Count);
            Assert.AreEqual("A", sut.Summaries[0].Name);
            Assert.AreEqual("B", sut.Summaries[1].Name);
            Assert.AreEqual(0.25, sut.Summaries[0].Mean, 1e-9);
            Assert.AreEqual(0.25, sut.Summaries[1].Mean, 1e-9);
            CollectionAssert.AreEqual(new[] { 0.3, 0.2 }, sut.Summaries[0].TestLosses.ToArray());
            Assert.AreEqual(1, sut.Summaries[0].Wins);
            Assert.AreEqual(1, sut.Summaries[1].Wins);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Summaries_ATieGoesToTheOptimizerListedFirst()
        {
            // ---
            // Act

            var sut = new OptimizerSeedStudyResult(1, new[] { Run(0.1, 0.1, 0.1) });

            // ------
            // Assert

            Assert.AreEqual(1, sut.Summaries[0].Wins);
            Assert.AreEqual(0, sut.Summaries[1].Wins);
            Assert.AreEqual(0, sut.Summaries[2].Wins);
        }
    }
}
