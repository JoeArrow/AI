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
    ///     Tests the Layer class.
    /// </summary>

    [TestClass]
    public class LayerTests
    {
        private const double Tolerance = 0.000000001;

        private static Layer CreateKnownLayer()
        {
            return new Layer(new double[][] { new[] { 0.5, -0.5 }, new[] { 1.0, 1.0 } }, new[] { 0.0, -1.0 }, new SigmoidActivation());
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0, 1)]
        [DataRow(1, 0)]
        [DataRow(-1, 1)]
        public void Constructor_RandomWeights_InvalidCounts_Throw(int inputCount, int outputCount)
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();
            var initializer = new RandomWeightInitializer(new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Layer(inputCount, outputCount, activation, initializer));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_RandomWeights_NullDependencies_Throw()
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();
            var initializer = new RandomWeightInitializer(new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new Layer(2, 2, activation, null!));
            Assert.ThrowsExactly<ArgumentNullException>(() => new Layer(2, 2, null!, initializer));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_RandomWeights_AsksInitializerForEveryWeight()
        {
            // -------
            // Arrange

            var initializer = new Mock<IWeightInitializer>();

            // ----------
            // Mock Setup

            initializer.Setup(i => i.NextWeight(2)).Returns(0.25);

            // ---
            // Act

            var layer = new Layer(2, 3, new SigmoidActivation(), initializer.Object);

            // ------
            // Assert

            Assert.AreEqual(2, layer.InputCount);
            Assert.AreEqual(3, layer.OutputCount);
            Assert.AreEqual(0.25, layer.GetWeight(2, 1), Tolerance);
            initializer.Verify(i => i.NextWeight(2), Times.Exactly(6));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_RandomWeights_BiasesStartAtZero()
        {
            // -------
            // Arrange

            var initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            var layer = new Layer(2, 3, new SigmoidActivation(), initializer);

            // ------
            // Assert

            Assert.AreEqual(0.0, layer.GetBias(0), Tolerance);
            Assert.AreEqual(0.0, layer.GetBias(1), Tolerance);
            Assert.AreEqual(0.0, layer.GetBias(2), Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SavedValues_NullArguments_Throw()
        {
            // -------
            // Arrange

            var biases = new[] { 0.0, -1.0 };
            var activation = new SigmoidActivation();
            var weights = new double[][] { new[] { 0.5, -0.5 }, new[] { 1.0, 1.0 } };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new Layer(weights, biases, null!));
            Assert.ThrowsExactly<ArgumentNullException>(() => new Layer(null!, biases, activation));
            Assert.ThrowsExactly<ArgumentNullException>(() => new Layer(weights, null!, activation));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SavedValues_NoNeurons_Throws()
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Layer(Array.Empty<double[]>(), Array.Empty<double>(), activation));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SavedValues_BiasCountMismatch_Throws()
        {
            // -------
            // Arrange

            var activation = new SigmoidActivation();
            var weights = new double[][] { new[] { 0.5, -0.5 }, new[] { 1.0, 1.0 } };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Layer(weights, new[] { 0.0 }, activation));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SavedValues_BadWeightRows_Throw()
        {
            // -------
            // Arrange

            var biases = new[] { 0.0, 0.0 };
            var activation = new SigmoidActivation();
            var missing = new double[][] { new[] { 1.0, 2.0 }, null! };
            var ragged = new double[][] { new[] { 1.0, 2.0 }, new[] { 1.0 } };
            var empty = new double[][] { Array.Empty<double>(), Array.Empty<double>() };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Layer(empty, biases, activation));
            Assert.ThrowsExactly<ArgumentException>(() => new Layer(ragged, biases, activation));
            Assert.ThrowsExactly<ArgumentException>(() => new Layer(missing, biases, activation));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SavedValues_CopiesTheArrays()
        {
            // -------
            // Arrange

            var biases = new[] { 0.0, -1.0 };
            var weights = new double[][] { new[] { 0.5, -0.5 }, new[] { 1.0, 1.0 } };

            // ---
            // Act

            var layer = new Layer(weights, biases, new SigmoidActivation());

            biases[0] = 99.0;
            weights[0][0] = 99.0;

            // ------
            // Assert

            Assert.AreEqual(0.0, layer.GetBias(0), Tolerance);
            Assert.AreEqual(0.5, layer.GetWeight(0, 0), Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Counts_SavedValues_MatchTheShape()
        {
            // ---
            // Act

            var layer = CreateKnownLayer();

            // ------
            // Assert

            Assert.AreEqual(2, layer.InputCount);
            Assert.AreEqual(2, layer.OutputCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GetWeightAndGetBias_ReturnSavedValues()
        {
            // ---
            // Act

            var layer = CreateKnownLayer();

            // ------
            // Assert

            Assert.AreEqual(-1.0, layer.GetBias(1), Tolerance);
            Assert.AreEqual(1.0, layer.GetWeight(1, 0), Tolerance);
            Assert.AreEqual(-0.5, layer.GetWeight(0, 1), Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GetWeight_OutOfRange_Throws()
        {
            // -------
            // Arrange

            var layer = CreateKnownLayer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetWeight(2, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetWeight(0, 2));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetWeight(-1, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetWeight(0, -1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GetBias_OutOfRange_Throws()
        {
            // -------
            // Arrange

            var layer = CreateKnownLayer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetBias(2));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.GetBias(-1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Forward_KnownWeights_ReturnsActivatedSums()
        {
            // -------
            // Arrange

            var inputs = new[] { 1.0, 2.0 };
            ILayer layer = CreateKnownLayer();

            // ---
            // Act

            var actual = layer.Forward(inputs);

            // ------
            // Assert

            // Neuron 0: 0.5*1 + -0.5*2 + 0 = -0.5, neuron 1: 1*1 + 1*2 - 1 = 2.

            Assert.AreEqual(2, actual.Length);
            Assert.AreEqual(0.3775406687981454, actual[0], Tolerance);
            Assert.AreEqual(0.8807970779778823, actual[1], Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Forward_InvalidInputs_Throw()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => layer.Forward(null!));
            Assert.ThrowsExactly<ArgumentException>(() => layer.Forward(new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backward_BeforeForward_Throws()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => layer.Backward(new[] { 1.0, 1.0 }, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backward_InvalidArguments_Throw()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            layer.Forward(new[] { 1.0, 2.0 });

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => layer.Backward(null!, 0.1));
            Assert.ThrowsExactly<ArgumentException>(() => layer.Backward(new[] { 1.0 }, 0.1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.Backward(new[] { 1.0, 1.0 }, 0.0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => layer.Backward(new[] { 1.0, 1.0 }, -0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backward_KnownValues_LearnsAndReturnsInputSlopes()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            layer.Forward(new[] { 1.0, 2.0 });

            // ---
            // Act

            var inputGradient = layer.Backward(new[] { 1.0, 1.0 }, 0.1);

            // ------
            // Assert

            Assert.AreEqual(0.22249544150430386, inputGradient[0], Tolerance);
            Assert.AreEqual(-0.01250827069729063, inputGradient[1], Tolerance);

            Assert.AreEqual(0.9895006414596493, layer.GetWeight(1, 0), Tolerance);
            Assert.AreEqual(0.9790012829192987, layer.GetWeight(1, 1), Tolerance);
            Assert.AreEqual(0.47649962877984053, layer.GetWeight(0, 0), Tolerance);
            Assert.AreEqual(-0.5470007424403189, layer.GetWeight(0, 1), Tolerance);

            Assert.AreEqual(-1.0104993585403506, layer.GetBias(1), Tolerance);
            Assert.AreEqual(-0.023500371220159452, layer.GetBias(0), Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backward_InputSlopes_MatchNumericalSlopes()
        {
            // -------
            // Arrange

            var numeric = new double[2];
            const double step = 0.000001;
            var inputs = new[] { 1.0, 2.0 };
            ILayer layer = CreateKnownLayer();

            // Treat the sum of the outputs as the error, so every output slope is 1.

            for(var i = 0; i < inputs.Length; i++)
            {
                var above = (double[])inputs.Clone();
                var below = (double[])inputs.Clone();

                above[i] += step;
                below[i] -= step;

                numeric[i] = (layer.Forward(above).Sum() - layer.Forward(below).Sum()) / (2.0 * step);
            }

            // ---
            // Act

            layer.Forward(inputs);

            var analytic = layer.Backward(new[] { 1.0, 1.0 }, 0.1);

            // ------
            // Assert

            Assert.AreEqual(numeric[0], analytic[0], 0.000001);
            Assert.AreEqual(numeric[1], analytic[1], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Backward_RepeatedSteps_MoveOutputTowardTarget()
        {
            // -------
            // Arrange

            var inputs = new[] { 1.0 };
            ILayer layer = new Layer(new double[][] { new[] { 0.0 } }, new[] { 0.0 }, new SigmoidActivation());
            var before = layer.Forward(inputs)[0];

            // ---
            // Act

            for(var step = 0; step < 100; step++)
            {
                var output = layer.Forward(inputs)[0];

                // Slope of (output - 1) squared: the target is 1.

                layer.Backward(new[] { 2.0 * (output - 1.0) }, 0.5);
            }

            var after = layer.Forward(inputs)[0];

            // ------
            // Assert

            Assert.IsTrue(after > 0.8);
            Assert.AreEqual(0.5, before, Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_NewNeuron_HasInitializerWeightsAndZeroBias()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();
            var initializer = new Mock<IWeightInitializer>();

            // ----------
            // Mock Setup

            initializer.Setup(i => i.NextWeight(2)).Returns(0.25);

            // ---
            // Act

            layer.AddOutput(initializer.Object);

            // ------
            // Assert

            Assert.AreEqual(2, layer.InputCount);
            Assert.AreEqual(3, layer.OutputCount);
            Assert.AreEqual(0.0, layer.GetBias(2), Tolerance);
            Assert.AreEqual(0.25, layer.GetWeight(2, 0), Tolerance);
            Assert.AreEqual(0.25, layer.GetWeight(2, 1), Tolerance);
            initializer.Verify(i => i.NextWeight(2), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_ExistingNeurons_AreUnchanged()
        {
            // -------
            // Arrange

            var inputs = new[] { 1.0, 2.0 };
            ILayer layer = CreateKnownLayer();
            var before = layer.Forward(inputs);

            // ---
            // Act

            layer.AddOutput(new RandomWeightInitializer(new Random(1)));

            var after = layer.Forward(inputs);

            // ------
            // Assert

            Assert.AreEqual(3, after.Length);
            Assert.AreEqual(before[0], after[0]);
            Assert.AreEqual(before[1], after[1]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_NullInitializer_Throws()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => layer.AddOutput(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddOutput_AfterForward_RequiresANewForwardBeforeBackward()
        {
            // -------
            // Arrange

            ILayer layer = CreateKnownLayer();

            layer.Forward(new[] { 1.0, 2.0 });
            layer.AddOutput(new RandomWeightInitializer(new Random(1)));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => layer.Backward(new[] { 1.0, 1.0, 1.0 }, 0.1));
        }
    }
}
