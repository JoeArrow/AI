#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WeightSnapshotter class.
    /// </summary>

    [TestClass]
    public class WeightSnapshotterTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Count_ForTwoThreeOne_IsThirteen()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ---
            // Act

            var result = sut.Count(new[] { 2, 3, 1 });

            // ------
            // Assert

            // Three neurons of two weights and a bias, then one neuron of three weights and a bias.

            Assert.AreEqual(13, result);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Count_NullLayerSizes_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Count(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Count_OnlyOneSize_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Count(new[] { 2 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Count_ZeroSize_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Count(new[] { 2, 0, 1 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Capture_NullNetwork_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Capture(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Capture_ListsWeightsNeuronByNeuronThenBiasesLayerByLayer()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();
            var activation = new SigmoidActivation();
            var network = new NeuralNetwork(new ILayer[]
            {
                new Layer(new[] { new[] { 1.0, 2.0 }, new[] { 3.0, 4.0 } }, new[] { 5.0, 6.0 }, activation),
                new Layer(new[] { new[] { 7.0, 8.0 } }, new[] { 9.0 }, activation)
            });

            // ---
            // Act

            var result = sut.Capture(network);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0 }, result);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_NullSnapshot_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Restore(null!, new[] { 2, 1 }, new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_NullActivation_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Restore(new double[3], new[] { 2, 1 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_WrongNumberOfValues_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Restore(new double[4], new[] { 2, 1 }, new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_BadLayerSizes_Throws()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Restore(new double[0], new[] { 3 }, new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_BuildsLayersOfTheRightShapeWithTheSavedValues()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();

            // ---
            // Act

            var result = sut.Restore(new[] { 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0 }, new[] { 2, 2, 1 }, new SigmoidActivation());

            // ------
            // Assert

            Assert.AreEqual(2, result.Layers.Count);
            Assert.AreEqual(2, result.InputCount);
            Assert.AreEqual(1, result.OutputCount);
            Assert.AreEqual(3.0, result.Layers[0].GetWeight(1, 0));
            Assert.AreEqual(6.0, result.Layers[0].GetBias(1));
            Assert.AreEqual(8.0, result.Layers[1].GetWeight(0, 1));
            Assert.AreEqual(9.0, result.Layers[1].GetBias(0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Restore_AfterCapture_GivesANetworkThatAnswersTheSame()
        {
            // -------
            // Arrange

            var sut = new WeightSnapshotter();
            var activation = new SigmoidActivation();
            var original = new NeuralNetwork(new[] { 2, 3, 1 }, activation, new RandomWeightInitializer(new Random(4)));

            // ---
            // Act

            var copy = sut.Restore(sut.Capture(original), new[] { 2, 3, 1 }, activation);

            // ------
            // Assert

            Assert.AreEqual(original.Predict(new[] { 0.3, 0.8 })[0], copy.Predict(new[] { 0.3, 0.8 })[0], 0.0000001);
            CollectionAssert.AreEqual(sut.Capture(original), sut.Capture(copy));
        }
    }
}
