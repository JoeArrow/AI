#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Remembers samples that were learned earlier, so some of them can
    ///     be shown again when something new is learned. Without this a
    ///     network that learns only new examples forgets the old ones.
    /// </summary>

    public interface ISampleMemory
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of remembered samples.
        /// </summary>

        int Count { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets every remembered sample, in the order they were remembered.
        /// </summary>

        IReadOnlyList<TrainingSample> Samples { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Remembers a sample.
        /// </summary>
        /// <param name="sample">
        ///     The sample to remember.
        /// </param>

        void Add(TrainingSample sample);

        // ------------------------------------------------
        /// <summary>
        ///     Picks remembered samples at random, without picking
        ///     the same sample twice.
        /// </summary>
        /// <param name="count">
        ///     How many to pick. If fewer are remembered, all are returned.
        /// </param>
        /// <returns>
        ///     The chosen samples.
        /// </returns>

        IReadOnlyList<TrainingSample> Sample(int count);

        // ------------------------------------------------
        /// <summary>
        ///     Updates every remembered sample for a network that has gained
        ///     one more possible answer.
        /// </summary>

        void AddClass();
    }
}
