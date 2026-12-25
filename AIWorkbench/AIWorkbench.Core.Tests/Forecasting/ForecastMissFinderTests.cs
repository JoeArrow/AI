#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastMissFinder class.
    /// </summary>

    [TestClass]
    public class ForecastMissFinderTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Largest_ReturnsTheBiggestErrorsFirst()
        {
            // -------
            // Arrange

            var finder = new ForecastMissFinder();
            var model = new Mock<IForecastModel>();
            var examples = new List<ForecastExample> { Example(1, 0.01), Example(2, 0.05), Example(3, -0.04), Example(4, 0.0) };

            // ----------
            // Mock Setup

            model.Setup(m => m.PredictReturn(It.IsAny<double[]>())).Returns(0.0);

            // ---
            // Act

            var misses = finder.Largest(model.Object, examples, 2);

            // ------
            // Assert

            Assert.HasCount(2, misses);
            Assert.AreSame(examples[1], misses[0].Example);
            Assert.AreSame(examples[2], misses[1].Example);
            Assert.AreEqual(0.0, misses[0].Predicted);
            Assert.AreEqual(-0.05, misses[0].Error, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Largest_CountAboveTheLessons_ReturnsThemAll()
        {
            // -------
            // Arrange

            var finder = new ForecastMissFinder();
            var model = new Mock<IForecastModel>();
            var examples = new List<ForecastExample> { Example(1, 0.01), Example(2, 0.05) };

            // ----------
            // Mock Setup

            model.Setup(m => m.PredictReturn(It.IsAny<double[]>())).Returns(0.0);

            // ---
            // Act

            var misses = finder.Largest(model.Object, examples, 10);

            // ------
            // Assert

            Assert.HasCount(2, misses);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Largest_CountBelowOne_Throws()
        {
            // -------
            // Arrange

            var finder = new ForecastMissFinder();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => finder.Largest(new Mock<IForecastModel>().Object, [Example(1)], 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Largest_NullModel_Throws()
        {
            // -------
            // Arrange

            var finder = new ForecastMissFinder();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => finder.Largest(null!, [Example(1)], 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Largest_NullLessons_Throws()
        {
            // -------
            // Arrange

            var finder = new ForecastMissFinder();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => finder.Largest(new Mock<IForecastModel>().Object, null!, 1));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
