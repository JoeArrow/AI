#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     What a weight forecast experiment found. Each loss is the average, over the
    ///     test networks, of the error on the task's examples.
    /// </summary>

    public class WeightForecastResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the result.
        /// </summary>
        /// <param name="runs">
        ///     What happened to each test network. There must be at least one.
        /// </param>

        public WeightForecastResult(IReadOnlyList<WeightForecastRun> runs)
        {
            ArgumentNullException.ThrowIfNull(runs);

            if(runs.Count == 0)
            {
                throw new ArgumentException("At least one test network is required.", nameof(runs));
            }

            Runs = runs.ToList();
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets what happened to each test network.
        /// </summary>

        public IReadOnlyList<WeightForecastRun> Runs { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how many test networks the losses are averaged over.
        /// </summary>

        public int TestRuns => Runs.Count;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average error at the early weights.
        /// </summary>

        public double EarlyLoss => Runs.Average(run => run.EarlyLoss);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average error at the forecast weights.
        /// </summary>

        public double ForecastLoss => Runs.Average(run => run.ForecastLoss);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average error at the late weights, after real training.
        /// </summary>

        public double TrainedLoss => Runs.Average(run => run.TrainedLoss);

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how much of the distance from the early error to the trained error the
        ///     forecast covered: 1 means the forecast is as good as real training, 0 means
        ///     it is no better than the early weights. It is 0 when training made no difference.
        /// </summary>

        public double GapClosed
        {
            get
            {
                var gap = EarlyLoss - TrainedLoss;

                return gap > 0.0 ? (EarlyLoss - ForecastLoss) / gap : 0.0;
            }
        }
    }
}
