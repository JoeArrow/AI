#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the TrainingResult class.
    /// </summary>

    [TestClass]
    public class TrainingResultTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresValues()
        {
            // ---
            // Act

            var result = new TrainingResult(2, 0.25, new[] { 0.5, 0.25 });

            // ------
            // Assert

            Assert.AreEqual(2, result.EpochsRun);
            Assert.AreEqual(0.25, result.FinalLoss, 0.0000001);
            CollectionAssert.AreEqual(new[] { 0.5, 0.25 }, result.LossHistory.ToArray());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullHistory_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new TrainingResult(1, 0.5, null!));
        }
    }
}
