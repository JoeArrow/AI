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
    ///     Tests the ForecastSplit class.
    /// </summary>

    [TestClass]
    public class ForecastSplitTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresBothSets()
        {
            // -------
            // Arrange

            IReadOnlyList<ForecastExample> train = [Example(0)];
            IReadOnlyList<ForecastExample> test = [Example(5)];

            // ---
            // Act

            var split = new ForecastSplit(train, test);

            // ------
            // Assert

            Assert.AreSame(train, split.Train);
            Assert.AreSame(test, split.Test);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrain_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastSplit(null!, []));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTest_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastSplit([], null!));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
