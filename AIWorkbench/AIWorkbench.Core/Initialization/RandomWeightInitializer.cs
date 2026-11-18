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
    ///     Supplies small random starting weights. Training cannot start
    ///     from all-equal weights, because every neuron would then learn
    ///     exactly the same thing. The range shrinks as the number of
    ///     inputs grows so that a neuron's weighted sum starts out small.
    /// </summary>

    public class RandomWeightInitializer : IWeightInitializer
    {
        private readonly Random _random;

        // ------------------------------------------------
        /// <summary>
        ///     Creates an initializer that draws from the supplied
        ///     random number generator. Supply a seeded generator for
        ///     repeatable results.
        /// </summary>
        /// <param name="random">
        ///     The random number generator.
        /// </param>

        public RandomWeightInitializer(Random random)
        {
            ArgumentNullException.ThrowIfNull(random);

            _random = random;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns a random weight between -1/sqrt(inputCount)
        ///     and +1/sqrt(inputCount).
        /// </summary>
        /// <param name="inputCount">
        ///     The number of inputs feeding the neuron that owns the weight.
        /// </param>
        /// <returns>
        ///     The starting weight.
        /// </returns>

        public double NextWeight(int inputCount)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inputCount);

            var limit = 1.0 / Math.Sqrt(inputCount);

            return (_random.NextDouble() * 2.0 - 1.0) * limit;
        }
    }
}
