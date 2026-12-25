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
    ///     Runs the optimizer experiment several times, each with its own seed, so that one lucky or
    ///     unlucky run does not decide the answer.
    /// </summary>

    public interface IOptimizerSeedStudy
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Runs the experiment once for each seed.
        /// </summary>
        /// <param name="options">
        ///     The experiment settings, the same for every run.
        /// </param>
        /// <param name="firstSeed">
        ///     The seed of the first run. Each later run uses the next number.
        /// </param>
        /// <param name="seedCount">
        ///     How many runs to make. It must be at least one.
        /// </param>
        /// <param name="progress">
        ///     Called after each generation of each run's training with the run's number, counting from 0,
        ///     the generation's number, counting from 1, and the error on the training problems. It may
        ///     be null.
        /// </param>
        /// <returns>
        ///     The result of every run, with a summary for each optimizer.
        /// </returns>

        OptimizerSeedStudyResult Run(OptimizerExperimentOptions options, int firstSeed, int seedCount, Action<int, int, double>? progress = null);
    }
}
