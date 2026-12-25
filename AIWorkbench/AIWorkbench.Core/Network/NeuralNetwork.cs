#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Network
{
    // ----------------------------------------------------
    /// <summary>
    ///     A feed-forward neural network built from fully connected layers.
    ///     The whole of what the network knows is the weights and biases
    ///     held by its layers.
    /// </summary>

    public class NeuralNetwork : INeuralNetwork
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a network from existing layers, such as layers
        ///     restored from a saved model.
        /// </summary>
        /// <param name="layers">
        ///     The layers, from input side to output side.
        /// </param>

        public NeuralNetwork(IReadOnlyList<ILayer> layers)
        {
            ArgumentNullException.ThrowIfNull(layers);

            if(layers.Count == 0)
            {
                throw new ArgumentException("A network needs at least one layer.", nameof(layers));
            }

            for(var i = 1; i < layers.Count; i++)
            {
                if(layers[i - 1].OutputCount != layers[i].InputCount)
                {
                    throw new ArgumentException($"Layer {i - 1} produces {layers[i - 1].OutputCount} values but layer {i} accepts {layers[i].InputCount}.", nameof(layers));
                }
            }

            Layers = layers;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates a new network with fresh starting weights.
        /// </summary>
        /// <param name="layerSizes">
        ///     The number of values at each stage: the inputs first,
        ///     then the neurons in each layer. {2, 4, 2} is two inputs,
        ///     a hidden layer of four neurons and two outputs.
        /// </param>
        /// <param name="activation">
        ///     The activation function used by every layer.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the starting weights.
        /// </param>

        public NeuralNetwork(int[] layerSizes, IActivationFunction activation, IWeightInitializer initializer)
            : this(BuildLayers(layerSizes, activation, activation, initializer))
        {
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates a new network whose last layer uses a different
        ///     activation function from the rest. A network that predicts a
        ///     number, not a category, gives its last layer a LinearActivation
        ///     so its answer is not squeezed between 0 and 1.
        /// </summary>
        /// <param name="layerSizes">
        ///     The number of values at each stage: the inputs first,
        ///     then the neurons in each layer.
        /// </param>
        /// <param name="hiddenActivation">
        ///     The activation function used by every layer but the last.
        /// </param>
        /// <param name="outputActivation">
        ///     The activation function used by the last layer.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the starting weights.
        /// </param>

        public NeuralNetwork(int[] layerSizes, IActivationFunction hiddenActivation, IActivationFunction outputActivation, IWeightInitializer initializer)
            : this(BuildLayers(layerSizes, hiddenActivation, outputActivation, initializer))
        {
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the layers, from input side to output side.
        /// </summary>

        public IReadOnlyList<ILayer> Layers { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the network accepts.
        /// </summary>

        public int InputCount => Layers[0].InputCount;

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the network produces.
        /// </summary>

        public int OutputCount => Layers[Layers.Count - 1].OutputCount;

        // ------------------------------------------------
        /// <summary>
        ///     Feeds the inputs through every layer in turn.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The output of the last layer.
        /// </returns>

        public double[] Predict(double[] inputs)
        {
            ArgumentNullException.ThrowIfNull(inputs);

            var values = inputs;

            foreach(var layer in Layers)
            {
                values = layer.Forward(values);
            }

            return values;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the index of the largest output.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The zero-based index of the largest output.
        /// </returns>

        public int Classify(double[] inputs)
        {
            var retVal = 0;
            var outputs = Predict(inputs);

            for(var i = 1; i < outputs.Length; i++)
            {
                if(outputs[i] > outputs[retVal])
                {
                    retVal = i;
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Passes the error slopes back through the layers, from
        ///     the last layer to the first.
        /// </summary>
        /// <param name="lossGradient">
        ///     How the error changes as each network output changes.
        /// </param>
        /// <param name="learningRate">
        ///     The size of the adjustment step.
        /// </param>

        public void Backpropagate(double[] lossGradient, double learningRate)
        {
            ArgumentNullException.ThrowIfNull(lossGradient);

            var gradient = lossGradient;

            for(var i = Layers.Count - 1; i >= 0; i--)
            {
                gradient = Layers[i].Backward(gradient, learningRate);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a neuron to the last layer.
        /// </summary>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new neuron.
        /// </param>

        public void AddOutput(IWeightInitializer initializer)
        {
            ArgumentNullException.ThrowIfNull(initializer);

            Layers[Layers.Count - 1].AddOutput(initializer);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds one layer between each pair of neighbouring sizes. Every
        ///     layer but the last uses the hidden activation.
        /// </summary>

        private static List<ILayer> BuildLayers(int[] layerSizes, IActivationFunction hiddenActivation, IActivationFunction outputActivation, IWeightInitializer initializer)
        {
            ArgumentNullException.ThrowIfNull(layerSizes);

            if(layerSizes.Length < 2 || layerSizes.Any(size => size <= 0))
            {
                throw new ArgumentException("At least an input size and an output size are required, and every size must be positive.", nameof(layerSizes));
            }

            var retVal = new List<ILayer>();

            for(var i = 1; i < layerSizes.Length; i++)
            {
                retVal.Add(new Layer(layerSizes[i - 1], layerSizes[i], i == layerSizes.Length - 1 ? outputActivation : hiddenActivation, initializer));
            }

            return retVal;
        }
    }
}
