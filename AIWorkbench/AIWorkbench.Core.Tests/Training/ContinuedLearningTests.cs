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
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows continued learning: a saved model is reloaded, and a miss is turned into new training data.
    /// </summary>

    [TestClass]
    public class ContinuedLearningTests
    {
        private static INeuralNetwork TrainOriginalModel()
        {
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(42));
            var network = new NeuralNetwork(new[] { 2, 4, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(42)));

            trainer.Train(network, PointSamples.BuildGrid(), new TrainingOptions { Epochs = 300 });

            return network;
        }

        private static IIncrementalLearner CreateLearner()
        {
            return new IncrementalLearner(new Trainer(new MeanSquaredErrorLoss(), new Random(42)), new SampleMemory(new Random(42)));
        }

        private static INeuralNetwork LearnTwoCategories(IIncrementalLearner learner)
        {
            var network = new NeuralNetwork(new[] { 2, 4, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(42)));

            learner.Learn(network, PointSamples.BuildOriginalSamples(), 0, new TrainingOptions { Epochs = 300 });

            return network;
        }

        private static INeuralNetwork SaveAndReload(INeuralNetwork network)
        {
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            using var stream = new MemoryStream();

            serializer.Save(network, stream);

            stream.Position = 0;

            return serializer.Load(stream);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SavedModel_KeepsEverythingItLearned()
        {
            // -------
            // Arrange

            var original = TrainOriginalModel();

            // ---
            // Act

            var reloaded = SaveAndReload(original);

            // ------
            // Assert

            Assert.AreEqual(1, reloaded.Classify(new[] { 0.8, 0.8 }));
            Assert.AreEqual(0, reloaded.Classify(new[] { -0.8, -0.8 }));
            CollectionAssert.AreEqual(original.Predict(new[] { 0.1, 0.4 }), reloaded.Predict(new[] { 0.1, 0.4 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SavedModel_StartsFurtherAheadThanANewModel()
        {
            // -------
            // Arrange

            var options = new TrainingOptions { Epochs = 1 };
            var reloaded = SaveAndReload(TrainOriginalModel());
            var newModel = new NeuralNetwork(new[] { 2, 4, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(1000)));

            // ---
            // Act

            var continued = new Trainer(new MeanSquaredErrorLoss(), new Random(5)).Train(reloaded, PointSamples.BuildGrid(), options);
            var fromScratch = new Trainer(new MeanSquaredErrorLoss(), new Random(5)).Train(newModel, PointSamples.BuildGrid(), options);

            // ------
            // Assert

            // Continuing from the saved weights means the first pass already makes few mistakes.

            Assert.IsTrue(continued.FinalLoss < 0.05);
            Assert.IsTrue(continued.FinalLoss < fromScratch.FinalLoss);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Miss_BecomesTrainingData_AndIsCorrected()
        {
            // -------
            // Arrange

            var point = new[] { 0.8, 0.8 };
            var model = SaveAndReload(TrainOriginalModel());

            // The model is sure this point is category 1. We now say it is category 0.

            var classBefore = model.Classify(point);
            var miss = TrainingSample.ForClass(point, 0, 2);
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(42));
            var options = new TrainingOptions { Epochs = 20000, TargetLoss = 0.02 };

            // ---
            // Act

            var result = trainer.Train(model, new List<TrainingSample> { miss }, options);

            var classAfter = model.Classify(point);

            // ------
            // Assert

            // The model was confidently wrong, so the sigmoid is flat and correction takes
            // many epochs. This slow start is what vanishing gradients look like.

            Assert.AreEqual(0, classAfter);
            Assert.AreEqual(1, classBefore);
            Assert.IsTrue(result.FinalLoss <= 0.02);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GrownNetwork_StillAnswersTheOldQuestions()
        {
            // -------
            // Arrange

            var probe = new[] { 0.8, 0.8 };
            var network = LearnTwoCategories(CreateLearner());
            var before = network.Predict(probe);

            // ---
            // Act

            network.AddOutput(new RandomWeightInitializer(new Random(43)));

            var after = network.Predict(probe);

            // ------
            // Assert

            // Adding a neuron changes nothing the network already knew: the old outputs are identical.

            Assert.AreEqual(3, after.Length);
            Assert.AreEqual(before[0], after[0]);
            Assert.AreEqual(before[1], after[1]);
            Assert.AreEqual(1, network.Classify(probe));
            Assert.AreEqual(0, network.Classify(new[] { -0.8, -0.8 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NewCategory_LearnedWithoutReplay_ForgetsTheOldOnes()
        {
            // -------
            // Arrange

            var learner = CreateLearner();
            var network = LearnTwoCategories(learner);
            var options = new TrainingOptions { Epochs = 300 };

            // ---
            // Act

            learner.LearnNewClass(network, new RandomWeightInitializer(new Random(43)), PointSamples.BuildNewRegionSamples(), 0, options);

            // ------
            // Assert

            var oldAnswersKept = network.Classify(new[] { -0.8, -0.8 }) == 0 && network.Classify(new[] { 0.8, 0.8 }) == 1;

            // The new category is learned, but training on it alone drags the old answers away.

            Assert.IsFalse(oldAnswersKept);
            Assert.AreEqual(2, network.Classify(new[] { 0.7, -0.7 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NewCategory_LearnedWithReplay_KeepsTheOldOnes()
        {
            // -------
            // Arrange

            var learner = CreateLearner();
            var network = LearnTwoCategories(learner);
            var options = new TrainingOptions { Epochs = 300 };

            // ---
            // Act

            learner.LearnNewClass(network, new RandomWeightInitializer(new Random(43)), PointSamples.BuildNewRegionSamples(), 10, options);

            // ------
            // Assert

            // Ten remembered samples were shown again alongside the new ones.

            Assert.AreEqual(1, network.Classify(new[] { 0.8, 0.8 }));
            Assert.AreEqual(2, network.Classify(new[] { 0.7, -0.7 }));
            Assert.AreEqual(0, network.Classify(new[] { -0.8, -0.8 }));
        }
    }
}
