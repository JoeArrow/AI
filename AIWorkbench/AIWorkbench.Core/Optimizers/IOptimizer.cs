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
    ///     Decides how to move a network's weights, given the gradient. Some optimizers remember
    ///     something about each weight between steps, and that memory has a cost.
    /// </summary>

    public interface IOptimizer
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets the optimizer's name.
        /// </summary>

        string Name { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how many numbers the optimizer remembers for every weight, beyond the weight itself.
        /// </summary>

        int MemoryPerWeight { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Forgets everything remembered, ready to start on a new network.
        /// </summary>

        void Reset();

        // ----------------------------------------------------
        /// <summary>
        ///     Takes one step.
        /// </summary>
        /// <param name="weights">
        ///     The current weights and biases.
        /// </param>
        /// <param name="gradient">
        ///     The gradient at those weights, of the same length.
        /// </param>
        /// <returns>
        ///     The new weights and biases. The arrays passed in are not changed.
        /// </returns>

        double[] Step(double[] weights, double[] gradient);
    }
}
