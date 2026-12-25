#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Divides lessons into training and test sets by date.
    /// </summary>

    public interface IForecastSplitter
    {
        // ------------------------------------------------
        /// <summary>
        ///     Takes the first part of the lessons for training and the rest
        ///     for testing, never mixing them. Shuffling would let the model
        ///     learn from days after the ones it is tested on, which is not
        ///     how it will be used. A gap of one horizon is also left between
        ///     the two sets: a lesson's target looks that many days ahead, so
        ///     the last training lessons would otherwise overlap the first
        ///     test lessons and flatter the score.
        /// </summary>
        /// <param name="examples">
        ///     The lessons, oldest first.
        /// </param>
        /// <param name="trainFraction">
        ///     The fraction of the lessons to train on, above 0 and below 1.
        /// </param>
        /// <param name="horizon">
        ///     How many trading days ahead the targets look. At least 1.
        /// </param>
        /// <returns>
        ///     The two sets.
        /// </returns>

        ForecastSplit Split(IReadOnlyList<ForecastExample> examples, double trainFraction, int horizon);
    }
}
