#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     One thing a curious learner can practise: a small network of its own,
    ///     the examples it practises on, and a fixed set of examples that is used
    ///     only to measure how well it is doing.
    /// </summary>

    public class CuriosityTask
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates a task.
        /// </summary>
        /// <param name="name">
        ///     What the task is called.
        /// </param>
        /// <param name="network">
        ///     The network that learns this task.
        /// </param>
        /// <param name="trainingSamples">
        ///     Supplies the examples for one pass of practice. It is called once per epoch,
        ///     so a task can offer fresh examples every time.
        /// </param>
        /// <param name="evaluationSamples">
        ///     The fixed examples used to measure progress. They are never practised on.
        /// </param>

        public CuriosityTask(string name, INeuralNetwork network, Func<IReadOnlyList<TrainingSample>> trainingSamples, IReadOnlyList<TrainingSample> evaluationSamples)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(trainingSamples);
            ArgumentNullException.ThrowIfNull(evaluationSamples);

            if(evaluationSamples.Count == 0)
            {
                throw new ArgumentException("At least one evaluation sample is required.", nameof(evaluationSamples));
            }

            Name = name;
            Network = network;
            TrainingSamples = trainingSamples;
            EvaluationSamples = evaluationSamples;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets what the task is called.
        /// </summary>

        public string Name { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the network that learns this task.
        /// </summary>

        public INeuralNetwork Network { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the method that supplies the examples for one epoch of practice.
        /// </summary>

        public Func<IReadOnlyList<TrainingSample>> TrainingSamples { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the fixed examples used to measure progress.
        /// </summary>

        public IReadOnlyList<TrainingSample> EvaluationSamples { get; }
    }
}
