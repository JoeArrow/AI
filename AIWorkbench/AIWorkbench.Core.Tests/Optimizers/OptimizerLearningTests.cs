#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows the point of the optimizer experiment: a tiny network can be trained, by evolution alone, to optimize other networks, and how it compares with SGD and Adam.
    /// </summary>

    [TestClass]
    public class OptimizerLearningTests
    {
        public TestContext TestContext { get; set; } = null!;

        // ------------------------------------------------

        private static OptimizerBenchmark BuildBenchmark()
        {
            var snapshotter = new WeightSnapshotter();
            var loss = new MeanSquaredErrorLoss();
            var activation = new SigmoidActivation();

            return new OptimizerBenchmark(new GradientCalculator(loss, snapshotter, activation), loss, snapshotter, activation);
        }

        // ------------------------------------------------

        private static OptimizerExperiment BuildExperiment()
        {
            var snapshotter = new WeightSnapshotter();

            return new OptimizerExperiment(new HyperplaneTaskSource(snapshotter), BuildBenchmark(), new LearnedOptimizerTrainer(BuildBenchmark(), snapshotter), snapshotter);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlainSgd_LearnsTheProblemsALittle()
        {
            // -------
            // Arrange

            var benchmark = BuildBenchmark();
            var tasks = new HyperplaneTaskSource(new WeightSnapshotter()).Create(new Random(1), 10);

            // ---
            // Act

            var untrained = benchmark.AverageFinalLoss(() => new SgdOptimizer(0.001), tasks, 20);
            var trained = benchmark.AverageFinalLoss(() => new SgdOptimizer(2.0), tasks, 20);

            // ------
            // Assert

            Assert.IsTrue(trained < untrained, $"Trained {trained:F4}, barely moved {untrained:F4}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Adam_BeatsPlainSgdOnProblemsItHasNeverSeen()
        {
            // -------
            // Arrange

            var benchmark = BuildBenchmark();
            var tasks = new HyperplaneTaskSource(new WeightSnapshotter()).Create(new Random(2), 20);

            // ---
            // Act

            var sgd = benchmark.AverageFinalLoss(() => new SgdOptimizer(2.0), tasks, 20);
            var adam = benchmark.AverageFinalLoss(() => new AdamOptimizer(0.5), tasks, 20);

            // ------
            // Assert

            Assert.IsTrue(adam < sgd / 2.0, $"Adam {adam:F4}, SGD {sgd:F4}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TrainingTheLearnedOptimizer_LowersItsErrorOnTheTrainingProblems()
        {
            // -------
            // Arrange

            var snapshotter = new WeightSnapshotter();
            var trainer = new LearnedOptimizerTrainer(BuildBenchmark(), snapshotter);
            var options = new LearnedOptimizerOptions { Population = 8, Generations = 40 };
            var starts = new List<double>();
            var finals = new List<double>();

            // ---
            // Act

            for(var seed = 1; seed <= 3; seed++)
            {
                var random = new Random(seed);
                var tasks = new HyperplaneTaskSource(snapshotter).Create(random, 4);
                var result = trainer.Train(tasks, 20, options, random);

                starts.Add(result.StartLoss);
                finals.Add(result.FinalLoss);
            }

            // ------
            // Assert

            // Nothing was told how to optimize. Evolution alone made the tiny network a much better optimizer.

            Assert.IsTrue(finals.Average() < starts.Average() * 0.75, $"Start {starts.Average():F4}, after training {finals.Average():F4}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Report_WritesTheNumbersToTheTestOutput()
        {
            // ---
            // Act

            var generations = new List<string>();
            var result = BuildExperiment().Run(new OptimizerExperimentOptions(), new Random(1), (generation, loss) =>
            {
                if(generation % 25 == 0)
                {
                    generations.Add($"  generation {generation,4}   error on the training problems {loss:F4}");
                }
            });

            // ------
            // Assert

            // Nothing to check here beyond the size. The point is the output: after the run, click
            // this test in Test Explorer, then the Output link, to see how the optimizers compare.

            TestContext.WriteLine("Average error after 30 steps on 30 new problems (lower is better):");
            TestContext.WriteLine("  optimizer   memory per weight   learning rate   training problems   new problems");

            foreach(var score in result.Scores)
            {
                var rate = score.LearningRate.HasValue ? score.LearningRate.Value.ToString("0.###") : "-";

                TestContext.WriteLine($"  {score.Name,-9}   {score.MemoryPerWeight,17}   {rate,13}   {score.TrainingLoss,17:F4}   {score.TestLoss,12:F4}");
            }

            TestContext.WriteLine(string.Empty);
            TestContext.WriteLine($"The learned optimizer started at an error of {result.Learned.StartLoss:F4} on the training problems.");

            foreach(var line in generations)
            {
                TestContext.WriteLine(line);
            }

            Assert.AreEqual(3, result.Scores.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LossCurve_FallsAsAnOptimizerTrains()
        {
            // -------
            // Arrange

            var benchmark = BuildBenchmark();
            var task = new HyperplaneTaskSource(new WeightSnapshotter()).Create(new Random(3), 1)[0];

            // ---
            // Act

            var curve = benchmark.LossCurve(new AdamOptimizer(0.5), task, 20);

            // ------
            // Assert

            Assert.AreEqual(21, curve.Length);
            Assert.IsTrue(curve[20] < curve[0], $"Before {curve[0]:F4}, after {curve[20]:F4}.");
        }
    }
}
