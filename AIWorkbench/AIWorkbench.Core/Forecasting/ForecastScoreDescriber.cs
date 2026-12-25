#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Describes a forecast score in plain sentences.
    /// </summary>

    public class ForecastScoreDescriber : IForecastScoreDescriber
    {
        private const double TieBand = 0.005;

        // ------------------------------------------------
        /// <summary>
        ///     Describes the score.
        /// </summary>

        public string Describe(ForecastScore score)
        {
            ArgumentNullException.ThrowIfNull(score);

            var verdict = score.Skill > TieBand
                ? $"The model beats \"no change\" by {Whole(score.Skill)}."
                : score.Skill < -TieBand
                    ? $"The model is worse than guessing \"no change\" by {Whole(-score.Skill)}."
                    : "The model is no better than guessing \"no change\".";

            return string.Join(Environment.NewLine,
                $"Tested on {score.Count} days the model never saw.",
                $"Typical error: {Percent(score.ModelMae)} for the model, {Percent(score.BaselineMae)} for guessing \"no change\".",
                verdict,
                $"Right direction on {Whole(score.DirectionHitRate)} of days; guessing \"up\" every time would be right {Whole(score.AlwaysUpHitRate)} of the time.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Formats a log-return error as a percentage with two decimals.
        /// </summary>

        private static string Percent(double value)
        {
            return (value * 100).ToString("0.00", CultureInfo.InvariantCulture) + "%";
        }

        // ------------------------------------------------
        /// <summary>
        ///     Formats a fraction as a whole percentage.
        /// </summary>

        private static string Whole(double value)
        {
            return (value * 100).ToString("0", CultureInfo.InvariantCulture) + "%";
        }
    }
}
