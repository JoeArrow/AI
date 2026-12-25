#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastPoint and ForecastLatest records.
    /// </summary>

    [TestClass]
    public class ForecastPointTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void ForecastPoint_StoresItsValues()
        {
            // ---
            // Act

            var point = new ForecastPoint(new DateOnly(2024, 3, 5), 101.5, 100.25);

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 3, 5), point.TargetDate);
            Assert.AreEqual(101.5, point.Predicted);
            Assert.AreEqual(100.25, point.Actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void ForecastLatest_StoresItsValues()
        {
            // ---
            // Act

            var latest = new ForecastLatest(new DateOnly(2024, 3, 5), 200.0, 210.0, 5);

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 3, 5), latest.AsOf);
            Assert.AreEqual(200.0, latest.LastClose);
            Assert.AreEqual(210.0, latest.PredictedClose);
            Assert.AreEqual(5, latest.Horizon);
        }
    }
}
