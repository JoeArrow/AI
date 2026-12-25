#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Asks whether a small network can learn to predict where training will take
    ///     another network's weights.
    /// </summary>

    public interface IWeightForecastExperiment
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Runs the experiment. Many small networks are trained on the task and their
        ///     weights saved early and late. A forecaster network learns to predict the late
        ///     weights from the early ones, then is judged on networks it has not seen.
        /// </summary>
        /// <param name="samples">
        ///     The task the small networks learn. The same examples measure their error.
        /// </param>
        /// <param name="options">
        ///     The experiment settings.
        /// </param>
        /// <param name="random">
        ///     Gives each small network and the forecaster their starting weights.
        /// </param>
        /// <returns>
        ///     The error at the early weights, the forecast weights and the trained weights.
        /// </returns>

        WeightForecastResult Run(IReadOnlyList<TrainingSample> samples, WeightForecastOptions options, Random random);
    }
}
