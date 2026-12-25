#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Scaling;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastModel class.
    /// </summary>

    [TestClass]
    public class ForecastModelTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresEverything()
        {
            // -------
            // Arrange

            var network = Network(2, 1).Object;
            var inputScaler = new Standardizer([0.0, 0.0], [1.0, 1.0]);
            var targetScaler = new Standardizer([0.0], [1.0]);

            // ---
            // Act

            var model = new ForecastModel(network, inputScaler, targetScaler, 5);

            // ------
            // Assert

            Assert.AreSame(network, model.Network);
            Assert.AreSame(inputScaler, model.InputScaler);
            Assert.AreSame(targetScaler, model.TargetScaler);
            Assert.AreEqual(5, model.Horizon);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullNetwork_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastModel(null!, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullInputScaler_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastModel(Network(1, 1).Object, null!, new Standardizer([0.0], [1.0]), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullTargetScaler_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastModel(Network(1, 1).Object, new Standardizer([0.0], [1.0]), null!, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_HorizonBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ForecastModel(Network(1, 1).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_InputScalerDoesNotMatchNetwork_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForecastModel(Network(2, 1).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NetworkWithTwoOutputs_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForecastModel(Network(1, 2).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_TargetScalerWithTwoNumbers_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ForecastModel(Network(1, 1).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0, 0.0], [1.0, 1.0]), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PredictReturn_ScalesTheInputs_AndConvertsTheAnswerBack()
        {
            // -------
            // Arrange

            var network = Network(1, 1);
            var model = new ForecastModel(network.Object, new Standardizer([10.0], [2.0]), new Standardizer([0.01], [0.02]), 1);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.Is<double[]>(a => a.Length == 1 && Math.Abs(a[0] - 2.0) < 1e-12))).Returns([1.5]);

            // ---
            // Act

            var result = model.PredictReturn([14.0]);

            // ------
            // Assert

            // 14 scales to (14 - 10) / 2 = 2; the answer 1.5 becomes 1.5 * 0.02 + 0.01.

            Assert.AreEqual(0.04, result, 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PredictReturn_NullInputs_Throws()
        {
            // -------
            // Arrange

            var model = new ForecastModel(Network(1, 1).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => model.PredictReturn(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PredictClose_AppliesTheReturnToTheBaseClose()
        {
            // -------
            // Arrange

            var network = Network(1, 1);
            var model = new ForecastModel(network.Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns([0.04]);

            // ---
            // Act

            var result = model.PredictClose([1.0], 200.0);

            // ------
            // Assert

            Assert.AreEqual(200.0 * Math.Exp(0.04), result, 1e-9);
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.0)]
        [DataRow(-5.0)]
        public void PredictClose_BaseCloseNotAboveZero_Throws(double baseClose)
        {
            // -------
            // Arrange

            var model = new ForecastModel(Network(1, 1).Object, new Standardizer([0.0], [1.0]), new Standardizer([0.0], [1.0]), 1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => model.PredictClose([1.0], baseClose));
        }

        // ----------------------------------------------------

        private static Mock<INeuralNetwork> Network(int inputs, int outputs)
        {
            var network = new Mock<INeuralNetwork>();

            network.SetupGet(n => n.InputCount).Returns(inputs);
            network.SetupGet(n => n.OutputCount).Returns(outputs);

            return network;
        }
    }
}
