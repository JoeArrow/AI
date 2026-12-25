#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastSplitter class.
    /// </summary>

    [TestClass]
    public class ForecastSplitterTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Split_TrainsOnTheOlderLessons_TestsOnTheNewer()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 100).Select(i => Example(i)).ToList();

            // ---
            // Act

            var split = splitter.Split(examples, 0.7, 5);

            // ------
            // Assert

            Assert.HasCount(70, split.Train);
            Assert.HasCount(25, split.Test);
            Assert.AreEqual(examples[0].Date, split.Train[0].Date);
            Assert.AreEqual(examples[69].Date, split.Train[^1].Date);
            Assert.AreEqual(examples[75].Date, split.Test[0].Date);
            Assert.AreEqual(examples[99].Date, split.Test[^1].Date);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_LeavesAGapOfOneHorizon_SoTargetsDoNotOverlap()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 100).Select(i => Example(i)).ToList();

            // ---
            // Act

            var split = splitter.Split(examples, 0.5, 10);

            // ------
            // Assert

            var lastTrain = examples.IndexOf(split.Train[^1]);
            var firstTest = examples.IndexOf(split.Test[0]);

            // The last training lesson looks 10 days ahead, so the first test lesson
            // must start after that day: 10 skipped lessons, so 11 positions apart.

            Assert.AreEqual(11, firstTest - lastTrain);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_SmallestPossibleSplit_GivesOneTestLesson()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 11).Select(i => Example(i)).ToList();

            // ---
            // Act

            var split = splitter.Split(examples, 0.5, 5);

            // ------
            // Assert

            Assert.HasCount(5, split.Train);
            Assert.HasCount(1, split.Test);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_TooFewLessonsForBothSets_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 10).Select(i => Example(i)).ToList();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => splitter.Split(examples, 0.5, 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_FractionRoundsToNoTrainingLessons_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 3).Select(i => Example(i)).ToList();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => splitter.Split(examples, 0.2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(1.0)]
        [DataRow(-0.1)]
        [DataRow(1.5)]
        public void Split_FractionOutsideZeroToOne_Throws(double fraction)
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 100).Select(i => Example(i)).ToList();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => splitter.Split(examples, fraction, 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_HorizonBelowOne_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = Enumerable.Range(0, 100).Select(i => Example(i)).ToList();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => splitter.Split(examples, 0.7, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_NullLessons_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => splitter.Split(null!, 0.7, 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_LessonsOutOfOrder_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = new List<ForecastExample> { Example(0), Example(2), Example(1), Example(3) };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => splitter.Split(examples, 0.5, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Split_RepeatedDate_Throws()
        {
            // -------
            // Arrange

            var splitter = new ForecastSplitter();
            var examples = new List<ForecastExample> { Example(0), Example(1), Example(1), Example(3) };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => splitter.Split(examples, 0.5, 1));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
