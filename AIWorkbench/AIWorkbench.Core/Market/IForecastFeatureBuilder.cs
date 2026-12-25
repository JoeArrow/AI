#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Turns a price history into lessons for a forecasting model. A model
    ///     cannot learn from a raw price list, so each day is boiled down to
    ///     a few numbers describing the recent past: how much the price moved
    ///     lately, how jumpy it was, and how busy the trading was.
    /// </summary>

    public interface IForecastFeatureBuilder
    {
        // ------------------------------------------------
        /// <summary>
        ///     The names of the input numbers, in order.
        /// </summary>

        IReadOnlyList<string> FeatureNames { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many earlier trading days a day needs behind it before its
        ///     inputs can be worked out.
        /// </summary>

        int Lookback { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Builds a lesson for every day that has enough history behind
        ///     it and a known close the given number of trading days ahead.
        /// </summary>
        /// <param name="bars">
        ///     The price history, oldest first.
        /// </param>
        /// <param name="horizon">
        ///     How many trading days ahead the target looks. Must be at least 1.
        /// </param>
        /// <returns>
        ///     The lessons, oldest first. Empty when the history is too short.
        /// </returns>

        IReadOnlyList<ForecastExample> BuildExamples(IReadOnlyList<PriceBar> bars, int horizon);

        // ------------------------------------------------
        /// <summary>
        ///     Works out the inputs for the most recent day in the history, so
        ///     the model can be asked about a future that has not happened yet.
        /// </summary>
        /// <param name="bars">
        ///     The price history, oldest first. It needs more days than Lookback.
        /// </param>
        /// <returns>
        ///     The input numbers for the last day.
        /// </returns>

        double[] BuildLatestInputs(IReadOnlyList<PriceBar> bars);
    }
}
