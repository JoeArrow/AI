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
    ///     Plain stochastic gradient descent: every weight moves against its gradient by a fixed
    ///     fraction of it. It remembers nothing.
    /// </summary>

    public class SgdOptimizer : IOptimizer
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the optimizer.
        /// </summary>
        /// <param name="learningRate">
        ///     The fraction of the gradient to move by.
        /// </param>

        public SgdOptimizer(double learningRate)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(learningRate);

            LearningRate = learningRate;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the fraction of the gradient the weights move by.
        /// </summary>

        public double LearningRate { get; }

        // ----------------------------------------------------
        public string Name => "SGD";

        // ----------------------------------------------------
        public int MemoryPerWeight => 0;

        // ----------------------------------------------------
        public void Reset()
        {
        }

        // ----------------------------------------------------
        public double[] Step(double[] weights, double[] gradient)
        {
            ArgumentNullException.ThrowIfNull(weights);
            ArgumentNullException.ThrowIfNull(gradient);

            if(weights.Length != gradient.Length)
            {
                throw new ArgumentException("There must be one gradient for each weight.", nameof(gradient));
            }

            var retVal = new double[weights.Length];

            for(var i = 0; i < retVal.Length; i++)
            {
                retVal[i] = weights[i] - LearningRate * gradient[i];
            }

            return retVal;
        }
    }
}
