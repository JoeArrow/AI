#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Teaches a network from examples.
    /// </summary>

    public interface ITrainer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Trains the network on the samples. The network is changed
        ///     in place and keeps whatever it already knew, so calling
        ///     this again continues learning from where it left off.
        /// </summary>
        /// <param name="network">
        ///     The network to teach.
        /// </param>
        /// <param name="samples">
        ///     The examples to learn from.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult Train(INeuralNetwork network, IReadOnlyList<TrainingSample> samples, TrainingOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Trains the network, asking for the samples again at the
        ///     start of every epoch. This lets each epoch use a different
        ///     selection, such as freshly chosen replayed samples.
        /// </summary>
        /// <param name="network">
        ///     The network to teach.
        /// </param>
        /// <param name="epochSamples">
        ///     Supplies the examples for one epoch. It is called once per epoch
        ///     and must return at least one sample.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        TrainingResult Train(INeuralNetwork network, Func<IReadOnlyList<TrainingSample>> epochSamples, TrainingOptions options);
    }
}
