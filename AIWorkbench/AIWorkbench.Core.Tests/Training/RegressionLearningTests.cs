#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows that a network with a linear output layer can learn to predict a number, including answers below 0 and above 1 that a sigmoid output could never give.
    /// </summary>

    [TestClass]
    public class RegressionLearningTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void LinearOutput_LearnsANumber_NotJustACategory()
        {
            // -------
            // Arrange

            var network = new NeuralNetwork([1, 4, 1], new SigmoidActivation(), new LinearActivation(), new RandomWeightInitializer(new Random(5)));
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(6));
            var options = new TrainingOptions { LearningRate = 0.1, Epochs = 4000 };
            double[] xs = [-1.0, -0.5, 0.0, 0.5, 1.0];
            var samples = xs.Select(x => new TrainingSample([x], [2 * x])).ToList();

            // ---
            // Act

            trainer.Train(network, samples, options);

            // ------
            // Assert

            foreach(var x in xs)
            {
                Assert.AreEqual(2 * x, network.Predict([x])[0], 0.15);
            }

            Assert.IsLessThan(-1.0, network.Predict([-1.0])[0]);
            Assert.IsGreaterThan(1.0, network.Predict([1.0])[0]);
        }
    }
}
