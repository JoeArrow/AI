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
    ///     What happened to one network: it was taught the original categories, then taught a new one.
    /// </summary>

    public class ForgettingRun
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the record of one run.
        /// </summary>
        /// <param name="replayCount">
        ///     How many earlier samples were mixed into each round of the new lesson.
        /// </param>
        /// <param name="seed">
        ///     The seed the network was made with.
        /// </param>
        /// <param name="originalBefore">
        ///     The share of the original points classified correctly before the new lesson, from 0 to 1.
        /// </param>
        /// <param name="originalAfter">
        ///     The same share after the new lesson, from 0 to 1.
        /// </param>
        /// <param name="newTaskAccuracy">
        ///     The share of the new category's points classified correctly after the new lesson, from 0 to 1.
        /// </param>
        /// <param name="newTaskEpochs">
        ///     How many rounds the new lesson took.
        /// </param>

        public ForgettingRun(int replayCount, int seed, double originalBefore, double originalAfter, double newTaskAccuracy, int newTaskEpochs)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(replayCount);
            ArgumentOutOfRangeException.ThrowIfNegative(originalBefore);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(originalBefore, 1.0);
            ArgumentOutOfRangeException.ThrowIfNegative(originalAfter);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(originalAfter, 1.0);
            ArgumentOutOfRangeException.ThrowIfNegative(newTaskAccuracy);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(newTaskAccuracy, 1.0);
            ArgumentOutOfRangeException.ThrowIfNegative(newTaskEpochs);

            ReplayCount = replayCount;
            Seed = seed;
            OriginalBefore = originalBefore;
            OriginalAfter = originalAfter;
            NewTaskAccuracy = newTaskAccuracy;
            NewTaskEpochs = newTaskEpochs;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how many earlier samples were mixed into each round of the new lesson.
        /// </summary>

        public int ReplayCount { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the seed the network was made with.
        /// </summary>

        public int Seed { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the share of the original points classified correctly before the new lesson.
        /// </summary>

        public double OriginalBefore { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the share of the original points classified correctly after the new lesson.
        /// </summary>

        public double OriginalAfter { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the share of the new category's points classified correctly after the new lesson.
        /// </summary>

        public double NewTaskAccuracy { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how many rounds the new lesson took.
        /// </summary>

        public int NewTaskEpochs { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how much of what was known was lost: the share right before, less the share right after.
        /// </summary>

        public double Forgotten => OriginalBefore - OriginalAfter;
    }
}
