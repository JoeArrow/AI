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
    ///     Tests the FirstIsLargerTaskSource class.
    /// </summary>

    [TestClass]
    public class FirstIsLargerTaskSourceTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Create_NullRandom_Throws()
        {
            // -------
            // Arrange

            var sut = new FirstIsLargerTaskSource();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Create(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_GivesFortyExamplesInTheUnitSquare()
        {
            // -------
            // Arrange

            var sut = new FirstIsLargerTaskSource();

            // ---
            // Act

            var result = sut.Create(new Random(1));

            // ------
            // Assert

            Assert.AreEqual(40, result.Count);
            Assert.IsTrue(result.All(sample => sample.Inputs.Length == 2 && sample.Targets.Length == 1));
            Assert.IsTrue(result.All(sample => sample.Inputs.All(value => value >= 0.0 && value < 1.0)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_AnswersOneExactlyWhereTheFirstNumberIsLarger()
        {
            // -------
            // Arrange

            var sut = new FirstIsLargerTaskSource();

            // ---
            // Act

            var result = sut.Create(new Random(2));

            // ------
            // Assert

            Assert.IsTrue(result.All(sample => sample.Targets[0] == (sample.Inputs[0] > sample.Inputs[1] ? 1.0 : 0.0)));
            Assert.IsTrue(result.Any(sample => sample.Targets[0] == 1.0) && result.Any(sample => sample.Targets[0] == 0.0));
        }
    }
}
