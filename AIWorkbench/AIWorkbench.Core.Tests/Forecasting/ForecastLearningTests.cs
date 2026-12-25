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
    ///     Shows the whole pipeline working: a model learns a real pattern and beats the do-nothing guess on days it never saw, and on pure noise it earns no credit.
    /// </summary>

    [TestClass]
    public class ForecastLearningTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Pipeline_LearnsARealPattern_AndBeatsTheBaseline()
        {
            // -------
            // Arrange

            var examples = MakeExamples(700, true);

            // ---
            // Act

            var skill = TrainAndScore(examples);

            // ------
            // Assert

            // The target is 0.3 * x0 - 0.2 * x1, so a good model should remove most of the error.

            Assert.IsGreaterThan(0.5, skill);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Pipeline_OnPureNoise_EarnsNoSkill()
        {
            // -------
            // Arrange

            var examples = MakeExamples(700, false);

            // ---
            // Act

            var skill = TrainAndScore(examples);

            // ------
            // Assert

            // Nothing can be learned, so honest scoring must not show a real edge.

            Assert.IsLessThan(0.2, skill);
        }

        // ----------------------------------------------------

        private static double TrainAndScore(List<ForecastExample> examples)
        {
            var split = new ForecastSplitter().Split(examples, 0.7, 1);
            var trainer = new ForecastTrainer(new Trainer(new MeanSquaredErrorLoss(), new Random(2)), new RandomWeightInitializer(new Random(1)));
            var outcome = trainer.Train(split.Train, 1, new ForecastOptions { Epochs = 30 });

            return new ForecastEvaluator().Evaluate(outcome.Model, split.Test).Skill;
        }

        // ----------------------------------------------------

        private static List<ForecastExample> MakeExamples(int count, bool withPattern)
        {
            var random = new Random(42);
            var examples = new List<ForecastExample>();

            for(var i = 0; i < count; i++)
            {
                var inputs = Enumerable.Range(0, 10).Select(_ => random.NextDouble() * 2 - 1).ToArray();
                var target = withPattern ? 0.3 * inputs[0] - 0.2 * inputs[1] : (random.NextDouble() - 0.5) * 0.1;
                var date = new DateOnly(2020, 1, 1).AddDays(i);

                examples.Add(new ForecastExample(date, date.AddDays(1), inputs, target, 100.0));
            }

            return examples;
        }
    }
}
