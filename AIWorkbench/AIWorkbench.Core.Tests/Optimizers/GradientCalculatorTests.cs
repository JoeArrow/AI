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
using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the GradientCalculator class.
    /// </summary>

    [TestClass]
    public class GradientCalculatorTests
    {
        private static GradientCalculator Build()
        {
            return new GradientCalculator(new MeanSquaredErrorLoss(), new WeightSnapshotter(), new SigmoidActivation());
        }

        // ------------------------------------------------

        private static List<TrainingSample> Samples()
        {
            return new List<TrainingSample>
            {
                new TrainingSample(new[] { 0.9, 0.2 }, new[] { 1.0 }),
                new TrainingSample(new[] { 0.1, 0.8 }, new[] { 0.0 }),
                new TrainingSample(new[] { 0.5, 0.4 }, new[] { 1.0 }),
                new TrainingSample(new[] { 0.3, 0.6 }, new[] { 0.0 })
            };
        }

        // ------------------------------------------------

        private static double MeanLoss(double[] weights, IReadOnlyList<TrainingSample> samples)
        {
            var network = new WeightSnapshotter().Restore(weights, new[] { 2, 3, 1 }, new SigmoidActivation());
            var loss = new MeanSquaredErrorLoss();

            return samples.Average(sample => loss.Calculate(network.Predict(sample.Inputs), sample.Targets));
        }

        // ------------------------------------------------

        private static double[] Weights()
        {
            var network = new NeuralNetwork(new[] { 2, 3, 1 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(3)));

            return new WeightSnapshotter().Capture(network);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLossFunction_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new GradientCalculator(null!, new WeightSnapshotter(), new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new GradientCalculator(new MeanSquaredErrorLoss(), null!, new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullActivation_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new GradientCalculator(new MeanSquaredErrorLoss(), new WeightSnapshotter(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullWeights_Throws()
        {
            // -------
            // Arrange

            var sut = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Calculate(null!, new[] { 2, 3, 1 }, Samples()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullLayerSizes_Throws()
        {
            // -------
            // Arrange

            var sut = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Calculate(Weights(), null!, Samples()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullSamples_Throws()
        {
            // -------
            // Arrange

            var sut = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Calculate(Weights(), new[] { 2, 3, 1 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NoSamples_Throws()
        {
            // -------
            // Arrange

            var sut = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Calculate(Weights(), new[] { 2, 3, 1 }, new List<TrainingSample>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_WrongNumberOfWeights_Throws()
        {
            // -------
            // Arrange

            var sut = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Calculate(new double[5], new[] { 2, 3, 1 }, Samples()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_AgreesWithTheSlopeFoundByNudgingEachWeight()
        {
            // -------
            // Arrange

            var sut = Build();
            var weights = Weights();
            var samples = Samples();
            const double nudge = 1e-6;

            // ---
            // Act

            var gradient = sut.Calculate(weights, new[] { 2, 3, 1 }, samples);

            // ------
            // Assert

            Assert.AreEqual(13, gradient.Length);

            for(var i = 0; i < weights.Length; i++)
            {
                var up = (double[])weights.Clone();
                var down = (double[])weights.Clone();

                up[i] += nudge;
                down[i] -= nudge;

                var slope = (MeanLoss(up, samples) - MeanLoss(down, samples)) / (2.0 * nudge);

                Assert.AreEqual(slope, gradient[i], 0.00001, $"Weight {i}.");
            }
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_LeavesTheWeightsItWasGivenAlone()
        {
            // -------
            // Arrange

            var sut = Build();
            var weights = Weights();
            var copy = (double[])weights.Clone();

            // ---
            // Act

            sut.Calculate(weights, new[] { 2, 3, 1 }, Samples());

            // ------
            // Assert

            CollectionAssert.AreEqual(copy, weights);
        }
    }
}
