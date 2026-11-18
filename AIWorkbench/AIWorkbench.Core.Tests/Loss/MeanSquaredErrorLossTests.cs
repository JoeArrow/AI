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
    ///     Tests the MeanSquaredErrorLoss class.
    /// </summary>

    [TestClass]
    public class MeanSquaredErrorLossTests
    {
        private const double Tolerance = 0.0000001;

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_IdenticalValues_ReturnsZero()
        {
            // -------
            // Arrange

            var values = new[] { 0.3, 0.9 };
            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var actual = loss.Calculate(values, values);

            // ------
            // Assert

            Assert.AreEqual(0.0, actual, Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_KnownValues_ReturnsMeanOfSquares()
        {
            // -------
            // Arrange

            var target = new[] { 0.0, 0.0 };
            var predicted = new[] { 1.0, 0.0 };
            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var actual = loss.Calculate(predicted, target);

            // ------
            // Assert

            Assert.AreEqual(0.5, actual, Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_ErrorInEitherDirection_CountsEqually()
        {
            // -------
            // Arrange

            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var tooHigh = loss.Calculate(new[] { 0.8 }, new[] { 0.2 });
            var tooLow = loss.Calculate(new[] { 0.2 }, new[] { 0.8 });

            // ------
            // Assert

            Assert.AreEqual(0.36, tooHigh, Tolerance);
            Assert.AreEqual(tooHigh, tooLow, Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_KnownValues_ReturnsScaledDifference()
        {
            // -------
            // Arrange

            var target = new[] { 0.0, 0.5 };
            var predicted = new[] { 1.0, 0.0 };
            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var actual = loss.Derivative(predicted, target);

            // ------
            // Assert

            Assert.AreEqual(2, actual.Length);
            Assert.AreEqual(1.0, actual[0], Tolerance);
            Assert.AreEqual(-0.5, actual[1], Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_PredictionMatchesTarget_ReturnsZero()
        {
            // -------
            // Arrange

            var values = new[] { 0.4, 0.6 };
            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var actual = loss.Derivative(values, values);

            // ------
            // Assert

            Assert.AreEqual(0.0, actual[0], Tolerance);
            Assert.AreEqual(0.0, actual[1], Tolerance);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_MatchesNumericalSlope()
        {
            // -------
            // Arrange

            const double step = 0.000001;
            var target = new[] { 0.2, 0.9 };
            ILossFunction loss = new MeanSquaredErrorLoss();

            // ---
            // Act

            var analytic = loss.Derivative(new[] { 0.7, 0.4 }, target);
            var above = loss.Calculate(new[] { 0.7 + step, 0.4 }, target);
            var below = loss.Calculate(new[] { 0.7 - step, 0.4 }, target);
            var numeric = (above - below) / (2.0 * step);

            // ------
            // Assert

            Assert.AreEqual(numeric, analytic[0], 0.000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_NullArguments_Throw()
        {
            // -------
            // Arrange

            ILossFunction loss = new MeanSquaredErrorLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Calculate(null!, new[] { 1.0 }));
            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Calculate(new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Calculate_EmptyOrMismatchedArrays_Throw()
        {
            // -------
            // Arrange

            ILossFunction loss = new MeanSquaredErrorLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => loss.Calculate(new[] { 1.0, 2.0 }, new[] { 1.0 }));
            Assert.ThrowsExactly<ArgumentException>(() => loss.Calculate(Array.Empty<double>(), Array.Empty<double>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_InvalidArguments_Throw()
        {
            // -------
            // Arrange

            ILossFunction loss = new MeanSquaredErrorLoss();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Derivative(null!, new[] { 1.0 }));
            Assert.ThrowsExactly<ArgumentNullException>(() => loss.Derivative(new[] { 1.0 }, null!));
            Assert.ThrowsExactly<ArgumentException>(() => loss.Derivative(new[] { 1.0, 2.0 }, new[] { 1.0 }));
        }
    }
}
