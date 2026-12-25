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
    ///     What a curiosity experiment found: which task was practised in each round,
    ///     and how well each task was learned in the end.
    /// </summary>

    public class CuriosityResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates a result.
        /// </summary>
        /// <param name="taskNames">
        ///     The name of each task.
        /// </param>
        /// <param name="choices">
        ///     The index of the task practised in each round, in order.
        /// </param>
        /// <param name="finalLosses">
        ///     The error on each task's measuring examples after the last round.
        /// </param>

        public CuriosityResult(IReadOnlyList<string> taskNames, IReadOnlyList<int> choices, IReadOnlyList<double> finalLosses)
        {
            ArgumentNullException.ThrowIfNull(taskNames);
            ArgumentNullException.ThrowIfNull(choices);
            ArgumentNullException.ThrowIfNull(finalLosses);

            if(finalLosses.Count != taskNames.Count)
            {
                throw new ArgumentException("There must be one final loss for each task.", nameof(finalLosses));
            }

            foreach(var choice in choices)
            {
                if(choice < 0 || choice >= taskNames.Count)
                {
                    throw new ArgumentException("A choice is not the index of a task.", nameof(choices));
                }
            }

            TaskNames = taskNames;
            Choices = choices;
            FinalLosses = finalLosses;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the name of each task.
        /// </summary>

        public IReadOnlyList<string> TaskNames { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the index of the task practised in each round, in order.
        /// </summary>

        public IReadOnlyList<int> Choices { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error on each task's measuring examples after the last round.
        /// </summary>

        public IReadOnlyList<double> FinalLosses { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Counts the rounds spent on one task.
        /// </summary>
        /// <param name="taskIndex">
        ///     The zero-based index of the task.
        /// </param>
        /// <returns>
        ///     The number of rounds.
        /// </returns>

        public int BurstCount(int taskIndex)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(taskIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(taskIndex, TaskNames.Count);

            return Choices.Count(choice => choice == taskIndex);
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the fraction of all rounds that were spent on one task.
        /// </summary>
        /// <param name="taskIndex">
        ///     The zero-based index of the task.
        /// </param>
        /// <returns>
        ///     A number from 0 to 1, or 0 when there were no rounds.
        /// </returns>

        public double Share(int taskIndex)
        {
            var count = BurstCount(taskIndex);

            return Choices.Count == 0 ? 0.0 : (double)count / Choices.Count;
        }
    }
}
