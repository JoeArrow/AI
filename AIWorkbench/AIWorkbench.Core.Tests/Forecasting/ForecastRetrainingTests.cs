#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows a model being corrected: after it is taught the real answer for a day it got wrong, it is closer to that answer.
    /// </summary>

    [TestClass]
    public class ForecastRetrainingTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Correction_MovesThePredictionTowardTheRealAnswer()
        {
            // -------
            // Arrange

            var examples = MakeExamples(300);
            var memory = new SampleMemory(new Random(5));
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(2));
            var forecastTrainer = new ForecastTrainer(trainer, new RandomWeightInitializer(new Random(1)));
            var learner = new ForecastLearner(new IncrementalLearner(trainer, memory), memory);
            var outcome = forecastTrainer.Train(examples, 1, new ForecastOptions { Epochs = 30 });
            var model = outcome.Model;
            var wrongDay = examples[0];
            var corrected = new ForecastExample(wrongDay.Date, wrongDay.TargetDate, wrongDay.Inputs, wrongDay.Target + 0.2, wrongDay.BaseClose);
            var before = Math.Abs(model.PredictReturn(wrongDay.Inputs) - corrected.Target);

            // ---
            // Act

            learner.Remember(model, examples);
            learner.Learn(model, [corrected], 20, new ForecastOptions { Epochs = 100, LearningRate = 0.05 });

            var after = Math.Abs(model.PredictReturn(wrongDay.Inputs) - corrected.Target);

            // ------
            // Assert

            // The network learned the correction in place, so the same model object is now closer.

            Assert.IsLessThan(before, after);
        }

        // ----------------------------------------------------

        private static List<ForecastExample> MakeExamples(int count)
        {
            var random = new Random(42);
            var examples = new List<ForecastExample>();

            for(var i = 0; i < count; i++)
            {
                var inputs = Enumerable.Range(0, 5).Select(_ => random.NextDouble() * 2 - 1).ToArray();
                var date = new DateOnly(2020, 1, 1).AddDays(i);

                examples.Add(new ForecastExample(date, date.AddDays(1), inputs, 0.3 * inputs[0] - 0.2 * inputs[1], 100.0));
            }

            return examples;
        }
    }
}
