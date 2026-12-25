#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Scales lessons with a model's own scalers and hands them to the
    ///     incremental learner.
    /// </summary>

    public class ForecastLearner : IForecastLearner
    {
        private readonly IIncrementalLearner _learner;
        private readonly ISampleMemory _memory;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a learner.
        /// </summary>
        /// <param name="learner">
        ///     Does the incremental learning.
        /// </param>
        /// <param name="memory">
        ///     The memory the incremental learner replays from. It must be
        ///     the same memory the incremental learner was built with.
        /// </param>

        public ForecastLearner(IIncrementalLearner learner, ISampleMemory memory)
        {
            ArgumentNullException.ThrowIfNull(learner);
            ArgumentNullException.ThrowIfNull(memory);

            _learner = learner;
            _memory = memory;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Learns the lessons.
        /// </summary>

        public TrainingResult Learn(IForecastModel model, IReadOnlyList<ForecastExample> examples, int replayCount, ForecastOptions options)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(examples);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfNegative(replayCount);

            if(examples.Count == 0)
            {
                throw new ArgumentException("At least one lesson is needed.", nameof(examples));
            }

            var trainingOptions = new TrainingOptions
            {
                Epochs = options.Epochs,
                LearningRate = options.LearningRate,
                EpochCompleted = options.EpochCompleted
            };

            return _learner.Learn(model.Network, Scale(model, examples), replayCount, trainingOptions);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Remembers the lessons.
        /// </summary>

        public void Remember(IForecastModel model, IReadOnlyList<ForecastExample> examples)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(examples);

            foreach(var sample in Scale(model, examples))
            {
                _memory.Add(sample);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Scales lessons the way the model was trained.
        /// </summary>

        private static List<TrainingSample> Scale(IForecastModel model, IReadOnlyList<ForecastExample> examples)
        {
            return examples
                .Select(e => new TrainingSample(model.InputScaler.Transform(e.Inputs), model.TargetScaler.Transform([e.Target])))
                .ToList();
        }
    }
}
