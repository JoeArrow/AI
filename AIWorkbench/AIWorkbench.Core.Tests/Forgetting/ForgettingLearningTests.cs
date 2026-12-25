#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Forgetting;

namespace AIWorkbench.Core.Tests.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows the point of the forgetting experiment: a network taught a new category forgets
    ///     the old ones unless earlier samples are mixed back into the new lesson.
    /// </summary>

    [TestClass]
    public class ForgettingLearningTests
    {
        public TestContext TestContext { get; set; } = null!;

        // ------------------------------------------------
        private static ForgettingExperiment Build()
        {
            return new ForgettingExperiment((seed, hidden) => new PointExperiment(seed, hidden), new ClassificationAccuracy());
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Replay_ProtectsWhatTheNetworkAlreadyKnew()
        {
            // -------
            // Arrange

            var options = new ForgettingOptions { ReplayCounts = new[] { 0, 30 }, SeedCount = 3 };

            // ---
            // Act

            var result = Build().Run(options);

            // ------
            // Assert

            var none = result.Summaries[0];
            var all = result.Summaries[1];

            // Both were taught the original categories well, and both learned the new one.

            Assert.IsTrue(none.MeanOriginalBefore > 0.95);
            Assert.IsTrue(all.MeanOriginalBefore > 0.95);
            Assert.IsTrue(none.MeanNewTaskAccuracy > 0.9);
            Assert.IsTrue(all.MeanNewTaskAccuracy > 0.9);

            // Trained on the corner alone, the network forgets most of what it knew. Mixing the earlier samples back in keeps it.

            Assert.IsTrue(none.MeanOriginalAfter < 0.5);
            Assert.IsTrue(all.MeanOriginalAfter > 0.85);
            Assert.IsTrue(all.MeanOriginalAfter > none.MeanOriginalAfter);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Report_WritesTheNumbersToTheTestOutput()
        {
            // ---
            // Act

            var result = Build().Run(new ForgettingOptions());

            // ------
            // Assert

            TestContext.WriteLine("Replay  Kept     Lowest   Highest  New learned  Epochs");

            foreach(var summary in result.Summaries)
            {
                TestContext.WriteLine($"{summary.ReplayCount,6}  {summary.MeanOriginalAfter,6:P0}  {summary.LowestOriginalAfter,6:P0}  {summary.HighestOriginalAfter,6:P0}  {summary.MeanNewTaskAccuracy,10:P0}  {summary.MeanNewTaskEpochs,6:0}");
            }

            Assert.AreEqual(31, result.Summaries.Count);
            Assert.AreEqual(310, result.Runs.Count);
        }
    }
}
