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
    ///     Scores a model on lessons.
    /// </summary>

    public interface IForecastEvaluator
    {
        // ------------------------------------------------
        /// <summary>
        ///     Asks the model about every lesson and compares its answers with
        ///     what really happened, and with the do-nothing guesses.
        /// </summary>
        /// <param name="model">
        ///     The model to score.
        /// </param>
        /// <param name="examples">
        ///     The lessons to score it on. At least one. For an honest score
        ///     these must be lessons the model was not trained on.
        /// </param>
        /// <returns>
        ///     The score.
        /// </returns>

        ForecastScore Evaluate(IForecastModel model, IReadOnlyList<ForecastExample> examples);
    }
}
