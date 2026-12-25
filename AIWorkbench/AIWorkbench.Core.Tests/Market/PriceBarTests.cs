#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Tests.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PriceBar class.
    /// </summary>

    [TestClass]
    public class PriceBarTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresEverything()
        {
            // ---
            // Act

            var bar = new PriceBar(new DateOnly(2024, 3, 5), 1.5, 2.5, 1.0, 2.0, 1000);

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 3, 5), bar.Date);
            Assert.AreEqual(1.5, bar.Open);
            Assert.AreEqual(2.5, bar.High);
            Assert.AreEqual(1.0, bar.Low);
            Assert.AreEqual(2.0, bar.Close);
            Assert.AreEqual(1000.0, bar.Volume);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_OpenNotAboveZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 0, 2, 1, 2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_HighNotAboveZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, 0, 1, 2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_LowNotAboveZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, 2, -1, 2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CloseNotAboveZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, 2, 1, 0, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_PriceNotANumber_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), double.NaN, 2, 1, 2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_PriceInfinite_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, double.PositiveInfinity, 1, 2, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NegativeVolume_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, 2, 1, 2, -1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_VolumeNotANumber_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PriceBar(new DateOnly(2024, 3, 5), 1, 2, 1, 2, double.NaN));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ZeroVolume_IsAllowed()
        {
            // ---
            // Act

            var bar = new PriceBar(new DateOnly(2024, 3, 5), 1, 2, 1, 2, 0);

            // ------
            // Assert

            Assert.AreEqual(0.0, bar.Volume);
        }
    }
}
