#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     The settings for a training run.
    /// </summary>

    public class TrainingOptions
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the size of each adjustment step. Too large
        ///     and the network overshoots; too small and it learns slowly.
        /// </summary>

        public double LearningRate { get; set; } = 0.5;

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the maximum number of passes over the samples.
        /// </summary>

        public int Epochs { get; set; } = 1000;

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets the average error at which training stops
        ///     early. The default of zero means train for every epoch.
        /// </summary>

        public double TargetLoss { get; set; } = 0.0;

        // ------------------------------------------------
        /// <summary>
        ///     Gets or sets a method called after every epoch with the epoch
        ///     number (starting at 1) and the average error for that epoch.
        ///     Return false to stop training early. This is how a screen can
        ///     show the network while it learns.
        /// </summary>

        public Func<int, double, bool>? EpochCompleted { get; set; }
    }
}
