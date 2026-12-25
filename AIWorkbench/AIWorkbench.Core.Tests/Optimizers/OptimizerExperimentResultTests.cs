#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerExperimentResult class.
    /// </summary>

    [TestClass]
    public class OptimizerExperimentResultTests
    {
        private static LearnedOptimizerResult Learned()
        {
            return new LearnedOptimizerResult(new[] { 1.0 }, 0.5, new[] { 0.4 }, 1);
        }

        // ------------------------------------------------

        private static List<OptimizerScore> Scores()
        {
            return new List<OptimizerScore>
            {
                new OptimizerScore("A", 0, null, 0.1, 0.1, () => new SgdOptimizer(0.1)),
                new OptimizerScore("B", 1, 0.5, 0.2, 0.2, () => new SgdOptimizer(0.5))
            };
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullScores_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperimentResult(null!, Learned(), new List<OptimizerTask>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLearned_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperimentResult(Scores(), null!, new List<OptimizerTask>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTestTasks_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerExperimentResult(Scores(), Learned(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoScores_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new OptimizerExperimentResult(new List<OptimizerScore>(), Learned(), new List<OptimizerTask>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // -------
            // Arrange

            var learned = Learned();
            var tasks = new List<OptimizerTask>();

            // ---
            // Act

            var sut = new OptimizerExperimentResult(Scores(), learned, tasks);

            // ------
            // Assert

            Assert.AreEqual(2, sut.Scores.Count);
            Assert.AreEqual("B", sut.Scores[1].Name);
            Assert.AreSame(learned, sut.Learned);
            Assert.AreSame(tasks, sut.TestTasks);
        }
    }
}
