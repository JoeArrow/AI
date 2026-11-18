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
    ///     Continues learning from an existing network. New samples are
    ///     trained together with a random selection of remembered ones
    ///     (replay), because training on new samples alone makes a network
    ///     drift toward them and forget the rest. The selection is made
    ///     again for every epoch, so over a lesson every remembered sample
    ///     gets replayed, not just the same few.
    /// </summary>

    public class IncrementalLearner : IIncrementalLearner
    {
        private readonly ITrainer _trainer;
        private readonly ISampleMemory _memory;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a learner.
        /// </summary>
        /// <param name="trainer">
        ///     Does the training.
        /// </param>
        /// <param name="memory">
        ///     Remembers the samples that have been learned.
        /// </param>

        public IncrementalLearner(ITrainer trainer, ISampleMemory memory)
        {
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(memory);

            _memory = memory;
            _trainer = trainer;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Trains the new samples together with replayed ones, choosing
        ///     the replayed ones afresh for every epoch, then remembers
        ///     the new samples.
        /// </summary>
        /// <param name="network">
        ///     The network to teach.
        /// </param>
        /// <param name="newSamples">
        ///     The samples to learn.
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

        public TrainingResult Learn(INeuralNetwork network, IReadOnlyList<TrainingSample> newSamples, int replayCount, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(newSamples);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfNegative(replayCount);

            var retVal = _trainer.Train(network, () => BuildBatch(newSamples, replayCount), options);

            foreach(var sample in newSamples)
            {
                _memory.Add(sample);
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds an output neuron, updates the remembered samples to
        ///     match, and learns the new samples.
        /// </summary>
        /// <param name="network">
        ///     The network to teach.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the starting weights of the new output neuron.
        /// </param>
        /// <param name="newSamples">
        ///     The samples of the new answer.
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

        public TrainingResult LearnNewClass(INeuralNetwork network, IWeightInitializer initializer, IReadOnlyList<TrainingSample> newSamples, int replayCount, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(initializer);

            network.AddOutput(initializer);
            _memory.AddClass();

            return Learn(network, newSamples, replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds one epoch's samples: the new ones plus a fresh random
        ///     selection of remembered ones.
        /// </summary>

        private List<TrainingSample> BuildBatch(IReadOnlyList<TrainingSample> newSamples, int replayCount)
        {
            var retVal = new List<TrainingSample>(newSamples);

            retVal.AddRange(_memory.Sample(replayCount));

            return retVal;
        }
    }
}
