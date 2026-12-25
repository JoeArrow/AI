#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     How one optimizer did.
    /// </summary>

    public class OptimizerScore
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the score.
        /// </summary>
        /// <param name="name">
        ///     The optimizer's name.
        /// </param>
        /// <param name="memoryPerWeight">
        ///     How many numbers the optimizer remembers for every weight.
        /// </param>
        /// <param name="learningRate">
        ///     The learning rate chosen for it, or null if it has none.
        /// </param>
        /// <param name="trainingLoss">
        ///     The average final error on the training problems.
        /// </param>
        /// <param name="testLoss">
        ///     The average final error on new problems.
        /// </param>
        /// <param name="createOptimizer">
        ///     Makes a new optimizer just like the one scored.
        /// </param>

        public OptimizerScore(string name, int memoryPerWeight, double? learningRate, double trainingLoss, double testLoss, Func<IOptimizer> createOptimizer)
        {
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(createOptimizer);

            CreateOptimizer = createOptimizer;
            Name = name;
            MemoryPerWeight = memoryPerWeight;
            LearningRate = learningRate;
            TrainingLoss = trainingLoss;
            TestLoss = testLoss;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the optimizer's name.
        /// </summary>

        public string Name { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how many numbers the optimizer remembers for every weight.
        /// </summary>

        public int MemoryPerWeight { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the learning rate chosen for the optimizer, or null if it has none.
        /// </summary>

        public double? LearningRate { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average final error on the training problems.
        /// </summary>

        public double TrainingLoss { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average final error on new problems.
        /// </summary>

        public double TestLoss { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets a way to make a new optimizer just like the one scored.
        /// </summary>

        public Func<IOptimizer> CreateOptimizer { get; }
    }
}
