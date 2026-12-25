#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forgetting;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ClassificationAccuracy class.
    /// </summary>

    [TestClass]
    public class ClassificationAccuracyTests
    {
        private static Mock<INeuralNetwork> NetworkThatAnswers(int category)
        {
            var network = new Mock<INeuralNetwork>();

            network.Setup(n => n.Classify(It.IsAny<double[]>())).Returns(category);

            return network;
        }

        // ------------------------------------------------
        // ----------------------------------------------------
        [TestMethod]
        public void Measure_NullNetwork_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ClassificationAccuracy().Measure(null!, new[] { TrainingSample.ForClass(new[] { 0.0, 0.0 }, 0, 2) }));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_NullSamples_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ClassificationAccuracy().Measure(NetworkThatAnswers(0).Object, null!));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_NoSamples_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ClassificationAccuracy().Measure(NetworkThatAnswers(0).Object, new List<TrainingSample>()));
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_AllRight_IsOne()
        {
            // -------
            // Arrange

            var samples = new[] { TrainingSample.ForClass(new[] { 0.0, 0.0 }, 1, 2), TrainingSample.ForClass(new[] { 1.0, 1.0 }, 1, 2) };

            // ---
            // Act

            var result = new ClassificationAccuracy().Measure(NetworkThatAnswers(1).Object, samples);

            // ------
            // Assert

            Assert.AreEqual(1.0, result);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_NoneRight_IsZero()
        {
            // -------
            // Arrange

            var samples = new[] { TrainingSample.ForClass(new[] { 0.0, 0.0 }, 1, 2), TrainingSample.ForClass(new[] { 1.0, 1.0 }, 1, 2) };

            // ---
            // Act

            var result = new ClassificationAccuracy().Measure(NetworkThatAnswers(0).Object, samples);

            // ------
            // Assert

            Assert.AreEqual(0.0, result);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_SomeRight_IsTheShareRight()
        {
            // -------
            // Arrange

            var samples = new[]
            {
                TrainingSample.ForClass(new[] { 0.0, 0.0 }, 0, 2),
                TrainingSample.ForClass(new[] { 1.0, 0.0 }, 0, 2),
                TrainingSample.ForClass(new[] { 2.0, 0.0 }, 0, 2),
                TrainingSample.ForClass(new[] { 3.0, 0.0 }, 1, 2)
            };

            // ----------
            // Mock Setup

            var network = new Mock<INeuralNetwork>();

            network.Setup(n => n.Classify(It.IsAny<double[]>())).Returns<double[]>(inputs => 0);

            // ---
            // Act

            var result = new ClassificationAccuracy().Measure(network.Object, samples);

            // ------
            // Assert

            Assert.AreEqual(0.75, result);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_TheRightCategoryIsTheLargestTarget()
        {
            // -------
            // Arrange

            var samples = new[] { new TrainingSample(new[] { 0.0, 0.0 }, new[] { 0.1, 0.0, 0.9 }) };

            // ---
            // Act

            var right = new ClassificationAccuracy().Measure(NetworkThatAnswers(2).Object, samples);
            var wrong = new ClassificationAccuracy().Measure(NetworkThatAnswers(0).Object, samples);

            // ------
            // Assert

            Assert.AreEqual(1.0, right);
            Assert.AreEqual(0.0, wrong);
        }

        // ----------------------------------------------------
        [TestMethod]
        public void Measure_AnOutputTheSampleNeverKnewAbout_CountsAsWrong()
        {
            // -------
            // Arrange

            var samples = new[] { TrainingSample.ForClass(new[] { 0.0, 0.0 }, 1, 2) };

            // ---
            // Act

            var result = new ClassificationAccuracy().Measure(NetworkThatAnswers(2).Object, samples);

            // ------
            // Assert

            Assert.AreEqual(0.0, result);
        }
    }
}
