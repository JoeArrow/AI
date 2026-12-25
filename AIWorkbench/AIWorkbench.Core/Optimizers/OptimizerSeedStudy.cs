#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Runs the optimizer experiment several times, each with its own seed.
    /// </summary>

    public class OptimizerSeedStudy : IOptimizerSeedStudy
    {
        private readonly IOptimizerExperiment _experiment;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the study.
        /// </summary>
        /// <param name="experiment">
        ///     The experiment to run for each seed.
        /// </param>

        public OptimizerSeedStudy(IOptimizerExperiment experiment)
        {
            ArgumentNullException.ThrowIfNull(experiment);

            _experiment = experiment;
        }

        // ----------------------------------------------------
        public OptimizerSeedStudyResult Run(OptimizerExperimentOptions options, int firstSeed, int seedCount, Action<int, int, double>? progress = null)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seedCount);

            var runs = new List<OptimizerExperimentResult>();

            for(var i = 0; i < seedCount; i++)
            {
                var run = i;
                Action<int, double>? report = progress == null ? null : (generation, loss) => progress(run, generation, loss);

                runs.Add(_experiment.Run(options, new Random(firstSeed + i), report));
            }

            return new OptimizerSeedStudyResult(firstSeed, runs);
        }
    }
}
