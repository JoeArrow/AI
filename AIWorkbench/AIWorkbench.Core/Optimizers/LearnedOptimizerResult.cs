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
    ///     What training a learned optimizer produced.
    /// </summary>

    public class LearnedOptimizerResult
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the result.
        /// </summary>
        /// <param name="parameters">
        ///     The best parameters the training found for the tiny network.
        /// </param>
        /// <param name="startLoss">
        ///     The average final error on the training problems before any training.
        /// </param>
        /// <param name="history">
        ///     The same measure after each generation. There must be at least one.
        /// </param>
        /// <param name="bestGeneration">
        ///     The generation the parameters came from, counting from 1, or 0 if no generation did better
        ///     than the starting parameters. It cannot be more than the number of generations.
        /// </param>

        public LearnedOptimizerResult(double[] parameters, double startLoss, IReadOnlyList<double> history, int bestGeneration)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            ArgumentNullException.ThrowIfNull(history);

            if(history.Count == 0)
            {
                throw new ArgumentException("At least one generation is required.", nameof(history));
            }

            ArgumentOutOfRangeException.ThrowIfNegative(bestGeneration);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(bestGeneration, history.Count);

            Parameters = (double[])parameters.Clone();
            StartLoss = startLoss;
            History = history.ToList();
            BestGeneration = bestGeneration;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the best parameters the training found.
        /// </summary>

        public double[] Parameters { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error on the training problems before any training.
        /// </summary>

        public double StartLoss { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error on the training problems after each generation.
        /// </summary>

        public IReadOnlyList<double> History { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error on the training problems after the last generation.
        /// </summary>

        public double FinalLoss => History[History.Count - 1];

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the generation the parameters came from, counting from 1, or 0 if no generation did
        ///     better than the starting parameters.
        /// </summary>

        public int BestGeneration { get; }
    }
}
