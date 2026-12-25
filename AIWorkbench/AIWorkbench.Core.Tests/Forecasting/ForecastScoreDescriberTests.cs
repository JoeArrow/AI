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
    ///     Tests the ForecastScoreDescriber class.
    /// </summary>

    [TestClass]
    public class ForecastScoreDescriberTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ModelBeatsBaseline_SaysSo()
        {
            // -------
            // Arrange

            var describer = new ForecastScoreDescriber();

            // ---
            // Act

            var text = describer.Describe(new ForecastScore(250, 0.01, 0.02, 0.012, 0.025, 0.58, 0.52));

            // ------
            // Assert

            Assert.Contains("Tested on 250 days", text);
            Assert.Contains("1.00% for the model, 2.00% for guessing", text);
            Assert.Contains("beats \"no change\" by 50%", text);
            Assert.Contains("Right direction on 58% of days", text);
            Assert.Contains("right 52% of the time", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ModelWorseThanBaseline_SaysSo()
        {
            // -------
            // Arrange

            var describer = new ForecastScoreDescriber();

            // ---
            // Act

            var text = describer.Describe(new ForecastScore(100, 0.03, 0.02, 0.03, 0.02, 0.5, 0.5));

            // ------
            // Assert

            Assert.Contains("worse than guessing \"no change\" by 50%", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ModelTiesBaseline_SaysNoBetter()
        {
            // -------
            // Arrange

            var describer = new ForecastScoreDescriber();

            // ---
            // Act

            var text = describer.Describe(new ForecastScore(100, 0.02, 0.02, 0.02, 0.02, 0.5, 0.5));

            // ------
            // Assert

            Assert.Contains("no better than guessing \"no change\"", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_TinyDifference_CountsAsATie()
        {
            // -------
            // Arrange

            var describer = new ForecastScoreDescriber();

            // ---
            // Act

            var text = describer.Describe(new ForecastScore(100, 0.01999, 0.02, 0.02, 0.02, 0.5, 0.5));

            // ------
            // Assert

            Assert.Contains("no better than", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_NullScore_Throws()
        {
            // -------
            // Arrange

            var describer = new ForecastScoreDescriber();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => describer.Describe(null!));
        }
    }
}
