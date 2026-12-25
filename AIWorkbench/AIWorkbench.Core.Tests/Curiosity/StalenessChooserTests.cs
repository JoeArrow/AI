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
using Moq;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the StalenessChooser class.
    /// </summary>

    [TestClass]
    public class StalenessChooserTests
    {
        public TestContext TestContext { get; set; } = null!;

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_FirstCall_ChoosesWhatTheInnerChooserWould()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.0), 0.1);

            // ---
            // Act

            var index = chooser.Choose(new[] { 0.1, 0.7, 0.3 });

            // ------
            // Assert

            Assert.AreEqual(1, index);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_ZeroBonus_BehavesLikeTheInnerChooser()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.0), 0.0);

            // ---
            // Act

            var picks = Enumerable.Range(0, 50).Select(_ => chooser.Choose(new[] { 0.0, 0.9, 0.0 })).ToList();

            // ------
            // Assert

            Assert.IsTrue(picks.All(pick => pick == 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NeglectedTask_EventuallyWins()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.0), 0.1);
            var scores = new[] { 0.5, 0.0 };

            // ---
            // Act

            var picks = Enumerable.Range(0, 7).Select(_ => chooser.Choose(scores)).ToList();

            // ------
            // Assert

            // Task 1 gains 0.1 for every round it is passed over, so it passes 0.5 on the seventh call.

            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 0, 0, 1 }, picks);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_AfterATaskIsChosen_ItsStalenessStartsOver()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.0), 0.1);
            var scores = new[] { 0.5, 0.0 };

            for(var i = 0; i < 7; i++)
            {
                chooser.Choose(scores);
            }

            // ---
            // Act

            var index = chooser.Choose(scores);

            // ------
            // Assert

            Assert.AreEqual(0, index);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_PassesTheScoresWithBonusesToTheInnerChooser()
        {
            // -------
            // Arrange

            var seen = new List<double[]>();
            var inner = new Mock<ITaskChooser>();

            // ----------
            // Mock Setup

            inner.Setup(c => c.Choose(It.IsAny<IReadOnlyList<double>>()))
                .Callback<IReadOnlyList<double>>(scores => seen.Add(scores.ToArray()))
                .Returns(0);

            ITaskChooser chooser = new StalenessChooser(inner.Object, 0.25);

            // ---
            // Act

            chooser.Choose(new[] { 1.0, 2.0 });
            chooser.Choose(new[] { 1.0, 2.0 });
            chooser.Choose(new[] { 1.0, 2.0 });

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 2.0 }, seen[0]);
            CollectionAssert.AreEqual(new[] { 1.0, 2.25 }, seen[1]);
            CollectionAssert.AreEqual(new[] { 1.0, 2.5 }, seen[2]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullInner_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new StalenessChooser(null!, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NegativeBonus_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new StalenessChooser(new RoundRobinChooser(), -0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NullScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new RoundRobinChooser(), 0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => chooser.Choose(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.1), 0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => chooser.Choose(new List<double>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NumberOfScoresChanges_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new StalenessChooser(new CuriosityChooser(new Random(1), 0.0), 0.1);

            chooser.Choose(new[] { 0.1, 0.2 });

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => chooser.Choose(new[] { 0.1, 0.2, 0.3 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(60, 1)]
        [DataRow(24, 1)]
        [DataRow(60, 2)]
        [DataRow(24, 2)]
        public void Report_RoundRobin(int rounds, int noiseTasks)
        {
            Report(rounds, noiseTasks, "Round robin", _ => new RoundRobinChooser());
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(60, 1, 0.0)]
        [DataRow(24, 1, 0.0)]
        [DataRow(60, 2, 0.0)]
        [DataRow(24, 2, 0.0)]
        [DataRow(60, 1, 0.002)]
        [DataRow(24, 1, 0.002)]
        [DataRow(60, 2, 0.002)]
        [DataRow(24, 2, 0.002)]
        [DataRow(60, 1, 0.01)]
        [DataRow(24, 1, 0.01)]
        [DataRow(60, 2, 0.01)]
        [DataRow(24, 2, 0.01)]
        [DataRow(60, 1, 0.05)]
        [DataRow(24, 1, 0.05)]
        [DataRow(60, 2, 0.05)]
        [DataRow(24, 2, 0.05)]
        public void Report_StalenessBonus(int rounds, int noiseTasks, double bonus)
        {
            Report(rounds, noiseTasks, $"Bonus {bonus}", seed => new StalenessChooser(new CuriosityChooser(new Random(seed), 0.1), bonus));
        }

        // ------------------------------------------------

        // Runs the curiosity experiment for ten seeds with one kind of chooser and writes how it did.

        private void Report(int rounds, int noiseTasks, string name, Func<int, ITaskChooser> create)
        {
            // -------
            // Arrange

            var noiseShares = new List<double>();
            var learned = new List<int>();
            var meanLosses = new List<double>();
            var noiseLosses = new List<double>();
            var noiseIndexes = Enumerable.Range(3, noiseTasks).ToList();

            // ---
            // Act

            for(var seed = 1; seed <= 10; seed++)
            {
                var tasks = CreateTasks(seed, noiseTasks);
                var experiment = new CuriosityExperiment(new Trainer(new MeanSquaredErrorLoss(), new Random(seed)), new MeanSquaredErrorLoss());
                var result = experiment.Run(tasks, create(seed), new LearningProgressTracker(tasks.Count), new CuriosityOptions { Rounds = rounds });

                noiseShares.Add(noiseIndexes.Sum(index => result.Share(index)));
                learned.Add(result.FinalLosses.Take(3).Count(loss => loss < 0.1));
                meanLosses.Add(result.FinalLosses.Take(3).Average());
                noiseLosses.AddRange(noiseIndexes.Select(index => result.FinalLosses[index]));
            }

            TestContext.WriteLine($"{rounds} rounds, {noiseTasks} noise: {name}: noise share {noiseShares.Average():P0}, learnable tasks learned {learned.Average():0.0} of 3, average error on them {meanLosses.Average():0.0000}");

            // ------
            // Assert

            // Pure noise can never be learned, however it is practised.

            Assert.IsTrue(noiseLosses.All(loss => loss > 0.2));
        }

        // ------------------------------------------------

        // Builds the standard four tasks, then adds the noise tasks of further task sets until there are as many as wanted.

        private static List<CuriosityTask> CreateTasks(int seed, int noiseTasks)
        {
            var tasks = new StandardCuriosityTasks().Create(new Random(seed)).ToList();

            for(var extra = 1; extra < noiseTasks; extra++)
            {
                tasks.Add(new StandardCuriosityTasks().Create(new Random(seed * 100 + extra))[3]);
            }

            return tasks;
        }
    }
}
