#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Supplies the tasks for a curiosity experiment.
    /// </summary>

    public interface ICuriosityTaskSource
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates a fresh set of tasks, each with a new untrained network.
        /// </summary>
        /// <param name="random">
        ///     The random number generator for the networks and the examples.
        /// </param>
        /// <returns>
        ///     The tasks.
        /// </returns>

        IReadOnlyList<CuriosityTask> Create(Random random);
    }
}
