#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastTrainer class.
    /// </summary>

    [TestClass]
    public class ForecastTrainerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastTrainer(null!, new Mock<IWeightInitializer>().Object));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullInitializer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastTrainer(new Mock<ITrainer>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_ScalesTheLessonsAndPassesThemToTheTrainer()
        {
            // -------
            // Arrange

            var trainer = new Mock<ITrainer>();
            var sut = new ForecastTrainer(trainer.Object, new RandomWeightInitializer(new Random(1)));
            var examples = new List<ForecastExample> { Example(0, 0.01, [1, 10]), Example(1, 0.03, [3, 20]), Example(2, 0.05, [5, 30]) };
            var expected = new TrainingResult(3, 0.1, [0.5, 0.2, 0.1]);
            INeuralNetwork? seenNetwork = null;
            IReadOnlyList<TrainingSample>? seenSamples = null;
            TrainingOptions? seenOptions = null;
            var options = new ForecastOptions { HiddenCount = 4, Epochs = 7, LearningRate = 0.02 };

            // ----------
            // Mock Setup

            trainer.Setup(t => t.Train(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>(), It.IsAny<TrainingOptions>()))
                .Callback<INeuralNetwork, IReadOnlyList<TrainingSample>, TrainingOptions>((n, s, o) => { seenNetwork = n; seenSamples = s; seenOptions = o; })
                .Returns(expected);

            // ---
            // Act

            var outcome = sut.Train(examples, 5, options);

            // ------
            // Assert

            Assert.AreSame(expected, outcome.Result);
            Assert.AreEqual(5, outcome.Model.Horizon);
            Assert.AreSame(seenNetwork, outcome.Model.Network);
            Assert.AreEqual(2, seenNetwork!.InputCount);
            Assert.AreEqual(1, seenNetwork.OutputCount);
            Assert.AreEqual(7, seenOptions!.Epochs);
            Assert.AreEqual(0.02, seenOptions.LearningRate);
            Assert.HasCount(3, seenSamples!);

            // Scaled lessons have a mean of 0 in every input and in the target.

            Assert.AreEqual(0.0, seenSamples.Average(s => s.Inputs[0]), 1e-9);
            Assert.AreEqual(0.0, seenSamples.Average(s => s.Inputs[1]), 1e-9);
            Assert.AreEqual(0.0, seenSamples.Average(s => s.Targets[0]), 1e-9);
            Assert.AreEqual(3.0, outcome.Model.InputScaler.Means[0], 1e-9);
            Assert.AreEqual(0.03, outcome.Model.TargetScaler.Means[0], 1e-9);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_PassesTheProgressCallbackOn()
        {
            // -------
            // Arrange

            var trainer = new Mock<ITrainer>();
            var sut = new ForecastTrainer(trainer.Object, new RandomWeightInitializer(new Random(1)));
            var examples = new List<ForecastExample> { Example(0), Example(1) };
            TrainingOptions? seenOptions = null;
            Func<int, double, bool> callback = (epoch, loss) => true;
            var options = new ForecastOptions { EpochCompleted = callback };

            // ----------
            // Mock Setup

            trainer.Setup(t => t.Train(It.IsAny<INeuralNetwork>(), It.IsAny<IReadOnlyList<TrainingSample>>(), It.IsAny<TrainingOptions>()))
                .Callback<INeuralNetwork, IReadOnlyList<TrainingSample>, TrainingOptions>((n, s, o) => seenOptions = o)
                .Returns(new TrainingResult(1, 0.1, [0.1]));

            // ---
            // Act

            sut.Train(examples, 1, options);

            // ------
            // Assert

            Assert.AreSame(callback, seenOptions!.EpochCompleted);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NoLessons_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastTrainer(new Mock<ITrainer>().Object, new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Train([], 1, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullLessons_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastTrainer(new Mock<ITrainer>().Object, new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Train(null!, 1, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullOptions_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastTrainer(new Mock<ITrainer>().Object, new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Train([Example(0)], 1, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_HorizonBelowOne_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastTrainer(new Mock<ITrainer>().Object, new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Train([Example(0)], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NoHiddenNeurons_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastTrainer(new Mock<ITrainer>().Object, new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Train([Example(0)], 1, new ForecastOptions { HiddenCount = 0 }));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
