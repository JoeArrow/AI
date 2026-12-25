#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Supplies problems for optimizers to solve.
    /// </summary>

    public interface IOptimizerTaskSource
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates a number of new problems.
        /// </summary>
        /// <param name="random">
        ///     Chooses the problems and the starting weights.
        /// </param>
        /// <param name="count">
        ///     How many problems to create.
        /// </param>
        /// <returns>
        ///     The problems.
        /// </returns>

        IReadOnlyList<OptimizerTask> Create(Random random, int count);
    }
}
