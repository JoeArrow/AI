#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     A small experiment in continued learning. A network learns to sort
    ///     points on a plane into categories, then keeps learning from its
    ///     misses and from a new category without starting again.
    /// </summary>

    public interface IPointExperiment
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets the network being taught.
        /// </summary>

        INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of categories the network can choose from.
        /// </summary>

        int ClassCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of neurons in the hidden layer.
        /// </summary>

        int HiddenCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets every point the network has been taught, so it can be shown.
        /// </summary>

        IReadOnlyList<TrainingSample> Samples { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of samples available for replay.
        /// </summary>

        int MemoryCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the network and the samples it remembers, so learning
        ///     can be continued later, with replay, from exactly here.
        /// </summary>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        void Save(Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the first task: two categories of points. This can
        ///     only be done once.
        /// </summary>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult LearnOriginalTask(TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Turns a miss into training data: the point and its correct
        ///     category are learned, alongside some replayed earlier samples.
        /// </summary>
        /// <param name="x">
        ///     The horizontal position of the point, from -1 to 1.
        /// </param>
        /// <param name="y">
        ///     The vertical position of the point, from -1 to 1.
        /// </param>
        /// <param name="correctClass">
        ///     The zero-based index of the correct category.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier samples to show again.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult LearnMiss(double x, double y, int correctClass, int replayCount, TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Adds a third category, the corner of the plane, and teaches
        ///     it alongside some replayed earlier samples. This can only
        ///     be done once.
        /// </summary>
        /// <param name="replayCount">
        ///     How many earlier samples to show again.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult AddCornerCategory(int replayCount, TrainingOptions options);
    }
}
