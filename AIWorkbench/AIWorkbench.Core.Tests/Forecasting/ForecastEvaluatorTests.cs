#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastEvaluator class.
    /// </summary>

    [TestClass]
    public class ForecastEvaluatorTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Evaluate_ComparesModelAndBaseline()
        {
            // -------
            // Arrange

            var evaluator = new ForecastEvaluator();
            var model = new Mock<IForecastModel>();
            var examples = new List<ForecastExample> { Example(1, 0.02), Example(2, -0.01), Example(3, 0.03), Example(4, -0.02) };

            // ----------
            // Mock Setup

            model.Setup(m => m.PredictReturn(It.Is<double[]>(a => a[0] == 1))).Returns(0.01);
            model.Setup(m => m.PredictReturn(It.Is<double[]>(a => a[0] == 2))).Returns(0.01);
            model.Setup(m => m.PredictReturn(It.Is<double[]>(a => a[0] == 3))).Returns(0.03);
            model.Setup(m => m.PredictReturn(It.Is<double[]>(a => a[0] == 4))).Returns(-0.02);

            // ---
            // Act

            var score = evaluator.Evaluate(model.Object, examples);

            // ------
            // Assert

            Assert.AreEqual(4, score.Count);
            Assert.AreEqual(0.0075, score.ModelMae, 1e-12);
            Assert.AreEqual(0.02, score.BaselineMae, 1e-12);
            Assert.AreEqual(Math.Sqrt(1.25e-4), score.ModelRmse, 1e-12);
            Assert.AreEqual(Math.Sqrt(4.5e-4), score.BaselineRmse, 1e-12);
            Assert.AreEqual(0.75, score.DirectionHitRate, 1e-12);
            Assert.AreEqual(0.5, score.AlwaysUpHitRate, 1e-12);
            Assert.AreEqual(0.625, score.Skill, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Evaluate_ModelThatAlwaysPredictsNoChange_HasZeroSkill()
        {
            // -------
            // Arrange

            var evaluator = new ForecastEvaluator();
            var model = new Mock<IForecastModel>();
            var examples = new List<ForecastExample> { Example(1, 0.02), Example(2, -0.03) };

            // ----------
            // Mock Setup

            model.Setup(m => m.PredictReturn(It.IsAny<double[]>())).Returns(0.0);

            // ---
            // Act

            var score = evaluator.Evaluate(model.Object, examples);

            // ------
            // Assert

            Assert.AreEqual(0.0, score.Skill, 1e-12);
            Assert.AreEqual(score.BaselineMae, score.ModelMae, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Evaluate_NoLessons_Throws()
        {
            // -------
            // Arrange

            var evaluator = new ForecastEvaluator();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => evaluator.Evaluate(new Mock<IForecastModel>().Object, []));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Evaluate_NullModel_Throws()
        {
            // -------
            // Arrange

            var evaluator = new ForecastEvaluator();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => evaluator.Evaluate(null!, [Example(1)]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Evaluate_NullLessons_Throws()
        {
            // -------
            // Arrange

            var evaluator = new ForecastEvaluator();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => evaluator.Evaluate(new Mock<IForecastModel>().Object, null!));
        }

        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
