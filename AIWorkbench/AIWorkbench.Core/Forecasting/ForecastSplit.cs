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
    ///     Lessons divided into the older ones to learn from and the newer
    ///     ones to be tested on.
    /// </summary>

    public class ForecastSplit
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a split.
        /// </summary>
        /// <param name="train">
        ///     The older lessons, for training.
        /// </param>
        /// <param name="test">
        ///     The newer lessons, for testing.
        /// </param>

        public ForecastSplit(IReadOnlyList<ForecastExample> train, IReadOnlyList<ForecastExample> test)
        {
            ArgumentNullException.ThrowIfNull(train);
            ArgumentNullException.ThrowIfNull(test);

            Train = train;
            Test = test;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The older lessons, for training.
        /// </summary>

        public IReadOnlyList<ForecastExample> Train { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The newer lessons, for testing.
        /// </summary>

        public IReadOnlyList<ForecastExample> Test { get; }
    }
}
