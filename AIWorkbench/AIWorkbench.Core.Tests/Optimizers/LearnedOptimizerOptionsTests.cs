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
    ///     Tests the LearnedOptimizerOptions class.
    /// </summary>

    [TestClass]
    public class LearnedOptimizerOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreTheSettingsTheExperimentWasDesignedAround()
        {
            // ---
            // Act

            var sut = new LearnedOptimizerOptions();

            // ------
            // Assert

            Assert.AreEqual(8, sut.Population);
            Assert.AreEqual(150, sut.Generations);
            Assert.AreEqual(0.2, sut.Sigma);
            Assert.AreEqual(0.3, sut.LearningRate);
            Assert.AreEqual(Environment.ProcessorCount, sut.MaxParallelism);
        }
    }
}
