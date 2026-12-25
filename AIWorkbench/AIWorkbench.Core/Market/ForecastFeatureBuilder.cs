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
    ///     Builds ten input numbers for each trading day. All of them look
    ///     only at that day and the days before it, never ahead. A "log
    ///     return" is ln(today's close / an earlier close): close to the
    ///     percentage change as a fraction, and it adds up over days.
    ///     <list type="number">
    ///         <item>The log return over the last day.</item>
    ///         <item>The log return of the day before that.</item>
    ///         <item>The log return two days before that.</item>
    ///         <item>The log return three days before that.</item>
    ///         <item>The log return four days before that.</item>
    ///         <item>The log return over the last 5 days.</item>
    ///         <item>The log return over the last 20 days.</item>
    ///         <item>How jumpy the last 20 days were: the standard deviation of their daily log returns.</item>
    ///         <item>How busy today was: ln of today's volume over the 20-day average volume (a 1 added to each, so a zero cannot break it).</item>
    ///         <item>Where today's close sits against its 20-day average: ln(close / average close).</item>
    ///     </list>
    /// </summary>

    public class ForecastFeatureBuilder : IForecastFeatureBuilder
    {
        private const int Window = 20;
        private static readonly string[] _names =
        [
            "Return 1 day", "Return 2 days ago", "Return 3 days ago", "Return 4 days ago", "Return 5 days ago",
            "Return 5 days", "Return 20 days", "Volatility 20 days", "Volume vs 20-day average", "Close vs 20-day average"
        ];

        // ------------------------------------------------
        /// <summary>
        ///     The names of the input numbers, in order.
        /// </summary>

        public IReadOnlyList<string> FeatureNames => _names;

        // ------------------------------------------------
        /// <summary>
        ///     Twenty earlier trading days are needed behind each day.
        /// </summary>

        public int Lookback => Window;

        // ------------------------------------------------
        /// <summary>
        ///     Builds a lesson for every day with enough history and a known
        ///     close the given number of trading days ahead.
        /// </summary>

        public IReadOnlyList<ForecastExample> BuildExamples(IReadOnlyList<PriceBar> bars, int horizon)
        {
            ArgumentNullException.ThrowIfNull(bars);
            ArgumentOutOfRangeException.ThrowIfLessThan(horizon, 1);

            RequireAscending(bars);

            var retVal = new List<ForecastExample>();

            for(var t = Window; t + horizon < bars.Count; t++)
            {
                var target = Math.Log(bars[t + horizon].Close / bars[t].Close);

                retVal.Add(new ForecastExample(bars[t].Date, bars[t + horizon].Date, InputsAt(bars, t), target, bars[t].Close));
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Works out the inputs for the last day in the history.
        /// </summary>

        public double[] BuildLatestInputs(IReadOnlyList<PriceBar> bars)
        {
            ArgumentNullException.ThrowIfNull(bars);

            RequireAscending(bars);

            if(bars.Count <= Window)
            {
                throw new ArgumentException($"At least {Window + 1} days of history are needed.", nameof(bars));
            }

            return InputsAt(bars, bars.Count - 1);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Works out the ten inputs for day t.
        /// </summary>

        private static double[] InputsAt(IReadOnlyList<PriceBar> bars, int t)
        {
            var returns = new double[Window];

            for(var i = 0; i < Window; i++)
            {
                var day = t - i;

                returns[i] = Math.Log(bars[day].Close / bars[day - 1].Close);
            }

            var meanReturn = returns.Average();
            var volatility = Math.Sqrt(returns.Select(r => (r - meanReturn) * (r - meanReturn)).Average());
            var meanVolume = Enumerable.Range(t - Window + 1, Window).Average(d => bars[d].Volume);
            var meanClose = Enumerable.Range(t - Window + 1, Window).Average(d => bars[d].Close);
            var close = bars[t].Close;

            return
            [
                returns[0], returns[1], returns[2], returns[3], returns[4],
                Math.Log(close / bars[t - 5].Close),
                Math.Log(close / bars[t - Window].Close),
                volatility,
                Math.Log((bars[t].Volume + 1) / (meanVolume + 1)),
                Math.Log(close / meanClose)
            ];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Rejects a history whose dates do not run strictly oldest first.
        /// </summary>

        private static void RequireAscending(IReadOnlyList<PriceBar> bars)
        {
            for(var i = 1; i < bars.Count; i++)
            {
                if(bars[i].Date <= bars[i - 1].Date)
                {
                    throw new ArgumentException("The price history must run oldest first, with no repeated dates.", nameof(bars));
                }
            }
        }
    }
}
