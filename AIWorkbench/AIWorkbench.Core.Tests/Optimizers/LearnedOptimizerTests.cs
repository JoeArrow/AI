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
    ///     Tests the LearnedOptimizer class.
    /// </summary>

    [TestClass]
    public class LearnedOptimizerTests
    {
        private static double[] Parameters(double bias = 0.0)
        {
            var retVal = new double[LearnedOptimizer.ParameterCount];

            retVal[16] = bias;

            return retVal;
        }

        // ----------------------------------------------------

        [TestMethod]
        public void ParameterCount_MatchesTheTinyNetwork()
        {
            // ---
            // Act

            var count = new WeightSnapshotter().Count(LearnedOptimizer.LayerSizes);

            // ------
            // Assert

            Assert.AreEqual(LearnedOptimizer.ParameterCount, count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullParameters_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizer(null!, new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LearnedOptimizer(Parameters(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_WrongNumberOfParameters_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new LearnedOptimizer(new double[5], new WeightSnapshotter()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NameAndMemory_AreLearnedAndOneNumberPerWeight()
        {
            // ---
            // Act

            var sut = new LearnedOptimizer(Parameters(), new WeightSnapshotter());

            // ------
            // Assert

            Assert.AreEqual("Learned", sut.Name);
            Assert.AreEqual(1, sut.MemoryPerWeight);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_ATinyNetworkThatAnswersOneHalf_LeavesTheWeightsAlone()
        {
            // -------
            // Arrange

            var sut = new LearnedOptimizer(Parameters(), new WeightSnapshotter());

            // ---
            // Act

            var result = sut.Step(new[] { 1.0, 2.0 }, new[] { 3.0, -3.0 });

            // ------
            // Assert

            // All-zero parameters answer 0.5 whatever they are shown, and 0.5 means stay still.

            Assert.AreEqual(1.0, result[0], 0.000000001);
            Assert.AreEqual(2.0, result[1], 0.000000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_ATinyNetworkThatAnswersThreeQuarters_MovesEveryWeightDown()
        {
            // -------
            // Arrange

            var sut = new LearnedOptimizer(Parameters(Math.Log(3.0)), new WeightSnapshotter());

            // ---
            // Act

            var result = sut.Step(new[] { 1.0, 2.0 }, new[] { 0.0, 0.0 });

            // ------
            // Assert

            // An answer of 0.75 is (0.75 - 0.5) * 2 * 0.5 = 0.25 below the weight.

            Assert.AreEqual(0.75, result[0], 0.000000001);
            Assert.AreEqual(1.75, result[1], 0.000000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_UsesTheMomentumItRemembers()
        {
            // -------
            // Arrange

            var parameters = Parameters(-2.0);

            parameters[1] = 1.0;
            parameters[12] = 4.0;
            var sut = new LearnedOptimizer(parameters, new WeightSnapshotter());

            // ---
            // Act

            var first = 1.0 - sut.Step(new[] { 1.0 }, new[] { 1.0 })[0];
            var second = 1.0 - sut.Step(new[] { 1.0 }, new[] { 1.0 })[0];

            // ------
            // Assert

            // The same gradient twice builds up momentum, so the second step is larger.

            Assert.IsTrue(first > 0.0);
            Assert.IsTrue(second > first);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Reset_ForgetsTheMomentum()
        {
            // -------
            // Arrange

            var parameters = Parameters(-2.0);

            parameters[1] = 1.0;
            parameters[12] = 4.0;
            var sut = new LearnedOptimizer(parameters, new WeightSnapshotter());

            // ---
            // Act

            var first = sut.Step(new[] { 1.0 }, new[] { 1.0 })[0];

            sut.Step(new[] { 1.0 }, new[] { 1.0 });
            sut.Reset();

            var again = sut.Step(new[] { 1.0 }, new[] { 1.0 })[0];

            // ------
            // Assert

            Assert.AreEqual(first, again, 0.000000000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_ANewNumberOfWeights_StartsAgain()
        {
            // -------
            // Arrange

            var parameters = Parameters(-2.0);

            parameters[1] = 1.0;
            parameters[12] = 4.0;
            var sut = new LearnedOptimizer(parameters, new WeightSnapshotter());

            // ---
            // Act

            var first = sut.Step(new[] { 1.0 }, new[] { 1.0 })[0];
            var result = sut.Step(new[] { 1.0, 1.0 }, new[] { 1.0, 1.0 });

            // ------
            // Assert

            Assert.AreEqual(first, result[0], 0.000000000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_NullWeights_Throws()
        {
            // -------
            // Arrange

            var sut = new LearnedOptimizer(Parameters(), new WeightSnapshotter());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Step(null!, new[] { 1.0 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_NullGradient_Throws()
        {
            // -------
            // Arrange

            var sut = new LearnedOptimizer(Parameters(), new WeightSnapshotter());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.Step(new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Step_DifferentLengths_Throws()
        {
            // -------
            // Arrange

            var sut = new LearnedOptimizer(Parameters(), new WeightSnapshotter());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.Step(new[] { 1.0, 2.0 }, new[] { 1.0 }));
        }
    }
}
