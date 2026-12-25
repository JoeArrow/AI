#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     An optimizer that is itself a tiny neural network. For every weight it is shown the gradient
    ///     and a running average of the gradient (the momentum), and it answers with how far to move that
    ///     weight. The same tiny network is used for every weight, so it needs no memory of its own beyond
    ///     one momentum number per weight. Its answer is squeezed into the range minus to plus the largest
    ///     step. What it does is set by its parameters, which are found by training, not by hand.
    /// </summary>

    public class LearnedOptimizer : IOptimizer
    {
        // ----------------------------------------------------
        /// <summary>
        ///     The size of the input, hidden layer and output of the tiny network.
        /// </summary>

        public static readonly int[] LayerSizes = { 2, 4, 1 };

        // ----------------------------------------------------
        /// <summary>
        ///     The number of weights and biases that define the tiny network.
        /// </summary>

        public const int ParameterCount = 17;

        private const double Beta = 0.9;
        private const double FeatureScale = 10.0;
        private const double LargestStep = 0.5;
        private readonly INeuralNetwork _network;
        private double[]? _momentum;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the optimizer.
        /// </summary>
        /// <param name="parameters">
        ///     The tiny network's weights and biases, as a snapshot. There must be ParameterCount of them.
        /// </param>
        /// <param name="snapshotter">
        ///     Builds the tiny network from the parameters.
        /// </param>

        public LearnedOptimizer(IReadOnlyList<double> parameters, IWeightSnapshotter snapshotter)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            ArgumentNullException.ThrowIfNull(snapshotter);

            if(parameters.Count != ParameterCount)
            {
                throw new ArgumentException($"The tiny network needs {ParameterCount} parameters but {parameters.Count} were given.", nameof(parameters));
            }

            _network = snapshotter.Restore(parameters.ToArray(), LayerSizes, new SigmoidActivation());
        }

        // ----------------------------------------------------
        public string Name => "Learned";

        // ----------------------------------------------------
        public int MemoryPerWeight => 1;

        // ----------------------------------------------------
        public void Reset()
        {
            _momentum = null;
        }

        // ----------------------------------------------------
        public double[] Step(double[] weights, double[] gradient)
        {
            ArgumentNullException.ThrowIfNull(weights);
            ArgumentNullException.ThrowIfNull(gradient);

            if(weights.Length != gradient.Length)
            {
                throw new ArgumentException("There must be one gradient for each weight.", nameof(gradient));
            }

            if(_momentum == null || _momentum.Length != weights.Length)
            {
                _momentum = new double[weights.Length];
            }

            var retVal = new double[weights.Length];

            for(var i = 0; i < retVal.Length; i++)
            {
                _momentum[i] = Beta * _momentum[i] + (1.0 - Beta) * gradient[i];

                var answer = _network.Predict(new[] { gradient[i] * FeatureScale, _momentum[i] * FeatureScale })[0];

                // The answer is between 0 and 1; 0.5 means stay still.

                retVal[i] = weights[i] - (answer - 0.5) * 2.0 * LargestStep;
            }

            return retVal;
        }
    }
}
