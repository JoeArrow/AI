#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Saves and loads a network together with the samples it remembers.
    ///     Saving the network alone keeps what it learned, but not the
    ///     examples that replay needs to protect that knowledge later.
    /// </summary>

    public interface ISessionSerializer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Writes a network and its remembered samples to a stream.
        /// </summary>
        /// <param name="network">
        ///     The network to save.
        /// </param>
        /// <param name="samples">
        ///     The samples remembered for replay.
        /// </param>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        void Save(INeuralNetwork network, IReadOnlyList<TrainingSample> samples, Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Reads a network and its remembered samples from a stream.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read from.
        /// </param>
        /// <returns>
        ///     The network and samples.
        /// </returns>

        TrainingSession Load(Stream stream);
    }
}
