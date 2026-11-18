#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     Learns to sort pictures into categories. A feature extractor boils
    ///     each picture down to a few numbers, and a small network learns
    ///     from those. New examples and new categories are added to the
    ///     existing network, with a replay of old examples so it does not
    ///     forget them.
    /// </summary>

    public class ImageClassifier : IImageClassifier
    {
        private readonly IFeatureExtractor _extractor;
        private readonly ISampleMemory _memory;
        private readonly IIncrementalLearner _learner;
        private readonly IWeightInitializer _initializer;
        private readonly List<string> _categories;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a classifier that knows its first categories but has
        ///     not been taught anything yet.
        /// </summary>
        /// <param name="extractor">
        ///     Turns each picture into features.
        /// </param>
        /// <param name="categories">
        ///     At least two different category names.
        /// </param>
        /// <param name="seed">
        ///     Seeds the random numbers, so a run can be repeated.
        /// </param>
        /// <param name="hiddenCount">
        ///     The number of hidden neurons. Must be at least 1.
        /// </param>
        /// <param name="loss">
        ///     The loss function; cross-entropy when omitted.
        /// </param>

        public ImageClassifier(IFeatureExtractor extractor, IReadOnlyList<string> categories, int seed, int hiddenCount = 16, ILossFunction? loss = null)
        {
            ArgumentNullException.ThrowIfNull(extractor);
            ArgumentNullException.ThrowIfNull(categories);
            ArgumentOutOfRangeException.ThrowIfLessThan(categories.Count, 2);
            ArgumentOutOfRangeException.ThrowIfLessThan(hiddenCount, 1);

            foreach(var name in categories)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(name);
            }

            if(categories.Distinct(StringComparer.OrdinalIgnoreCase).Count() != categories.Count)
            {
                throw new ArgumentException("The category names must all be different.", nameof(categories));
            }

            _extractor = extractor;
            _categories = new List<string>(categories);
            _initializer = new RandomWeightInitializer(new Random(seed));
            _memory = new SampleMemory(new Random(seed + 1));
            _learner = new IncrementalLearner(new Trainer(loss ?? new BinaryCrossEntropyLoss(), new Random(seed + 2)), _memory);

            Network = new NeuralNetwork(new[] { extractor.FeatureCount, hiddenCount, categories.Count }, new SigmoidActivation(), _initializer);
        }

        // ------------------------------------------------
        /// <summary>
        ///     The network that does the learning.
        /// </summary>

        public INeuralNetwork Network { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The category names, in the network's output order.
        /// </summary>

        public IReadOnlyList<string> Categories => _categories;

        // ------------------------------------------------
        /// <summary>
        ///     How many examples are remembered for replay.
        /// </summary>

        public int MemoryCount => _memory.Count;

        // ------------------------------------------------
        /// <summary>
        ///     Gives the network's score for each category.
        /// </summary>

        public double[] Score(RawImage image)
        {
            ArgumentNullException.ThrowIfNull(image);

            return Network.Predict(_extractor.Extract(image));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Names the category with the highest score.
        /// </summary>

        public string Classify(RawImage image)
        {
            var scores = Score(image);
            var best = 0;

            for(var i = 1; i < scores.Length; i++)
            {
                if(scores[i] > scores[best])
                {
                    best = i;
                }
            }

            return _categories[best];
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches labelled pictures of categories that already exist.
        /// </summary>

        public TrainingResult Teach(IReadOnlyList<LabelledImage> examples, int replayCount, TrainingOptions options)
        {
            ArgumentNullException.ThrowIfNull(examples);
            ArgumentNullException.ThrowIfNull(options);

            if(examples.Count == 0)
            {
                throw new ArgumentException("There must be at least one example.", nameof(examples));
            }

            var samples = new List<TrainingSample>();

            foreach(var example in examples)
            {
                var index = IndexOf(example.Category);

                if(index < 0)
                {
                    throw new ArgumentException($"The category '{example.Category}' does not exist. Use AddCategory to add it.", nameof(examples));
                }

                samples.Add(TrainingSample.ForClass(_extractor.Extract(example.Image), index, _categories.Count));
            }

            return _learner.Learn(Network, samples, replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a category and teaches it from pictures of it.
        /// </summary>

        public TrainingResult AddCategory(string name, IReadOnlyList<RawImage> images, int replayCount, TrainingOptions options)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(images);
            ArgumentNullException.ThrowIfNull(options);

            if(images.Count == 0)
            {
                throw new ArgumentException("There must be at least one picture of the new category.", nameof(images));
            }

            if(IndexOf(name) >= 0)
            {
                throw new ArgumentException($"The category '{name}' already exists.", nameof(name));
            }

            var index = _categories.Count;
            var samples = new List<TrainingSample>();

            foreach(var image in images)
            {
                ArgumentNullException.ThrowIfNull(image);

                samples.Add(TrainingSample.ForClass(_extractor.Extract(image), index, index + 1));
            }

            _categories.Add(name);

            return _learner.LearnNewClass(Network, _initializer, samples, replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Finds a category by name, ignoring case; -1 when it is not there.
        /// </summary>

        private int IndexOf(string name)
        {
            return _categories.FindIndex(c => string.Equals(c, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
