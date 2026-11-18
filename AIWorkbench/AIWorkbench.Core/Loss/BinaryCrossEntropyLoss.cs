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
    ///     Binary cross-entropy: for each output it punishes a confident
    ///     wrong answer far more than a mildly wrong one. It pairs with
    ///     sigmoid outputs (which stay between 0 and 1). Unlike mean squared
    ///     error, its slope does not shrink when a sigmoid is saturated, so
    ///     a network that is confidently wrong still learns quickly.
    /// </summary>

    public class BinaryCrossEntropyLoss : ILossFunction
    {
        private const double Epsilon = 1e-12;

        // ------------------------------------------------
        /// <summary>
        ///     Calculates the average of -(t * ln(p) + (1 - t) * ln(1 - p)).
        ///     Predictions are kept just inside 0 and 1 so the result stays finite.
        /// </summary>
        /// <param name="predicted">
        ///     What the network produced, each between 0 and 1.
        /// </param>
        /// <param name="target">
        ///     What the network should have produced.
        /// </param>
        /// <returns>
        ///     The cross-entropy error.
        /// </returns>

        public double Calculate(double[] predicted, double[] target)
        {
            Validate(predicted, target);

            var sum = 0.0;

            for(var i = 0; i < predicted.Length; i++)
            {
                var p = Math.Clamp(predicted[i], Epsilon, 1.0 - Epsilon);

                sum -= target[i] * Math.Log(p) + (1.0 - target[i]) * Math.Log(1.0 - p);
            }

            return sum / predicted.Length;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Calculates (-t / p + (1 - t) / (1 - p)) / count for each
        ///     predicted value. Multiplied by the sigmoid's slope, p * (1 - p),
        ///     this becomes simply (p - t) / count.
        /// </summary>
        /// <param name="predicted">
        ///     What the network produced, each between 0 and 1.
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
                var p = Math.Clamp(predicted[i], Epsilon, 1.0 - Epsilon);

                retVal[i] = (-target[i] / p + (1.0 - target[i]) / (1.0 - p)) / predicted.Length;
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
