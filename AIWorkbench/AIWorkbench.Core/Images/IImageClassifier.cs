#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     Sorts pictures into named categories, and keeps learning. A wrong
    ///     answer is corrected by teaching the right one: the model is kept
    ///     and nudged, never thrown away and retrained from nothing.
    /// </summary>

    public interface IImageClassifier
    {
        // ------------------------------------------------
        /// <summary>
        ///     The network that does the learning.
        /// </summary>

        INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The category names, in the network's output order.
        /// </summary>

        IReadOnlyList<string> Categories { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many examples are remembered for replay.
        /// </summary>

        int MemoryCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gives the network's score (0 to 1) for each category.
        /// </summary>
        /// <param name="image">
        ///     The picture to look at.
        /// </param>
        /// <returns>
        ///     One score per category, in the order of Categories.
        /// </returns>

        double[] Score(RawImage image);

        // ------------------------------------------------
        /// <summary>
        ///     Names the category with the highest score.
        /// </summary>
        /// <param name="image">
        ///     The picture to look at.
        /// </param>
        /// <returns>
        ///     The name of the category the network picks.
        /// </returns>

        string Classify(RawImage image);

        // ------------------------------------------------
        /// <summary>
        ///     Teaches labelled pictures of categories the network already
        ///     knows. This is also how a wrong answer is corrected.
        /// </summary>
        /// <param name="examples">
        ///     The labelled pictures. Every category must already exist.
        /// </param>
        /// <param name="replayCount">
        ///     How many remembered examples to mix in each epoch.
        /// </param>
        /// <param name="options">
        ///     How to train.
        /// </param>
        /// <returns>
        ///     How the training went.
        /// </returns>

        TrainingResult Teach(IReadOnlyList<LabelledImage> examples, int replayCount, TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Adds a new category, keeping what the network already knows,
        ///     and teaches it from pictures of the new category.
        /// </summary>
        /// <param name="name">
        ///     The new category's name. It must not exist already.
        /// </param>
        /// <param name="images">
        ///     At least one picture of the new category.
        /// </param>
        /// <param name="replayCount">
        ///     How many remembered examples to mix in each epoch.
        /// </param>
        /// <param name="options">
        ///     How to train.
        /// </param>
        /// <returns>
        ///     How the training went.
        /// </returns>

        TrainingResult AddCategory(string name, IReadOnlyList<RawImage> images, int replayCount, TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Saves the whole session to a stream: the category names, the
        ///     network and the remembered examples.
        /// </summary>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        void Save(Stream stream);
    }
}
