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
    ///     Builds and trains a forecasting model from lessons.
    /// </summary>

    public interface IForecastTrainer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Scales the lessons, builds a network and trains it. The
        ///     scalers are fitted to these lessons only, and are kept with
        ///     the model so it can be used on real numbers afterwards.
        /// </summary>
        /// <param name="examples">
        ///     The lessons to learn from. At least one.
        /// </param>
        /// <param name="horizon">
        ///     How many trading days ahead the lessons' targets look.
        /// </param>
        /// <param name="options">
        ///     How to build and train.
        /// </param>
        /// <returns>
        ///     The trained model and how training went.
        /// </returns>

        ForecastTrainingOutcome Train(IReadOnlyList<ForecastExample> examples, int horizon, ForecastOptions options);
    }
}
