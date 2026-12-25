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
    ///     Tests the ForecastOptions class.
    /// </summary>

    [TestClass]
    public class ForecastOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreSensible()
        {
            // ---
            // Act

            var options = new ForecastOptions();

            // ------
            // Assert

            Assert.AreEqual(8, options.HiddenCount);
            Assert.AreEqual(30, options.Epochs);
            Assert.AreEqual(0.01, options.LearningRate);
            Assert.IsNull(options.EpochCompleted);
        }
    }
}
