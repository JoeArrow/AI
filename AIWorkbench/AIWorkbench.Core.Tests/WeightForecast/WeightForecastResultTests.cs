#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WeightForecastResult class.
    /// </summary>

    [TestClass]
    public class WeightForecastResultTests
    {
        // ------------------------------------------------

        private static IReadOnlyList<WeightForecastRun> Runs(params (double Early, double Forecast, double Trained)[] losses)
        {
            return losses.Select(loss => new WeightForecastRun(new[] { 1.0 }, new[] { 2.0 }, new[] { 3.0 }, loss.Early, loss.Forecast, loss.Trained)).ToList();
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastResult(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoRuns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new WeightForecastResult(new List<WeightForecastRun>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Losses_AreAveragedOverTheRuns()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.2, 0.1, 0.0), (0.4, 0.3, 0.2)));

            // ------
            // Assert

            Assert.AreEqual(2, sut.TestRuns);
            Assert.AreEqual(2, sut.Runs.Count);
            Assert.AreEqual(0.3, sut.EarlyLoss, 0.0000001);
            Assert.AreEqual(0.2, sut.ForecastLoss, 0.0000001);
            Assert.AreEqual(0.1, sut.TrainedLoss, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GapClosed_ForecastAsGoodAsTraining_IsOne()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.2, 0.05, 0.05)));

            // ---
            // Act

            var result = sut.GapClosed;

            // ------
            // Assert

            Assert.AreEqual(1.0, result, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GapClosed_ForecastHalfwayThere_IsHalf()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.2, 0.125, 0.05)));

            // ---
            // Act

            var result = sut.GapClosed;

            // ------
            // Assert

            Assert.AreEqual(0.5, result, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GapClosed_ForecastNoBetterThanEarly_IsZero()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.2, 0.2, 0.05)));

            // ---
            // Act

            var result = sut.GapClosed;

            // ------
            // Assert

            Assert.AreEqual(0.0, result, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GapClosed_TrainingMadeNoDifference_IsZero()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.1, 0.05, 0.1)));

            // ---
            // Act

            var result = sut.GapClosed;

            // ------
            // Assert

            Assert.AreEqual(0.0, result, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void GapClosed_TrainingMadeThingsWorse_IsZero()
        {
            // -------
            // Arrange

            var sut = new WeightForecastResult(Runs((0.1, 0.05, 0.2)));

            // ---
            // Act

            var result = sut.GapClosed;

            // ------
            // Assert

            Assert.AreEqual(0.0, result, 0.0000001);
        }
    }
}
