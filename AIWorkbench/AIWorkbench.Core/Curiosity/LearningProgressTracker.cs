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
    ///     Scores each task by a smoothed average of its recent gains. The first
    ///     measurement replaces the optimistic starting score; after that each new
    ///     measurement is blended in, so one lucky or unlucky burst does not decide
    ///     the score by itself.
    /// </summary>

    public class LearningProgressTracker : ILearningProgressTracker
    {
        private readonly double[] _scores;
        private readonly bool[] _measured;
        private readonly double _smoothing;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates a tracker.
        /// </summary>
        /// <param name="taskCount">
        ///     The number of tasks.
        /// </param>
        /// <param name="smoothing">
        ///     How much weight a new measurement gets, above 0 and at most 1. Small
        ///     values forget slowly; 1 means only the latest measurement counts.
        /// </param>
        /// <param name="optimisticScore">
        ///     The score of a task that has not been tried yet.
        /// </param>

        public LearningProgressTracker(int taskCount, double smoothing = 0.3, double optimisticScore = 1.0)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(taskCount);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(smoothing);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(smoothing, 1.0);

            _smoothing = smoothing;
            _scores = new double[taskCount];
            _measured = new bool[taskCount];

            Array.Fill(_scores, optimisticScore);
        }

        // ----------------------------------------------------
        public IReadOnlyList<double> Scores => (double[])_scores.Clone();

        // ----------------------------------------------------
        public void Record(int taskIndex, double gain)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(taskIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(taskIndex, _scores.Length);

            if(_measured[taskIndex])
            {
                _scores[taskIndex] = _smoothing * gain + (1.0 - _smoothing) * _scores[taskIndex];
            }
            else
            {
                _scores[taskIndex] = gain;
                _measured[taskIndex] = true;
            }
        }
    }
}
