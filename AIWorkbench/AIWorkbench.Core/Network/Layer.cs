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
    ///     A fully connected layer. Each neuron adds up its inputs, each
    ///     multiplied by a weight, adds a bias, and passes the sum through
    ///     the activation function. Everything the layer has learned is
    ///     held in its weights and biases.
    /// </summary>

    public class Layer : ILayer
    {
        private double[] _biases;
        private double[][] _weights;
        private double[]? _lastSums;
        private double[]? _lastInputs;
        private readonly IActivationFunction _activation;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a new layer with fresh starting weights and
        ///     biases of zero.
        /// </summary>
        /// <param name="inputCount">
        ///     The number of values the layer accepts.
        /// </param>
        /// <param name="outputCount">
        ///     The number of neurons.
        /// </param>
        /// <param name="activation">
        ///     The activation function applied to each weighted sum.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the starting weights.
        /// </param>

        public Layer(int inputCount, int outputCount, IActivationFunction activation, IWeightInitializer initializer)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inputCount);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(outputCount);
            ArgumentNullException.ThrowIfNull(activation);
            ArgumentNullException.ThrowIfNull(initializer);

            _activation = activation;
            _weights = new double[outputCount][];
            _biases = new double[outputCount];

            for(var neuron = 0; neuron < outputCount; neuron++)
            {
                _weights[neuron] = new double[inputCount];

                for(var input = 0; input < inputCount; input++)
                {
                    _weights[neuron][input] = initializer.NextWeight(inputCount);
                }
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates a layer from weights and biases that were learned
        ///     earlier. This is how a saved model is restored.
        /// </summary>
        /// <param name="weights">
        ///     The weights, indexed by neuron and then by input.
        /// </param>
        /// <param name="biases">
        ///     The bias of each neuron.
        /// </param>
        /// <param name="activation">
        ///     The activation function applied to each weighted sum.
        /// </param>

        public Layer(double[][] weights, double[] biases, IActivationFunction activation)
        {
            ArgumentNullException.ThrowIfNull(weights);
            ArgumentNullException.ThrowIfNull(biases);
            ArgumentNullException.ThrowIfNull(activation);

            if(weights.Length == 0 || weights.Length != biases.Length)
            {
                throw new ArgumentException("There must be at least one neuron, with one bias for each.");
            }

            _activation = activation;
            _biases = (double[])biases.Clone();
            _weights = new double[weights.Length][];

            for(var neuron = 0; neuron < weights.Length; neuron++)
            {
                if(weights[neuron] == null || weights[neuron].Length == 0 || weights[neuron].Length != weights[0].Length)
                {
                    throw new ArgumentException("Every neuron must have the same, non-zero number of weights.");
                }

                _weights[neuron] = (double[])weights[neuron].Clone();
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the layer accepts.
        /// </summary>

        public int InputCount => _weights[0].Length;

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of neurons.
        /// </summary>

        public int OutputCount => _weights.Length;

        // ------------------------------------------------
        /// <summary>
        ///     Gets the weight that scales one input of one neuron.
        /// </summary>
        /// <param name="neuron">
        ///     The zero-based neuron index.
        /// </param>
        /// <param name="input">
        ///     The zero-based input index.
        /// </param>
        /// <returns>
        ///     The weight.
        /// </returns>

        public double GetWeight(int neuron, int input)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(neuron);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(neuron, OutputCount);
            ArgumentOutOfRangeException.ThrowIfNegative(input);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(input, InputCount);

            return _weights[neuron][input];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the bias of one neuron.
        /// </summary>
        /// <param name="neuron">
        ///     The zero-based neuron index.
        /// </param>
        /// <returns>
        ///     The bias.
        /// </returns>

        public double GetBias(int neuron)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(neuron);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(neuron, OutputCount);

            return _biases[neuron];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Calculates activation(bias + sum of weight * input)
        ///     for each neuron.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The activated output of each neuron.
        /// </returns>

        public double[] Forward(double[] inputs)
        {
            ArgumentNullException.ThrowIfNull(inputs);

            if(inputs.Length != InputCount)
            {
                throw new ArgumentException($"Expected {InputCount} inputs but received {inputs.Length}.", nameof(inputs));
            }

            var sums = new double[OutputCount];
            var outputs = new double[OutputCount];

            for(var neuron = 0; neuron < OutputCount; neuron++)
            {
                var sum = _biases[neuron];

                for(var input = 0; input < InputCount; input++)
                {
                    sum += _weights[neuron][input] * inputs[input];
                }

                sums[neuron] = sum;
                outputs[neuron] = _activation.Activate(sum);
            }

            _lastSums = sums;
            _lastInputs = (double[])inputs.Clone();

            return outputs;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Moves every weight and bias a small step in the direction
        ///     that reduces the error (gradient descent), and returns the
        ///     error slopes for the previous layer.
        /// </summary>
        /// <param name="outputGradient">
        ///     How the error changes as each output of this layer changes.
        /// </param>
        /// <param name="learningRate">
        ///     The size of the adjustment step.
        /// </param>
        /// <returns>
        ///     How the error changes as each input of this layer changes.
        /// </returns>

        public double[] Backward(double[] outputGradient, double learningRate)
        {
            ArgumentNullException.ThrowIfNull(outputGradient);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(learningRate);

            if(_lastInputs == null || _lastSums == null)
            {
                throw new InvalidOperationException("Forward must be called before Backward.");
            }

            if(outputGradient.Length != OutputCount)
            {
                throw new ArgumentException($"Expected {OutputCount} gradients but received {outputGradient.Length}.", nameof(outputGradient));
            }

            var inputGradient = new double[InputCount];

            for(var neuron = 0; neuron < OutputCount; neuron++)
            {
                // How the error changes as this neuron's weighted sum changes (the chain rule).

                var delta = outputGradient[neuron] * _activation.Derivative(_lastSums[neuron]);

                for(var input = 0; input < InputCount; input++)
                {
                    // Pass the slope back using the weight as it was during Forward, then learn.

                    inputGradient[input] += delta * _weights[neuron][input];
                    _weights[neuron][input] -= learningRate * delta * _lastInputs[input];
                }

                _biases[neuron] -= learningRate * delta;
            }

            return inputGradient;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a neuron whose weights come from the initializer and
        ///     whose bias is zero. The values remembered by the last Forward
        ///     call are discarded, because they no longer match the layer.
        /// </summary>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new neuron.
        /// </param>

        public void AddOutput(IWeightInitializer initializer)
        {
            ArgumentNullException.ThrowIfNull(initializer);

            var newWeights = new double[InputCount];

            for(var input = 0; input < newWeights.Length; input++)
            {
                newWeights[input] = initializer.NextWeight(InputCount);
            }

            Array.Resize(ref _weights, _weights.Length + 1);
            Array.Resize(ref _biases, _biases.Length + 1);

            _lastSums = null;
            _lastInputs = null;
            _weights[_weights.Length - 1] = newWeights;
        }
    }
}
