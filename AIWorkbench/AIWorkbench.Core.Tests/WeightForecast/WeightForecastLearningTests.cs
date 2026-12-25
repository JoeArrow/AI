#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows the point of the weight forecast experiment: a small network can learn to predict, from a network's early weights, where training will take them.
    /// </summary>

    [TestClass]
    public class WeightForecastLearningTests
    {
        private const int Seeds = 3;

        // ------------------------------------------------

        public TestContext TestContext { get; set; } = null!;

        // ------------------------------------------------

        private static WeightForecastResult RunOne(int seed)
        {
            var random = new Random(seed);
            var experiment = new WeightForecastExperiment(new Trainer(new MeanSquaredErrorLoss(), random), new MeanSquaredErrorLoss(), new WeightSnapshotter());

            return experiment.Run(new FirstIsLargerTaskSource().Create(random), new WeightForecastOptions(), random);
        }

        // ------------------------------------------------

        private static List<WeightForecastResult> RunAll()
        {
            return Enumerable.Range(1, Seeds).Select(RunOne).ToList();
        }

        // ----------------------------------------------------

        [TestMethod]
        public void RealTraining_ImprovesOnTheEarlyWeights()
        {
            // ---
            // Act

            var results = RunAll();

            // ------
            // Assert

            Assert.IsTrue(results.Average(r => r.TrainedLoss) < results.Average(r => r.EarlyLoss) / 2.0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Forecast_ImprovesGreatlyOnTheEarlyWeights()
        {
            // ---
            // Act

            var results = RunAll();

            // ------
            // Assert

            // The forecaster never saw these networks, yet its weights are far better than the early ones.

            Assert.IsTrue(results.Average(r => r.ForecastLoss) < results.Average(r => r.EarlyLoss) / 2.0, $"Forecast {results.Average(r => r.ForecastLoss):F4}, early {results.Average(r => r.EarlyLoss):F4}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Forecast_CoversMostOfTheDistanceToRealTraining()
        {
            // ---
            // Act

            var results = RunAll();

            // ------
            // Assert

            Assert.IsTrue(results.Average(r => r.GapClosed) > 0.8, $"Gap closed {results.Average(r => r.GapClosed):P0}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Report_WritesTheNumbersToTheTestOutput()
        {
            // ---
            // Act

            var result = RunOne(1);

            // ------
            // Assert

            // Nothing to check here beyond the size. The point is the output: after the run, click
            // this test in Test Explorer, then the Output link, to see how each test network did.

            TestContext.WriteLine("Average error on the task, over the test networks (lower is better):");
            TestContext.WriteLine($"  early weights    {result.EarlyLoss:F4}");
            TestContext.WriteLine($"  forecast weights {result.ForecastLoss:F4}");
            TestContext.WriteLine($"  trained weights  {result.TrainedLoss:F4}");
            TestContext.WriteLine($"  the forecast covered {result.GapClosed:P0} of the distance from early to trained");
            TestContext.WriteLine(string.Empty);
            TestContext.WriteLine("  network   early    forecast  trained");

            for(var i = 0; i < result.Runs.Count; i++)
            {
                var run = result.Runs[i];

                TestContext.WriteLine($"  {i + 1,7}   {run.EarlyLoss:F4}   {run.ForecastLoss:F4}    {run.TrainedLoss:F4}");
            }

            Assert.AreEqual(30, result.Runs.Count);
        }
    }
}
