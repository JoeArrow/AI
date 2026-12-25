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
    ///     Tests the LearningProgressTracker class.
    /// </summary>

    [TestClass]
    public class LearningProgressTrackerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Scores_BeforeAnyMeasurement_AreOptimistic()
        {
            // ---
            // Act

            ILearningProgressTracker tracker = new LearningProgressTracker(3, 0.3, 2.0);

            // ------
            // Assert

            Assert.AreEqual(3, tracker.Scores.Count);
            Assert.IsTrue(tracker.Scores.All(score => score == 2.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_Defaults_StartAtOne()
        {
            // ---
            // Act

            ILearningProgressTracker tracker = new LearningProgressTracker(2);

            // ------
            // Assert

            Assert.IsTrue(tracker.Scores.All(score => score == 1.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Record_FirstMeasurement_ReplacesTheOptimisticScore()
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(2, 0.3, 1.0);

            // ---
            // Act

            tracker.Record(1, 0.2);

            // ------
            // Assert

            Assert.AreEqual(1.0, tracker.Scores[0], 0.0000001);
            Assert.AreEqual(0.2, tracker.Scores[1], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Record_LaterMeasurement_IsBlendedIn()
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(1, 0.25, 1.0);

            tracker.Record(0, 0.8);

            // ---
            // Act

            tracker.Record(0, 0.0);

            // ------
            // Assert

            Assert.AreEqual(0.6, tracker.Scores[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Record_NegativeGain_LowersTheScore()
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(1, 0.5, 1.0);

            tracker.Record(0, 0.1);

            // ---
            // Act

            tracker.Record(0, -0.3);

            // ------
            // Assert

            Assert.AreEqual(-0.1, tracker.Scores[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Record_SmoothingOfOne_KeepsOnlyTheLatest()
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(1, 1.0, 1.0);

            tracker.Record(0, 0.9);

            // ---
            // Act

            tracker.Record(0, 0.4);

            // ------
            // Assert

            Assert.AreEqual(0.4, tracker.Scores[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(-1)]
        [DataRow(2)]
        public void Record_InvalidIndex_Throws(int index)
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => tracker.Record(index, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Scores_ChangingTheReturnedList_DoesNotChangeTheTracker()
        {
            // -------
            // Arrange

            ILearningProgressTracker tracker = new LearningProgressTracker(1, 0.3, 1.0);

            // ---
            // Act

            var scores = (double[])tracker.Scores;

            scores[0] = 99.0;

            // ------
            // Assert

            Assert.AreEqual(1.0, tracker.Scores[0], 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoTasks_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LearningProgressTracker(0));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-0.1)]
        [DataRow(1.1)]
        public void Constructor_InvalidSmoothing_Throws(double smoothing)
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new LearningProgressTracker(2, smoothing));
        }
    }
}
