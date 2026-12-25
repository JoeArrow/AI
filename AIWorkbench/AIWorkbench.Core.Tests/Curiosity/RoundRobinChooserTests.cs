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
    ///     Tests the RoundRobinChooser class.
    /// </summary>

    [TestClass]
    public class RoundRobinChooserTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Choose_CalledRepeatedly_GoesThroughEveryTaskInTurn()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new RoundRobinChooser();

            // ---
            // Act

            var picks = Enumerable.Range(0, 7).Select(_ => chooser.Choose(new[] { 0.9, 0.1, 0.0 })).ToList();

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 0, 1, 2, 0, 1, 2, 0 }, picks);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NoScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new RoundRobinChooser();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => chooser.Choose(new List<double>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Choose_NullScores_Throws()
        {
            // -------
            // Arrange

            ITaskChooser chooser = new RoundRobinChooser();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => chooser.Choose(null!));
        }
    }
}
