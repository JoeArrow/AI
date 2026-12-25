#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Scaling;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     A trained forecasting model: a network together with the scalers
    ///     it was trained with, so that it can take real, unscaled inputs and
    ///     give a real answer. The answer is a log return: ln(later close /
    ///     today's close), so 0.05 means about 5% up.
    /// </summary>

    public interface IForecastModel
    {
        // ------------------------------------------------
        /// <summary>
        ///     The network that does the predicting.
        /// </summary>

        INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the real inputs to what the network expects.
        /// </summary>

        IStandardizer InputScaler { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the real target to what the network was trained on, and
        ///     back.
        /// </summary>

        IStandardizer TargetScaler { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many trading days ahead the model looks.
        /// </summary>

        int Horizon { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Predicts the log return over the horizon.
        /// </summary>
        /// <param name="inputs">
        ///     The real, unscaled input numbers for a day.
        /// </param>
        /// <returns>
        ///     The predicted log return.
        /// </returns>

        double PredictReturn(double[] inputs);

        // ------------------------------------------------
        /// <summary>
        ///     Predicts the close at the end of the horizon.
        /// </summary>
        /// <param name="inputs">
        ///     The real, unscaled input numbers for a day.
        /// </param>
        /// <param name="baseClose">
        ///     That day's close. Must be above zero.
        /// </param>
        /// <returns>
        ///     The predicted close.
        /// </returns>

        double PredictClose(double[] inputs, double baseClose);
    }
}
