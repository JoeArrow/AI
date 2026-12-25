#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;

namespace AIWorkbench.Core.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Measures how much a network forgets when it learns something new, and how much replaying
    ///     earlier samples prevents that.
    /// </summary>

    public class ForgettingExperiment : IForgettingExperiment
    {
        private readonly Func<int, int, IPointExperiment> _createExperiment;
        private readonly IClassificationAccuracy _accuracy;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the experiment.
        /// </summary>
        /// <param name="createExperiment">
        ///     Makes a fresh point experiment from a seed and a number of hidden neurons.
        /// </param>
        /// <param name="accuracy">
        ///     Measures how many points a network classifies correctly.
        /// </param>

        public ForgettingExperiment(Func<int, int, IPointExperiment> createExperiment, IClassificationAccuracy accuracy)
        {
            ArgumentNullException.ThrowIfNull(createExperiment);
            ArgumentNullException.ThrowIfNull(accuracy);

            _createExperiment = createExperiment;
            _accuracy = accuracy;
        }

        // ----------------------------------------------------
        public ForgettingResult Run(ForgettingOptions options, Action<int, int>? progress = null)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(options.ReplayCounts);
            ArgumentNullException.ThrowIfNull(options.FirstTask);
            ArgumentNullException.ThrowIfNull(options.NewTask);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.SeedCount);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.HiddenCount);

            if(options.ReplayCounts.Length == 0)
            {
                throw new ArgumentException("At least one replay count is required.", nameof(options));
            }

            if(options.ReplayCounts.Any(count => count < 0))
            {
                throw new ArgumentOutOfRangeException(nameof(options), "A replay count cannot be negative.");
            }

            var original = PointSets.BuildOriginalSamples();
            var corner = PointSets.BuildCornerSamples();
            var runs = new List<ForgettingRun>();
            var total = options.ReplayCounts.Length * options.SeedCount;

            foreach(var replay in options.ReplayCounts)
            {
                for(var i = 0; i < options.SeedCount; i++)
                {
                    var seed = options.FirstSeed + i;
                    var experiment = _createExperiment(seed, options.HiddenCount);

                    experiment.LearnOriginalTask(options.FirstTask);

                    var before = _accuracy.Measure(experiment.Network, original);
                    var lesson = experiment.AddCornerCategory(replay, options.NewTask);
                    var after = _accuracy.Measure(experiment.Network, original);
                    var learned = _accuracy.Measure(experiment.Network, corner);

                    runs.Add(new ForgettingRun(replay, seed, before, after, learned, lesson.EpochsRun));
                    progress?.Invoke(runs.Count, total);
                }
            }

            return new ForgettingResult(runs);
        }
    }
}
