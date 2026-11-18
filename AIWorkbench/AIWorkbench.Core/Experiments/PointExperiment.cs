#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Runs the point experiment with a small network of two inputs,
    ///     four hidden neurons and two outputs, all built from this library.
    /// </summary>

    public class PointExperiment : IPointExperiment
    {
        private readonly ISampleMemory _memory;
        private readonly IIncrementalLearner _learner;
        private readonly IWeightInitializer _initializer;
        private readonly List<TrainingSample> _samples = new List<TrainingSample>();

        // ------------------------------------------------
        /// <summary>
        ///     Creates an untrained experiment.
        /// </summary>
        /// <param name="seed">
        ///     Seeds every random choice, so the same seed gives the
        ///     same experiment each time.
        /// </param>
        /// <param name="hiddenCount">
        ///     How many neurons the hidden layer has. More neurons let the
        ///     network bend its boundary in more ways.
        /// </param>
        /// <param name="loss">
        ///     How error is measured while training. Mean squared error
        ///     is used when this is left out.
        /// </param>

        public PointExperiment(int seed, int hiddenCount = 4, ILossFunction? loss = null)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(hiddenCount, 1);

            _initializer = new RandomWeightInitializer(new Random(seed));
            _memory = new SampleMemory(new Random(seed + 1));
            _learner = new IncrementalLearner(new Trainer(loss ?? new MeanSquaredErrorLoss(), new Random(seed + 2)), _memory);

            Network = new NeuralNetwork(new[] { 2, hiddenCount, 2 }, new SigmoidActivation(), _initializer);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the network being taught.
        /// </summary>

        public INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of categories the network can choose from.
        /// </summary>

        public int ClassCount => Network.OutputCount;

        // ------------------------------------------------
        /// <summary>
        ///     Gets every point the network has been taught.
        /// </summary>

        public IReadOnlyList<TrainingSample> Samples => _samples;

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of samples available for replay.
        /// </summary>

        public int MemoryCount => _memory.Count;

        // ------------------------------------------------
        /// <summary>
        ///     Teaches two categories of points. Nothing is replayed,
        ///     because nothing has been learned yet.
        /// </summary>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        public TrainingResult LearnOriginalTask(TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if(_samples.Count > 0)
            {
                throw new InvalidOperationException("The first task has already been taught.");
            }

            var samples = PointSets.BuildOriginalSamples();

            _samples.AddRange(samples);

            return _learner.Learn(Network, samples, 0, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Learns one corrected point, alongside replayed samples.
        /// </summary>
        /// <param name="x">
        ///     The horizontal position of the point, from -1 to 1.
        /// </param>
        /// <param name="y">
        ///     The vertical position of the point, from -1 to 1.
        /// </param>
        /// <param name="correctClass">
        ///     The zero-based index of the correct category.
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

        public TrainingResult LearnMiss(double x, double y, int correctClass, int replayCount, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var sample = TrainingSample.ForClass([x, y], correctClass, ClassCount);

            _samples.Add(sample);

            return _learner.Learn(Network, [sample], replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Grows the network by one output and teaches the corner of the
        ///     plane as a third category, alongside replayed samples.
        /// </summary>
        /// <param name="replayCount">
        ///     How many earlier samples to show again.
        /// </param>
        /// <param name="options">
        ///     The training settings.
        /// </param>
        /// <returns>
        ///     A description of the training run.
        /// </returns>

        public TrainingResult AddCornerCategory(int replayCount, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            if(ClassCount != 2)
            {
                throw new InvalidOperationException("The third category has already been added.");
            }

            var samples = PointSets.BuildCornerSamples();

            _samples.AddRange(samples);

            return _learner.LearnNewClass(Network, _initializer, samples, replayCount, options);
        }
    }
}
