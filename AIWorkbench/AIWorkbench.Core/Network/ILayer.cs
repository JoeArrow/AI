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
    ///     A fully connected layer of neurons.
    /// </summary>

    public interface ILayer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of values the layer accepts.
        /// </summary>

        int InputCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of neurons, which is also the number
        ///     of values the layer produces.
        /// </summary>

        int OutputCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the weight that scales one input of one neuron.
        /// </summary>
        /// <param name="neuron">
        ///     The zero-based neuron index.
        /// </param>
        /// <param name="input">
        ///     The zero-based input index.
        /// </param>
        /// <returns>
        ///     The weight.
        /// </returns>

        double GetWeight(int neuron, int input);

        // ------------------------------------------------
        /// <summary>
        ///     Gets the bias of one neuron.
        /// </summary>
        /// <param name="neuron">
        ///     The zero-based neuron index.
        /// </param>
        /// <returns>
        ///     The bias.
        /// </returns>

        double GetBias(int neuron);

        // ------------------------------------------------
        /// <summary>
        ///     Passes the inputs forward through the layer. The inputs
        ///     and weighted sums are remembered so that Backward can
        ///     be called afterwards.
        /// </summary>
        /// <param name="inputs">
        ///     The values to process.
        /// </param>
        /// <returns>
        ///     The activated output of each neuron.
        /// </returns>

        double[] Forward(double[] inputs);

        // ------------------------------------------------
        /// <summary>
        ///     Learns from an error. Adjusts the weights and biases to
        ///     reduce the error seen in the most recent Forward call.
        /// </summary>
        /// <param name="outputGradient">
        ///     How the error changes as each output of this layer changes.
        /// </param>
        /// <param name="learningRate">
        ///     The size of the adjustment step.
        /// </param>
        /// <returns>
        ///     How the error changes as each input of this layer changes.
        ///     The previous layer learns from these values.
        /// </returns>

        double[] Backward(double[] outputGradient, double learningRate);

        // ------------------------------------------------
        /// <summary>
        ///     Adds one more neuron to the layer, giving the network one more
        ///     possible answer. Every existing weight and bias is kept, so
        ///     what the layer already knows is untouched. Forward must be
        ///     called again before Backward.
        /// </summary>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new neuron.
        /// </param>

        void AddOutput(IWeightInitializer initializer);
    }
}
