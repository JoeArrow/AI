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
    ///     Mean squared error: the average of the squared differences
    ///     between the predicted and target values.
    /// </summary>

    public class MeanSquaredErrorLoss : ILossFunction
    {
        // ------------------------------------------------
        /// <summary>
        ///     Calculates the average of (predicted - target) squared.
        /// </summary>
        /// <param name="predicted">
        ///     What the network produced.
        /// </param>
        /// <param name="target">
        ///     What the network should have produced.
        /// </param>
        /// <returns>
        ///     The mean squared error.
        /// </returns>

        public double Calculate(double[] predicted, double[] target)
        {
            Validate(predicted, target);

            var sum = 0.0;

            for(var i = 0; i < predicted.Length; i++)
            {
                var error = predicted[i] - target[i];

                sum += error * error;
            }

            return sum / predicted.Length;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Calculates 2 * (predicted - target) / count for
        ///     each predicted value.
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

        public double[] Derivative(double[] predicted, double[] target)
        {
            Validate(predicted, target);

            var retVal = new double[predicted.Length];

            for(var i = 0; i < predicted.Length; i++)
            {
                retVal[i] = 2.0 * (predicted[i] - target[i]) / predicted.Length;
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Rejects missing, empty or mismatched arrays.
        /// </summary>

        private static void Validate(double[] predicted, double[] target)
        {
            ArgumentNullException.ThrowIfNull(predicted);
            ArgumentNullException.ThrowIfNull(target);

            if(predicted.Length == 0)
            {
                throw new ArgumentException("At least one value is required.", nameof(predicted));
            }

            if(predicted.Length != target.Length)
            {
                throw new ArgumentException("The predicted and target arrays must be the same length.", nameof(target));
            }
        }
    }
}
