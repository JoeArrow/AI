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
    ///     Tests the OptimizerExperiment class.
    /// </summary>

    [TestClass]
    public class OptimizerExperimentTests
    {
        private static OptimizerTask Task()
        {
            var samples = new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };

            return new OptimizerTask(samples, new double[13], new[] { 2, 3, 1 });
        }

        // ------------------------------------------------

        private static OptimizerExperimentOptions Small()
        {
            return new OptimizerExperimentOptions { TrainingTasks = 2, TestTasks = 3, Steps = 7, SgdRates = new[] { 0.5, 1.0, 2.0 }, AdamRates = new[] { 0.1, 0.2 } };
        }

        // ------------------------------------------------

        private static LearnedOptimizerResult LearnedResult()
        {
            return new LearnedOptimizerResult(new double[LearnedOptimizer.ParameterCount], 0.9, new[] { 0.8 }, 1);
        }

        // ------------------------------------------------

        private static (Mock<IOptimizerTaskSource> Source, Mock<IOptimizerBenchmark> Benchmark, Mock<ILearnedOptimizerTrainer> Trainer, List<OptimizerTask> Training, List<OptimizerTask> Test) Mocks()
        {
            var training = new List<OptimizerTask> { Task(), Task() };
            var test = new List<OptimizerTask> { Task(), Task(), Task() };
            var source = new Mock<IOptimizerTaskSource>();
            var benchmark = new Mock<IOptimizerBenchmark>();
            var trainer = new Mock<ILearnedOptimizerTrainer>();

            source.Setup(s => s.Create(It.IsAny<Random>(), 2)).Returns(training);
            source.Setup(s => s.Create(It.IsAny<Random>(), 3)).Returns(test);

            // The best SGD rate is 1.0 and the best Adam rate is 0.2. The training problems score
            // a little worse than the test problems, so the two can be told apart.

            benchmark.Setup(b => b.AverageFinalLoss(It.IsAny<Func<IOptimizer>>(), It.IsAny<IReadOnlyList<OptimizerTask>>(), 7))
                .Returns<Func<IOptimizer>, IReadOnlyList<OptimizerTask>, int>((create, tasks, steps) =>
                {
                    var optimizer = create();
                    var loss = optimizer switch
                    {
                        SgdOptimizer sgd => 0.1 + Math.Abs(sgd.LearningRate - 1.0),
                        AdamOptimizer adam => 0.1 + Math.Abs(adam.LearningRate - 0.2),
                        _ => 0.3
                    };

                    return ReferenceEquals(tasks, training) ? loss + 0.05 : loss;
                });
            trainer.Setup(t => t.Train(It.IsAny<IReadOnlyList<OptimizerTask>>(), 7, It.IsAny<LearnedOptimizerOptions>(), It.IsAny<Random>(), It.IsAny<Action<int, double>>())).Returns(LearnedResult());

            return (source, benchmark, trainer, training, test);
        }

        // ------------------------------------------------

        private static OptimizerExperiment Build((Mock<IOptimizerTaskSource> Source, Mock<IOptimizerBenchmark> Benchmark, Mock<ILearnedOptimizerTrainer> Trainer, List<OptimizerTask> Training, List<OptimizerTask> Test) mocks)
        {
            return new OptimizerExperiment(mocks.Source.Object, mocks.Benchmark.Object, mocks.Trainer.Object, new WeightSnapshotter());
        }

        // ------------------------------------------------

        private static void AssertRunThrows(Action<OptimizerExperimentOptions> change)
        {
            var options = Small();

            change(options);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Build(Mocks()).Run(options, new Random(1)));
        }

        // ------------------------------------------------

        private static OptimizerExperimentOptions OptionsWith(Action<OptimizerExperimentOptions> change)
        {
            var options = Small();

            change(options);

            return options;
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTaskSource_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperiment(null!, new Mock<IOptimizerBenchmark>().Object, new Mock<ILearnedOptimizerTrainer>().Object, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullBenchmark_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperiment(new Mock<IOptimizerTaskSource>().Object, null!, new Mock<ILearnedOptimizerTrainer>().Object, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperiment(new Mock<IOptimizerTaskSource>().Object, new Mock<IOptimizerBenchmark>().Object, null!, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperiment(new Mock<IOptimizerTaskSource>().Object, new Mock<IOptimizerBenchmark>().Object, new Mock<ILearnedOptimizerTrainer>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullOptions_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(Mocks()).Run(null!, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullRandom_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(Mocks()).Run(Small(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullSgdRates_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(Mocks()).Run(OptionsWith(o => o.SgdRates = null!), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullAdamRates_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(Mocks()).Run(OptionsWith(o => o.AdamRates = null!), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullLearnedOptions_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(Mocks()).Run(OptionsWith(o => o.Learned = null!), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NoSgdRates_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Build(Mocks()).Run(OptionsWith(o => o.SgdRates = new double[0]), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NoAdamRates_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Build(Mocks()).Run(OptionsWith(o => o.AdamRates = new double[0]), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadTrainingTasks_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.TrainingTasks = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadTestTasks_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.TestTasks = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadSteps_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.Steps = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_AsksForTheTrainingAndTestProblems()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            mocks.Source.Verify(s => s.Create(It.IsAny<Random>(), 2), Times.Once);
            mocks.Source.Verify(s => s.Create(It.IsAny<Random>(), 3), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_GivesEachBaselineTheBestRateFromItsListOnTheTrainingProblems()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            var result = Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            Assert.AreEqual(1.0, result.Scores[0].LearningRate);
            Assert.AreEqual(0.2, result.Scores[1].LearningRate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_ScoresSgdThenAdamThenTheLearnedOptimizer()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            var result = Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "SGD", "Adam", "Learned" }, result.Scores.Select(score => score.Name).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 2, 1 }, result.Scores.Select(score => score.MemoryPerWeight).ToArray());
            Assert.IsNull(result.Scores[2].LearningRate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_ScoresEachOptimizerOnTheTrainingAndTheTestProblems()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            var result = Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            Assert.AreEqual(0.15, result.Scores[0].TrainingLoss, 0.0000001);
            Assert.AreEqual(0.10, result.Scores[0].TestLoss, 0.0000001);
            Assert.AreEqual(0.15, result.Scores[1].TrainingLoss, 0.0000001);
            Assert.AreEqual(0.10, result.Scores[1].TestLoss, 0.0000001);
            Assert.AreEqual(0.35, result.Scores[2].TrainingLoss, 0.0000001);
            Assert.AreEqual(0.30, result.Scores[2].TestLoss, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_TrainsTheLearnedOptimizerOnTheTrainingProblemsAndPassesOnTheProgressReport()
        {
            // -------
            // Arrange

            var mocks = Mocks();
            var options = Small();
            Action<int, double> progress = (generation, loss) => { };

            // ---
            // Act

            var result = Build(mocks).Run(options, new Random(1), progress);

            // ------
            // Assert

            mocks.Trainer.Verify(t => t.Train(mocks.Training, 7, options.Learned, It.IsAny<Random>(), progress), Times.Once);
            Assert.AreEqual(0.8, result.Learned.FinalLoss);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_GivesEachScoreAWayToMakeItsOptimizer()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            var result = Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            var sgd = (SgdOptimizer)result.Scores[0].CreateOptimizer();
            var adam = (AdamOptimizer)result.Scores[1].CreateOptimizer();

            Assert.AreEqual(1.0, sgd.LearningRate);
            Assert.AreEqual(0.2, adam.LearningRate);
            Assert.IsInstanceOfType<LearnedOptimizer>(result.Scores[2].CreateOptimizer());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_ReturnsTheTestProblems()
        {
            // -------
            // Arrange

            var mocks = Mocks();

            // ---
            // Act

            var result = Build(mocks).Run(Small(), new Random(1));

            // ------
            // Assert

            Assert.AreSame(mocks.Test, result.TestTasks);
        }
    }
}
