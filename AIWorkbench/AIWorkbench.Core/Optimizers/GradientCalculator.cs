#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Finds the gradient with the network's own backpropagation. Each example is sent back through
    ///     the network with a very small learning rate, so the weights hardly move and every example is
    ///     measured at nearly the original weights. The total distance the weights moved, divided by the
    ///     small learning rate and the number of examples, is the average gradient.
    /// </summary>

    public class GradientCalculator : IGradientCalculator
    {
        private const double Probe = 1e-7;
        private readonly ILossFunction _lossFunction;
        private readonly IWeightSnapshotter _snapshotter;
        private readonly IActivationFunction _activation;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the calculator.
        /// </summary>
        /// <param name="lossFunction">
        ///     Measures the error.
        /// </param>
        /// <param name="snapshotter">
        ///     Builds a network from a snapshot of weights, and copies the weights back out.
        /// </param>
        /// <param name="activation">
        ///     The activation function that every layer uses.
        /// </param>

        public GradientCalculator(ILossFunction lossFunction, IWeightSnapshotter snapshotter, IActivationFunction activation)
        {
            ArgumentNullException.ThrowIfNull(lossFunction);
            ArgumentNullException.ThrowIfNull(snapshotter);
            ArgumentNullException.ThrowIfNull(activation);

            _lossFunction = lossFunction;
            _snapshotter = snapshotter;
            _activation = activation;
        }

        // ----------------------------------------------------
        public double[] Calculate(double[] weights, IReadOnlyList<int> layerSizes, IReadOnlyList<TrainingSample> samples)
        {
            ArgumentNullException.ThrowIfNull(weights);
            ArgumentNullException.ThrowIfNull(layerSizes);
            ArgumentNullException.ThrowIfNull(samples);

            if(samples.Count == 0)
            {
                throw new ArgumentException("At least one sample is required.", nameof(samples));
            }

            var network = _snapshotter.Restore(weights, layerSizes, _activation);

            foreach(var sample in samples)
            {
                var predicted = network.Predict(sample.Inputs);

                network.Backpropagate(_lossFunction.Derivative(predicted, sample.Targets), Probe);
            }

            var after = _snapshotter.Capture(network);
            var retVal = new double[weights.Length];

            for(var i = 0; i < retVal.Length; i++)
            {
                retVal[i] = (weights[i] - after[i]) / (Probe * samples.Count);
            }

            return retVal;
        }
    }
}
