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
    ///     Tests the CuriosityChooser class.
    /// </summary>

    [TestClass]
    public class CuriosityChooserTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoExploration_PicksTheHighestScore()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.0);

            // ---
            // Act

            var index = chooser.Choose(new[] { 0.1, 0.7, 0.3 });

            // ------
            // Assert

            Assert.AreEqual(1, index);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoExploration_TiesGoToTheFirst()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.0);

            // ---
            // Act

            var index = chooser.Choose(new[] { 0.5, 0.5, 0.1 });

            // ------
            // Assert

            Assert.AreEqual(0, index);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NegativeScores_PicksTheLeastNegative()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.0);

            // ---
            // Act

            var index = chooser.Choose(new[] { -0.4, -0.1, -0.2 });

            // ------
            // Assert

            Assert.AreEqual(1, index);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_AlwaysExploring_VisitsEveryTask()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 1.0);
            var seen = new HashSet<int>();

            // ---
            // Act

            for(var i = 0; i < 200; i++)
            {
                seen.Add(chooser.Choose(new[] { 0.9, 0.0, 0.0, 0.0 }));
            }

            // ------
            // Assert

            CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }, seen.ToArray());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoExploration_NeverLeavesTheBest()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.0);

            // ---
            // Act

            var picks = Enumerable.Range(0, 100).Select(_ => chooser.Choose(new[] { 0.0, 0.9, 0.0 })).ToList();

            // ------
            // Assert

            Assert.IsTrue(picks.All(pick => pick == 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => chooser.Choose(new List<double>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NullScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new CuriosityChooser(new Random(1), 0.1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => chooser.Choose(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullRandom_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityChooser(null!, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(-0.1)]
        [DataRow(1.1)]
        public void Constructor_ExplorationRateOutsideZeroToOne_Throws(double rate)
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CuriosityChooser(new Random(1), rate));
        }
    }
}
