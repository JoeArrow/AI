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
    ///     Tests the ForecastFeatureBuilder class.
    /// </summary>

    [TestClass]
    public class ForecastFeatureBuilderTests
    {
        // ----------------------------------------------------

        private static List<PriceBar> Bars(int count, Func<int, double> close, Func<int, double> volume)
        {
            var retVal = new List<PriceBar>();

            for(var i = 0; i < count; i++)
            {
                var price = close(i);

                retVal.Add(new PriceBar(new DateOnly(2024, 1, 1).AddDays(i), price, price, price, price, volume(i)));
            }

            return retVal;
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FeatureNames_HaveOneNamePerInput()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();

            // ---
            // Act

            var names = builder.FeatureNames;

            // ------
            // Assert

            Assert.HasCount(10, names);
            Assert.AreEqual(20, builder.Lookback);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_NullBars_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => builder.BuildExamples(null!, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_HorizonBelowOne_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => builder.BuildExamples(bars, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_DatesOutOfOrder_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);
            bars.Reverse();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => builder.BuildExamples(bars, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_TooLittleHistory_GivesNothing()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(20, i => 100 + i, i => 1000);

            // ---
            // Act

            var examples = builder.BuildExamples(bars, 1);

            // ------
            // Assert

            Assert.IsEmpty(examples);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_CountsOnlyDaysWithHistoryAndAKnownFuture()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);

            // ---
            // Act

            var oneDay = builder.BuildExamples(bars, 1);
            var fiveDays = builder.BuildExamples(bars, 5);

            // ------
            // Assert

            Assert.HasCount(9, oneDay);
            Assert.HasCount(5, fiveDays);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_SteadyGrowth_GivesTheExpectedNumbers()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);
            var step = Math.Log(1.01);

            // ---
            // Act

            var example = builder.BuildExamples(bars, 1)[0];

            // ------
            // Assert

            Assert.AreEqual(bars[20].Date, example.Date);
            Assert.AreEqual(bars[21].Date, example.TargetDate);
            Assert.AreEqual(bars[20].Close, example.BaseClose, 1e-9);
            Assert.AreEqual(step, example.Target, 1e-12);

            for(var i = 0; i < 5; i++)
            {
                Assert.AreEqual(step, example.Inputs[i], 1e-12);
            }

            Assert.AreEqual(5 * step, example.Inputs[5], 1e-12);
            Assert.AreEqual(20 * step, example.Inputs[6], 1e-12);
            Assert.AreEqual(0.0, example.Inputs[7], 1e-12);
            Assert.AreEqual(0.0, example.Inputs[8], 1e-12);
            Assert.AreEqual(Math.Log(bars[20].Close / bars.Skip(1).Take(20).Average(x => x.Close)), example.Inputs[9], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_TargetLooksTheWholeHorizonAhead()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 + i, i => 1000);

            // ---
            // Act

            var example = builder.BuildExamples(bars, 5)[0];

            // ------
            // Assert

            Assert.AreEqual(bars[25].Date, example.TargetDate);
            Assert.AreEqual(Math.Log(125.0 / 120.0), example.Target, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_AlternatingMoves_GiveTheirSizeAsVolatility()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.02, i % 2 == 0 ? 0 : 1), i => 1000);

            // ---
            // Act

            var example = builder.BuildExamples(bars, 1)[0];

            // ------
            // Assert

            Assert.AreEqual(Math.Log(1.02), example.Inputs[7], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_BusyDay_ShowsInTheVolumeInput()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 + i, i => i == 20 ? 2000 : 1000);

            // ---
            // Act

            var example = builder.BuildExamples(bars, 1)[0];

            // ------
            // Assert

            Assert.AreEqual(Math.Log(2001.0 / 1051.0), example.Inputs[8], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_ZeroVolumeEverywhere_DoesNotBreak()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 + i, i => 0);

            // ---
            // Act

            var example = builder.BuildExamples(bars, 1)[0];

            // ------
            // Assert

            Assert.AreEqual(0.0, example.Inputs[8], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildExamples_NeverUsesTheFuture()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);
            var changed = Bars(30, i => i > 20 ? 5000 : 100 * Math.Pow(1.01, i), i => 1000);

            // ---
            // Act

            var before = builder.BuildExamples(bars, 1)[0].Inputs;
            var after = builder.BuildExamples(changed, 1)[0].Inputs;

            // ------
            // Assert

            CollectionAssert.AreEqual(before, after);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildLatestInputs_NullBars_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => builder.BuildLatestInputs(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildLatestInputs_TooLittleHistory_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(20, i => 100 + i, i => 1000);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => builder.BuildLatestInputs(bars));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildLatestInputs_DatesOutOfOrder_Throws()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);
            bars.Reverse();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => builder.BuildLatestInputs(bars));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildLatestInputs_DescribesTheLastDay()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);
            var step = Math.Log(1.01);

            // ---
            // Act

            var inputs = builder.BuildLatestInputs(bars);

            // ------
            // Assert

            Assert.HasCount(10, inputs);
            Assert.AreEqual(step, inputs[0], 1e-12);
            Assert.AreEqual(20 * step, inputs[6], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildLatestInputs_MatchesTheLastLessonsInputs()
        {
            // -------
            // Arrange

            IForecastFeatureBuilder builder = new ForecastFeatureBuilder();
            var bars = Bars(30, i => 100 * Math.Pow(1.01, i), i => 1000);

            // ---
            // Act

            var latest = builder.BuildLatestInputs(bars);
            var lesson = builder.BuildExamples(bars.Take(29).ToList(), 1).Last();

            // ------
            // Assert

            CollectionAssert.AreEqual(latest, builder.BuildLatestInputs(bars));
            Assert.AreEqual(bars[27].Date, lesson.Date);
            CollectionAssert.AreEqual(builder.BuildLatestInputs(bars.Take(28).ToList()), lesson.Inputs);
        }
    }
}
