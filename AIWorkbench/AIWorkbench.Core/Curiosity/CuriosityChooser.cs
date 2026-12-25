#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     A curious chooser: it practises the task with the highest learning-progress
    ///     score, and every so often tries a random task instead, so that a task that
    ///     looked stuck gets another chance.
    /// </summary>

    public class CuriosityChooser : ITaskChooser
    {
        private readonly Random _random;
        private readonly double _explorationRate;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates a chooser.
        /// </summary>
        /// <param name="random">
        ///     The random number generator. Supply a seeded one for repeatable results.
        /// </param>
        /// <param name="explorationRate">
        ///     The chance, from 0 to 1, of trying a random task instead of the best one.
        /// </param>

        public CuriosityChooser(Random random, double explorationRate)
        {
            ArgumentNullException.ThrowIfNull(random);
            ArgumentOutOfRangeException.ThrowIfNegative(explorationRate);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(explorationRate, 1.0);

            _random = random;
            _explorationRate = explorationRate;
        }

        // ----------------------------------------------------
        public int Choose(IReadOnlyList<double> scores)
        {
            ArgumentNullException.ThrowIfNull(scores);

            if(scores.Count == 0)
            {
                throw new ArgumentException("At least one score is required.", nameof(scores));
            }

            if(_random.NextDouble() < _explorationRate)
            {
                return _random.Next(scores.Count);
            }

            var best = 0;

            for(var i = 1; i < scores.Count; i++)
            {
                if(scores[i] > scores[best])
                {
                    best = i;
                }
            }

            return best;
        }
    }
}
