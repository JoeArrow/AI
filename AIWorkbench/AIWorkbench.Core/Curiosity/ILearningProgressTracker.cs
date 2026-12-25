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
    ///     Keeps a score for each task that says how much the learner has been
    ///     improving on it lately. A task that has not been tried yet scores high, so
    ///     every task gets tried; a task that is not improving, because it is mastered
    ///     or because there is nothing to learn, scores near zero.
    /// </summary>

    public interface ILearningProgressTracker
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets the current score of each task.
        /// </summary>

        IReadOnlyList<double> Scores { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Records how much a burst of practice improved one task.
        /// </summary>
        /// <param name="taskIndex">
        ///     The zero-based index of the task that was practised.
        /// </param>
        /// <param name="gain">
        ///     The error before the practice minus the error after it. Positive means
        ///     the task improved; zero or negative means it did not.
        /// </param>

        void Record(int taskIndex, double gain);
    }
}
