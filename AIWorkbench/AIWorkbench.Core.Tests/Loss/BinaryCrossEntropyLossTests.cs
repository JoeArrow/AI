#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Loss;

namespace AIWorkbench.Core.Tests.Loss
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the BinaryCrossEntropyLoss class.
    /// </summary>

    [TestClass]
    public class BinaryCrossEntropyLossTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_PerfectPrediction_ReturnsAlmostZero()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var actual = loss.Calculate(new[] { 1.0, 0.0 }, new[] { 1.0, 0.0 });

            // ------
            // Assert

            Assert.AreEqual(0.0, actual, 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_HalfConfidence_ReturnsNaturalLogOfTwo()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var actual = loss.Calculate(new[] { 0.5, 0.5 }, new[] { 1.0, 0.0 });

            // ------
            // Assert

            Assert.AreEqual(Math.Log(2.0), actual, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_ConfidentlyWrong_IsPunishedMoreThanMeanSquaredError()
        {
            // -------
            // Arrange

            var target = new[] { 1.0 };
            var predicted = new[] { 0.0001 };
            ILossFunction squared = new MeanSquaredErrorLoss();
            ILossFunction crossEntropy = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var squaredError = squared.Calculate(predicted, target);
            var crossEntropyError = crossEntropy.Calculate(predicted, target);

            // ------
            // Assert

            Assert.IsLessThan(1.0, squaredError);
            Assert.IsGreaterThan(9.0, crossEntropyError);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.0, 1.0)]
        [DataRow(1.0, 0.0)]
        public void Calculate_PredictionAtTheEdge_StaysFinite(double predicted, double target)
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var actual = loss.Calculate(new[] { predicted }, new[] { target });

            // ------
            // Assert

            Assert.IsTrue(double.IsFinite(actual));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_KnownValues_ReturnsSlopes()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var actual = loss.Derivative(new[] { 0.9, 0.2 }, new[] { 0.0, 1.0 });

            // ------
            // Assert

            Assert.AreEqual(5.0, actual[0], 0.000001);
            Assert.AreEqual(-2.5, actual[1], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_TimesSigmoidSlope_IsSimplyPredictedMinusTargetOverCount()
        {
            // -------
            // Arrange

            var target = new[] { 1.0, 0.0 };
            var predicted = new[] { 0.0001, 0.3 };
            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var slopes = loss.Derivative(predicted, target);

            // ------
            // Assert

            Assert.AreEqual((predicted[0] - target[0]) / 2.0, slopes[0] * predicted[0] * (1.0 - predicted[0]), 0.000001);
            Assert.AreEqual((predicted[1] - target[1]) / 2.0, slopes[1] * predicted[1] * (1.0 - predicted[1]), 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_PredictionAtTheEdge_StaysFinite()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ---
            // Act

            var actual = loss.Derivative(new[] { 0.0, 1.0 }, new[] { 1.0, 0.0 });

            // ------
            // Assert

            Assert.IsTrue(actual.All(double.IsFinite));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullPredicted_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Calculate(null!, new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullTarget_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Calculate(new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_EmptyArrays_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => loss.Calculate([], []));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_MismatchedLengths_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => loss.Calculate(new[] { 0.5 }, new[] { 1.0, 0.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_NullPredicted_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Derivative(null!, new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_NullTarget_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Derivative(new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_MismatchedLengths_Throws()
        {
            // -------
            // Arrange

            ILossFunction loss = new BinaryCrossEntropyLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => loss.Derivative(new[] { 0.5 }, new[] { 1.0, 0.0 }));
        }
    }
}
