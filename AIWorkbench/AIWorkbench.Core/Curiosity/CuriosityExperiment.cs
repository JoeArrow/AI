#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Runs a curiosity experiment. Learning progress is the fall in error on
    ///     a task's fixed measuring examples across one burst of practice. A task with
    ///     nothing to learn, such as pure noise, shows no fall and stops being chosen;
    ///     a task that has been mastered also stops falling and is left behind.
    /// </summary>

    public class CuriosityExperiment : ICuriosityExperiment
    {
        private readonly ITrainer _trainer;
        private readonly ILossFunction _lossFunction;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the experiment.
        /// </summary>
        /// <param name="trainer">
        ///     Teaches a task's network during a burst.
        /// </param>
        /// <param name="lossFunction">
        ///     Measures the error on a task's measuring examples.
        /// </param>

        public CuriosityExperiment(ITrainer trainer, ILossFunction lossFunction)
        {
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(lossFunction);

            _trainer = trainer;
            _lossFunction = lossFunction;
        }

        // ----------------------------------------------------
        public CuriosityResult Run(IReadOnlyList<CuriosityTask> tasks, ITaskChooser chooser, ILearningProgressTracker tracker, CuriosityOptions options)
        {
            ArgumentNullException.ThrowIfNull(tasks);
            ArgumentNullException.ThrowIfNull(chooser);
            ArgumentNullException.ThrowIfNull(tracker);
            ArgumentNullException.ThrowIfNull(options);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Rounds);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.EpochsPerBurst);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.LearningRate);

            if(tasks.Count == 0)
            {
                throw new ArgumentException("At least one task is required.", nameof(tasks));
            }

            var burst = new TrainingOptions { Epochs = options.EpochsPerBurst, LearningRate = options.LearningRate };
            var choices = new List<int>();

            for(var round = 0; round < options.Rounds; round++)
            {
                var index = chooser.Choose(tracker.Scores);

                if(index < 0 || index >= tasks.Count)
                {
                    throw new InvalidOperationException($"The chooser returned {index}, which is not the index of a task.");
                }

                var task = tasks[index];
                var before = Measure(task);

                _trainer.Train(task.Network, task.TrainingSamples, burst);

                tracker.Record(index, before - Measure(task));
                choices.Add(index);
            }

            var names = tasks.Select(task => task.Name).ToList();
            var finalLosses = tasks.Select(Measure).ToList();

            return new CuriosityResult(names, choices, finalLosses);
        }

        // ----------------------------------------------------
        private double Measure(CuriosityTask task)
        {
            var total = 0.0;

            foreach(var sample in task.EvaluationSamples)
            {
                total += _lossFunction.Calculate(task.Network.Predict(sample.Inputs), sample.Targets);
            }

            return total / task.EvaluationSamples.Count;
        }
    }
}
