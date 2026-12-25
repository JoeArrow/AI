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
    ///     Tests the ForgettingRun class.
    /// </summary>

    [TestClass]
    public class ForgettingRunTests
    {
        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NegativeReplayCount_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(-1, 1, 1.0, 0.5, 1.0, 10));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_BeforeOutsideZeroToOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, -0.1, 0.5, 1.0, 10));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.1, 0.5, 1.0, 10));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_AfterOutsideZeroToOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.0, -0.1, 1.0, 10));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.0, 1.1, 1.0, 10));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NewTaskAccuracyOutsideZeroToOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.0, 0.5, -0.1, 10));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.0, 0.5, 1.1, 10));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_NegativeEpochs_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForgettingRun(0, 1, 1.0, 0.5, 1.0, -1));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // ---
            // Act

            var sut = new ForgettingRun(5, 7, 1.0, 0.75, 0.5, 120);

            // ------
            // Assert

            Assert.AreEqual(5, sut.ReplayCount);
            Assert.AreEqual(7, sut.Seed);
            Assert.AreEqual(1.0, sut.OriginalBefore);
            Assert.AreEqual(0.75, sut.OriginalAfter);
            Assert.AreEqual(0.5, sut.NewTaskAccuracy);
            Assert.AreEqual(120, sut.NewTaskEpochs);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Forgotten_IsWhatWasRightBeforeLessWhatIsRightAfter()
        {
            // ---
            // Act

            var sut = new ForgettingRun(0, 1, 1.0, 0.25, 1.0, 10);

            // ------
            // Assert

            Assert.AreEqual(0.75, sut.Forgotten, 1e-9);
        }
    }
}
