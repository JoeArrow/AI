#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the CuriosityResult class.
    /// </summary>

    [TestClass]
    public class CuriosityResultTests
    {
        private static CuriosityResult Build()
        {
            return new CuriosityResult(new[] { "A", "B", "C" }, new[] { 0, 1, 1, 2, 1 }, new[] { 0.1, 0.2, 0.3 });
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresWhatItIsGiven()
        {
            // ---
            // Act

            var result = Build();

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "A", "B", "C" }, result.TaskNames.ToArray());
            CollectionAssert.AreEqual(new[] { 0, 1, 1, 2, 1 }, result.Choices.ToArray());
            CollectionAssert.AreEqual(new[] { 0.1, 0.2, 0.3 }, result.FinalLosses.ToArray());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BurstCount_CountsTheRoundsSpentOnATask()
        {
            // -------
            // Arrange

            var result = Build();

            // ---
            // Act

            var a = result.BurstCount(0);
            var b = result.BurstCount(1);
            var c = result.BurstCount(2);

            // ------
            // Assert

            Assert.AreEqual(1, a);
            Assert.AreEqual(3, b);
            Assert.AreEqual(1, c);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Share_IsTheFractionOfAllRounds()
        {
            // -------
            // Arrange

            var result = Build();

            // ---
            // Act

            var share = result.Share(1);

            // ------
            // Assert

            Assert.AreEqual(0.6, share, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Share_NoRounds_IsZero()
        {
            // -------
            // Arrange

            var result = new CuriosityResult(new[] { "A" }, new List<int>(), new[] { 0.1 });

            // ---
            // Act

            var share = result.Share(0);

            // ------
            // Assert

            Assert.AreEqual(0.0, share, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(-1)]
        [DataRow(3)]
        public void BurstCount_InvalidTask_Throws(int index)
        {
            // -------
            // Arrange

            var result = Build();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => result.BurstCount(index));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullArguments_Throw()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityResult(null!, new[] { 0 }, new[] { 0.1 }));
            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityResult(new[] { "A" }, null!, new[] { 0.1 }));
            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityResult(new[] { "A" }, new[] { 0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_LossCountDiffersFromTaskCount_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new CuriosityResult(new[] { "A", "B" }, new[] { 0 }, new[] { 0.1 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(-1)]
        [DataRow(2)]
        public void Constructor_ChoiceIsNotATask_Throws(int choice)
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new CuriosityResult(new[] { "A", "B" }, new[] { 0, choice }, new[] { 0.1, 0.2 }));
        }
    }
}
