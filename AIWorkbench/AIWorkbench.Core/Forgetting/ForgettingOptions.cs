#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     The settings for the forgetting experiment.
    /// </summary>

    public class ForgettingOptions
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many earlier samples are mixed into each round of the new lesson, for
        ///     each run of the experiment. The default is every number from 0 to 30; the network
        ///     remembers 30 samples from its first lesson.
        /// </summary>

        public int[] ReplayCounts { get; set; } = Enumerable.Range(0, 31).ToArray();

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many networks are taught for each replay count, each with its own seed, so
        ///     that the results can be averaged.
        /// </summary>

        public int SeedCount { get; set; } = 10;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the seed of the first network. Each later one uses the next number.
        /// </summary>

        public int FirstSeed { get; set; } = 1;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many hidden neurons each network has.
        /// </summary>

        public int HiddenCount { get; set; } = 4;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how the first lesson, the two original categories, is taught.
        /// </summary>

        public TrainingOptions FirstTask { get; set; } = new TrainingOptions { Epochs = 2000, TargetLoss = 0.02 };

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how the new lesson, the third category, is taught.
        /// </summary>

        public TrainingOptions NewTask { get; set; } = new TrainingOptions { Epochs = 1000, TargetLoss = 0.02 };
    }
}
