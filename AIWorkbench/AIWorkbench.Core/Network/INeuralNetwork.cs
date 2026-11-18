#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Network
{
    // ----------------------------------------------------
    /// <summary>
    ///     A feed-forward neural network: a chain of layers.
    /// </summary>

    public interface INeuralNetwork
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets the layers, from input side to output side.
        /// </summary>

        IReadOnlyList<ILayer> Layers { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the network accepts.
        /// </summary>

        int InputCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the network produces.
        /// </summary>

        int OutputCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Runs the inputs through every layer.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The output of the last layer.
        /// </returns>

        double[] Predict(double[] inputs);

        // ------------------------------------------------
        /// <summary>
        ///     Runs the inputs through the network and returns the
        ///     index of the strongest output, which is the network's
        ///     chosen category.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The zero-based index of the largest output.
        /// </returns>

        int Classify(double[] inputs);

        // ------------------------------------------------
        /// <summary>
        ///     Sends an error back through the layers, last to first,
        ///     so that every layer learns from it. Predict must have
        ///     been called for the sample being learned.
        /// </summary>
        /// <param name="lossGradient">
        ///     How the error changes as each network output changes.
        /// </param>
        /// <param name="learningRate">
        ///     The size of the adjustment step.
        /// </param>

        void Backpropagate(double[] lossGradient, double learningRate);

        // ------------------------------------------------
        /// <summary>
        ///     Gives the network one more possible answer by adding a
        ///     neuron to the last layer. Everything already learned is kept.
        /// </summary>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new neuron.
        /// </param>

        void AddOutput(IWeightInitializer initializer);
    }
}
