#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Scaling;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastLearner class.
    /// </summary>

    [TestClass]
    public class ForecastLearnerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLearner_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLearner(null!, new Mock<ISampleMemory>().Object));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullMemory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLearner(new Mock<IIncrementalLearner>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_ScalesWithTheModelsOwnScalers_AndPassesTheSettingsOn()
        {
            // -------
            // Arrange

            var learner = new Mock<IIncrementalLearner>();
            var sut = new ForecastLearner(learner.Object, new Mock<ISampleMemory>().Object);
            var network = new Mock<INeuralNetwork>();
            var model = new Mock<IForecastModel>();
            var expected = new TrainingResult(2, 0.1, [0.2, 0.1]);
            var options = new ForecastOptions { Epochs = 7, LearningRate = 0.02 };

            // ----------
            // Mock Setup

            model.SetupGet(m => m.Network).Returns(network.Object);
            model.SetupGet(m => m.InputScaler).Returns(new Standardizer([10.0], [2.0]));
            model.SetupGet(m => m.TargetScaler).Returns(new Standardizer([0.01], [0.02]));
            learner.Setup(l => l.Learn(
                    network.Object,
                    It.Is<IReadOnlyList<TrainingSample>>(s => s.Count == 1 && Math.Abs(s[0].Inputs[0] - 2.0) < 1e-12 && Math.Abs(s[0].Targets[0] - 2.0) < 1e-12),
                    5,
                    It.Is<TrainingOptions>(o => o.Epochs == 7 && o.LearningRate == 0.02)))
                .Returns(expected);

            // ---
            // Act

            var result = sut.Learn(model.Object, [Example(0, 0.05, [14.0])], 5, options);

            // ------
            // Assert

            // 14 scales to (14 - 10) / 2 = 2 and 0.05 to (0.05 - 0.01) / 0.02 = 2.

            Assert.AreSame(expected, result);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_NoLessons_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastLearner(new Mock<IIncrementalLearner>().Object, new Mock<ISampleMemory>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Learn(new Mock<IForecastModel>().Object, [], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_NegativeReplayCount_Throws()
        {
            // -------
            // Arrange

            var sut = new ForecastLearner(new Mock<IIncrementalLearner>().Object, new Mock<ISampleMemory>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Learn(new Mock<IForecastModel>().Object, [Example(0)], -1, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_NullArguments_Throw()
        {
            // -------
            // Arrange

            var sut = new ForecastLearner(new Mock<IIncrementalLearner>().Object, new Mock<ISampleMemory>().Object);
            var model = new Mock<IForecastModel>().Object;

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Learn(null!, [Example(0)], 0, new ForecastOptions()));
            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Learn(model, null!, 0, new ForecastOptions()));
            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Learn(model, [Example(0)], 0, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Remember_AddsEveryScaledLessonToMemory()
        {
            // -------
            // Arrange

            var memory = new Mock<ISampleMemory>();
            var sut = new ForecastLearner(new Mock<IIncrementalLearner>().Object, memory.Object);
            var network = new Mock<INeuralNetwork>();
            var model = new Mock<IForecastModel>();

            // ----------
            // Mock Setup

            model.SetupGet(m => m.Network).Returns(network.Object);
            model.SetupGet(m => m.InputScaler).Returns(new Standardizer([10.0], [2.0]));
            model.SetupGet(m => m.TargetScaler).Returns(new Standardizer([0.01], [0.02]));

            // ---
            // Act

            sut.Remember(model.Object, [Example(0, 0.05, [14.0]), Example(1, 0.01, [10.0])]);

            // ------
            // Assert

            memory.Verify(m => m.Add(It.Is<TrainingSample>(s => Math.Abs(s.Inputs[0] - 2.0) < 1e-12 && Math.Abs(s.Targets[0] - 2.0) < 1e-12)), Times.Once);
            memory.Verify(m => m.Add(It.Is<TrainingSample>(s => Math.Abs(s.Inputs[0]) < 1e-12 && Math.Abs(s.Targets[0]) < 1e-12)), Times.Once);
            memory.Verify(m => m.Add(It.IsAny<TrainingSample>()), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Remember_NullArguments_Throw()
        {
            // -------
            // Arrange

            var sut = new ForecastLearner(new Mock<IIncrementalLearner>().Object, new Mock<ISampleMemory>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Remember(null!, [Example(0)]));
            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Remember(new Mock<IForecastModel>().Object, null!));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
