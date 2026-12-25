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
    ///     Finds the days a model got most wrong.
    /// </summary>

    public interface IForecastMissFinder
    {
        // ------------------------------------------------
        /// <summary>
        ///     Asks the model about every lesson and returns the ones with the
        ///     biggest errors, biggest first.
        /// </summary>
        /// <param name="model">
        ///     The model to check.
        /// </param>
        /// <param name="examples">
        ///     The lessons to check it on.
        /// </param>
        /// <param name="count">
        ///     How many misses to return at most. At least 1.
        /// </param>
        /// <returns>
        ///     The misses, biggest error first.
        /// </returns>

        IReadOnlyList<ForecastMiss> Largest(IForecastModel model, IReadOnlyList<ForecastExample> examples, int count);
    }
}
