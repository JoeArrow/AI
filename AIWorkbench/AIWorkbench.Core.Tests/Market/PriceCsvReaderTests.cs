#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text;

using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Tests.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PriceCsvReader class.
    /// </summary>

    [TestClass]
    public class PriceCsvReaderTests
    {
        // ----------------------------------------------------

        private static IReadOnlyList<PriceBar> ReadText(string text)
        {
            IPriceCsvReader reader = new PriceCsvReader();

            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));

            return reader.Read(stream);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_NullStream_Throws()
        {
            // -------
            // Arrange

            IPriceCsvReader reader = new PriceCsvReader();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => reader.Read(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_TheLayoutOfTheTeslaFile_ReadsEveryColumn()
        {
            // ---
            // Act

            var bars = ReadText("Date,Open,High,Low,Close,Volume\n2010-06-29,1.266667008,1.666666985,1.169332981,1.592666984,281494500\n2010-06-30,1.719333053,2.028000116,1.553333044,1.588667035,257806500\n");

            // ------
            // Assert

            Assert.HasCount(2, bars);
            Assert.AreEqual(new DateOnly(2010, 6, 29), bars[0].Date);
            Assert.AreEqual(1.266667008, bars[0].Open, 1e-12);
            Assert.AreEqual(1.666666985, bars[0].High, 1e-12);
            Assert.AreEqual(1.169332981, bars[0].Low, 1e-12);
            Assert.AreEqual(1.592666984, bars[0].Close, 1e-12);
            Assert.AreEqual(281494500.0, bars[0].Volume);
            Assert.AreEqual(new DateOnly(2010, 6, 30), bars[1].Date);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_WindowsLineEndingsAndBlankLines_AreFine()
        {
            // ---
            // Act

            var bars = ReadText("Date,Open,High,Low,Close,Volume\r\n\r\n2024-01-02,1,2,1,2,10\r\n\r\n2024-01-03,2,3,2,3,20\r\n");

            // ------
            // Assert

            Assert.HasCount(2, bars);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_ColumnsInAnyOrder_AndExtraColumns_AreHandled()
        {
            // ---
            // Act

            var bars = ReadText("Volume,Adj Close,Close,Low,High,Open,Date\n10,9,2,1,3,1.5,2024-01-02\n");

            // ------
            // Assert

            Assert.HasCount(1, bars);
            Assert.AreEqual(1.5, bars[0].Open);
            Assert.AreEqual(3.0, bars[0].High);
            Assert.AreEqual(1.0, bars[0].Low);
            Assert.AreEqual(2.0, bars[0].Close);
            Assert.AreEqual(10.0, bars[0].Volume);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_HeaderNamesInAnyCase_AreFine()
        {
            // ---
            // Act

            var bars = ReadText("DATE,open,HIGH,Low,CLOSE,volume\n2024-01-02,1,2,1,2,10\n");

            // ------
            // Assert

            Assert.HasCount(1, bars);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_NasdaqStyle_DollarSignsQuotedCommasAndSlashDates()
        {
            // ---
            // Act

            var bars = ReadText("Date,Close/Last,Volume,Open,High,Low\n03/05/2024,\"$1,234.50\",\"1,000,000\",$1200.00,$1300.00,$1100.00\n");

            // ------
            // Assert

            Assert.HasCount(1, bars);
            Assert.AreEqual(new DateOnly(2024, 3, 5), bars[0].Date);
            Assert.AreEqual(1234.5, bars[0].Close);
            Assert.AreEqual(1000000.0, bars[0].Volume);
            Assert.AreEqual(1200.0, bars[0].Open);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_QuotedFieldWithAnEscapedQuote_DoesNotBreakTheLine()
        {
            // ---
            // Act

            var bars = ReadText("Date,Open,High,Low,Close,Volume,Note\n2024-01-02,1,2,1,2,10,\"say \"\"hi\"\", ok\"\n");

            // ------
            // Assert

            Assert.HasCount(1, bars);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_NewestFirst_IsSortedOldestFirst()
        {
            // ---
            // Act

            var bars = ReadText("Date,Open,High,Low,Close,Volume\n2024-01-03,2,3,2,3,20\n2024-01-02,1,2,1,2,10\n");

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 1, 2), bars[0].Date);
            Assert.AreEqual(new DateOnly(2024, 1, 3), bars[1].Date);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_OnlyAHeader_GivesNoDays()
        {
            // ---
            // Act

            var bars = ReadText("Date,Open,High,Low,Close,Volume\n");

            // ------
            // Assert

            Assert.IsEmpty(bars);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_LeavesTheStreamOpen()
        {
            // -------
            // Arrange

            IPriceCsvReader reader = new PriceCsvReader();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("Date,Open,High,Low,Close,Volume\n2024-01-02,1,2,1,2,10\n"));

            // ---
            // Act

            reader.Read(stream);

            // ------
            // Assert

            Assert.IsTrue(stream.CanRead);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_EmptyFile_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText(""));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_MissingVolumeColumn_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close\n2024-01-02,1,2,1,2\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_RowWithTooFewColumns_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\n2024-01-02,1,2,1,2\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_UnreadableDate_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\nyesterday,1,2,1,2,10\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_UnreadableNumber_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\n2024-01-02,abc,2,1,2,10\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_PriceOfZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\n2024-01-02,0,2,1,2,10\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_RepeatedDate_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\n2024-01-02,1,2,1,2,10\n2024-01-02,1,2,1,2,10\n"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Read_BadValue_MessageNamesTheLine()
        {
            // ---
            // Act

            var ex = Assert.ThrowsExactly<InvalidDataException>(() => ReadText("Date,Open,High,Low,Close,Volume\n2024-01-02,1,2,1,2,10\n2024-01-03,abc,2,1,2,10\n"));

            // ------
            // Assert

            Assert.Contains("Line 3", ex.Message);
        }
    }
}
