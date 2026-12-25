#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     One small problem for an optimizer to solve: a network's starting weights and the examples
    ///     it must learn.
    /// </summary>

    public class OptimizerTask
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the task.
        /// </summary>
        /// <param name="samples">
        ///     The examples to learn. There must be at least one.
        /// </param>
        /// <param name="startWeights">
        ///     The network's weights and biases before any training, as a snapshot.
        /// </param>
        /// <param name="layerSizes">
        ///     The size of the input, then of each layer after it.
        /// </param>

        public OptimizerTask(IReadOnlyList<TrainingSample> samples, double[] startWeights, int[] layerSizes)
        {
            ArgumentNullException.ThrowIfNull(samples);
            ArgumentNullException.ThrowIfNull(startWeights);
            ArgumentNullException.ThrowIfNull(layerSizes);

            if(samples.Count == 0)
            {
                throw new ArgumentException("At least one sample is required.", nameof(samples));
            }

            Samples = samples;
            StartWeights = (double[])startWeights.Clone();
            LayerSizes = (int[])layerSizes.Clone();
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the examples to learn.
        /// </summary>

        public IReadOnlyList<TrainingSample> Samples { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the network's starting weights and biases.
        /// </summary>

        public double[] StartWeights { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the size of the input, then of each layer after it.
        /// </summary>

        public int[] LayerSizes { get; }
    }
}
