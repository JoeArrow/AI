#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Loss
{
    // ----------------------------------------------------
    /// <summary>
    ///     Measures how far a network's output is from the answer
    ///     it should have given.
    /// </summary>

    public interface ILossFunction
    {
        // ------------------------------------------------
        /// <summary>
        ///     Calculates a single number describing the error.
        ///     Zero means the prediction matched the target exactly.
        /// </summary>
        /// <param name="predicted">
        ///     What the network produced.
        /// </param>
        /// <param name="target">
        ///     What the network should have produced.
        /// </param>
        /// <returns>
        ///     The error.
        /// </returns>

        double Calculate(double[] predicted, double[] target);

        // ------------------------------------------------
        /// <summary>
        ///     Calculates how the error changes as each predicted value
        ///     changes. Backpropagation starts from these values.
        /// </summary>
        /// <param name="predicted">
        ///     What the network produced.
        /// </param>
        /// <param name="target">
        ///     What the network should have produced.
        /// </param>
        /// <returns>
        ///     One slope for each predicted value.
        /// </returns>

        double[] Derivative(double[] predicted, double[] target);
    }
}
