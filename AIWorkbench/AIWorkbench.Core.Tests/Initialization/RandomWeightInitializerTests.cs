#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Initialization
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the RandomWeightInitializer class.
    /// </summary>

    [TestClass]
    public class RandomWeightInitializerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullRandom_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new RandomWeightInitializer(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0)]
        [DataRow(-3)]
        public void NextWeight_InvalidInputCount_Throws(int inputCount)
        {
            // -------
            // Arrange

            IWeightInitializer initializer = new RandomWeightInitializer(new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => initializer.NextWeight(inputCount));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NextWeight_FourInputs_StaysWithinHalf()
        {
            // -------
            // Arrange

            IWeightInitializer initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            var weights = Enumerable.Range(0, 1000).Select(_ => initializer.NextWeight(4)).ToList();

            // ------
            // Assert

            Assert.IsTrue(weights.All(w => Math.Abs(w) <= 0.5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NextWeight_MoreInputs_GivesNarrowerRange()
        {
            // -------
            // Arrange

            IWeightInitializer initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            var weights = Enumerable.Range(0, 1000).Select(_ => initializer.NextWeight(100)).ToList();

            // ------
            // Assert

            Assert.IsTrue(weights.All(w => Math.Abs(w) <= 0.1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NextWeight_ProducesBothSigns()
        {
            // -------
            // Arrange

            IWeightInitializer initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            var weights = Enumerable.Range(0, 200).Select(_ => initializer.NextWeight(2)).ToList();

            // ------
            // Assert

            Assert.IsTrue(weights.Any(w => w > 0.0));
            Assert.IsTrue(weights.Any(w => w < 0.0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NextWeight_ProducesVariedWeights()
        {
            // -------
            // Arrange

            IWeightInitializer initializer = new RandomWeightInitializer(new Random(1));

            // ---
            // Act

            var weights = Enumerable.Range(0, 100).Select(_ => initializer.NextWeight(2)).ToList();

            // ------
            // Assert

            Assert.IsTrue(weights.Distinct().Count() > 90);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NextWeight_SameSeed_GivesSameWeights()
        {
            // -------
            // Arrange

            IWeightInitializer first = new RandomWeightInitializer(new Random(7));
            IWeightInitializer second = new RandomWeightInitializer(new Random(7));

            // ---
            // Act

            var firstWeights = Enumerable.Range(0, 10).Select(_ => first.NextWeight(3)).ToList();
            var secondWeights = Enumerable.Range(0, 10).Select(_ => second.NextWeight(3)).ToList();

            // ------
            // Assert

            CollectionAssert.AreEqual(firstWeights, secondWeights);
        }
    }
}
