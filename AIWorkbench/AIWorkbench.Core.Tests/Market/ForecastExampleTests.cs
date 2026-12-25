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
    ///     Tests the ForecastExample class.
    /// </summary>

    [TestClass]
    public class ForecastExampleTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresEverything()
        {
            // ---
            // Act

            double[] inputs = [1, 2];
            var example = new ForecastExample(new DateOnly(2024, 3, 5), new DateOnly(2024, 3, 6), inputs, 0.05, 123.4);

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 3, 5), example.Date);
            Assert.AreEqual(new DateOnly(2024, 3, 6), example.TargetDate);
            Assert.AreSame(inputs, example.Inputs);
            Assert.AreEqual(0.05, example.Target);
            Assert.AreEqual(123.4, example.BaseClose);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullInputs_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastExample(new DateOnly(2024, 3, 5), new DateOnly(2024, 3, 6), null!, 0, 1));
        }
    }
}
