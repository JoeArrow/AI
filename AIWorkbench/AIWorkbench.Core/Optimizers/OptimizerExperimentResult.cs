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
    ///     What the optimizer experiment found.
    /// </summary>

    public class OptimizerExperimentResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the result.
        /// </summary>
        /// <param name="scores">
        ///     How each optimizer did. There must be at least one.
        /// </param>
        /// <param name="learned">
        ///     How the learned optimizer's training went.
        /// </param>
        /// <param name="testTasks">
        ///     The new problems the optimizers were judged on.
        /// </param>

        public OptimizerExperimentResult(IReadOnlyList<OptimizerScore> scores, LearnedOptimizerResult learned, IReadOnlyList<OptimizerTask> testTasks)
        {
            ArgumentNullException.ThrowIfNull(scores);
            ArgumentNullException.ThrowIfNull(learned);
            ArgumentNullException.ThrowIfNull(testTasks);

            if(scores.Count == 0)
            {
                throw new ArgumentException("At least one score is required.", nameof(scores));
            }

            Scores = scores.ToList();
            Learned = learned;
            TestTasks = testTasks;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how each optimizer did.
        /// </summary>

        public IReadOnlyList<OptimizerScore> Scores { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how the learned optimizer's training went.
        /// </summary>

        public LearnedOptimizerResult Learned { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the new problems the optimizers were judged on.
        /// </summary>

        public IReadOnlyList<OptimizerTask> TestTasks { get; }
    }
}
