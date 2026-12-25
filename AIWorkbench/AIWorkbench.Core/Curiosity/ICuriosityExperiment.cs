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
    ///     Lets a learner spend a fixed amount of practice on several tasks, and
    ///     records where it chose to spend it.
    /// </summary>

    public interface ICuriosityExperiment
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Runs the experiment. Each round the chooser picks a task from the
        ///     current scores, the task's network practises for one burst, and the
        ///     improvement in its measuring error is recorded as its learning progress.
        /// </summary>
        /// <param name="tasks">
        ///     The tasks to choose between.
        /// </param>
        /// <param name="chooser">
        ///     Decides which task to practise next.
        /// </param>
        /// <param name="tracker">
        ///     Scores the tasks. It must have been created for the same number of tasks.
        /// </param>
        /// <param name="options">
        ///     The experiment settings.
        /// </param>
        /// <returns>
        ///     Where the practice went and how well each task was learned.
        /// </returns>

        CuriosityResult Run(IReadOnlyList<CuriosityTask> tasks, ITaskChooser chooser, ILearningProgressTracker tracker, CuriosityOptions options);
    }
}
