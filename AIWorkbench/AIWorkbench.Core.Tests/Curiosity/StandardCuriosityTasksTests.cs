#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the StandardCuriosityTasks class.
    /// </summary>

    [TestClass]
    public class StandardCuriosityTasksTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Create_MakesThreeLearnableTasksAndOneNoiseTask()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var tasks = source.Create(new Random(1));

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "Both inputs high", "First is larger", "Close together", "Pure noise" }, tasks.Select(task => task.Name).ToArray());
            Assert.IsTrue(tasks.All(task => task.Network.InputCount == 2 && task.Network.OutputCount == 1));
            Assert.IsTrue(tasks.All(task => task.EvaluationSamples.Count == 100));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_LearnableTasks_LabelPointsByTheirRule()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var tasks = source.Create(new Random(1));

            // ------
            // Assert

            Assert.IsTrue(tasks[0].EvaluationSamples.All(s => s.Targets[0] == (s.Inputs[0] > 0.5 && s.Inputs[1] > 0.5 ? 1.0 : 0.0)));
            Assert.IsTrue(tasks[1].EvaluationSamples.All(s => s.Targets[0] == (s.Inputs[0] > s.Inputs[1] ? 1.0 : 0.0)));
            Assert.IsTrue(tasks[2].EvaluationSamples.All(s => s.Targets[0] == (Math.Abs(s.Inputs[0] - s.Inputs[1]) < 0.25 ? 1.0 : 0.0)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_LearnableTasks_OfferTheSameTrainingSamplesEveryTime()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var tasks = source.Create(new Random(1));
            var first = tasks[0].TrainingSamples();
            var second = tasks[0].TrainingSamples();

            // ------
            // Assert

            Assert.AreEqual(40, first.Count);
            Assert.AreSame(first, second);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_NoiseTask_OffersFreshSamplesEveryTime()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var noise = source.Create(new Random(1))[3];
            var first = noise.TrainingSamples();
            var second = noise.TrainingSamples();

            // ------
            // Assert

            Assert.AreEqual(40, first.Count);
            Assert.AreEqual(40, second.Count);
            Assert.IsFalse(first.Zip(second).All(pair => pair.First.Inputs[0] == pair.Second.Inputs[0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_NoiseTask_HasBothAnswersAndBothAreCommon()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var noise = source.Create(new Random(1))[3];
            var ones = noise.EvaluationSamples.Count(s => s.Targets[0] == 1.0);

            // ------
            // Assert

            Assert.IsTrue(ones > 25 && ones < 75);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_SameSeed_GivesTheSameNetworks()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ---
            // Act

            var one = source.Create(new Random(5));
            var two = source.Create(new Random(5));
            var probe = new[] { 0.3, 0.7 };

            // ------
            // Assert

            Assert.AreEqual(one[0].Network.Predict(probe)[0], two[0].Network.Predict(probe)[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_NullRandom_Throws()
        {
            // -------
            // Arrange

            ICuriosityTaskSource source = new StandardCuriosityTasks();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => source.Create(null!));
        }
    }
}
