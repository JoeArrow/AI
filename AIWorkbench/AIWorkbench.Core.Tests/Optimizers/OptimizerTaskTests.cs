#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerTask class.
    /// </summary>

    [TestClass]
    public class OptimizerTaskTests
    {
        private static List<TrainingSample> Samples()
        {
            return new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSamples_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerTask(null!, new[] { 1.0 }, new[] { 2, 1 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullStartWeights_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerTask(Samples(), null!, new[] { 2, 1 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLayerSizes_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerTask(Samples(), new[] { 1.0 }, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoSamples_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new OptimizerTask(new List<TrainingSample>(), new[] { 1.0 }, new[] { 2, 1 }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_KeepsTheValuesItWasGiven()
        {
            // -------
            // Arrange

            var samples = Samples();

            // ---
            // Act

            var sut = new OptimizerTask(samples, new[] { 1.0, 2.0, 3.0 }, new[] { 2, 1 });

            // ------
            // Assert

            Assert.AreSame(samples, sut.Samples);
            CollectionAssert.AreEqual(new[] { 1.0, 2.0, 3.0 }, sut.StartWeights);
            CollectionAssert.AreEqual(new[] { 2, 1 }, sut.LayerSizes);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_CopiesTheArrays()
        {
            // -------
            // Arrange

            var weights = new[] { 1.0 };
            var sizes = new[] { 2, 1 };

            // ---
            // Act

            var sut = new OptimizerTask(Samples(), weights, sizes);

            weights[0] = 99.0;
            sizes[0] = 99;

            // ------
            // Assert

            Assert.AreEqual(1.0, sut.StartWeights[0]);
            Assert.AreEqual(2, sut.LayerSizes[0]);
        }
    }
}
