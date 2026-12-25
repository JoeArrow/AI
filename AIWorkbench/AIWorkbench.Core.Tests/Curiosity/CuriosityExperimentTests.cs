#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the CuriosityExperiment class.
    /// </summary>

    [TestClass]
    public class CuriosityExperimentTests
    {
        private static CuriosityTask BuildTask(string name)
        {
            var network = new Mock<INeuralNetwork>();

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });

            var samples = new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };

            return new CuriosityTask(name, network.Object, () => samples, samples);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityExperiment(null!, new Mock<ILossFunction>().Object));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLossFunction_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityExperiment(new Mock<ITrainer>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_PracticesTheChosenTaskAndRecordsItsGain()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A"), BuildTask("B") };
            var options = new CuriosityOptions { Rounds = 3, EpochsPerBurst = 7, LearningRate = 0.25 };

            // ----------
            // Mock Setup

            var trainer = new Mock<ITrainer>();
            var loss = new Mock<ILossFunction>();
            var chooser = new Mock<ITaskChooser>();
            var tracker = new Mock<ILearningProgressTracker>();

            tracker.Setup(t => t.Scores).Returns(new[] { 1.0, 1.0 });
            chooser.SetupSequence(c => c.Choose(It.IsAny<IReadOnlyList<double>>())).Returns(1).Returns(0).Returns(1);
            loss.SetupSequence(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>()))
                .Returns(0.5).Returns(0.3)
                .Returns(0.4).Returns(0.4)
                .Returns(0.9).Returns(0.6)
                .Returns(0.11).Returns(0.22);

            // ---
            // Act

            ICuriosityExperiment experiment = new CuriosityExperiment(trainer.Object, loss.Object);

            var result = experiment.Run(tasks, chooser.Object, tracker.Object, options);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1, 0, 1 }, result.Choices.ToArray());
            CollectionAssert.AreEqual(new[] { "A", "B" }, result.TaskNames.ToArray());
            CollectionAssert.AreEqual(new[] { 0.11, 0.22 }, result.FinalLosses.ToArray());

            trainer.Verify(t => t.Train(tasks[1].Network, tasks[1].TrainingSamples, It.Is<TrainingOptions>(o => o.Epochs == 7 && o.LearningRate == 0.25)), Times.Exactly(2));
            trainer.Verify(t => t.Train(tasks[0].Network, tasks[0].TrainingSamples, It.IsAny<TrainingOptions>()), Times.Once);
            tracker.Verify(t => t.Record(1, It.Is<double>(g => Math.Abs(g - 0.2) < 0.0000001)), Times.Once);
            tracker.Verify(t => t.Record(0, It.Is<double>(g => Math.Abs(g) < 0.0000001)), Times.Once);
            tracker.Verify(t => t.Record(1, It.Is<double>(g => Math.Abs(g - 0.3) < 0.0000001)), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(-1)]
        [DataRow(1)]
        public void Run_ChooserReturnsNotATask_Throws(int index)
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };

            // ----------
            // Mock Setup

            var chooser = new Mock<ITaskChooser>();
            var tracker = new Mock<ILearningProgressTracker>();

            tracker.Setup(t => t.Scores).Returns(new[] { 1.0 });
            chooser.Setup(c => c.Choose(It.IsAny<IReadOnlyList<double>>())).Returns(index);

            // ---
            // Act

            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------
            // Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => experiment.Run(tasks, chooser.Object, tracker.Object, new CuriosityOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullTasks_Throws()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.Run(null!, new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NoTasks_Throws()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => experiment.Run(new List<CuriosityTask>(), new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullChooser_Throws()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.Run(tasks, null!, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullTracker_Throws()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.Run(tasks, new Mock<ITaskChooser>().Object, null!, new CuriosityOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Run_NullOptions_Throws()
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.Run(tasks, new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void Run_InvalidRounds_Throws(int rounds)
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => experiment.Run(tasks, new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions { Rounds = rounds }));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void Run_InvalidEpochsPerBurst_Throws(int epochs)
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => experiment.Run(tasks, new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions { EpochsPerBurst = epochs }));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-0.5)]
        public void Run_InvalidLearningRate_Throws(double rate)
        {
            // -------
            // Arrange

            var tasks = new List<CuriosityTask> { BuildTask("A") };
            ICuriosityExperiment experiment = new CuriosityExperiment(new Mock<ITrainer>().Object, new Mock<ILossFunction>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => experiment.Run(tasks, new Mock<ITaskChooser>().Object, new Mock<ILearningProgressTracker>().Object, new CuriosityOptions { LearningRate = rate }));
        }
    }
}
