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
    ///     What the forgetting experiment found.
    /// </summary>

    public class ForgettingResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the result.
        /// </summary>
        /// <param name="runs">
        ///     Every run, in any order. There must be at least one.
        /// </param>

        public ForgettingResult(IReadOnlyList<ForgettingRun> runs)
        {
            ArgumentNullException.ThrowIfNull(runs);

            if(runs.Count == 0)
            {
                throw new ArgumentException("At least one run is required.", nameof(runs));
            }

            Runs = runs.ToList();
            Summaries = Runs
                .GroupBy(run => run.ReplayCount)
                .OrderBy(group => group.Key)
                .Select(group => new ForgettingSummary(group.Key, group.ToList()))
                .ToList();
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets every run.
        /// </summary>

        public IReadOnlyList<ForgettingRun> Runs { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets a summary for each replay count, lowest first.
        /// </summary>

        public IReadOnlyList<ForgettingSummary> Summaries { get; }
    }
}
