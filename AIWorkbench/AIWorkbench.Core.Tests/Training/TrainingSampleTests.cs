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
    ///     Tests the TrainingSample class.
    /// </summary>

    [TestClass]
    public class TrainingSampleTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_ValidArrays_StoresCopies()
        {
            // -------
            // Arrange

            var targets = new[] { 1.0 };
            var inputs = new[] { 1.0, 2.0 };

            // ---
            // Act

            var sample = new TrainingSample(inputs, targets);

            inputs[0] = 99.0;
            targets[0] = 99.0;

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0 }, sample.Targets);
            CollectionAssert.AreEqual(new[] { 1.0, 2.0 }, sample.Inputs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_InvalidArrays_Throw()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new TrainingSample(null!, new[] { 1.0 }));
            Assert.ThrowsExactly<ArgumentNullException>(() => new TrainingSample(new[] { 1.0 }, null!));
            Assert.ThrowsExactly<ArgumentException>(() => new TrainingSample(Array.Empty<double>(), new[] { 1.0 }));
            Assert.ThrowsExactly<ArgumentException>(() => new TrainingSample(new[] { 1.0 }, Array.Empty<double>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void ForClass_ChosenClass_IsOneHot()
        {
            // ---
            // Act

            var sample = TrainingSample.ForClass(new[] { 0.1, 0.2 }, 2, 4);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 0.1, 0.2 }, sample.Inputs);
            CollectionAssert.AreEqual(new[] { 0.0, 0.0, 1.0, 0.0 }, sample.Targets);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void ForClass_InvalidClass_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TrainingSample.ForClass(new[] { 1.0 }, 0, 0));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TrainingSample.ForClass(new[] { 1.0 }, 2, 2));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TrainingSample.ForClass(new[] { 1.0 }, -1, 2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void WithAddedClass_AppendsAZeroTarget()
        {
            // -------
            // Arrange

            var sample = TrainingSample.ForClass(new[] { 0.1, 0.2 }, 1, 2);

            // ---
            // Act

            var longer = sample.WithAddedClass();

            // ------
            // Assert

            Assert.AreEqual(2, sample.Targets.Length);
            CollectionAssert.AreEqual(new[] { 0.1, 0.2 }, longer.Inputs);
            CollectionAssert.AreEqual(new[] { 0.0, 1.0, 0.0 }, longer.Targets);
        }
    }
}
