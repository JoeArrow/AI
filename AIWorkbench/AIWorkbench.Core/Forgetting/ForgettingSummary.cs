#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     How the networks taught with one replay count did, on average.
    /// </summary>

    public class ForgettingSummary
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the summary.
        /// </summary>
        /// <param name="replayCount">
        ///     The replay count all the runs share.
        /// </param>
        /// <param name="runs">
        ///     The runs. There must be at least one, and each must have used this replay count.
        /// </param>

        public ForgettingSummary(int replayCount, IReadOnlyList<ForgettingRun> runs)
        {
            ArgumentNullException.ThrowIfNull(runs);

            if(runs.Count == 0)
            {
                throw new ArgumentException("At least one run is required.", nameof(runs));
            }

            if(runs.Any(run => run.ReplayCount != replayCount))
            {
                throw new ArgumentException("Every run must have used the same replay count.", nameof(runs));
            }

            ReplayCount = replayCount;
            Runs = runs.ToList();
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the replay count the runs share.
        /// </summary>

        public int ReplayCount { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the runs.
        /// </summary>

        public IReadOnlyList<ForgettingRun> Runs { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average share of the original points right before the new lesson.
        /// </summary>

        public double MeanOriginalBefore => Runs.Average(run => run.OriginalBefore);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average share of the original points still right after the new lesson.
        /// </summary>

        public double MeanOriginalAfter => Runs.Average(run => run.OriginalAfter);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the lowest share of the original points still right in any run.
        /// </summary>

        public double LowestOriginalAfter => Runs.Min(run => run.OriginalAfter);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the highest share of the original points still right in any run.
        /// </summary>

        public double HighestOriginalAfter => Runs.Max(run => run.OriginalAfter);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average amount forgotten.
        /// </summary>

        public double MeanForgotten => Runs.Average(run => run.Forgotten);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average share of the new category's points classified correctly.
        /// </summary>

        public double MeanNewTaskAccuracy => Runs.Average(run => run.NewTaskAccuracy);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average number of rounds the new lesson took.
        /// </summary>

        public double MeanNewTaskEpochs => Runs.Average(run => run.NewTaskEpochs);
    }
}
