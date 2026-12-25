#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     How well a model did on lessons it had not seen, next to what two
    ///     do-nothing guesses would have scored. Errors are in log-return
    ///     units, so 0.02 is about 2 percentage points. The first do-nothing
    ///     guess is "no change": it predicts a return of 0, meaning the close
    ///     stays where it is. The second is "always up".
    /// </summary>

    public class ForecastScore
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a score.
        /// </summary>
        /// <param name="count">
        ///     How many lessons were scored. At least 1.
        /// </param>
        /// <param name="modelMae">
        ///     The model's mean absolute error.
        /// </param>
        /// <param name="baselineMae">
        ///     The mean absolute error of predicting no change.
        /// </param>
        /// <param name="modelRmse">
        ///     The model's root mean squared error.
        /// </param>
        /// <param name="baselineRmse">
        ///     The root mean squared error of predicting no change.
        /// </param>
        /// <param name="directionHitRate">
        ///     The fraction of lessons where the model got up or down right.
        /// </param>
        /// <param name="alwaysUpHitRate">
        ///     The fraction of lessons where the price did go up, which is how
        ///     often a guess of "up" every time would have been right.
        /// </param>

        public ForecastScore(int count, double modelMae, double baselineMae, double modelRmse, double baselineRmse, double directionHitRate, double alwaysUpHitRate)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
            RequireNotNegative(modelMae, nameof(modelMae));
            RequireNotNegative(baselineMae, nameof(baselineMae));
            RequireNotNegative(modelRmse, nameof(modelRmse));
            RequireNotNegative(baselineRmse, nameof(baselineRmse));
            RequireFraction(directionHitRate, nameof(directionHitRate));
            RequireFraction(alwaysUpHitRate, nameof(alwaysUpHitRate));

            Count = count;
            ModelMae = modelMae;
            BaselineMae = baselineMae;
            ModelRmse = modelRmse;
            BaselineRmse = baselineRmse;
            DirectionHitRate = directionHitRate;
            AlwaysUpHitRate = alwaysUpHitRate;
        }

        // ------------------------------------------------
        /// <summary>
        ///     How many lessons were scored.
        /// </summary>

        public int Count { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The model's mean absolute error.
        /// </summary>

        public double ModelMae { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The mean absolute error of predicting no change.
        /// </summary>

        public double BaselineMae { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The model's root mean squared error.
        /// </summary>

        public double ModelRmse { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The root mean squared error of predicting no change.
        /// </summary>

        public double BaselineRmse { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The fraction of lessons where the model got up or down right.
        /// </summary>

        public double DirectionHitRate { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The fraction of lessons where the price went up.
        /// </summary>

        public double AlwaysUpHitRate { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How much better than "no change" the model is, as a fraction
        ///     of the no-change error: 1 minus the two mean absolute errors'
        ///     ratio. Above 0 beats the do-nothing guess, 0 ties it, and
        ///     below 0 is worse than doing nothing. It is 0 when the
        ///     do-nothing guess is perfect.
        /// </summary>

        public double Skill => BaselineMae > 0 ? 1.0 - ModelMae / BaselineMae : 0.0;

        // ------------------------------------------------
        /// <summary>
        ///     Rejects a value that is not a number of at least zero.
        /// </summary>

        private static void RequireNotNegative(double value, string name)
        {
            if(double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            {
                throw new ArgumentOutOfRangeException(name, "An error must be a number that is not negative.");
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Rejects a value that is not a fraction from 0 to 1.
        /// </summary>

        private static void RequireFraction(double value, string name)
        {
            if(double.IsNaN(value) || value < 0 || value > 1)
            {
                throw new ArgumentOutOfRangeException(name, "A rate must be a number from 0 to 1.");
            }
        }
    }
}
