#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Scaling;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastModelSerializer class.
    /// </summary>

    [TestClass]
    public class ForecastModelSerializerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSerializer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastModelSerializer(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SaveThenLoad_GivesTheSameModel()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));
            var network = new NeuralNetwork([2, 3, 1], new SigmoidActivation(), new LinearActivation(), new RandomWeightInitializer(new Random(3)));
            var model = new ForecastModel(network, new Standardizer([1.0, 2.0], [0.5, 4.0]), new Standardizer([0.01], [0.03]), 21);
            using var stream = new MemoryStream();

            // ---
            // Act

            serializer.Save(model, stream);
            stream.Position = 0;

            var loaded = serializer.Load(stream);

            // ------
            // Assert

            Assert.AreEqual(21, loaded.Horizon);
            Assert.AreEqual(2, loaded.InputScaler.Count);
            Assert.AreEqual(0.5, loaded.InputScaler.StandardDeviations[0]);
            Assert.AreEqual(0.01, loaded.TargetScaler.Means[0]);
            Assert.AreEqual(0.03, loaded.TargetScaler.StandardDeviations[0]);
            Assert.AreEqual(model.PredictReturn([1.5, 6.0]), loaded.PredictReturn([1.5, 6.0]), 1e-12);
            Assert.AreEqual(model.PredictReturn([-3.0, 0.0]), loaded.PredictReturn([-3.0, 0.0]), 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullArguments_Throw()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(null!, new MemoryStream()));
            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(new Mock<IForecastModel>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Load(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NotJson_Throws()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));
            using var stream = new MemoryStream("this is not json"u8.ToArray());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_JsonNull_Throws()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));
            using var stream = new MemoryStream("null"u8.ToArray());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NetworkThatIsNotBase64_Throws()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));
            using var stream = new MemoryStream("""{"Horizon":1,"InputMeans":[0],"InputStandardDeviations":[1],"TargetMean":0,"TargetStandardDeviation":1,"Network":"%%%"}"""u8.ToArray());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_ScalerThatCannotBeBuilt_Throws()
        {
            // -------
            // Arrange

            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));
            var network = new NeuralNetwork([1, 2, 1], new SigmoidActivation(), new LinearActivation(), new RandomWeightInitializer(new Random(3)));
            using var saved = new MemoryStream();

            new ModelSerializer(new SigmoidActivation(), new LinearActivation()).Save(network, saved);

            var json = "{\"Horizon\":1,\"InputMeans\":[0],\"InputStandardDeviations\":[0],\"TargetMean\":0,\"TargetStandardDeviation\":1,\"Network\":\"" + Convert.ToBase64String(saved.ToArray()) + "\"}";
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }
    }
}
