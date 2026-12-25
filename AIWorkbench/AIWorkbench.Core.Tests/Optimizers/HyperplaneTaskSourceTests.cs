#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the HyperplaneTaskSource class.
    /// </summary>

    [TestClass]
    public class HyperplaneTaskSourceTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new HyperplaneTaskSource(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_NullRandom_Throws()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Create(null!, 3));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_ZeroCount_Throws()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Create(new Random(1), 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_GivesTheRequestedNumberOfTasksOfTheRightShape()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ---
            // Act

            var result = sut.Create(new Random(1), 4);

            // ------
            // Assert

            Assert.AreEqual(4, result.Count);
            Assert.IsTrue(result.All(task => task.Samples.Count == 40));
            Assert.IsTrue(result.All(task => task.StartWeights.Length == 13));
            Assert.IsTrue(result.All(task => task.LayerSizes.SequenceEqual(new[] { 2, 3, 1 })));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_GivesExamplesInTheUnitSquareWithAnswersOfZeroOrOne()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ---
            // Act

            var result = sut.Create(new Random(2), 3);

            // ------
            // Assert

            var samples = result.SelectMany(task => task.Samples).ToList();

            Assert.IsTrue(samples.All(sample => sample.Inputs.All(value => value >= 0.0 && value < 1.0)));
            Assert.IsTrue(samples.All(sample => sample.Targets.Length == 1 && (sample.Targets[0] == 0.0 || sample.Targets[0] == 1.0)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_TheSameSeedGivesTheSameTasks()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ---
            // Act

            var one = sut.Create(new Random(5), 2);
            var two = sut.Create(new Random(5), 2);

            // ------
            // Assert

            CollectionAssert.AreEqual(one[1].StartWeights, two[1].StartWeights);
            CollectionAssert.AreEqual(one[1].Samples[7].Inputs, two[1].Samples[7].Inputs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Create_EachTaskIsDifferent()
        {
            // -------
            // Arrange

            var sut = new HyperplaneTaskSource(new WeightSnapshotter());

            // ---
            // Act

            var result = sut.Create(new Random(6), 2);

            // ------
            // Assert

            CollectionAssert.AreNotEqual(result[0].StartWeights, result[1].StartWeights);
            Assert.IsFalse(result[0].Samples.Select(sample => sample.Targets[0]).SequenceEqual(result[1].Samples.Select(sample => sample.Targets[0])));
        }
    }
}
