#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;
using Moq;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the LearnedOptimizerTrainer class.
    /// </summary>

    [TestClass]
    public class LearnedOptimizerTrainerTests
    {
        private static List<OptimizerTask> Tasks()
        {
            var samples = new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };

            return new List<OptimizerTask> { new OptimizerTask(samples, new double[13], new[] { 2, 3, 1 }) };
        }

        // ------------------------------------------------

        private static LearnedOptimizerOptions Small()
        {
            return new LearnedOptimizerOptions { Population = 3, Generations = 4, Sigma = 0.2, LearningRate = 0.3, MaxParallelism = 1 };
        }

        // ------------------------------------------------

        private static Mock<IOptimizerBenchmark> Sequenced(params double[] generationLosses)
        {
            var benchmark = new Mock<IOptimizerBenchmark>();
            var call = 0;

            // The first call measures the start. After that, each generation makes six candidate
            // measurements (three changes, each both ways) and then one for its new parameters.

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), It.IsAny<int>())).Returns(() =>
            {
                call++;

                var offset = call - 2;

                return call >= 2 && offset % 7 == 6 ? generationLosses[offset / 7] : 0.5;
            });

            return benchmark;
        }

        // ------------------------------------------------

        private static LearnedOptimizerTrainer Build(Mock<IOptimizerBenchmark> benchmark)
        {
            return new LearnedOptimizerTrainer(benchmark.Object, new WeightSnapshotter());
        }

        // ------------------------------------------------

        private static void AssertTrainThrows(Action<LearnedOptimizerOptions> change)
        {
            var options = Small();

            change(options);

            var sut = Build(new Mock<IOptimizerBenchmark>());

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Train(Tasks(), 5, options, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullBenchmark_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizerTrainer(null!, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizerTrainer(new Mock<IOptimizerBenchmark>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullTasks_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IOptimizerBenchmark>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Train(null!, 5, Small(), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullOptions_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IOptimizerBenchmark>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Train(Tasks(), 5, null!, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullRandom_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IOptimizerBenchmark>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Train(Tasks(), 5, Small(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NoTasks_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IOptimizerBenchmark>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Train(new List<OptimizerTask>(), 5, Small(), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_ZeroSteps_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IOptimizerBenchmark>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Train(Tasks(), 0, Small(), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_BadPopulation_Throws()
        {
            // ------------
            // Act & Assert

            AssertTrainThrows(o => o.Population = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_BadGenerations_Throws()
        {
            // ------------
            // Act & Assert

            AssertTrainThrows(o => o.Generations = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_BadSigma_Throws()
        {
            // ------------
            // Act & Assert

            AssertTrainThrows(o => o.Sigma = 0.0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_BadLearningRate_Throws()
        {
            // ------------
            // Act & Assert

            AssertTrainThrows(o => o.LearningRate = 0.0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_BadMaxParallelism_Throws()
        {
            // ------------
            // Act & Assert

            AssertTrainThrows(o => o.MaxParallelism = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_MeasuresTheStartAndThenEachCandidateAndEachGeneration()
        {
            // ----------
            // Mock Setup

            var benchmark = new Mock<IOptimizerBenchmark>();

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), 5)).Returns(0.5);

            // ---
            // Act

            var result = Build(benchmark).Train(Tasks(), 5, Small(), new Random(1));

            // ------
            // Assert

            // One measurement of the start, then for each of 4 generations: 3 changes each tried both ways, and the new parameters.

            benchmark.Verify(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), 5), Times.Exactly(1 + 4 * (2 * 3 + 1)));
            Assert.AreEqual(LearnedOptimizer.ParameterCount, result.Parameters.Length);
            Assert.AreEqual(4, result.History.Count);
            Assert.AreEqual(0.5, result.StartLoss);
            Assert.AreEqual(0.5, result.FinalLoss);
            Assert.AreEqual(0, result.BestGeneration);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_ReturnsTheBestGenerationNotTheLastOne()
        {
            // ---
            // Act

            var four = Build(Sequenced(0.3, 0.1, 0.4, 0.2)).Train(Tasks(), 5, Small(), new Random(1));
            var two = Build(Sequenced(0.3, 0.1)).Train(Tasks(), 5, new LearnedOptimizerOptions { Population = 3, Generations = 2, Sigma = 0.2, LearningRate = 0.3, MaxParallelism = 1 }, new Random(1));

            // ------
            // Assert

            // The second generation was the best, so it is the one returned. Training for just two generations from the same seed stops there.

            Assert.AreEqual(2, four.BestGeneration);
            CollectionAssert.AreEqual(new[] { 0.3, 0.1, 0.4, 0.2 }, four.History.ToArray());
            CollectionAssert.AreEqual(two.Parameters, four.Parameters);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_WhenNoGenerationBeatsTheStart_ReturnsTheStartingParameters()
        {
            // ---
            // Act

            var four = Build(Sequenced(0.9, 0.8, 0.7, 0.6)).Train(Tasks(), 5, Small(), new Random(1));
            var one = Build(Sequenced(0.9)).Train(Tasks(), 5, new LearnedOptimizerOptions { Population = 3, Generations = 1, Sigma = 0.2, LearningRate = 0.3, MaxParallelism = 1 }, new Random(1));

            // ------
            // Assert

            Assert.AreEqual(0, four.BestGeneration);
            Assert.AreEqual(0, one.BestGeneration);
            CollectionAssert.AreEqual(one.Parameters, four.Parameters);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_WhenNoChangeHelps_TheParametersStayWhereTheyStarted()
        {
            // ----------
            // Mock Setup

            var benchmark = new Mock<IOptimizerBenchmark>();

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), It.IsAny<int>())).Returns(0.5);

            // ---
            // Act

            var one = Build(benchmark).Train(Tasks(), 5, Small(), new Random(7));
            var more = Build(benchmark).Train(Tasks(), 5, new LearnedOptimizerOptions { Population = 3, Generations = 9, Sigma = 0.2, LearningRate = 0.3, MaxParallelism = 1 }, new Random(7));

            // ------
            // Assert

            // Every candidate scores the same, so there is nothing to follow and more generations change nothing.

            CollectionAssert.AreEqual(one.Parameters, more.Parameters);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_ReportsProgressAfterEachGeneration()
        {
            // -------
            // Arrange

            var reports = new List<(int Generation, double Loss)>();

            // ----------
            // Mock Setup

            var benchmark = new Mock<IOptimizerBenchmark>();

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), It.IsAny<int>())).Returns(0.5);

            // ---
            // Act

            Build(benchmark).Train(Tasks(), 5, Small(), new Random(1), (generation, loss) => reports.Add((generation, loss)));

            // ------
            // Assert

            Assert.AreEqual(4, reports.Count);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4 }, reports.Select(report => report.Generation).ToArray());
            Assert.IsTrue(reports.All(report => report.Loss == 0.5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_TheSameSeedGivesTheSameParameters()
        {
            // ----------
            // Mock Setup

            var benchmark = new Mock<IOptimizerBenchmark>();

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), It.IsAny<int>())).Returns(0.5);

            // ---
            // Act

            var one = Build(benchmark).Train(Tasks(), 5, Small(), new Random(3));
            var two = Build(benchmark).Train(Tasks(), 5, Small(), new Random(3));
            var other = Build(benchmark).Train(Tasks(), 5, Small(), new Random(4));

            // ------
            // Assert

            CollectionAssert.AreEqual(one.Parameters, two.Parameters);
            CollectionAssert.AreNotEqual(one.Parameters, other.Parameters);
        }
    }
}
