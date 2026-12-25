#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Curiosity;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the CuriosityTask class.
    /// </summary>

    [TestClass]
    public class CuriosityTaskTests
    {
        private static CuriosityTask Build(string name = "Task")
        {
            var network = new Mock<INeuralNetwork>();

            return new CuriosityTask(name, network.Object, () => Samples(), Samples());
        }

        private static List<TrainingSample> Samples()
        {
            return new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresWhatItIsGiven()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            var evaluation = Samples();
            Func<IReadOnlyList<TrainingSample>> training = () => Samples();

            // ---
            // Act

            var task = new CuriosityTask("And", network.Object, training, evaluation);

            // ------
            // Assert

            Assert.AreEqual("And", task.Name);
            Assert.AreSame(network.Object, task.Network);
            Assert.AreSame(training, task.TrainingSamples);
            Assert.AreSame(evaluation, task.EvaluationSamples);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Build(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void Constructor_BlankName_Throws(string name)
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Build(name));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullNetwork_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityTask("Task", null!, () => Samples(), Samples()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTrainingSamples_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityTask("Task", network.Object, null!, Samples()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullEvaluationSamples_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new CuriosityTask("Task", network.Object, () => Samples(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoEvaluationSamples_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new CuriosityTask("Task", network.Object, () => Samples(), new List<TrainingSample>()));
        }
    }
}
