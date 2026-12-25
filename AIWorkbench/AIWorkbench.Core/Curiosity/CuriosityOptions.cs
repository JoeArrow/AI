#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     The settings for a curiosity experiment.
    /// </summary>

    public class CuriosityOptions
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many bursts of practice the learner may spend in all.
        /// </summary>

        public int Rounds { get; set; } = 60;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many epochs make up one burst of practice on one task.
        /// </summary>

        public int EpochsPerBurst { get; set; } = 30;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the size of each adjustment step while practising.
        /// </summary>

        public double LearningRate { get; set; } = 0.5;
    }
}
