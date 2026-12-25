#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Scaling
{
    // ----------------------------------------------------
    /// <summary>
    ///     Rescales numbers so each position has an average of 0 and a typical
    ///     spread of 1 (a "z-score"). Networks learn far better when their
    ///     inputs and targets are of similar size: a daily return of 0.02 and
    ///     a volume of 30 million would otherwise pull the weights in very
    ///     different ways. The averages and spreads come from the training
    ///     data, and the same ones must be used every time afterwards.
    /// </summary>

    public interface IStandardizer
    {
        // ------------------------------------------------
        /// <summary>
        ///     How many numbers make up one row.
        /// </summary>

        int Count { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The average of each position in the data it was built from.
        /// </summary>

        IReadOnlyList<double> Means { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The spread (standard deviation) of each position.
        /// </summary>

        IReadOnlyList<double> StandardDeviations { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Converts real values to scaled ones: (value - mean) / spread.
        /// </summary>
        /// <param name="values">
        ///     One row of real values. It must have Count numbers.
        /// </param>
        /// <returns>
        ///     The scaled row.
        /// </returns>

        double[] Transform(double[] values);

        // ------------------------------------------------
        /// <summary>
        ///     Converts scaled values back to real ones: value * spread + mean.
        /// </summary>
        /// <param name="values">
        ///     One row of scaled values. It must have Count numbers.
        /// </param>
        /// <returns>
        ///     The row in real units.
        /// </returns>

        double[] Inverse(double[] values);
    }
}
