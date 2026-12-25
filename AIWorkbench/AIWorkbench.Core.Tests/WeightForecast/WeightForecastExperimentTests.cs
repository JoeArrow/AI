#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;
using Moq;

namespace AIWorkbench.Core.Tests.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WeightForecastExperiment class.
    /// </summary>

    [TestClass]
    public class WeightForecastExperimentTests
    {
        private static readonly IReadOnlyList<TrainingSample> Samples = new List<TrainingSample>
        {
            new TrainingSample(new[] { 0.9, 0.1 }, new[] { 1.0 }),
            new TrainingSample(new[] { 0.1, 0.9 }, new[] { 0.0 })
        };

        // ------------------------------------------------

        private static WeightForecastExperiment Build(Mock<ITrainer> trainer, Mock<ILossFunction> loss)
        {
            return new WeightForecastExperiment(trainer.Object, loss.Object, new WeightSnapshotter());
        }

        // ------------------------------------------------

        private static WeightForecastOptions Small()
        {
            return new WeightForecastOptions { EarlyEpochs = 4, LateEpochs = 9, LearningRate = 0.25, TrainingRuns = 3, TestRuns = 2, ForecasterHiddenSize = 5, ForecasterEpochs = 6, ForecasterLearningRate = 0.75 };
        }

        // ------------------------------------------------

        private static void AssertRunThrows(Action<WeightForecastOptions> change)
        {
            var options = Small();

            change(options);

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Run(Samples, options, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastExperiment(null!, new Mock<ILossFunction>().Object, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLossFunction_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastExperiment(new Mock<ITrainer>().Object, null!, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullSamples_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Run(null!, Small(), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullOptions_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Run(Samples, null!, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullRandom_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Run(Samples, Small(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullLayerSizes_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());
            var options = Small();

            options.LayerSizes = null!;

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Run(Samples, options, new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NoSamples_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<ITrainer>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Run(new List<TrainingSample>(), Small(), new Random(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadEarlyEpochs_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.EarlyEpochs = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadLateEpochsNotAfterEarlyEpochs_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.LateEpochs = o.EarlyEpochs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadLearningRate_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.LearningRate = 0.0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadTrainingRuns_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.TrainingRuns = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadTestRuns_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.TestRuns = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadForecasterHiddenSize_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.ForecasterHiddenSize = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadForecasterEpochs_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.ForecasterEpochs = 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_BadForecasterLearningRate_Throws()
        {
            // ------------
            // Act & Assert

            AssertRunThrows(o => o.ForecasterLearningRate = 0.0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_TrainsEachNetworkEarlyThenLate_AndTheForecasterOnce()
        {
            // -------
            // Arrange

            var options = Small();

            // ----------
            // Mock Setup

            var trainer = new Mock<ITrainer>();
            var loss = new Mock<ILossFunction>();
            var calls = new List<TrainingOptions>();

            trainer.Setup(t => t.Train(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>(), It.IsAny<TrainingOptions>()))
                .Callback<INeuralNetwork, IReadOnlyList<TrainingSample>, TrainingOptions>((network, samples, trainingOptions) => calls.Add(trainingOptions));
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);

            // ---
            // Act

            Build(trainer, loss).Run(Samples, options, new Random(1));

            // ------
            // Assert

            // Five networks, each trained for 4 epochs and then 5 more, then the forecaster.

            Assert.AreEqual(11, calls.Count);
            Assert.AreEqual(5, calls.Count(call => call.Epochs == 4 && call.LearningRate == 0.25));
            Assert.AreEqual(5, calls.Count(call => call.Epochs == 5 && call.LearningRate == 0.25));
            Assert.AreEqual(1, calls.Count(call => call.Epochs == 6 && call.LearningRate == 0.75));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_GivesTheForecasterOneLessonPerTrainingRun()
        {
            // -------
            // Arrange

            var options = Small();

            // ----------
            // Mock Setup

            var trainer = new Mock<ITrainer>();
            var loss = new Mock<ILossFunction>();
            var lessons = new List<IReadOnlyList<TrainingSample>>();

            trainer.Setup(t => t.Train(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>(), It.IsAny<TrainingOptions>()))
                .Callback<INeuralNetwork, IReadOnlyList<TrainingSample>, TrainingOptions>((network, samples, trainingOptions) => lessons.Add(samples));
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);

            // ---
            // Act

            Build(trainer, loss).Run(Samples, options, new Random(1));

            // ------
            // Assert

            var forecasterLessons = lessons[lessons.Count - 1];

            // The mock trainer changes nothing, so the weights never move and every target says no change.

            Assert.AreEqual(3, forecasterLessons.Count);
            Assert.IsTrue(forecasterLessons.All(lesson => lesson.Inputs.Length == 13 && lesson.Targets.Length == 13));
            Assert.IsTrue(forecasterLessons.All(lesson => lesson.Targets.All(target => target == 0.5)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_AveragesTheLossOverTheTestRuns()
        {
            // -------
            // Arrange

            var options = Small();

            // ----------
            // Mock Setup

            var trainer = new Mock<ITrainer>();
            var loss = new Mock<ILossFunction>();

            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);

            // ---
            // Act

            var result = Build(trainer, loss).Run(Samples, options, new Random(1));

            // ------
            // Assert

            Assert.AreEqual(2, result.TestRuns);
            Assert.AreEqual(0.25, result.EarlyLoss, 0.0000001);
            Assert.AreEqual(0.25, result.ForecastLoss, 0.0000001);
            Assert.AreEqual(0.25, result.TrainedLoss, 0.0000001);

            // Two test networks, three weight sets each, two samples each.

            loss.Verify(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>()), Times.Exactly(12));
        }
    }
}
