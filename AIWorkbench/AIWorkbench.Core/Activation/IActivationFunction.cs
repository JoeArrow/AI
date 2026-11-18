#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Activation
{
    // ----------------------------------------------------
    /// <summary>
    ///     Defines the operations required for a neural-network
    ///     activation function.
    /// </summary>

    public interface IActivationFunction
    {
        // ------------------------------------------------
        /// <summary>
        ///     Applies the activation function to the supplied value.
        /// </summary>
        /// <param name="value">
        ///     The input value.
        /// </param>
        /// <returns>
        ///     The activated value.
        /// </returns>

        double Activate(double value);

        // ------------------------------------------------
        /// <summary>
        ///     Calculates the derivative of the activation function
        ///     for the supplied value.
        /// </summary>
        /// <param name="value">
        ///     The input value.
        /// </param>
        /// <returns>
        ///     The derivative of the activation function.
        /// </returns>

        double Derivative(double value);
    }
}
