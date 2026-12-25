#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Measures how much a network forgets when it learns something new, and how much replaying
    ///     earlier samples prevents that.
    /// </summary>

    public interface IForgettingExperiment
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Runs the experiment. For each replay count, and for each seed, a network is taught the two
        ///     original categories, then a third category in the corner, with that many earlier samples
        ///     mixed into each round of the new lesson. How many of the original points it classifies
        ///     correctly is measured before and after.
        /// </summary>
        /// <param name="options">
        ///     The settings.
        /// </param>
        /// <param name="progress">
        ///     Called after each network with how many have been taught and how many there will be. It may
        ///     be null.
        /// </param>
        /// <returns>
        ///     Every run, with a summary for each replay count.
        /// </returns>

        ForgettingResult Run(ForgettingOptions options, Action<int, int>? progress = null);
    }
}
