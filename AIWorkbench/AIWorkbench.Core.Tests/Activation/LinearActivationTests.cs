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
    ///     Tests the LinearActivation class.
    /// </summary>

    [TestClass]
    public class LinearActivationTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Activate_ReturnsTheValueUnchanged()
        {
            // -------
            // Arrange

            IActivationFunction activation = new LinearActivation();

            // ---
            // Act

            var negative = activation.Activate(-3.5);
            var zero = activation.Activate(0.0);
            var large = activation.Activate(1e6);

            // ------
            // Assert

            Assert.AreEqual(-3.5, negative);
            Assert.AreEqual(0.0, zero);
            Assert.AreEqual(1e6, large);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Derivative_IsAlwaysOne()
        {
            // -------
            // Arrange

            IActivationFunction activation = new LinearActivation();

            // ---
            // Act

            var negative = activation.Derivative(-3.5);
            var zero = activation.Derivative(0.0);
            var large = activation.Derivative(1e6);

            // ------
            // Assert

            Assert.AreEqual(1.0, negative);
            Assert.AreEqual(1.0, zero);
            Assert.AreEqual(1.0, large);
        }
    }
}
