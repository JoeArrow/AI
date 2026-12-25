#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forgetting;

namespace AIWorkbench.Core.Tests.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForgettingOptions class.
    /// </summary>

    [TestClass]
    public class ForgettingOptionsTests
    {
        // ----------------------------------------------------
        [TestMethod]
        public void Defaults_AreTheSettingsTheExperimentWasDesignedAround()
        {
            // ---
            // Act

            var sut = new ForgettingOptions();

            // ------
            // Assert

            CollectionAssert.AreEqual(Enumerable.Range(0, 31).ToArray(), sut.ReplayCounts);
            Assert.AreEqual(10, sut.SeedCount);
            Assert.AreEqual(1, sut.FirstSeed);
            Assert.AreEqual(4, sut.HiddenCount);
            Assert.AreEqual(2000, sut.FirstTask.Epochs);
            Assert.AreEqual(0.02, sut.FirstTask.TargetLoss);
            Assert.AreEqual(1000, sut.NewTask.Epochs);
            Assert.AreEqual(0.02, sut.NewTask.TargetLoss);
        }
    }
}
