#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Trains a network by gradient descent: for every sample, predict,
    ///     measure the error, and send the error back through the network
    ///     so each weight moves a little in the direction that reduces it.
    ///     Each pass over the samples is an epoch.
    /// </summary>

    public class Trainer : ITrainer
    {
        private readonly Random _random;
        private readonly ILossFunction _lossFunction;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a trainer.
        /// </summary>
        /// <param name="lossFunction">
        ///     Measures the error of each prediction.
        /// </param>
        /// <param name="random">
        ///     Shuffles the samples. Supply a seeded generator
        ///     for repeatable results.
        /// </param>

        public Trainer(ILossFunction lossFunction, Random random)
        {
            ArgumentNullException.ThrowIfNull(lossFunction);
            ArgumentNullException.ThrowIfNull(random);

            _random = random;
            _lossFunction = lossFunction;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Trains the network in place. The error reported for an epoch
        ///     is measured as each sample is met, just before the network
        ///     learns from it, so it is the average error over the epoch.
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

        public TrainingResult Train(INeuralNetwork network, IReadOnlyList<TrainingSample> samples, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(samples);

            return Train(network, () => samples, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Trains the network in place, asking for the samples again at
        ///     the start of every epoch. The error reported for an epoch is
        ///     the average over that epoch's samples, measured as each sample
        ///     is met, just before the network learns from it.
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

        public TrainingResult Train(INeuralNetwork network, Func<IReadOnlyList<TrainingSample>> epochSamples, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(epochSamples);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Epochs);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.LearningRate);

            var order = new int[0];
            var history = new List<double>();

            for(var epoch = 0; epoch < options.Epochs; epoch++)
            {
                var samples = epochSamples();

                if(samples.Count == 0)
                {
                    throw new ArgumentException("At least one sample is required.", nameof(epochSamples));
                }

                if(order.Length != samples.Count)
                {
                    order = Enumerable.Range(0, samples.Count).ToArray();
                }

                Shuffle(order);

                var totalLoss = 0.0;

                foreach(var index in order)
                {
                    var sample = samples[index];
                    var predicted = network.Predict(sample.Inputs);

                    totalLoss += _lossFunction.Calculate(predicted, sample.Targets);

                    var gradient = _lossFunction.Derivative(predicted, sample.Targets);

                    network.Backpropagate(gradient, options.LearningRate);
                }

                var averageLoss = totalLoss / samples.Count;

                history.Add(averageLoss);

                var keepGoing = options.EpochCompleted == null || options.EpochCompleted(epoch + 1, averageLoss);

                if(averageLoss <= options.TargetLoss || !keepGoing)
                {
                    break;
                }
            }

            return new TrainingResult(history.Count, history[history.Count - 1], history);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Puts the values in a random order (Fisher-Yates shuffle).
        ///     Showing the samples in a different order each epoch stops
        ///     the network from learning the order itself.
        /// </summary>

        private void Shuffle(int[] values)
        {
            for(var i = values.Length - 1; i > 0; i--)
            {
                var j = _random.Next(i + 1);

                (values[i], values[j]) = (values[j], values[i]);
            }
        }
    }
}
