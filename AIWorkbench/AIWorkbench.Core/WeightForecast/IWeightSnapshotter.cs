#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Network;

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Turns a network's weights into a flat list of numbers and back again. The flat
    ///     list holds each layer in turn: first every neuron's weights, neuron by neuron,
    ///     then the layer's biases.
    /// </summary>

    public interface IWeightSnapshotter
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Counts the numbers in a snapshot of a network with the given layer sizes.
        /// </summary>
        /// <param name="layerSizes">
        ///     The size of the input, then of each layer after it.
        /// </param>
        /// <returns>
        ///     The number of weights and biases in all.
        /// </returns>

        int Count(IReadOnlyList<int> layerSizes);

        // ----------------------------------------------------
        /// <summary>
        ///     Copies a network's weights and biases into a flat list.
        /// </summary>
        /// <param name="network">
        ///     The network to copy.
        /// </param>
        /// <returns>
        ///     The snapshot.
        /// </returns>

        double[] Capture(INeuralNetwork network);

        // ----------------------------------------------------
        /// <summary>
        ///     Builds a network that holds the weights and biases of a snapshot.
        /// </summary>
        /// <param name="snapshot">
        ///     The flat list made by Capture.
        /// </param>
        /// <param name="layerSizes">
        ///     The size of the input, then of each layer after it.
        /// </param>
        /// <param name="activation">
        ///     The activation function that every layer uses.
        /// </param>
        /// <returns>
        ///     A new network.
        /// </returns>

        INeuralNetwork Restore(double[] snapshot, IReadOnlyList<int> layerSizes, IActivationFunction activation);
    }
}
