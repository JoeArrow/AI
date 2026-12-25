#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Forgetting;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForgettingExperiment class.
    /// </summary>

    [TestClass]
    public class ForgettingExperimentTests
    {
        private static ForgettingExperiment Build()
        {
            return new ForgettingExperiment((seed, hidden) => new Mock<IPointExperiment>().Object, new Mock<IClassificationAccuracy>().Object);
        }

        // ------------------------------------------------
        private static void AssertRunThrows<TException>(Action<ForgettingOptions> change)
            where TException : Exception
        {
            var options = new ForgettingOptions();

            change(options);

            Assert.ThrowsExactly<TException>(() => Build().Run(options));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullFactory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForgettingExperiment(null!, new Mock<IClassificationAccuracy>().Object));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NullAccuracy_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForgettingExperiment((seed, hidden) => new Mock<IPointExperiment>().Object, null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NullOptions_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build().Run(null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NullReplayCounts_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentNullException>(o => o.ReplayCounts = null!);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NoReplayCounts_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentException>(o => o.ReplayCounts = Array.Empty<int>());
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NegativeReplayCount_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentOutOfRangeException>(o => o.ReplayCounts = new[] { 0, -1 });
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NoSeeds_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentOutOfRangeException>(o => o.SeedCount = 0);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NoHiddenNeurons_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentOutOfRangeException>(o => o.HiddenCount = 0);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NullFirstTask_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentNullException>(o => o.FirstTask = null!);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_NullNewTask_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows<ArgumentNullException>(o => o.NewTask = null!);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_TeachesEachNetworkAndRecordsWhatItKept()
        {
            // -------
            // Arrange

            var options = new ForgettingOptions { ReplayCounts = new[] { 0, 5 }, SeedCount = 2, FirstSeed = 10, HiddenCount = 3 };
            var created = new List<(int Seed, int Hidden, Mock<IPointExperiment> Experiment)>();

            // ----------
            // Mock Setup

            var network = new Mock<INeuralNetwork>();
            var accuracy = new Mock<IClassificationAccuracy>();

            // Each run measures the original points twice, before and after, and the corner points once.

            accuracy.SetupSequence(a => a.Measure(network.Object, It.Is<IReadOnlyList<TrainingSample>>(s => s.Count == 30)))
                .Returns(1.0).Returns(0.2)
                .Returns(1.0).Returns(0.4)
                .Returns(1.0).Returns(0.6)
                .Returns(1.0).Returns(0.8);
            accuracy.Setup(a => a.Measure(network.Object, It.Is<IReadOnlyList<TrainingSample>>(s => s.Count == 6))).Returns(0.5);

            var sut = new ForgettingExperiment(
                (seed, hidden) =>
                {
                    var experiment = new Mock<IPointExperiment>();

                    experiment.Setup(e => e.Network).Returns(network.Object);
                    experiment.Setup(e => e.AddCornerCategory(It.IsAny<int>(), It.IsAny<TrainingOptions>())).Returns(new TrainingResult(7, 0.01, new List<double>()));
                    created.Add((seed, hidden, experiment));

                    return experiment.Object;
                },
                accuracy.Object);

            // ---
            // Act

            var result = sut.Run(options);

            // ------
            // Assert

            Assert.AreEqual(4, result.Runs.Count);
            CollectionAssert.AreEqual(new[] { 10, 11, 10, 11 }, created.Select(c => c.Seed).ToArray());
            Assert.IsTrue(created.All(c => c.Hidden == 3));
            CollectionAssert.AreEqual(new[] { 0, 0, 5, 5 }, result.Runs.Select(r => r.ReplayCount).ToArray());
            CollectionAssert.AreEqual(new[] { 10, 11, 10, 11 }, result.Runs.Select(r => r.Seed).ToArray());
            CollectionAssert.AreEqual(new[] { 0.2, 0.4, 0.6, 0.8 }, result.Runs.Select(r => r.OriginalAfter).ToArray());
            Assert.IsTrue(result.Runs.All(r => r.OriginalBefore == 1.0 && r.NewTaskAccuracy == 0.5 && r.NewTaskEpochs == 7));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_TeachesTheOriginalCategoriesThenAddsTheCorner_WithTheReplayCount()
        {
            // -------
            // Arrange

            var options = new ForgettingOptions { ReplayCounts = new[] { 3, 8 }, SeedCount = 1 };
            var experiments = new List<Mock<IPointExperiment>>();

            // ----------
            // Mock Setup

            var accuracy = new Mock<IClassificationAccuracy>();

            accuracy.Setup(a => a.Measure(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>())).Returns(0.5);

            var sut = new ForgettingExperiment(
                (seed, hidden) =>
                {
                    var experiment = new Mock<IPointExperiment>();

                    experiment.Setup(e => e.Network).Returns(new Mock<INeuralNetwork>().Object);
                    experiment.Setup(e => e.AddCornerCategory(It.IsAny<int>(), It.IsAny<TrainingOptions>())).Returns(new TrainingResult(1, 0.01, new List<double>()));
                    experiments.Add(experiment);

                    return experiment.Object;
                },
                accuracy.Object);

            // ---
            // Act

            sut.Run(options);

            // ------
            // Assert

            experiments[0].Verify(e => e.LearnOriginalTask(options.FirstTask), Times.Once);
            experiments[0].Verify(e => e.AddCornerCategory(3, options.NewTask), Times.Once);
            experiments[1].Verify(e => e.LearnOriginalTask(options.FirstTask), Times.Once);
            experiments[1].Verify(e => e.AddCornerCategory(8, options.NewTask), Times.Once);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Run_ReportsProgressAfterEachNetwork()
        {
            // -------
            // Arrange

            var options = new ForgettingOptions { ReplayCounts = new[] { 0, 1 }, SeedCount = 2 };
            var reports = new List<(int Done, int Total)>();

            // ----------
            // Mock Setup

            var accuracy = new Mock<IClassificationAccuracy>();

            accuracy.Setup(a => a.Measure(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>())).Returns(0.5);

            var sut = new ForgettingExperiment(
                (seed, hidden) =>
                {
                    var experiment = new Mock<IPointExperiment>();

                    experiment.Setup(e => e.Network).Returns(new Mock<INeuralNetwork>().Object);
                    experiment.Setup(e => e.AddCornerCategory(It.IsAny<int>(), It.IsAny<TrainingOptions>())).Returns(new TrainingResult(1, 0.01, new List<double>()));

                    return experiment.Object;
                },
                accuracy.Object);

            // ---
            // Act

            sut.Run(options, (done, total) => reports.Add((done, total)));

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { (1, 4), (2, 4), (3, 4), (4, 4) }, reports);
        }
    }
}
