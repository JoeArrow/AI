#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Trains a learned optimizer with a simple form of evolution. Nothing is differentiated:
    ///     the optimizer is only ever run and scored, which is why even a network used as an optimizer
    ///     can be trained this way.
    /// </summary>

    public class LearnedOptimizerTrainer : ILearnedOptimizerTrainer
    {
        private const double StartSpread = 0.3;
        private readonly IOptimizerBenchmark _benchmark;
        private readonly IWeightSnapshotter _snapshotter;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the trainer.
        /// </summary>
        /// <param name="benchmark">
        ///     Scores a candidate optimizer on the training problems.
        /// </param>
        /// <param name="snapshotter">
        ///     Builds a candidate optimizer's tiny network from its parameters.
        /// </param>

        public LearnedOptimizerTrainer(IOptimizerBenchmark benchmark, IWeightSnapshotter snapshotter)
        {
            ArgumentNullException.ThrowIfNull(benchmark);
            ArgumentNullException.ThrowIfNull(snapshotter);

            _benchmark = benchmark;
            _snapshotter = snapshotter;
        }

        // ----------------------------------------------------
        public LearnedOptimizerResult Train(IReadOnlyList<OptimizerTask> tasks, int steps, LearnedOptimizerOptions options, Random random, Action<int, double>? progress = null)
        {
            ArgumentNullException.ThrowIfNull(tasks);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(random);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Population);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Generations);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Sigma);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.LearningRate);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.MaxParallelism);

            if(tasks.Count == 0)
            {
                throw new ArgumentException("At least one task is required.", nameof(tasks));
            }

            var count = LearnedOptimizer.ParameterCount;
            var parameters = new double[count];

            for(var i = 0; i < count; i++)
            {
                parameters[i] = NextGaussian(random) * StartSpread;
            }

            var startLoss = Score(parameters, tasks, steps);
            var best = parameters;
            var bestLoss = startLoss;
            var bestGeneration = 0;
            var history = new List<double>();
            var parallel = new ParallelOptions { MaxDegreeOfParallelism = options.MaxParallelism };

            for(var generation = 0; generation < options.Generations; generation++)
            {
                var changes = new double[options.Population][];

                for(var k = 0; k < options.Population; k++)
                {
                    changes[k] = new double[count];

                    for(var i = 0; i < count; i++)
                    {
                        changes[k][i] = NextGaussian(random);
                    }
                }

                var advantage = new double[options.Population];
                var current = parameters;

                Parallel.For(0, options.Population, parallel, k =>
                {
                    var plus = Score(Shifted(current, changes[k], options.Sigma), tasks, steps);
                    var minus = Score(Shifted(current, changes[k], -options.Sigma), tasks, steps);

                    // Positive when the change helped: its optimizer ended with the lower error.

                    advantage[k] = minus - plus;
                });

                var spread = Spread(advantage);

                for(var k = 0; k < options.Population; k++)
                {
                    advantage[k] = spread > 0.0 ? advantage[k] / spread : 0.0;
                }

                var next = new double[count];

                for(var i = 0; i < count; i++)
                {
                    var total = 0.0;

                    for(var k = 0; k < options.Population; k++)
                    {
                        total += advantage[k] * changes[k][i];
                    }

                    next[i] = parameters[i] + options.LearningRate * total / options.Population;
                }

                parameters = next;

                var loss = Score(parameters, tasks, steps);

                history.Add(loss);

                // The search wanders, and a late generation can be worse than an earlier one. Keep the best.

                if(loss < bestLoss)
                {
                    best = parameters;
                    bestLoss = loss;
                    bestGeneration = generation + 1;
                }

                progress?.Invoke(generation + 1, loss);
            }

            return new LearnedOptimizerResult(best, startLoss, history, bestGeneration);
        }

        // ----------------------------------------------------
        private double Score(double[] parameters, IReadOnlyList<OptimizerTask> tasks, int steps)
        {
            return _benchmark.AverageFinalLoss(() => new LearnedOptimizer(parameters, _snapshotter), tasks, steps);
        }

        // ----------------------------------------------------
        private static double[] Shifted(double[] parameters, double[] change, double size)
        {
            var retVal = new double[parameters.Length];

            for(var i = 0; i < retVal.Length; i++)
            {
                retVal[i] = parameters[i] + size * change[i];
            }

            return retVal;
        }

        // ----------------------------------------------------
        private static double Spread(double[] values)
        {
            var mean = values.Average();

            return Math.Sqrt(values.Select(value => (value - mean) * (value - mean)).Average());
        }

        // ----------------------------------------------------
        private static double NextGaussian(Random random)
        {
            return Math.Sqrt(-2.0 * Math.Log(1.0 - random.NextDouble())) * Math.Cos(2.0 * Math.PI * random.NextDouble());
        }
    }
}
