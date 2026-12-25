#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;
using Moq;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerSeedStudy class.
    /// </summary>

    [TestClass]
    public class OptimizerSeedStudyTests
    {
        private static OptimizerExperimentResult Result()
        {
            var scores = new List<OptimizerScore> { new OptimizerScore("A", 0, null, 0.0, 0.1, () => new SgdOptimizer(0.1)) };

            return new OptimizerExperimentResult(scores, new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.4 }, 1), new List<OptimizerTask>());
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullExperiment_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerSeedStudy(null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NullOptions_Throws()
        {
            // -------
            // Arrange

            var sut = new OptimizerSeedStudy(new Mock<IOptimizerExperiment>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Run(null!, 1, 2));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NoSeeds_Throws()
        {
            // -------
            // Arrange

            var sut = new OptimizerSeedStudy(new Mock<IOptimizerExperiment>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Run(new OptimizerExperimentOptions(), 1, 0));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_RunsTheExperimentOncePerSeed_EachWithItsOwnSeed()
        {
            // -------
            // Arrange

            var options = new OptimizerExperimentOptions();
            var draws = new List<int>();

            // ----------
            // Mock Setup

            var experiment = new Mock<IOptimizerExperiment>();

            experiment.Setup(e => e.Run(options, It.IsAny<Random>(), It.IsAny<Action<int, double>?>()))
                .Returns((OptimizerExperimentOptions o, Random random, Action<int, double>? progress) =>
                {
                    draws.Add(random.Next());

                    return Result();
                });

            // ---
            // Act

            var result = new OptimizerSeedStudy(experiment.Object).Run(options, 7, 3);

            // ------
            // Assert

            Assert.AreEqual(7, result.FirstSeed);
            Assert.AreEqual(3, result.Runs.Count);
            CollectionAssert.AreEqual(new[] { new Random(7).Next(), new Random(8).Next(), new Random(9).Next() }, draws);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_ReportsProgressWithTheRunNumber()
        {
            // -------
            // Arrange

            var reports = new List<(int Run, int Generation, double Loss)>();

            // ----------
            // Mock Setup

            var experiment = new Mock<IOptimizerExperiment>();

            experiment.Setup(e => e.Run(It.IsAny<OptimizerExperimentOptions>(), It.IsAny<Random>(), It.IsAny<Action<int, double>?>()))
                .Returns((OptimizerExperimentOptions o, Random random, Action<int, double>? progress) =>
                {
                    progress!(1, 0.25);
                    progress(2, 0.125);

                    return Result();
                });

            // ---
            // Act

            new OptimizerSeedStudy(experiment.Object).Run(new OptimizerExperimentOptions(), 1, 2, (run, generation, loss) => reports.Add((run, generation, loss)));

            // ------
            // Assert

            CollectionAssert.AreEqual(
                new[] { (0, 1, 0.25), (0, 2, 0.125), (1, 1, 0.25), (1, 2, 0.125) },
                reports);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_WithoutProgress_GivesTheExperimentNone()
        {
            // ----------
            // Mock Setup

            var experiment = new Mock<IOptimizerExperiment>();

            experiment.Setup(e => e.Run(It.IsAny<OptimizerExperimentOptions>(), It.IsAny<Random>(), It.IsAny<Action<int, double>?>())).Returns(Result());

            // ---
            // Act

            new OptimizerSeedStudy(experiment.Object).Run(new OptimizerExperimentOptions(), 1, 1);

            // ------
            // Assert

            experiment.Verify(e => e.Run(It.IsAny<OptimizerExperimentOptions>(), It.IsAny<Random>(), null), Times.Once);
        }
    }
}
