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
    ///     The settings for the optimizer experiment.
    /// </summary>

    public class OptimizerExperimentOptions
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many problems the learned optimizer is trained on, and the baselines'
        ///     learning rates are chosen on.
        /// </summary>

        public int TrainingTasks { get; set; } = 8;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many new problems the optimizers are finally judged on.
        /// </summary>

        public int TestTasks { get; set; } = 30;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many steps an optimizer gets on each problem.
        /// </summary>

        public int Steps { get; set; } = 30;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the learning rates tried for plain SGD. The best on the training problems is used.
        /// </summary>

        public double[] SgdRates { get; set; } = { 0.1, 0.3, 0.5, 1.0, 2.0, 4.0, 8.0, 16.0, 32.0 };

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the learning rates tried for Adam. The best on the training problems is used.
        /// </summary>

        public double[] AdamRates { get; set; } = { 0.01, 0.03, 0.1, 0.3, 0.5, 1.0, 2.0 };

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the settings for training the learned optimizer.
        /// </summary>

        public LearnedOptimizerOptions Learned { get; set; } = new LearnedOptimizerOptions();
    }
}
