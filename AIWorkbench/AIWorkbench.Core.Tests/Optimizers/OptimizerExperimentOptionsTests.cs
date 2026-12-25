#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerExperimentOptions class.
    /// </summary>

    [TestClass]
    public class OptimizerExperimentOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreTheSettingsTheExperimentWasDesignedAround()
        {
            // ---
            // Act

            var sut = new OptimizerExperimentOptions();

            // ------
            // Assert

            Assert.AreEqual(8, sut.TrainingTasks);
            Assert.AreEqual(30, sut.TestTasks);
            Assert.AreEqual(30, sut.Steps);
            CollectionAssert.AreEqual(new[] { 0.1, 0.3, 0.5, 1.0, 2.0, 4.0, 8.0, 16.0, 32.0 }, sut.SgdRates);
            CollectionAssert.AreEqual(new[] { 0.01, 0.03, 0.1, 0.3, 0.5, 1.0, 2.0 }, sut.AdamRates);
            Assert.IsNotNull(sut.Learned);
        }
    }
}
