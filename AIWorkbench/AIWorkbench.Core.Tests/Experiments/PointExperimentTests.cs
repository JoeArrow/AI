#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;
using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Loss;

namespace AIWorkbench.Core.Tests.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PointExperiment class.
    /// </summary>

    [TestClass]
    public class PointExperimentTests
    {
        private static TrainingOptions Quick(int epochs)
        {
            return new TrainingOptions { Epochs = epochs };
        }

        private static PointExperiment CreateTaughtExperiment()
        {
            var experiment = new PointExperiment(42);

            experiment.LearnOriginalTask(Quick(300));

            return experiment;
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NewExperiment_IsUntrained()
        {
            // ---
            // Act

            IPointExperiment experiment = new PointExperiment(42);

            // ------
            // Assert

            Assert.AreEqual(2, experiment.ClassCount);
            Assert.AreEqual(0, experiment.MemoryCount);
            Assert.AreEqual(0, experiment.Samples.Count);
            Assert.AreEqual(2, experiment.Network.InputCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_HiddenCount_SetsTheHiddenLayerSize()
        {
            // ---
            // Act

            IPointExperiment experiment = new PointExperiment(42, 9);

            // ------
            // Assert

            Assert.AreEqual(2, experiment.Network.Layers[1].OutputCount);
            Assert.AreEqual(9, experiment.Network.Layers[0].OutputCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CrossEntropyLoss_StillLearnsTheFirstTask()
        {
            // -------
            // Arrange

            IPointExperiment experiment = new PointExperiment(42, 8, new BinaryCrossEntropyLoss());

            // ---
            // Act

            experiment.LearnOriginalTask(Quick(300));

            // ------
            // Assert

            Assert.AreEqual(0, experiment.Network.Classify(new[] { -0.8, -0.8 }));
            Assert.AreEqual(1, experiment.Network.Classify(new[] { 0.8, 0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoHiddenNeurons_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PointExperiment(42, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnOriginalTask_NullOptions_Throws()
        {
            // -------
            // Arrange

            IPointExperiment experiment = new PointExperiment(42);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.LearnOriginalTask(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnOriginalTask_TeachesBothCategories()
        {
            // -------
            // Arrange

            IPointExperiment experiment = new PointExperiment(42);

            // ---
            // Act

            var result = experiment.LearnOriginalTask(Quick(300));

            // ------
            // Assert

            Assert.AreEqual(300, result.EpochsRun);
            Assert.AreEqual(30, experiment.MemoryCount);
            Assert.AreEqual(30, experiment.Samples.Count);
            Assert.AreEqual(1, experiment.Network.Classify(new[] { 0.8, 0.8 }));
            Assert.AreEqual(0, experiment.Network.Classify(new[] { -0.8, -0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnOriginalTask_CalledTwice_Throws()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => experiment.LearnOriginalTask(Quick(1)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnOriginalTask_ReportsProgressEachEpoch()
        {
            // -------
            // Arrange

            var epochs = new List<int>();
            IPointExperiment experiment = new PointExperiment(42);
            var options = new TrainingOptions { Epochs = 5, EpochCompleted = (epoch, loss) => { epochs.Add(epoch); return true; } };

            // ---
            // Act

            experiment.LearnOriginalTask(options);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, epochs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnMiss_NullOptions_Throws()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.LearnMiss(0.8, 0.8, 0, 0, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnMiss_UnknownCategory_ThrowsAndLearnsNothing()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ---
            // Act

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => experiment.LearnMiss(0.8, 0.8, 2, 0, Quick(1)));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => experiment.LearnMiss(0.8, 0.8, -1, 0, Quick(1)));

            // ------
            // Assert

            Assert.AreEqual(30, experiment.Samples.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnMiss_RemembersTheCorrectedPoint()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ---
            // Act

            experiment.LearnMiss(0.8, 0.8, 0, 5, Quick(1));

            // ------
            // Assert

            Assert.AreEqual(2, experiment.ClassCount);
            Assert.AreEqual(31, experiment.MemoryCount);
            Assert.AreEqual(31, experiment.Samples.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LearnMiss_ConfidentMiss_IsCorrected()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();
            var classBefore = experiment.Network.Classify(new[] { 0.8, 0.8 });

            // ---
            // Act

            experiment.LearnMiss(0.8, 0.8, 0, 0, new TrainingOptions { Epochs = 20000, TargetLoss = 0.02 });

            // ------
            // Assert

            // Corrected without retraining on anything else: the network was already confident the other way.

            Assert.AreEqual(1, classBefore);
            Assert.AreEqual(0, experiment.Network.Classify(new[] { 0.8, 0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCornerCategory_NullOptions_Throws()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => experiment.AddCornerCategory(10, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCornerCategory_WithReplay_LearnsTheNewCategoryAndKeepsTheOldOnes()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ---
            // Act

            experiment.AddCornerCategory(10, Quick(300));

            // ------
            // Assert

            Assert.AreEqual(3, experiment.ClassCount);
            Assert.AreEqual(36, experiment.MemoryCount);
            Assert.AreEqual(36, experiment.Samples.Count);
            Assert.AreEqual(1, experiment.Network.Classify(new[] { 0.8, 0.8 }));
            Assert.AreEqual(2, experiment.Network.Classify(new[] { 0.7, -0.7 }));
            Assert.AreEqual(0, experiment.Network.Classify(new[] { -0.8, -0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCornerCategory_WithoutReplay_ForgetsSomethingOld()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            // ---
            // Act

            experiment.AddCornerCategory(0, Quick(300));

            // ------
            // Assert

            var oldAnswersKept = experiment.Network.Classify(new[] { -0.8, -0.8 }) == 0 && experiment.Network.Classify(new[] { 0.8, 0.8 }) == 1;

            Assert.IsFalse(oldAnswersKept);
            Assert.AreEqual(2, experiment.Network.Classify(new[] { 0.7, -0.7 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCornerCategory_CalledTwice_Throws()
        {
            // -------
            // Arrange

            IPointExperiment experiment = CreateTaughtExperiment();

            experiment.AddCornerCategory(10, Quick(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => experiment.AddCornerCategory(10, Quick(1)));
        }
    }
}
