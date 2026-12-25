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
    ///     Supplies the task that the small networks of a weight forecast experiment learn.
    /// </summary>

    public interface IForecastTaskSource
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the task's examples.
        /// </summary>
        /// <param name="random">
        ///     Chooses the examples.
        /// </param>
        /// <returns>
        ///     The examples.
        /// </returns>

        IReadOnlyList<TrainingSample> Create(Random random);
    }
}
