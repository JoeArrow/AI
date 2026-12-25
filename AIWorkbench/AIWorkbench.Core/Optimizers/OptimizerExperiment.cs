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
    ///     Runs the optimizer experiment. Fairness matters here: the two baselines are not left at a
    ///     poor setting. Each gets the learning rate, from a list, that does best on the same training
    ///     problems the learned optimizer practises on.
    /// </summary>

    public class OptimizerExperiment : IOptimizerExperiment
    {
        private readonly IOptimizerTaskSource _taskSource;
        private readonly IOptimizerBenchmark _benchmark;
        private readonly ILearnedOptimizerTrainer _trainer;
        private readonly IWeightSnapshotter _snapshotter;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the experiment.
        /// </summary>
        /// <param name="taskSource">
        ///     Supplies the training and test problems.
        /// </param>
        /// <param name="benchmark">
        ///     Scores an optimizer on a set of problems.
        /// </param>
        /// <param name="trainer">
        ///     Trains the learned optimizer.
        /// </param>
        /// <param name="snapshotter">
        ///     Builds the learned optimizer's tiny network from its parameters.
        /// </param>

        public OptimizerExperiment(IOptimizerTaskSource taskSource, IOptimizerBenchmark benchmark, ILearnedOptimizerTrainer trainer, IWeightSnapshotter snapshotter)
        {
            ArgumentNullException.ThrowIfNull(taskSource);
            ArgumentNullException.ThrowIfNull(benchmark);
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(snapshotter);

            _taskSource = taskSource;
            _benchmark = benchmark;
            _trainer = trainer;
            _snapshotter = snapshotter;
        }

        // ----------------------------------------------------
        public OptimizerExperimentResult Run(OptimizerExperimentOptions options, Random random, Action<int, double>? progress = null)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(random);
            ArgumentNullException.ThrowIfNull(options.SgdRates);
            ArgumentNullException.ThrowIfNull(options.AdamRates);
            ArgumentNullException.ThrowIfNull(options.Learned);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TrainingTasks);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TestTasks);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Steps);

            if(options.SgdRates.Length == 0 || options.AdamRates.Length == 0)
            {
                throw new ArgumentException("At least one learning rate is needed for each baseline.", nameof(options));
            }

            var training = _taskSource.Create(random, options.TrainingTasks);
            var test = _taskSource.Create(random, options.TestTasks);

            var sgdRate = BestRate(options.SgdRates, rate => new SgdOptimizer(rate), training, options.Steps);
            var adamRate = BestRate(options.AdamRates, rate => new AdamOptimizer(rate), training, options.Steps);
            var learned = _trainer.Train(training, options.Steps, options.Learned, random, progress);

            var scores = new List<OptimizerScore>
            {
                Score(() => new SgdOptimizer(sgdRate), sgdRate, training, test, options.Steps),
                Score(() => new AdamOptimizer(adamRate), adamRate, training, test, options.Steps),
                Score(() => new LearnedOptimizer(learned.Parameters, _snapshotter), null, training, test, options.Steps)
            };

            return new OptimizerExperimentResult(scores, learned, test);
        }

        // ----------------------------------------------------
        private double BestRate(double[] rates, Func<double, IOptimizer> create, IReadOnlyList<OptimizerTask> training, int steps)
        {
            var retVal = rates[0];
            var best = double.MaxValue;

            foreach(var rate in rates)
            {
                var loss = _benchmark.AverageFinalLoss(() => create(rate), training, steps);

                if(loss < best)
                {
                    best = loss;
                    retVal = rate;
                }
            }

            return retVal;
        }

        // ----------------------------------------------------
        private OptimizerScore Score(Func<IOptimizer> create, double? rate, IReadOnlyList<OptimizerTask> training, IReadOnlyList<OptimizerTask> test, int steps)
        {
            var optimizer = create();

            return new OptimizerScore(
                optimizer.Name,
                optimizer.MemoryPerWeight,
                rate,
                _benchmark.AverageFinalLoss(create, training, steps),
                _benchmark.AverageFinalLoss(create, test, steps),
                create);
        }
    }
}
