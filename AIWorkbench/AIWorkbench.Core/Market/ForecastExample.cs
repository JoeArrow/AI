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
    ///     One lesson for a forecasting model: what was known at the end of a
    ///     day (the inputs), and what happened some trading days later (the
    ///     target). The target is the log return, ln(later close / close),
    ///     so +0.05 means about 5% up and -0.05 about 5% down.
    /// </summary>

    public class ForecastExample
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a lesson.
        /// </summary>
        /// <param name="date">
        ///     The day the inputs describe.
        /// </param>
        /// <param name="targetDate">
        ///     The later day whose close is the target.
        /// </param>
        /// <param name="inputs">
        ///     The numbers known at the end of that day.
        /// </param>
        /// <param name="target">
        ///     The log return from that day's close to the later close.
        /// </param>
        /// <param name="baseClose">
        ///     That day's close, which the log return starts from.
        /// </param>

        public ForecastExample(DateOnly date, DateOnly targetDate, double[] inputs, double target, double baseClose)
        {
            ArgumentNullException.ThrowIfNull(inputs);

            Date = date;
            TargetDate = targetDate;
            Inputs = inputs;
            Target = target;
            BaseClose = baseClose;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The day the inputs describe.
        /// </summary>

        public DateOnly Date { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The later day whose close is the target.
        /// </summary>

        public DateOnly TargetDate { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The numbers known at the end of the day.
        /// </summary>

        public double[] Inputs { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The log return from the day's close to the later close.
        /// </summary>

        public double Target { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The close of the day the inputs describe.
        /// </summary>

        public double BaseClose { get; }
    }
}
