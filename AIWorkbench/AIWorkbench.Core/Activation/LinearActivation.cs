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
    ///     The "do nothing" activation: the output is the weighted sum itself.
    ///     A sigmoid can only answer between 0 and 1, which suits "how sure is
    ///     the network that this is category A". To predict a number that can
    ///     be negative or large, such as a price change, the last layer uses
    ///     this instead, so it is free to give any value.
    /// </summary>

    public class LinearActivation : IActivationFunction
    {
        // ------------------------------------------------
        /// <summary>
        ///     Returns the value unchanged.
        /// </summary>
        /// <param name="value">
        ///     The input value.
        /// </param>
        /// <returns>
        ///     The same value.
        /// </returns>

        public double Activate(double value)
        {
            return value;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The slope of a straight line is always 1.
        /// </summary>
        /// <param name="value">
        ///     The input value, which does not change the answer.
        /// </param>
        /// <returns>
        ///     1.
        /// </returns>

        public double Derivative(double value)
        {
            return 1.0;
        }
    }
}
