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
    ///     How a forecasting model is built and trained. The defaults are
    ///     sensible starting points to experiment from.
    /// </summary>

    public class ForecastOptions
    {
        // ------------------------------------------------
        /// <summary>
        ///     How many hidden neurons the network has. More can fit more
        ///     detail, including noise. Must be at least 1.
        /// </summary>

        public int HiddenCount { get; set; } = 8;

        // ------------------------------------------------
        /// <summary>
        ///     How many times training goes through the whole set of lessons.
        /// </summary>

        public int Epochs { get; set; } = 30;

        // ------------------------------------------------
        /// <summary>
        ///     How big a step each lesson takes. Smaller is steadier but
        ///     slower. The inputs and targets are scaled to about 1, which is
        ///     why this is much smaller than the 0.5 the picture and point
        ///     experiments use.
        /// </summary>

        public double LearningRate { get; set; } = 0.01;

        // ------------------------------------------------
        /// <summary>
        ///     Called after every epoch with its number and its loss. Return
        ///     false to stop training. Useful for showing progress.
        /// </summary>

        public Func<int, double, bool>? EpochCompleted { get; set; }
    }
}
