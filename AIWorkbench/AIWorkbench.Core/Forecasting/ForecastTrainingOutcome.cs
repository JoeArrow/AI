#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     What training a forecasting model produces: the model, and the
    ///     record of how training went.
    /// </summary>

    public class ForecastTrainingOutcome
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates an outcome.
        /// </summary>
        /// <param name="model">
        ///     The trained model.
        /// </param>
        /// <param name="result">
        ///     How training went.
        /// </param>

        public ForecastTrainingOutcome(IForecastModel model, TrainingResult result)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(result);

            Model = model;
            Result = result;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The trained model.
        /// </summary>

        public IForecastModel Model { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How training went.
        /// </summary>

        public TrainingResult Result { get; }
    }
}
