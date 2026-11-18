#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Moq;

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the IncrementalLearner class.
    /// </summary>

    [TestClass]
    public class IncrementalLearnerTests
    {
        private static TrainingSample CreateSample(double input)
        {
            return new TrainingSample(new[] { input }, new[] { 1.0 });
        }

        private static TrainingResult CreateResult()
        {
            return new TrainingResult(1, 0.5, new[] { 0.5 });
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullDependencies_Throw()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new IncrementalLearner(new Mock<ITrainer>().Object, null!));
            Assert.ThrowsExactly<ArgumentNullException>(() => new IncrementalLearner(null!, new Mock<ISampleMemory>().Object));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_InvalidArguments_Throw()
        {
            // -------
            // Arrange

            var options = new TrainingOptions();
            var network = new Mock<INeuralNetwork>().Object;
            var samples = new List<TrainingSample> { CreateSample(1.0) };
            IIncrementalLearner learner = new IncrementalLearner(new Mock<ITrainer>().Object, new Mock<ISampleMemory>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => learner.Learn(null!, samples, 0, options));
            Assert.ThrowsExactly<ArgumentNullException>(() => learner.Learn(network, null!, 0, options));
            Assert.ThrowsExactly<ArgumentNullException>(() => learner.Learn(network, samples, 0, null!));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => learner.Learn(network, samples, -1, options));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_TrainsNewSamplesAlongsideReplayedOnes()
        {
            // -------
            // Arrange

            var fresh = CreateSample(1.0);
            var older = CreateSample(2.0);
            var trainer = new Mock<ITrainer>();
            var options = new TrainingOptions();
            var memory = new Mock<ISampleMemory>();
            IReadOnlyList<TrainingSample>? batch = null;
            var network = new Mock<INeuralNetwork>().Object;
            IIncrementalLearner learner = new IncrementalLearner(trainer.Object, memory.Object);

            // ----------
            // Mock Setup

            memory.Setup(m => m.Sample(1)).Returns(new List<TrainingSample> { older });

            trainer.Setup(t => t.Train(network, It.IsAny<Func<IReadOnlyList<TrainingSample>>>(), options))
                   .Callback<INeuralNetwork, Func<IReadOnlyList<TrainingSample>>, TrainingOptions>((n, s, o) => batch = s())
                   .Returns(CreateResult());

            // ---
            // Act

            learner.Learn(network, new List<TrainingSample> { fresh }, 1, options);

            // ------
            // Assert

            Assert.IsNotNull(batch);
            Assert.AreEqual(2, batch.Count);
            Assert.AreSame(fresh, batch[0]);
            Assert.AreSame(older, batch[1]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_RemembersTheNewSamplesAfterTraining()
        {
            // -------
            // Arrange

            var fresh = CreateSample(1.0);
            var calls = new List<string>();
            var trainer = new Mock<ITrainer>();
            var memory = new Mock<ISampleMemory>();
            var network = new Mock<INeuralNetwork>().Object;
            IIncrementalLearner learner = new IncrementalLearner(trainer.Object, memory.Object);

            // ----------
            // Mock Setup

            memory.Setup(m => m.Sample(0)).Returns(new List<TrainingSample>());
            memory.Setup(m => m.Add(fresh)).Callback(() => calls.Add("remember"));

            trainer.Setup(t => t.Train(network, It.IsAny<Func<IReadOnlyList<TrainingSample>>>(), It.IsAny<TrainingOptions>()))
                   .Callback(() => calls.Add("train"))
                   .Returns(CreateResult());

            // ---
            // Act

            learner.Learn(network, new List<TrainingSample> { fresh }, 0, new TrainingOptions());

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "train", "remember" }, calls);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_ReturnsTheTrainersResult()
        {
            // -------
            // Arrange

            var expected = CreateResult();
            var trainer = new Mock<ITrainer>();
            var memory = new Mock<ISampleMemory>();
            var network = new Mock<INeuralNetwork>().Object;
            IIncrementalLearner learner = new IncrementalLearner(trainer.Object, memory.Object);

            // ----------
            // Mock Setup

            memory.Setup(m => m.Sample(0)).Returns(new List<TrainingSample>());
            trainer.Setup(t => t.Train(network, It.IsAny<Func<IReadOnlyList<TrainingSample>>>(), It.IsAny<TrainingOptions>())).Returns(expected);

            // ---
            // Act

            var actual = learner.Learn(network, new List<TrainingSample> { CreateSample(1.0) }, 0, new TrainingOptions());

            // ------
            // Assert

            Assert.AreSame(expected, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnNewClass_GrowsTheNetworkThenUpdatesMemoryThenLearns()
        {
            // -------
            // Arrange

            var calls = new List<string>();
            var trainer = new Mock<ITrainer>();
            var memory = new Mock<ISampleMemory>();
            var network = new Mock<INeuralNetwork>();
            var initializer = new Mock<IWeightInitializer>().Object;
            IIncrementalLearner learner = new IncrementalLearner(trainer.Object, memory.Object);

            // ----------
            // Mock Setup

            network.Setup(n => n.AddOutput(initializer)).Callback(() => calls.Add("grow"));
            memory.Setup(m => m.AddClass()).Callback(() => calls.Add("update memory"));
            memory.Setup(m => m.Sample(0)).Returns(new List<TrainingSample>());

            trainer.Setup(t => t.Train(network.Object, It.IsAny<Func<IReadOnlyList<TrainingSample>>>(), It.IsAny<TrainingOptions>()))
                   .Callback(() => calls.Add("train"))
                   .Returns(CreateResult());

            // ---
            // Act

            learner.LearnNewClass(network.Object, initializer, new List<TrainingSample> { CreateSample(1.0) }, 0, new TrainingOptions());

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "grow", "update memory", "train" }, calls);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnNewClass_NullArguments_Throw()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>().Object;
            var initializer = new Mock<IWeightInitializer>().Object;
            var samples = new List<TrainingSample> { CreateSample(1.0) };
            IIncrementalLearner learner = new IncrementalLearner(new Mock<ITrainer>().Object, new Mock<ISampleMemory>().Object);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => learner.LearnNewClass(network, null!, samples, 0, new TrainingOptions()));
            Assert.ThrowsExactly<ArgumentNullException>(() => learner.LearnNewClass(null!, initializer, samples, 0, new TrainingOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Learn_ChoosesTheReplayedSamplesAgainForEveryEpoch()
        {
            // -------
            // Arrange

            var fresh = CreateSample(1.0);
            var first = CreateSample(2.0);
            var second = CreateSample(3.0);
            var trainer = new Mock<ITrainer>();
            var memory = new Mock<ISampleMemory>();
            var batches = new List<IReadOnlyList<TrainingSample>>();
            var network = new Mock<INeuralNetwork>().Object;
            IIncrementalLearner learner = new IncrementalLearner(trainer.Object, memory.Object);

            // ----------
            // Mock Setup

            memory.SetupSequence(m => m.Sample(1))
                  .Returns(new List<TrainingSample> { first })
                  .Returns(new List<TrainingSample> { second });

            trainer.Setup(t => t.Train(network, It.IsAny<Func<IReadOnlyList<TrainingSample>>>(), It.IsAny<TrainingOptions>()))
                   .Callback<INeuralNetwork, Func<IReadOnlyList<TrainingSample>>, TrainingOptions>((n, s, o) => { batches.Add(s()); batches.Add(s()); })
                   .Returns(CreateResult());

            // ---
            // Act

            learner.Learn(network, new List<TrainingSample> { fresh }, 1, new TrainingOptions());

            // ------
            // Assert

            Assert.AreEqual(2, batches.Count);
            Assert.AreSame(fresh, batches[0][0]);
            Assert.AreSame(fresh, batches[1][0]);
            Assert.AreSame(first, batches[0][1]);
            Assert.AreSame(second, batches[1][1]);
            memory.Verify(m => m.Sample(1), Times.Exactly(2));
        }
    }
}
