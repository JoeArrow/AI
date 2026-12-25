#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Initialization;

namespace AIWorkbench.Core.Tests.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ModelSerializer class.
    /// </summary>

    [TestClass]
    public class ModelSerializerTests
    {
        private static INeuralNetwork CreateNetwork()
        {
            return new NeuralNetwork(new[] { 2, 3, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(3)));
        }

        private static MemoryStream ToStream(string json)
        {
            return new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullActivation_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ModelSerializer(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullArguments_Throw()
        {
            // -------
            // Arrange

            var network = CreateNetwork();
            using var stream = new MemoryStream();
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(null!, stream));
            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(network, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // -------
            // Arrange

            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Load(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_LeavesTheStreamOpen()
        {
            // -------
            // Arrange

            using var stream = new MemoryStream();
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ---
            // Act

            serializer.Save(CreateNetwork(), stream);

            // ------
            // Assert

            Assert.IsTrue(stream.CanWrite);
            Assert.IsTrue(stream.Length > 0);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void RoundTrip_RestoresEveryWeightAndBias()
        {
            // -------
            // Arrange

            var original = CreateNetwork();
            using var stream = new MemoryStream();
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ---
            // Act

            serializer.Save(original, stream);

            stream.Position = 0;

            var restored = serializer.Load(stream);

            // ------
            // Assert

            Assert.AreEqual(original.Layers.Count, restored.Layers.Count);

            for(var i = 0; i < original.Layers.Count; i++)
            {
                Assert.AreEqual(original.Layers[i].InputCount, restored.Layers[i].InputCount);
                Assert.AreEqual(original.Layers[i].OutputCount, restored.Layers[i].OutputCount);

                for(var neuron = 0; neuron < original.Layers[i].OutputCount; neuron++)
                {
                    Assert.AreEqual(original.Layers[i].GetBias(neuron), restored.Layers[i].GetBias(neuron));

                    for(var input = 0; input < original.Layers[i].InputCount; input++)
                    {
                        Assert.AreEqual(original.Layers[i].GetWeight(neuron, input), restored.Layers[i].GetWeight(neuron, input));
                    }
                }
            }
        }

        // ----------------------------------------------------

        [TestMethod]
        public void RoundTrip_RestoredNetworkPredictsTheSame()
        {
            // -------
            // Arrange

            var original = CreateNetwork();
            var inputs = new[] { 0.3, -0.7 };
            using var stream = new MemoryStream();
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ---
            // Act

            serializer.Save(original, stream);

            stream.Position = 0;

            var restored = serializer.Load(stream);

            // ------
            // Assert

            CollectionAssert.AreEqual(original.Predict(inputs), restored.Predict(inputs));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_MalformedJson_Throws()
        {
            // -------
            // Arrange

            using var stream = ToStream("this is not json");
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ------------
            // Act & Assert

            Assert.Throws<System.Text.Json.JsonException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_EmptyStream_Throws()
        {
            // -------
            // Arrange

            using var stream = new MemoryStream();
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ------------
            // Act & Assert

            Assert.Throws<System.Text.Json.JsonException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("{}")]
        [DataRow("null")]
        [DataRow("{\"Layers\":[]}")]
        [DataRow("{\"Layers\":null}")]
        [DataRow("{\"Layers\":[null]}")]
        [DataRow("{\"Layers\":[{\"Weights\":null,\"Biases\":[0]}]}")]
        [DataRow("{\"Layers\":[{\"Weights\":[[1]],\"Biases\":null}]}")]
        public void Load_NotANetwork_Throws(string json)
        {
            // -------
            // Arrange

            using var stream = ToStream(json);
            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_InconsistentLayers_Throws()
        {
            // -------
            // Arrange

            IModelSerializer serializer = new ModelSerializer(new SigmoidActivation());
            using var stream = ToStream("{\"Layers\":[{\"Weights\":[[1,2]],\"Biases\":[0]},{\"Weights\":[[1,2,3]],\"Biases\":[0]}]}");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        private static INeuralNetwork LoadWithSingleActivation(MemoryStream stream)
        {
            stream.Position = 0;

            return new ModelSerializer(new SigmoidActivation()).Load(stream);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void RoundTrip_LastLayerKeepsItsOwnActivation()
        {
            // -------
            // Arrange

            var original = new NeuralNetwork([2, 3, 1], new SigmoidActivation(), new LinearActivation(), new RandomWeightInitializer(new Random(3)));
            using var stream = new MemoryStream();
            double[] inputs = [3.0, -2.0];

            // ---
            // Act

            new ModelSerializer(new SigmoidActivation(), new LinearActivation()).Save(original, stream);

            stream.Position = 0;

            var restored = new ModelSerializer(new SigmoidActivation(), new LinearActivation()).Load(stream);
            var wrong = LoadWithSingleActivation(stream);

            // ------
            // Assert

            Assert.AreEqual(original.Predict(inputs)[0], restored.Predict(inputs)[0], 1e-12);
            Assert.AreNotEqual(original.Predict(inputs)[0], wrong.Predict(inputs)[0]);
        }
    }
}
