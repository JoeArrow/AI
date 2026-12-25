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
    ///     Compares a learned optimizer with plain SGD and with Adam.
    /// </summary>

    public interface IOptimizerExperiment
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Runs the experiment. SGD and Adam each get the best learning rate from a list, chosen on the
        ///     training problems. The learned optimizer is trained on the same problems. All three are then
        ///     judged on new problems none of them has seen.
        /// </summary>
        /// <param name="options">
        ///     The settings.
        /// </param>
        /// <param name="random">
        ///     Chooses the problems and drives the training.
        /// </param>
        /// <param name="progress">
        ///     Called after each generation of the learned optimizer's training with its number and the
        ///     error on the training problems. It may be null.
        /// </param>
        /// <returns>
        ///     A score for each optimizer, and how the learned optimizer's training went.
        /// </returns>

        OptimizerExperimentResult Run(OptimizerExperimentOptions options, Random random, Action<int, double>? progress = null);
    }
}
