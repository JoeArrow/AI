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
    ///     What running the optimizer experiment with several seeds found.
    /// </summary>

    public class OptimizerSeedStudyResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the result.
        /// </summary>
        /// <param name="firstSeed">
        ///     The seed of the first run. The next run used the next number, and so on.
        /// </param>
        /// <param name="runs">
        ///     The result of each run, in seed order. There must be at least one, and each must score the
        ///     same optimizers in the same order.
        /// </param>

        public OptimizerSeedStudyResult(int firstSeed, IReadOnlyList<OptimizerExperimentResult> runs)
        {
            ArgumentNullException.ThrowIfNull(runs);

            if(runs.Count == 0)
            {
                throw new ArgumentException("At least one run is required.", nameof(runs));
            }

            var optimizers = runs[0].Scores.Count;

            if(runs.Any(run => run.Scores.Count != optimizers))
            {
                throw new ArgumentException("Every run must score the same optimizers.", nameof(runs));
            }

            FirstSeed = firstSeed;
            Runs = runs.ToList();
            Summaries = Summarize(Runs, optimizers);
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the seed of the first run.
        /// </summary>

        public int FirstSeed { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the result of each run, in seed order.
        /// </summary>

        public IReadOnlyList<OptimizerExperimentResult> Runs { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets a summary for each optimizer, in the order the runs list them.
        /// </summary>

        public IReadOnlyList<OptimizerSeedSummary> Summaries { get; }

        // ----------------------------------------------------
        private static List<OptimizerSeedSummary> Summarize(IReadOnlyList<OptimizerExperimentResult> runs, int optimizers)
        {
            var wins = new int[optimizers];

            foreach(var run in runs)
            {
                var winner = 0;

                // A tie goes to the optimizer listed first.

                for(var i = 1; i < optimizers; i++)
                {
                    if(run.Scores[i].TestLoss < run.Scores[winner].TestLoss)
                    {
                        winner = i;
                    }
                }

                wins[winner]++;
            }

            var retVal = new List<OptimizerSeedSummary>();

            for(var i = 0; i < optimizers; i++)
            {
                var index = i;

                retVal.Add(new OptimizerSeedSummary(runs[0].Scores[i].Name, runs.Select(run => run.Scores[index].TestLoss).ToList(), wins[i]));
            }

            return retVal;
        }
    }
}
