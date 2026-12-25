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

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Runs a weight forecast experiment. Each small network is saved twice, early
    ///     and late in its training. The forecaster is shown the early weights and asked
    ///     for the change that training went on to make. Its answers are squeezed into the
    ///     range 0 to 1, which is all a sigmoid output can give: 0.5 means no change.
    /// </summary>

    public class WeightForecastExperiment : IWeightForecastExperiment
    {
        private readonly ITrainer _trainer;
        private readonly ILossFunction _lossFunction;
        private readonly IWeightSnapshotter _snapshotter;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the experiment.
        /// </summary>
        /// <param name="trainer">
        ///     Trains the small networks and the forecaster.
        /// </param>
        /// <param name="lossFunction">
        ///     Measures the error of a small network on the task's examples.
        /// </param>
        /// <param name="snapshotter">
        ///     Saves a network's weights and builds a network from saved weights.
        /// </param>

        public WeightForecastExperiment(ITrainer trainer, ILossFunction lossFunction, IWeightSnapshotter snapshotter)
        {
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(lossFunction);
            ArgumentNullException.ThrowIfNull(snapshotter);

            _trainer = trainer;
            _lossFunction = lossFunction;
            _snapshotter = snapshotter;
        }

        // ----------------------------------------------------
        public WeightForecastResult Run(IReadOnlyList<TrainingSample> samples, WeightForecastOptions options, Random random)
        {
            ArgumentNullException.ThrowIfNull(samples);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(random);
            ArgumentNullException.ThrowIfNull(options.LayerSizes);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.EarlyEpochs);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(options.LateEpochs, options.EarlyEpochs);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.LearningRate);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TrainingRuns);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.TestRuns);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.ForecasterHiddenSize);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.ForecasterEpochs);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.ForecasterLearningRate);

            if(samples.Count == 0)
            {
                throw new ArgumentException("At least one sample is required.", nameof(samples));
            }

            var size = _snapshotter.Count(options.LayerSizes);
            var activation = new SigmoidActivation();
            var early = new List<double[]>();
            var late = new List<double[]>();

            for(var run = 0; run < options.TrainingRuns + options.TestRuns; run++)
            {
                var network = new NeuralNetwork(options.LayerSizes, activation, new RandomWeightInitializer(random));

                _trainer.Train(network, samples, new TrainingOptions { Epochs = options.EarlyEpochs, LearningRate = options.LearningRate });
                early.Add(_snapshotter.Capture(network));

                _trainer.Train(network, samples, new TrainingOptions { Epochs = options.LateEpochs - options.EarlyEpochs, LearningRate = options.LearningRate });
                late.Add(_snapshotter.Capture(network));
            }

            var scale = LargestChange(early, late, options.TrainingRuns);
            var lessons = new List<TrainingSample>();

            for(var run = 0; run < options.TrainingRuns; run++)
            {
                lessons.Add(new TrainingSample(early[run], Squeeze(early[run], late[run], scale)));
            }

            var forecaster = new NeuralNetwork(new[] { size, options.ForecasterHiddenSize, size }, activation, new RandomWeightInitializer(random));

            _trainer.Train(forecaster, lessons, new TrainingOptions { Epochs = options.ForecasterEpochs, LearningRate = options.ForecasterLearningRate });

            var runs = new List<WeightForecastRun>();

            for(var run = options.TrainingRuns; run < early.Count; run++)
            {
                var answer = forecaster.Predict(early[run]);
                var forecast = new double[size];

                for(var i = 0; i < size; i++)
                {
                    forecast[i] = early[run][i] + (answer[i] - 0.5) * 2.0 * scale;
                }

                runs.Add(new WeightForecastRun(
                    early[run],
                    forecast,
                    late[run],
                    Measure(early[run], options, activation, samples),
                    Measure(forecast, options, activation, samples),
                    Measure(late[run], options, activation, samples)));
            }

            return new WeightForecastResult(runs);
        }

        // ----------------------------------------------------
        private static double LargestChange(List<double[]> early, List<double[]> late, int runs)
        {
            var retVal = 0.0;

            for(var run = 0; run < runs; run++)
            {
                for(var i = 0; i < early[run].Length; i++)
                {
                    retVal = Math.Max(retVal, Math.Abs(late[run][i] - early[run][i]));
                }
            }

            // When nothing changed at all, any scale will do.

            return retVal > 0.0 ? retVal : 1.0;
        }

        // ----------------------------------------------------
        private static double[] Squeeze(double[] early, double[] late, double scale)
        {
            var retVal = new double[early.Length];

            for(var i = 0; i < early.Length; i++)
            {
                retVal[i] = 0.5 + (late[i] - early[i]) / (2.0 * scale);
            }

            return retVal;
        }

        // ----------------------------------------------------
        private double Measure(double[] snapshot, WeightForecastOptions options, IActivationFunction activation, IReadOnlyList<TrainingSample> samples)
        {
            var network = _snapshotter.Restore(snapshot, options.LayerSizes, activation);
            var total = 0.0;

            foreach(var sample in samples)
            {
                total += _lossFunction.Calculate(network.Predict(sample.Inputs), sample.Targets);
            }

            return total / samples.Count;
        }
    }
}
