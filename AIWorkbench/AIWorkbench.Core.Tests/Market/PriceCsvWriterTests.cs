#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;
using System.Text;

using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Tests.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PriceCsvWriter class.
    /// </summary>

    [TestClass]
    public class PriceCsvWriterTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Write_WritesAHeaderAndOneLinePerDay()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();
            using var stream = new MemoryStream();
            IReadOnlyList<PriceBar> bars = [Bar(2, 10.5), Bar(3, 11.25)];

            // ---
            // Act

            writer.Write(bars, stream);

            // ------
            // Assert

            var text = Encoding.UTF8.GetString(stream.ToArray());
            var expected = string.Join(Environment.NewLine, "Date,Open,High,Low,Close,Volume", "2024-01-02,10,12,9,10.5,1000", "2024-01-03,10,12,9,11.25,1000") + Environment.NewLine;

            Assert.AreEqual(expected, text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Write_ThenRead_GivesTheSameDays()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();
            using var stream = new MemoryStream();
            IReadOnlyList<PriceBar> bars = [Bar(2, 10.123456789), Bar(3, 11.25)];

            // ---
            // Act

            writer.Write(bars, stream);
            stream.Position = 0;

            var read = new PriceCsvReader().Read(stream);

            // ------
            // Assert

            Assert.HasCount(2, read);
            Assert.AreEqual(bars[0].Date, read[0].Date);
            Assert.AreEqual(bars[0].Close, read[0].Close);
            Assert.AreEqual(bars[1].Close, read[1].Close);
            Assert.AreEqual(bars[1].Volume, read[1].Volume);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Write_UsesADecimalPointWhateverTheLanguage()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();
            using var stream = new MemoryStream();
            var original = CultureInfo.CurrentCulture;

            // ---
            // Act

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");

                writer.Write([Bar(2, 10.5)], stream);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }

            // ------
            // Assert

            Assert.Contains("10.5", Encoding.UTF8.GetString(stream.ToArray()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Write_LeavesTheStreamOpen()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();
            using var stream = new MemoryStream();

            // ---
            // Act

            writer.Write([Bar(2, 10.5)], stream);

            // ------
            // Assert

            Assert.IsTrue(stream.CanWrite);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Write_NoDays_WritesOnlyTheHeader()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();
            using var stream = new MemoryStream();

            // ---
            // Act

            writer.Write([], stream);

            // ------
            // Assert

            Assert.AreEqual("Date,Open,High,Low,Close,Volume" + Environment.NewLine, Encoding.UTF8.GetString(stream.ToArray()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Write_NullArguments_Throw()
        {
            // -------
            // Arrange

            var writer = new PriceCsvWriter();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => writer.Write(null!, new MemoryStream()));
            Assert.ThrowsExactly<ArgumentNullException>(() => writer.Write([], null!));
        }

        // ----------------------------------------------------

        private static PriceBar Bar(int day, double close)
        {
            return new PriceBar(new DateOnly(2024, 1, day), 10, 12, 9, close, 1000);
        }
    }
}
