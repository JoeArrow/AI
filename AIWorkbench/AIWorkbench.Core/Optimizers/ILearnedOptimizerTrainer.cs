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
    ///     Finds the parameters of a learned optimizer by evolution.
    /// </summary>

    public interface ILearnedOptimizerTrainer
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Trains the optimizer. Each generation, random changes are made to its parameters. A change
        ///     and its opposite are each tried on the training problems, and the parameters move toward
        ///     the changes whose optimizer finished with the lower error. The search wanders, so the
        ///     parameters returned are the best of all the generations, not necessarily the last.
        /// </summary>
        /// <param name="tasks">
        ///     The training problems.
        /// </param>
        /// <param name="steps">
        ///     How many steps an optimizer gets on each problem.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <param name="random">
        ///     Chooses the starting parameters and the random changes.
        /// </param>
        /// <param name="progress">
        ///     Called after each generation with its number, counting from 1, and the error on the
        ///     training problems. It may be null.
        /// </param>
        /// <returns>
        ///     The best parameters found and how the error fell.
        /// </returns>

        LearnedOptimizerResult Train(IReadOnlyList<OptimizerTask> tasks, int steps, LearnedOptimizerOptions options, Random random, Action<int, double>? progress = null);
    }
}
