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
    ///     Adam, a widely used optimizer. For every weight it remembers two numbers: a running average
    ///     of the gradient (the momentum) and a running average of the gradient squared. It steps by the
    ///     momentum divided by the square root of the squared average, so each weight moves at a pace
    ///     suited to its own gradient.
    /// </summary>

    public class AdamOptimizer : IOptimizer
    {
        private readonly double _beta1;
        private readonly double _beta2;
        private readonly double _epsilon;
        private double[]? _momentum;
        private double[]? _squares;
        private int _steps;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the optimizer.
        /// </summary>
        /// <param name="learningRate">
        ///     The size of a step.
        /// </param>
        /// <param name="beta1">
        ///     How slowly the momentum forgets, from 0 up to but not including 1.
        /// </param>
        /// <param name="beta2">
        ///     How slowly the squared average forgets, from 0 up to but not including 1.
        /// </param>
        /// <param name="epsilon">
        ///     A tiny number that stops a division by zero.
        /// </param>

        public AdamOptimizer(double learningRate, double beta1 = 0.9, double beta2 = 0.999, double epsilon = 1e-8)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(learningRate);
            ArgumentOutOfRangeException.ThrowIfNegative(beta1);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(beta1, 1.0);
            ArgumentOutOfRangeException.ThrowIfNegative(beta2);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(beta2, 1.0);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(epsilon);

            LearningRate = learningRate;
            _beta1 = beta1;
            _beta2 = beta2;
            _epsilon = epsilon;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the size of a step.
        /// </summary>

        public double LearningRate { get; }

        // ----------------------------------------------------
        public string Name => "Adam";

        // ----------------------------------------------------
        public int MemoryPerWeight => 2;

        // ----------------------------------------------------
        public void Reset()
        {
            _momentum = null;
            _squares = null;
            _steps = 0;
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

            if(_momentum == null || _squares == null || _momentum.Length != weights.Length)
            {
                _momentum = new double[weights.Length];
                _squares = new double[weights.Length];
                _steps = 0;
            }

            _steps++;

            var retVal = new double[weights.Length];

            for(var i = 0; i < retVal.Length; i++)
            {
                _momentum[i] = _beta1 * _momentum[i] + (1.0 - _beta1) * gradient[i];
                _squares[i] = _beta2 * _squares[i] + (1.0 - _beta2) * gradient[i] * gradient[i];

                // Both averages start at zero, so early on they are too small; this corrects for that.

                var momentum = _momentum[i] / (1.0 - Math.Pow(_beta1, _steps));
                var squares = _squares[i] / (1.0 - Math.Pow(_beta2, _steps));

                retVal[i] = weights[i] - LearningRate * momentum / (Math.Sqrt(squares) + _epsilon);
            }

            return retVal;
        }
    }
}
