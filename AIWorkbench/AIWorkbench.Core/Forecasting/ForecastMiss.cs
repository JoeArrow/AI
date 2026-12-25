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
    ///     One day the model got wrong, and by how much. Errors are in
    ///     log-return units, so 0.02 is about 2 percentage points.
    /// </summary>

    public class ForecastMiss
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a miss.
        /// </summary>
        /// <param name="example">
        ///     The day and what really happened.
        /// </param>
        /// <param name="predicted">
        ///     The log return the model predicted.
        /// </param>

        public ForecastMiss(ForecastExample example, double predicted)
        {
            ArgumentNullException.ThrowIfNull(example);

            Example = example;
            Predicted = predicted;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The day and what really happened.
        /// </summary>

        public ForecastExample Example { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The log return the model predicted.
        /// </summary>

        public double Predicted { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The log return that really happened.
        /// </summary>

        public double Actual => Example.Target;

        // ------------------------------------------------
        /// <summary>
        ///     Predicted minus actual. Positive means the model was too hopeful.
        /// </summary>

        public double Error => Predicted - Actual;

        // ------------------------------------------------
        /// <summary>
        ///     How far off the model was, ignoring direction.
        /// </summary>

        public double AbsoluteError => Math.Abs(Error);
    }
}
