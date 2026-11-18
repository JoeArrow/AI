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
    ///     A network together with the samples it remembers, as loaded
    ///     from a saved session.
    /// </summary>

    public class TrainingSession
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a session.
        /// </summary>
        /// <param name="network">
        ///     The network, with its learned weights.
        /// </param>
        /// <param name="samples">
        ///     The samples remembered for replay.
        /// </param>

        public TrainingSession(INeuralNetwork network, IReadOnlyList<TrainingSample> samples)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(samples);

            Network = network;
            Samples = samples;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the network, with its learned weights.
        /// </summary>

        public INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the samples remembered for replay.
        /// </summary>

        public IReadOnlyList<TrainingSample> Samples { get; }
    }
}
