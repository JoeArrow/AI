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
    ///     Decides which task to practise next.
    /// </summary>

    public interface ITaskChooser
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Chooses the next task.
        /// </summary>
        /// <param name="scores">
        ///     The current learning-progress score of each task.
        /// </param>
        /// <returns>
        ///     The zero-based index of the task to practise.
        /// </returns>

        int Choose(IReadOnlyList<double> scores);
    }
}
