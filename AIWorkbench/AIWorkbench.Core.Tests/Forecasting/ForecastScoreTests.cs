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
    ///     Tests the ForecastScore class.
    /// </summary>

    [TestClass]
    public class ForecastScoreTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresEverything()
        {
            // ---
            // Act

            var score = new ForecastScore(50, 0.01, 0.02, 0.015, 0.03, 0.55, 0.52);

            // ------
            // Assert

            Assert.AreEqual(50, score.Count);
            Assert.AreEqual(0.01, score.ModelMae);
            Assert.AreEqual(0.02, score.BaselineMae);
            Assert.AreEqual(0.015, score.ModelRmse);
            Assert.AreEqual(0.03, score.BaselineRmse);
            Assert.AreEqual(0.55, score.DirectionHitRate);
            Assert.AreEqual(0.52, score.AlwaysUpHitRate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Skill_HalfTheBaselineError_IsOneHalf()
        {
            // ---
            // Act

            var score = new ForecastScore(10, 0.01, 0.02, 0.01, 0.02, 0.5, 0.5);

            // ------
            // Assert

            Assert.AreEqual(0.5, score.Skill, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Skill_SameAsBaseline_IsZero()
        {
            // ---
            // Act

            var score = new ForecastScore(10, 0.02, 0.02, 0.02, 0.02, 0.5, 0.5);

            // ------
            // Assert

            Assert.AreEqual(0.0, score.Skill, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Skill_WorseThanBaseline_IsNegative()
        {
            // ---
            // Act

            var score = new ForecastScore(10, 0.03, 0.02, 0.03, 0.02, 0.5, 0.5);

            // ------
            // Assert

            Assert.AreEqual(-0.5, score.Skill, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Skill_PerfectBaseline_IsZero()
        {
            // ---
            // Act

            var score = new ForecastScore(10, 0.01, 0.0, 0.01, 0.0, 0.5, 0.5);

            // ------
            // Assert

            Assert.AreEqual(0.0, score.Skill);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CountBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(0, 0.01, 0.02, 0.01, 0.02, 0.5, 0.5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BadError_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, -0.01, 0.02, 0.01, 0.02, 0.5, 0.5));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, double.NaN, 0.01, 0.02, 0.5, 0.5));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, double.PositiveInfinity, 0.02, 0.5, 0.5));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, 0.01, -1, 0.5, 0.5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BadRate_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, 0.01, 0.02, -0.1, 0.5));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, 0.01, 0.02, 1.1, 0.5));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, 0.01, 0.02, 0.5, double.NaN));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastScore(1, 0.01, 0.02, 0.01, 0.02, 0.5, 2.0));
        }
    }
}
