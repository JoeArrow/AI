#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Measures optimizers by letting each one train a network on a set of problems.
    /// </summary>

    public class OptimizerBenchmark : IOptimizerBenchmark
    {
        private readonly IGradientCalculator _gradients;
        private readonly ILossFunction _lossFunction;
        private readonly IWeightSnapshotter _snapshotter;
        private readonly IActivationFunction _activation;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the benchmark.
        /// </summary>
        /// <param name="gradients">
        ///     Finds the gradient at the network's current weights.
        /// </param>
        /// <param name="lossFunction">
        ///     Measures the error at the end.
        /// </param>
        /// <param name="snapshotter">
        ///     Builds a network from weights, so its error can be measured.
        /// </param>
        /// <param name="activation">
        ///     The activation function that every layer uses.
        /// </param>

        public OptimizerBenchmark(IGradientCalculator gradients, ILossFunction lossFunction, IWeightSnapshotter snapshotter, IActivationFunction activation)
        {
            ArgumentNullException.ThrowIfNull(gradients);
            ArgumentNullException.ThrowIfNull(lossFunction);
            ArgumentNullException.ThrowIfNull(snapshotter);
            ArgumentNullException.ThrowIfNull(activation);

            _gradients = gradients;
            _lossFunction = lossFunction;
            _snapshotter = snapshotter;
            _activation = activation;
        }

        // ----------------------------------------------------
        public double AverageFinalLoss(Func<IOptimizer> create, IReadOnlyList<OptimizerTask> tasks, int steps)
        {
            ArgumentNullException.ThrowIfNull(create);
            ArgumentNullException.ThrowIfNull(tasks);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);

            if(tasks.Count == 0)
            {
                throw new ArgumentException("At least one task is required.", nameof(tasks));
            }

            var total = 0.0;

            foreach(var task in tasks)
            {
                total += Measure(Trajectory(create(), task, steps).Last(), task);
            }

            return total / tasks.Count;
        }

        // ----------------------------------------------------
        public double[] LossCurve(IOptimizer optimizer, OptimizerTask task, int steps)
        {
            ArgumentNullException.ThrowIfNull(optimizer);
            ArgumentNullException.ThrowIfNull(task);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);

            return Trajectory(optimizer, task, steps).Select(weights => Measure(weights, task)).ToArray();
        }

        // ----------------------------------------------------
        private IEnumerable<double[]> Trajectory(IOptimizer optimizer, OptimizerTask task, int steps)
        {
            var weights = (double[])task.StartWeights.Clone();

            optimizer.Reset();

            yield return weights;

            for(var step = 0; step < steps; step++)
            {
                weights = optimizer.Step(weights, _gradients.Calculate(weights, task.LayerSizes, task.Samples));

                yield return weights;
            }
        }

        // ----------------------------------------------------
        private double Measure(double[] weights, OptimizerTask task)
        {
            var network = _snapshotter.Restore(weights, task.LayerSizes, _activation);
            var total = 0.0;

            foreach(var sample in task.Samples)
            {
                total += _lossFunction.Calculate(network.Predict(sample.Inputs), sample.Targets);
            }

            return total / task.Samples.Count;
        }
    }
}
