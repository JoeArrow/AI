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
    ///     Ranks lessons by how wrong the model was.
    /// </summary>

    public class ForecastMissFinder : IForecastMissFinder
    {
        // ------------------------------------------------
        /// <summary>
        ///     Returns the biggest misses.
        /// </summary>

        public IReadOnlyList<ForecastMiss> Largest(IForecastModel model, IReadOnlyList<ForecastExample> examples, int count)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(examples);
            ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

            return examples
                .Select(e => new ForecastMiss(e, model.PredictReturn(e.Inputs)))
                .OrderByDescending(m => m.AbsoluteError)
                .Take(count)
                .ToList();
        }
    }
}
