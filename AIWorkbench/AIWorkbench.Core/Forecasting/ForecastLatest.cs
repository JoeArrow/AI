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
    ///     The model's forecast from the newest day in the price file.
    /// </summary>
    /// <param name="AsOf">
    ///     The newest day in the file.
    /// </param>
    /// <param name="LastClose">
    ///     That day's close.
    /// </param>
    /// <param name="PredictedClose">
    ///     The close predicted for the end of the horizon.
    /// </param>
    /// <param name="Horizon">
    ///     How many trading days ahead the prediction is.
    /// </param>

    public readonly record struct ForecastLatest(DateOnly AsOf, double LastClose, double PredictedClose, int Horizon);
}
