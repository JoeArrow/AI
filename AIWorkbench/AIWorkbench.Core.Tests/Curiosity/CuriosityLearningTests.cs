#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Shows the point of the curiosity experiment: a learner that rewards learning
    ///     progress spends far less time on pure noise than one that takes every task in turn,
    ///     and still learns the tasks that can be learned.
    /// </summary>

    [TestClass]
    public class CuriosityLearningTests
    {
        private const int Seeds = 5;

        private static CuriosityResult Run(int seed, ITaskChooser chooser)
        {
            var tasks = new StandardCuriosityTasks().Create(new Random(seed));
            var experiment = new CuriosityExperiment(new Trainer(new MeanSquaredErrorLoss(), new Random(seed)), new MeanSquaredErrorLoss());

            return experiment.Run(tasks, chooser, new LearningProgressTracker(tasks.Count), new CuriosityOptions());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void CuriousLearner_SpendsLittleOfItsTimeOnNoise()
        {
            // -------
            // Arrange

            var noiseShares = new List<double>();

            // ---
            // Act

            for(var seed = 1; seed <= Seeds; seed++)
            {
                noiseShares.Add(Run(seed, new CuriosityChooser(new Random(seed), 0.1)).Share(3));
            }

            // ------
            // Assert

            // A learner that is not curious gives noise a quarter of its time.

            Assert.IsTrue(noiseShares.Average() < 0.15, $"Noise share was {noiseShares.Average():P0}.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void RoundRobinLearner_GivesNoiseItsFullShare()
        {
            // ---
            // Act

            var result = Run(1, new RoundRobinChooser());

            // ------
            // Assert

            Assert.AreEqual(0.25, result.Share(3), 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void CuriousLearner_StillLearnsTheTasksThatCanBeLearned()
        {
            // -------
            // Arrange

            var learned = new List<int>();

            // ---
            // Act

            for(var seed = 1; seed <= Seeds; seed++)
            {
                var result = Run(seed, new CuriosityChooser(new Random(seed), 0.1));

                learned.Add(result.FinalLosses.Take(3).Count(loss => loss < 0.1));
            }

            // ------
            // Assert

            Assert.IsTrue(learned.Average() >= 2.0, $"On average {learned.Average():0.0} of the 3 learnable tasks were learned.");
        }

        // ----------------------------------------------------

        [TestMethod]
        public void CuriousLearner_NeverLearnsNoise()
        {
            // ---
            // Act

            var result = Run(1, new CuriosityChooser(new Random(1), 0.1));

            // ------
            // Assert

            // Guessing 0.5 for every random 0 or 1 gives an error of 0.25, and no network can do better.

            Assert.IsTrue(result.FinalLosses[3] > 0.2);
        }
    }
}
