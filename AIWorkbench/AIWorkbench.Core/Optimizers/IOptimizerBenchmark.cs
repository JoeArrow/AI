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
    ///     Measures how well an optimizer solves problems.
    /// </summary>

    public interface IOptimizerBenchmark
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Lets an optimizer train a fresh network on each problem for a fixed number of steps and
        ///     measures the error at the end.
        /// </summary>
        /// <param name="create">
        ///     Makes a new optimizer. It is called once for each problem, so that nothing one problem
        ///     taught an optimizer leaks into the next.
        /// </param>
        /// <param name="tasks">
        ///     The problems.
        /// </param>
        /// <param name="steps">
        ///     How many steps the optimizer gets on each problem.
        /// </param>
        /// <returns>
        ///     The average final error over the problems; lower is better.
        /// </returns>

        double AverageFinalLoss(Func<IOptimizer> create, IReadOnlyList<OptimizerTask> tasks, int steps);

        // ----------------------------------------------------
        /// <summary>
        ///     Lets one optimizer train a fresh network on one problem and measures the error before
        ///     the first step and again after every step.
        /// </summary>
        /// <param name="optimizer">
        ///     The optimizer. It is reset first.
        /// </param>
        /// <param name="task">
        ///     The problem.
        /// </param>
        /// <param name="steps">
        ///     How many steps the optimizer gets.
        /// </param>
        /// <returns>
        ///     The error at each point, one more value than there are steps.
        /// </returns>

        double[] LossCurve(IOptimizer optimizer, OptimizerTask task, int steps);
    }
}
