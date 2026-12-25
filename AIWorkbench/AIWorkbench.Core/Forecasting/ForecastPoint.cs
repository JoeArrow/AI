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
    ///     One day on the predicted-against-actual chart: the close the model
    ///     predicted for a date, next to the close that really happened.
    /// </summary>
    /// <param name="TargetDate">
    ///     The date the prediction was for.
    /// </param>
    /// <param name="Predicted">
    ///     The predicted close.
    /// </param>
    /// <param name="Actual">
    ///     The actual close.
    /// </param>

    public readonly record struct ForecastPoint(DateOnly TargetDate, double Predicted, double Actual);
}
