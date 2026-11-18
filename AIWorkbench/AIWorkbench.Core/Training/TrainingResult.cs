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
    ///     What happened during a training run.
    /// </summary>

    public class TrainingResult
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a training result.
        /// </summary>
        /// <param name="epochsRun">
        ///     The number of passes that were made.
        /// </param>
        /// <param name="finalLoss">
        ///     The average error during the last pass.
        /// </param>
        /// <param name="lossHistory">
        ///     The average error during each pass.
        /// </param>

        public TrainingResult(int epochsRun, double finalLoss, IReadOnlyList<double> lossHistory)
        {
            ArgumentNullException.ThrowIfNull(lossHistory);

            EpochsRun = epochsRun;
            FinalLoss = finalLoss;
            LossHistory = lossHistory;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of passes that were made.
        /// </summary>

        public int EpochsRun { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the average error during the last pass.
        /// </summary>

        public double FinalLoss { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the average error during each pass.
        /// </summary>

        public IReadOnlyList<double> LossHistory { get; }
    }
}
