#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Moq;

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Network
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the NeuralNetwork class.
    /// </summary>

    [TestClass]
    public class NeuralNetworkTests
    {
        private const double Tolerance = 0.000000001;

        private static Mock<ILayer> CreateMockLayer()
        {
            var layer = new Mock<ILayer>();

            layer.Setup(l => l.InputCount).Returns(1);
            layer.Setup(l => l.OutputCount).Returns(1);

            return layer;
        }

        private static INeuralNetwork CreateClassifier()
        {
            // Three neurons reading one input: weights of +1, -1 and 0 and no bias.

            var layer = new Layer(new double[][] { new[] { 1.0 }, new[] { -1.0 }, new[] { 0.0 } }, new[] { 0.0, 0.0, 0.0 }, new SigmoidActivation());

            return new NeuralNetwork(new List<ILayer> { layer });
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLayers_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new NeuralNetwork((IReadOnlyList<ILayer>)null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoLayers_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new NeuralNetwork(new List<ILayer>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_MismatchedLayers_Throws()
        {
            // -------
            // Arrange

            var first = new Mock<ILayer>();
            var second = new Mock<ILayer>();

            // ----------
            // Mock Setup

            first.Setup(l => l.OutputCount).Returns(3);
            second.Setup(l => l.InputCount).Returns(2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new NeuralNetwork(new List<ILayer> { first.Object, second.Object }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_LayerSizes_BuildsOneLayerPerStep()
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();
            var initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            INeuralNetwork network = new NeuralNetwork(new[] { 2, 3, 1 }, activation, initializer);

            // ------
            // Assert

            Assert.AreEqual(2, network.InputCount);
            Assert.AreEqual(1, network.OutputCount);
            Assert.AreEqual(2, network.Layers.Count);
            Assert.AreEqual(3, network.Layers[1].InputCount);
            Assert.AreEqual(3, network.Layers[0].OutputCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BadLayerSizes_Throw()
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();
            var initializer = new RandomWeightInitializer(new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new NeuralNetwork(new[] { 2 }, activation, initializer));
            Assert.ThrowsExactly<ArgumentNullException>(() => new NeuralNetwork((int[])null!, activation, initializer));
            Assert.ThrowsExactly<ArgumentException>(() => new NeuralNetwork(new[] { 2, 0, 1 }, activation, initializer));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Predict_TwoLayers_ChainsTheLayers()
        {
            // -------
            // Arrange

            INeuralNetwork network = new NeuralNetwork(new List<ILayer>
            {
                new Layer(new double[][] { new[] { 2.0 }, new[] { -2.0 } }, new[] { 0.0, 0.0 }, new SigmoidActivation()),
                new Layer(new double[][] { new[] { 1.0, 2.0 } }, new[] { 0.0 }, new SigmoidActivation())
            });

            // ---
            // Act

            var actual = network.Predict(new[] { 0.5 });

            // ------
            // Assert

            // Layer one gives sigmoid(1) and sigmoid(-1); layer two gives sigmoid(sigmoid(1) + 2 * sigmoid(-1)).

            Assert.AreEqual(1, actual.Length);
            Assert.AreEqual(0.7805614828542452, actual[0], Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Predict_NullInputs_Throws()
        {
            // -------
            // Arrange

            INeuralNetwork network = CreateClassifier();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => network.Predict(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Predict_FeedsEachLayerTheOutputOfThePreviousOne()
        {
            // -------
            // Arrange

            var first = CreateMockLayer();
            var second = CreateMockLayer();

            // ----------
            // Mock Setup

            first.Setup(l => l.Forward(It.Is<double[]>(v => v.SequenceEqual(new[] { 1.0 })))).Returns(new[] { 2.0 });
            second.Setup(l => l.Forward(It.Is<double[]>(v => v.SequenceEqual(new[] { 2.0 })))).Returns(new[] { 3.0 });

            // ---
            // Act

            INeuralNetwork network = new NeuralNetwork(new List<ILayer> { first.Object, second.Object });

            var actual = network.Predict(new[] { 1.0 });

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 3.0 }, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Classify_PositiveInput_ChoosesFirstNeuron()
        {
            // -------
            // Arrange

            var network = CreateClassifier();

            // ---
            // Act

            var actual = network.Classify(new[] { 2.0 });

            // ------
            // Assert

            Assert.AreEqual(0, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Classify_NegativeInput_ChoosesSecondNeuron()
        {
            // -------
            // Arrange

            var network = CreateClassifier();

            // ---
            // Act

            var actual = network.Classify(new[] { -2.0 });

            // ------
            // Assert

            Assert.AreEqual(1, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Classify_ZeroInput_ChoosesFirstOfTheTies()
        {
            // -------
            // Arrange

            var network = CreateClassifier();

            // ---
            // Act

            var actual = network.Classify(new[] { 0.0 });

            // ------
            // Assert

            Assert.AreEqual(0, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backpropagate_NullGradient_Throws()
        {
            // -------
            // Arrange

            var network = CreateClassifier();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => network.Backpropagate(null!, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backpropagate_SendsTheErrorBackThroughLayersInReverse()
        {
            // -------
            // Arrange

            var first = CreateMockLayer();
            var second = CreateMockLayer();
            var calls = new List<string>();

            // ----------
            // Mock Setup

            second.Setup(l => l.Backward(It.IsAny<double[]>(), 0.3))
                  .Callback<double[], double>((g, rate) => calls.Add("second"))
                  .Returns(new[] { 9.0 });

            first.Setup(l => l.Backward(It.IsAny<double[]>(), 0.3))
                 .Callback<double[], double>((g, rate) => calls.Add("first"))
                 .Returns(new[] { 7.0 });

            // ---
            // Act

            INeuralNetwork network = new NeuralNetwork(new List<ILayer> { first.Object, second.Object });

            network.Backpropagate(new[] { 5.0 }, 0.3);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "second", "first" }, calls);

            second.Verify(l => l.Backward(It.Is<double[]>(g => g.SequenceEqual(new[] { 5.0 })), 0.3), Times.Once());
            first.Verify(l => l.Backward(It.Is<double[]>(g => g.SequenceEqual(new[] { 9.0 })), 0.3), Times.Once());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_GrowsOnlyTheLastLayer()
        {
            // -------
            // Arrange

            INeuralNetwork network = new NeuralNetwork(new[] { 2, 3, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(1)));

            // ---
            // Act

            network.AddOutput(new RandomWeightInitializer(new Random(2)));

            // ------
            // Assert

            Assert.AreEqual(3, network.OutputCount);
            Assert.AreEqual(3, network.Layers[1].InputCount);
            Assert.AreEqual(3, network.Layers[0].OutputCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_NullInitializer_Throws()
        {
            // -------
            // Arrange

            var network = CreateClassifier();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => network.AddOutput(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_AsksTheLastLayerToGrow()
        {
            // -------
            // Arrange

            var first = CreateMockLayer();
            var second = CreateMockLayer();
            var initializer = new Mock<IWeightInitializer>();
            INeuralNetwork network = new NeuralNetwork(new List<ILayer> { first.Object, second.Object });

            // ---
            // Act

            network.AddOutput(initializer.Object);

            // ------
            // Assert

            second.Verify(l => l.AddOutput(initializer.Object), Times.Once());
            first.Verify(l => l.AddOutput(It.IsAny<IWeightInitializer>()), Times.Never());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_OutputActivation_AppliesOnlyToTheLastLayer()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ----------
            // Mock Setup

            initializer.Setup(i => i.NextWeight(It.IsAny<int>())).Returns(1.0);

            // ---
            // Act

            var network = new NeuralNetwork([1, 2, 1], new SigmoidActivation(), new LinearActivation(), initializer.Object);
            var hidden = network.Layers[0].Forward([0.0]);
            var output = network.Predict([0.0]);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 0.5, 0.5 }, hidden);
            Assert.AreEqual(1.0, output[0], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_OutputActivation_LetsTheAnswerGoBelowZero()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ----------
            // Mock Setup

            initializer.Setup(i => i.NextWeight(It.IsAny<int>())).Returns(-1.0);

            // ---
            // Act

            var network = new NeuralNetwork([1, 2, 1], new SigmoidActivation(), new LinearActivation(), initializer.Object);
            var output = network.Predict([0.0]);

            // ------
            // Assert

            Assert.AreEqual(-1.0, output[0], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SingleActivation_AppliesToEveryLayer()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ----------
            // Mock Setup

            initializer.Setup(i => i.NextWeight(It.IsAny<int>())).Returns(1.0);

            // ---
            // Act

            var network = new NeuralNetwork([1, 2, 1], new SigmoidActivation(), initializer.Object);
            var output = network.Predict([0.0]);

            // ------
            // Assert

            Assert.AreEqual(1.0 / (1.0 + Math.Exp(-1.0)), output[0], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullOutputActivation_Throws()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new NeuralNetwork([1, 1], new SigmoidActivation(), null!, initializer.Object));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_OutputActivation_NullLayerSizes_Throws()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new NeuralNetwork(null!, new SigmoidActivation(), new LinearActivation(), initializer.Object));
        }
    }
}
