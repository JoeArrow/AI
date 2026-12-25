#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WeightForecastOptions class.
    /// </summary>

    [TestClass]
    public class WeightForecastOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreTheSettingsTheExperimentWasDesignedAround()
        {
            // ---
            // Act

            var sut = new WeightForecastOptions();

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 2, 3, 1 }, sut.LayerSizes);
            Assert.AreEqual(10, sut.EarlyEpochs);
            Assert.AreEqual(150, sut.LateEpochs);
            Assert.AreEqual(0.5, sut.LearningRate);
            Assert.AreEqual(100, sut.TrainingRuns);
            Assert.AreEqual(30, sut.TestRuns);
            Assert.AreEqual(16, sut.ForecasterHiddenSize);
            Assert.AreEqual(200, sut.ForecasterEpochs);
            Assert.AreEqual(0.5, sut.ForecasterLearningRate);
        }
    }
}
