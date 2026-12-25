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
    ///     Wraps another chooser and adds a bonus to the score of every task for each round it has gone
    ///     unpractised. A task that looked finished, or stuck, is therefore looked at again after a while,
    ///     in case more can be learned from it now.
    /// </summary>

    public class StalenessChooser : ITaskChooser
    {
        private readonly ITaskChooser _inner;
        private readonly double _bonusPerRound;
        private int[]? _idleRounds;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates a chooser.
        /// </summary>
        /// <param name="inner">
        ///     The chooser that makes the choice, from the scores with the bonuses added.
        /// </param>
        /// <param name="bonusPerRound">
        ///     How much is added to a task's score for each round since it was last practised. Zero makes
        ///     this chooser behave exactly like the inner one.
        /// </param>

        public StalenessChooser(ITaskChooser inner, double bonusPerRound)
        {
            ArgumentNullException.ThrowIfNull(inner);
            ArgumentOutOfRangeException.ThrowIfNegative(bonusPerRound);

            _inner = inner;
            _bonusPerRound = bonusPerRound;
        }

        // ----------------------------------------------------
        public int Choose(IReadOnlyList<double> scores)
        {
            ArgumentNullException.ThrowIfNull(scores);

            _idleRounds ??= new int[scores.Count];

            if(scores.Count != _idleRounds.Length)
            {
                throw new ArgumentException($"The number of scores changed from {_idleRounds.Length} to {scores.Count}.", nameof(scores));
            }

            var adjusted = new double[scores.Count];

            for(var i = 0; i < adjusted.Length; i++)
            {
                adjusted[i] = scores[i] + _bonusPerRound * _idleRounds[i];
            }

            var chosen = _inner.Choose(adjusted);

            for(var i = 0; i < _idleRounds.Length; i++)
            {
                _idleRounds[i] = i == chosen ? 0 : _idleRounds[i] + 1;
            }

            return chosen;
        }
    }
}
