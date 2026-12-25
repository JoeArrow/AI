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
    ///     The saved form of a forecasting model.
    /// </summary>

    public class ForecastModelData
    {
        // ------------------------------------------------
        /// <summary>
        ///     How many trading days ahead the model looks.
        /// </summary>

        public int Horizon { get; set; }

        // ------------------------------------------------
        /// <summary>
        ///     The mean of each input, for scaling.
        /// </summary>

        public double[] InputMeans { get; set; } = [];

        // ------------------------------------------------
        /// <summary>
        ///     The spread of each input, for scaling.
        /// </summary>

        public double[] InputStandardDeviations { get; set; } = [];

        // ------------------------------------------------
        /// <summary>
        ///     The mean of the target, for scaling.
        /// </summary>

        public double TargetMean { get; set; }

        // ------------------------------------------------
        /// <summary>
        ///     The spread of the target, for scaling.
        /// </summary>

        public double TargetStandardDeviation { get; set; }

        // ------------------------------------------------
        /// <summary>
        ///     The saved network, as base 64 text.
        /// </summary>

        public string Network { get; set; } = "";
    }
}
