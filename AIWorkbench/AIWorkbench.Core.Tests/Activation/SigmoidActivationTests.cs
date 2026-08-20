#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;

namespace AIWorkbench.Core.Tests.Activation
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the SigmoidActivation class.
    /// </summary>

    [TestClass]
    public class SigmoidActivationTests
    {
        private const double Tolerance = 0.0000001;

        // ------------------------------------------------
        /// <summary>
        ///     Verifies that Activate returns 0.5 when the
        ///     supplied value is zero.
        /// </summary>

        [TestMethod]
        public void Activate_Zero_ReturnsOneHalf()
        {
            // -------
            // Arrange

            IActivationFunction activationFunction = new SigmoidActivation();

            const double value = 0.0;
            const double expected = 0.5;

            // ----------
            // Mock Setup

            // ---
            // Act

            double actual = activationFunction.Activate(value);

            // ------
            // Assert

            Assert.AreEqual(expected, actual, Tolerance);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Verifies known sigmoid activation values.
        /// </summary>

        [TestMethod]
        [DataRow(1.0, 0.7310585786300049)]
        [DataRow(2.0, 0.8807970779778823)]
        [DataRow(-1.0, 0.2689414213699951)]
        [DataRow(-2.0, 0.11920292202211755)]
        public void Activate_KnownValue_ReturnsExpectedValue(
            double value,
            double expected)
        {
            // -------
            // Arrange

            IActivationFunction activationFunction = new SigmoidActivation();

            // ----------
            // Mock Setup

            // ---
            // Act

            double actual = activationFunction.Activate(value);

            // ------
            // Assert

            Assert.AreEqual(expected, actual, Tolerance);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Verifies that the derivative at zero is 0.25.
        /// </summary>

        [TestMethod]
        public void Derivative_Zero_ReturnsOneQuarter()
        {
            // -------
            // Arrange

            IActivationFunction activationFunction = new SigmoidActivation();

            const double value = 0.0;
            const double expected = 0.25;

            // ----------
            // Mock Setup

            // ---
            // Act

            double actual = activationFunction.Derivative(value);

            // ------
            // Assert

            Assert.AreEqual(expected, actual, Tolerance);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Verifies known sigmoid derivative values.
        /// </summary>

        [TestMethod]
        [DataRow(1.0, 0.19661193324148185)]
        [DataRow(2.0, 0.10499358540350662)]
        [DataRow(-1.0, 0.19661193324148185)]
        [DataRow(-2.0, 0.10499358540350662)]
        public void Derivative_KnownValue_ReturnsExpectedValue(
            double value,
            double expected)
        {
            // -------
            // Arrange

            IActivationFunction activationFunction = new SigmoidActivation();

            // ----------
            // Mock Setup

            // ---
            // Act

            double actual = activationFunction.Derivative(value);

            // ------
            // Assert

            Assert.AreEqual(expected, actual, Tolerance);
        }
    }
}