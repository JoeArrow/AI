#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Moq;

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the Trainer class.
    /// </summary>

    [TestClass]
    public class TrainerTests
    {
        private const double Tolerance = 0.0000001;

        // ----------------------------------------------------

        private static Trainer CreateTrainer(int seed)
        {
            return new Trainer(new MeanSquaredErrorLoss(), new Random(seed));
        }

        // ----------------------------------------------------

        private static INeuralNetwork CreateNetwork(int seed)
        {
            return new NeuralNetwork(new[] { 2, 4, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(seed)));
        }

        // ----------------------------------------------------

        private static List<TrainingSample> CreateTwoSamples()
        {
            return new List<TrainingSample>
            {
                new TrainingSample(new[] { 1.0 }, new[] { 1.0 }),
                new TrainingSample(new[] { 2.0 }, new[] { 0.0 })
            };
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullDependencies_Throw()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new Trainer(null!, new Random(1)));
            Assert.ThrowsExactly<ArgumentNullException>(() => new Trainer(new MeanSquaredErrorLoss(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullArguments_Throw()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(1);
            var network = CreateNetwork(1);
            var options = new TrainingOptions();
            var samples = PointSamples.BuildGrid();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => trainer.Train(null!, samples, options));
            Assert.ThrowsExactly<ArgumentNullException>(() => trainer.Train(network, (IReadOnlyList<TrainingSample>)null!, options));
            Assert.ThrowsExactly<ArgumentNullException>(() => trainer.Train(network, samples, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NoSamples_Throws()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(1);
            var network = CreateNetwork(1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => trainer.Train(network, new List<TrainingSample>(), new TrainingOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_InvalidOptions_Throw()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(1);
            var network = CreateNetwork(1);
            var samples = PointSamples.BuildGrid();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => trainer.Train(network, samples, new TrainingOptions { Epochs = 0 }));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => trainer.Train(network, samples, new TrainingOptions { LearningRate = 0.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_Mocks_LearnsFromEverySampleInEveryEpoch()
        {
            // -------
            // Arrange

            var samples = CreateTwoSamples();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var options = new TrainingOptions { Epochs = 3, LearningRate = 0.3 };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            var result = trainer.Train(network.Object, samples, options);

            // ------
            // Assert

            network.Verify(n => n.Predict(It.IsAny<double[]>()), Times.Exactly(6));
            loss.Verify(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>()), Times.Exactly(6));
            network.Verify(n => n.Backpropagate(It.Is<double[]>(g => g.SequenceEqual(new[] { 0.1 })), 0.3), Times.Exactly(6));

            Assert.AreEqual(3, result.EpochsRun);
            Assert.AreEqual(3, result.LossHistory.Count);
            Assert.AreEqual(0.25, result.FinalLoss, Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_Mocks_VisitsEverySampleOncePerEpoch()
        {
            // -------
            // Arrange

            var seen = new List<double>();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            var samples = new List<TrainingSample>
            {
                new TrainingSample(new[] { 1.0 }, new[] { 1.0 }),
                new TrainingSample(new[] { 2.0 }, new[] { 1.0 }),
                new TrainingSample(new[] { 3.0 }, new[] { 1.0 })
            };
            ITrainer trainer = new Trainer(loss.Object, new Random(1));

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>()))
                   .Callback<double[]>(inputs => seen.Add(inputs[0]))
                   .Returns(new[] { 0.5 });

            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            trainer.Train(network.Object, samples, new TrainingOptions { Epochs = 2 });

            // ------
            // Assert

            Assert.AreEqual(2, seen.Count(v => v == 1.0));
            Assert.AreEqual(2, seen.Count(v => v == 2.0));
            Assert.AreEqual(2, seen.Count(v => v == 3.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_Mocks_StopsWhenTargetLossReached()
        {
            // -------
            // Arrange

            var samples = CreateTwoSamples();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.0);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.0 });

            // ---
            // Act

            var result = trainer.Train(network.Object, samples, new TrainingOptions { Epochs = 50, TargetLoss = 0.1 });

            // ------
            // Assert

            Assert.AreEqual(1, result.EpochsRun);
            network.Verify(n => n.Predict(It.IsAny<double[]>()), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochCompleted_ReportsEachEpochAndItsLoss()
        {
            // -------
            // Arrange

            var epochs = new List<int>();
            var losses = new List<double>();
            var samples = CreateTwoSamples();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var options = new TrainingOptions { Epochs = 3, EpochCompleted = (epoch, averageLoss) => { epochs.Add(epoch); losses.Add(averageLoss); return true; } };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            trainer.Train(network.Object, samples, options);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, epochs);
            CollectionAssert.AreEqual(new[] { 0.25, 0.25, 0.25 }, losses);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochCompleted_ReturningFalseStopsTraining()
        {
            // -------
            // Arrange

            var samples = CreateTwoSamples();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var options = new TrainingOptions { Epochs = 10, EpochCompleted = (epoch, averageLoss) => epoch < 2 };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            var result = trainer.Train(network.Object, samples, options);

            // ------
            // Assert

            Assert.AreEqual(2, result.EpochsRun);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochCompleted_IsCalledWhenTargetLossIsReached()
        {
            // -------
            // Arrange

            var epochs = new List<int>();
            var samples = CreateTwoSamples();
            var loss = new Mock<ILossFunction>();
            var network = new Mock<INeuralNetwork>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var options = new TrainingOptions { Epochs = 10, TargetLoss = 0.1, EpochCompleted = (epoch, averageLoss) => { epochs.Add(epoch); return true; } };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.0);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.0 });

            // ---
            // Act

            trainer.Train(network.Object, samples, options);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1 }, epochs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_PointRule_LossFalls()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(42);
            var network = CreateNetwork(42);
            var samples = PointSamples.BuildGrid();

            // ---
            // Act

            var result = trainer.Train(network, samples, new TrainingOptions { Epochs = 300 });

            // ------
            // Assert

            Assert.AreEqual(300, result.EpochsRun);
            Assert.IsTrue(result.FinalLoss < 0.05);
            Assert.IsTrue(result.LossHistory[299] < result.LossHistory[0]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_PointRule_ClassifiesPointsOnEachSide()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(42);
            var network = CreateNetwork(42);
            var samples = PointSamples.BuildGrid();

            // ---
            // Act

            trainer.Train(network, samples, new TrainingOptions { Epochs = 300 });

            // ------
            // Assert

            Assert.AreEqual(1, network.Classify(new[] { 0.8, 0.8 }));
            Assert.AreEqual(0, network.Classify(new[] { -0.8, -0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_TargetLoss_StopsBeforeTheEpochLimit()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(42);
            var network = CreateNetwork(42);
            var samples = PointSamples.BuildGrid();

            // ---
            // Act

            var result = trainer.Train(network, samples, new TrainingOptions { Epochs = 5000, TargetLoss = 0.1 });

            // ------
            // Assert

            Assert.IsTrue(result.EpochsRun < 5000);
            Assert.IsTrue(result.FinalLoss <= 0.1);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_SameSeeds_GiveIdenticalResults()
        {
            // -------
            // Arrange

            var samples = PointSamples.BuildGrid();
            var options = new TrainingOptions { Epochs = 20 };

            // ---
            // Act

            var first = CreateTrainer(5).Train(CreateNetwork(5), samples, options);
            var second = CreateTrainer(5).Train(CreateNetwork(5), samples, options);

            // ------
            // Assert

            CollectionAssert.AreEqual(first.LossHistory.ToArray(), second.LossHistory.ToArray());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_CalledAgain_KeepsWhatWasAlreadyLearned()
        {
            // -------
            // Arrange

            var trainer = CreateTrainer(42);
            var network = CreateNetwork(42);
            var samples = PointSamples.BuildGrid();
            trainer.Train(network, samples, new TrainingOptions { Epochs = 300 });

            // ---
            // Act

            var second = trainer.Train(network, samples, new TrainingOptions { Epochs = 1 });

            // ------
            // Assert

            // A brand new network would start near 0.25. The second run starts where the first stopped.

            Assert.IsTrue(second.LossHistory[0] < 0.05);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochSamples_IsAskedForOncePerEpoch()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            var loss = new Mock<ILossFunction>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var calls = 0;
            var samples = CreateTwoSamples();
            var options = new TrainingOptions { Epochs = 4 };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            trainer.Train(network.Object, () => { calls++; return samples; }, options);

            // ------
            // Assert

            Assert.AreEqual(4, calls);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochSamples_CanDifferFromEpochToEpoch()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            var loss = new Mock<ILossFunction>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var one = new List<TrainingSample> { CreateTwoSamples()[0] };
            var two = CreateTwoSamples();
            var batches = new Queue<List<TrainingSample>>(new[] { one, two, one });
            var options = new TrainingOptions { Epochs = 3 };

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.5 });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);
            loss.Setup(l => l.Derivative(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new[] { 0.1 });

            // ---
            // Act

            trainer.Train(network.Object, () => batches.Dequeue(), options);

            // ------
            // Assert

            // 1 + 2 + 1 samples were met across the three epochs.

            network.Verify(n => n.Predict(It.IsAny<double[]>()), Times.Exactly(4));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EpochSamples_EmptyEpoch_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            var loss = new Mock<ILossFunction>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));
            var options = new TrainingOptions { Epochs = 2 };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => trainer.Train(network.Object, () => new List<TrainingSample>(), options));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_NullEpochSamples_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            var loss = new Mock<ILossFunction>();
            ITrainer trainer = new Trainer(loss.Object, new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => trainer.Train(network.Object, (Func<IReadOnlyList<TrainingSample>>)null!, new TrainingOptions()));
        }
    }
}
