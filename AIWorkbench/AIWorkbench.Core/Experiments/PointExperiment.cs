#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Runs the point experiment with a small network of two inputs,
    ///     one hidden layer and two outputs, all built from this library.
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
            : this(seed, null, [], hiddenCount, loss)
        {
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates an experiment around a network and samples that
        ///     were learned earlier, or an untrained network when none are given.
        /// </summary>

        private PointExperiment(int seed, INeuralNetwork? network, IReadOnlyList<TrainingSample> samples, int hiddenCount, ILossFunction? loss)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(hiddenCount, 1);

            _initializer = new RandomWeightInitializer(new Random(seed));
            _memory = new SampleMemory(new Random(seed + 1));
            _learner = new IncrementalLearner(new Trainer(loss ?? new MeanSquaredErrorLoss(), new Random(seed + 2)), _memory);

            Network = network ?? new NeuralNetwork(new[] { 2, hiddenCount, 2 }, new SigmoidActivation(), _initializer);

            foreach(var sample in samples)
            {
                _memory.Add(sample);
                _samples.Add(sample);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Loads an experiment that was saved with Save, including the
        ///     samples it remembers, so it can keep learning with replay.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read from.
        /// </param>
        /// <param name="seed">
        ///     Seeds the random choices made from now on.
        /// </param>
        /// <param name="loss">
        ///     How error is measured while training. Mean squared error
        ///     is used when this is left out.
        /// </param>
        /// <returns>
        ///     The loaded experiment.
        /// </returns>

        public static PointExperiment Load(Stream stream, int seed, ILossFunction? loss = null)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var session = new SessionSerializer(new ModelSerializer(new SigmoidActivation())).Load(stream);

            if(session.Network.InputCount != 2 || session.Network.Layers.Count != 2 || session.Network.OutputCount < 2)
            {
                throw new InvalidDataException("The saved network is not a point experiment.");
            }

            return new PointExperiment(seed, session.Network, session.Samples, session.Network.Layers[0].OutputCount, loss);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the network and the samples it remembers, so a later
        ///     session can continue learning, with replay, from here.
        /// </summary>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        public void Save(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            new SessionSerializer(new ModelSerializer(new SigmoidActivation())).Save(Network, _memory.Samples, stream);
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
        ///     Gets the number of neurons in the hidden layer.
        /// </summary>

        public int HiddenCount => Network.Layers[0].OutputCount;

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
