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
    ///     Splits lessons by date, with a gap between the two sets.
    /// </summary>

    public class ForecastSplitter : IForecastSplitter
    {
        // ------------------------------------------------
        /// <summary>
        ///     Splits the lessons.
        /// </summary>

        public ForecastSplit Split(IReadOnlyList<ForecastExample> examples, double trainFraction, int horizon)
        {
            ArgumentNullException.ThrowIfNull(examples);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(trainFraction, 0.0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(trainFraction, 1.0);
            ArgumentOutOfRangeException.ThrowIfLessThan(horizon, 1);

            for(var i = 1; i < examples.Count; i++)
            {
                if(examples[i].Date <= examples[i - 1].Date)
                {
                    throw new ArgumentException("The lessons must run oldest first, with no repeated dates.", nameof(examples));
                }
            }

            var trainCount = (int)Math.Floor(examples.Count * trainFraction);
            var testStart = trainCount + horizon;

            if(trainCount < 1 || testStart >= examples.Count)
            {
                throw new ArgumentException("There are too few lessons to leave both a training set and a test set.", nameof(examples));
            }

            return new ForecastSplit(examples.Take(trainCount).ToList(), examples.Skip(testStart).ToList());
        }
    }
}
