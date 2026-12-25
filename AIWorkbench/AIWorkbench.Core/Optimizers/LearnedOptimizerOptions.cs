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
    ///     The settings for training a learned optimizer by evolution.
    /// </summary>

    public class LearnedOptimizerOptions
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many random changes are tried each generation. Each is tried in both
        ///     directions, so twice this many candidates are measured.
        /// </summary>

        public int Population { get; set; } = 8;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many generations the training lasts.
        /// </summary>

        public int Generations { get; set; } = 150;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how large the random changes are.
        /// </summary>

        public double Sigma { get; set; } = 0.2;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how far the parameters move each generation toward the changes that helped.
        /// </summary>

        public double LearningRate { get; set; } = 0.3;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many candidates are measured at the same time.
        /// </summary>

        public int MaxParallelism { get; set; } = Environment.ProcessorCount;
    }
}
