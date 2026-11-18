#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Teaches a network that already knows something, without
    ///     starting again and without forgetting what it knew.
    /// </summary>

    public interface IIncrementalLearner
    {
        // ------------------------------------------------
        /// <summary>
        ///     Learns new samples, such as the corrected answer to a miss.
        ///     A random selection of earlier samples is shown again
        ///     alongside them, chosen afresh for every epoch, and the
        ///     new samples are then remembered.
        /// </summary>
        /// <param name="network">
        ///     The network to teach. It keeps what it already knows.
        /// </param>
        /// <param name="newSamples">
        ///     The samples to learn.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier samples to show again. Zero shows none.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult Learn(INeuralNetwork network, IReadOnlyList<TrainingSample> newSamples, int replayCount, TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Gives the network one more possible answer and learns it.
        ///     The samples' targets must already include the new answer.
        /// </summary>
        /// <param name="network">
        ///     The network to teach. It keeps what it already knows.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new output neuron.
        /// </param>
        /// <param name="newSamples">
        ///     The samples of the new answer.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier samples to show again. Zero shows none.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult LearnNewClass(INeuralNetwork network, IWeightInitializer initializer, IReadOnlyList<TrainingSample> newSamples, int replayCount, TrainingOptions options);
    }
}
