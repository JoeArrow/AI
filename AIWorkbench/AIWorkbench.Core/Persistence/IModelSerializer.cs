#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Saves a trained network so that learning can continue later,
    ///     and restores it.
    /// </summary>

    public interface IModelSerializer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Writes the weights and biases of every layer to the stream.
        ///     The stream is left open.
        /// </summary>
        /// <param name="network">
        ///     The network to save.
        /// </param>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        void Save(INeuralNetwork network, Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Rebuilds a network from a stream written by Save.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read from.
        /// </param>
        /// <returns>
        ///     The restored network, ready to predict or to keep training.
        /// </returns>

        INeuralNetwork Load(Stream stream);
    }
}
