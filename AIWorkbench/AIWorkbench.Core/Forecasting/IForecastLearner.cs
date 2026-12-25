#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Teaches a trained forecasting model new or corrected lessons
    ///     without starting again and without forgetting the old ones.
    /// </summary>

    public interface IForecastLearner
    {
        // ------------------------------------------------
        /// <summary>
        ///     Learns the lessons using the model's own scalers, which stay
        ///     as they were so that what the model already knows still means
        ///     the same thing. Earlier lessons that were remembered are shown
        ///     again alongside, and the new lessons are then remembered.
        /// </summary>
        /// <param name="model">
        ///     The model to teach.
        /// </param>
        /// <param name="examples">
        ///     The new or corrected lessons. At least one.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier lessons to show again. Zero shows none.
        /// </param>
        /// <param name="options">
        ///     Epochs and learning rate to use. The hidden size is ignored.
        /// </param>
        /// <returns>
        ///     How training went.
        /// </returns>

        TrainingResult Learn(IForecastModel model, IReadOnlyList<ForecastExample> examples, int replayCount, ForecastOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Remembers lessons, such as those the model was first trained
        ///     on, so they can be shown again later. Nothing is trained.
        /// </summary>
        /// <param name="model">
        ///     The model whose scalers the lessons are scaled with.
        /// </param>
        /// <param name="examples">
        ///     The lessons to remember.
        /// </param>

        void Remember(IForecastModel model, IReadOnlyList<ForecastExample> examples);
    }
}
