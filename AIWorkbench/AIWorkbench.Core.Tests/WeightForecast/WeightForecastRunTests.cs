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
    ///     Tests the WeightForecastRun class.
    /// </summary>

    [TestClass]
    public class WeightForecastRunTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // ---
            // Act

            var sut = new WeightForecastRun(new[] { 1.0, 2.0 }, new[] { 3.0 }, new[] { 4.0 }, 0.3, 0.2, 0.1);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 2.0 }, sut.EarlyWeights);
            CollectionAssert.AreEqual(new[] { 3.0 }, sut.ForecastWeights);
            CollectionAssert.AreEqual(new[] { 4.0 }, sut.TrainedWeights);
            Assert.AreEqual(0.3, sut.EarlyLoss);
            Assert.AreEqual(0.2, sut.ForecastLoss);
            Assert.AreEqual(0.1, sut.TrainedLoss);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CopiesTheWeights()
        {
            // -------
            // Arrange

            var early = new[] { 1.0 };

            // ---
            // Act

            var sut = new WeightForecastRun(early, new[] { 2.0 }, new[] { 3.0 }, 0.3, 0.2, 0.1);

            early[0] = 99.0;

            // ------
            // Assert

            Assert.AreEqual(1.0, sut.EarlyWeights[0]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullEarlyWeights_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastRun(null!, new[] { 1.0 }, new[] { 1.0 }, 0.3, 0.2, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullForecastWeights_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastRun(new[] { 1.0 }, null!, new[] { 1.0 }, 0.3, 0.2, 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainedWeights_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new WeightForecastRun(new[] { 1.0 }, new[] { 1.0 }, null!, 0.3, 0.2, 0.1));
        }
    }
}
