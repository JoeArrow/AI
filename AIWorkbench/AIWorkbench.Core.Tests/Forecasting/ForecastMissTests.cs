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
    ///     Tests the ForecastMiss class.
    /// </summary>

    [TestClass]
    public class ForecastMissTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresTheExampleAndPrediction()
        {
            // -------
            // Arrange

            var example = Example(1, 0.05);

            // ---
            // Act

            var miss = new ForecastMiss(example, 0.02);

            // ------
            // Assert

            Assert.AreSame(example, miss.Example);
            Assert.AreEqual(0.02, miss.Predicted);
            Assert.AreEqual(0.05, miss.Actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Error_TooGloomy_IsNegative()
        {
            // -------
            // Arrange

            var miss = new ForecastMiss(Example(1, 0.05), 0.02);

            // ------
            // Assert

            Assert.AreEqual(-0.03, miss.Error, 1e-12);
            Assert.AreEqual(0.03, miss.AbsoluteError, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Error_TooHopeful_IsPositive()
        {
            // -------
            // Arrange

            var miss = new ForecastMiss(Example(1, -0.01), 0.02);

            // ------
            // Assert

            Assert.AreEqual(0.03, miss.Error, 1e-12);
            Assert.AreEqual(0.03, miss.AbsoluteError, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullExample_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastMiss(null!, 0.0));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
