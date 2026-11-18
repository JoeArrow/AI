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
    ///     Implements the sigmoid activation function.
    ///     Squashes any number into 0 to 1
    /// </summary>

    public class SigmoidActivation : IActivationFunction
    {
        // ------------------------------------------------
        /// <summary>
        ///     Applies the sigmoid activation function to the
        ///     supplied value.
        /// </summary>
        /// <param name="value">
        ///     The input value.
        /// </param>
        /// <returns>
        ///     A value greater than zero and less than one.
        /// </returns>

        public double Activate(double value)
        {
            return 1.0 / (1.0 + Math.Exp(-value));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Calculates the derivative of the sigmoid activation
        ///     function for the supplied value.
        /// </summary>
        /// <param name="value">
        ///     The input value.
        /// </param>
        /// <returns>
        ///     The derivative of the sigmoid function.
        /// </returns>

        public double Derivative(double value)
        {
            var activatedValue = Activate(value);

            return activatedValue * (1.0 - activatedValue);
        }
    }
}
