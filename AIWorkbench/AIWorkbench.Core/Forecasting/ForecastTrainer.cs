#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Scaling;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Builds a network with a linear output, fits scalers to the
    ///     lessons, and trains the network on the scaled lessons.
    /// </summary>

    public class ForecastTrainer : IForecastTrainer
    {
        private readonly ITrainer _trainer;
        private readonly IWeightInitializer _initializer;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a trainer.
        /// </summary>
        /// <param name="trainer">
        ///     Does the training. Mean squared error suits a number target.
        /// </param>
        /// <param name="initializer">
        ///     Supplies the network's starting weights.
        /// </param>

        public ForecastTrainer(ITrainer trainer, IWeightInitializer initializer)
        {
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(initializer);

            _trainer = trainer;
            _initializer = initializer;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Scales the lessons, builds a network and trains it.
        /// </summary>

        public ForecastTrainingOutcome Train(IReadOnlyList<ForecastExample> examples, int horizon, ForecastOptions options)
        {
            ArgumentNullException.ThrowIfNull(examples);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfLessThan(horizon, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.HiddenCount, 1);

            if(examples.Count == 0)
            {
                throw new ArgumentException("At least one lesson is needed.", nameof(examples));
            }

            var inputScaler = Standardizer.Fit(examples.Select(e => e.Inputs).ToList());
            var targetScaler = Standardizer.Fit(examples.Select(e => new[] { e.Target }).ToList());
            var samples = examples.Select(e => new TrainingSample(inputScaler.Transform(e.Inputs), targetScaler.Transform([e.Target]))).ToList();
            var network = new NeuralNetwork([inputScaler.Count, options.HiddenCount, 1], new SigmoidActivation(), new LinearActivation(), _initializer);

            var trainingOptions = new TrainingOptions
            {
                Epochs = options.Epochs,
                LearningRate = options.LearningRate,
                EpochCompleted = options.EpochCompleted
            };

            var result = _trainer.Train(network, samples, trainingOptions);

            return new ForecastTrainingOutcome(new ForecastModel(network, inputScaler, targetScaler, horizon), result);
        }
    }
}
