#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Initialization
{
    // ----------------------------------------------------
    /// <summary>
    ///     Supplies the starting values for the weights of a layer.
    /// </summary>

    public interface IWeightInitializer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Returns the starting value for one weight.
        /// </summary>
        /// <param name="inputCount">
        ///     The number of inputs feeding the neuron that owns the weight.
        /// </param>
        /// <returns>
        ///     The starting weight.
        /// </returns>

        double NextWeight(int inputCount);
    }
}
