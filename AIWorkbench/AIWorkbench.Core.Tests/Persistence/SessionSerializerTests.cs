#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the SessionSerializer class.
    /// </summary>

    [TestClass]
    public class SessionSerializerTests
    {
        private static INeuralNetwork CreateNetwork()
        {
            return new NeuralNetwork(new[] { 2, 3, 2 }, new SigmoidActivation(), new RandomWeightInitializer(new Random(1)));
        }

        private static ISessionSerializer CreateSerializer()
        {
            return new SessionSerializer(new ModelSerializer(new SigmoidActivation()));
        }

        private static MemoryStream ToStream(string json)
        {
            return new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
        }

        private static string SaveModelJson()
        {
            using var stream = new MemoryStream();

            new ModelSerializer(new SigmoidActivation()).Save(CreateNetwork(), stream);

            return System.Text.Encoding.UTF8.GetString(stream.ToArray());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSerializer_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new SessionSerializer(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullArguments_Throw()
        {
            // -------
            // Arrange

            var network = CreateNetwork();
            var samples = new List<TrainingSample>();
            var serializer = CreateSerializer();
            using var stream = new MemoryStream();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(null!, samples, stream));
            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(network, null!, stream));
            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Save(network, samples, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => serializer.Load(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SaveThenLoad_KeepsTheNetworkAndTheSamples()
        {
            // -------
            // Arrange

            var network = CreateNetwork();
            var serializer = CreateSerializer();
            using var stream = new MemoryStream();
            var samples = new List<TrainingSample> { new TrainingSample(new[] { 0.1, -0.2 }, new[] { 1.0, 0.0 }), new TrainingSample(new[] { 0.7, 0.3 }, new[] { 0.0, 1.0 }) };

            // ---
            // Act

            serializer.Save(network, samples, stream);

            stream.Position = 0;

            var session = serializer.Load(stream);

            // ------
            // Assert

            var expected = network.Predict(new[] { 0.4, 0.4 });
            var actual = session.Network.Predict(new[] { 0.4, 0.4 });

            Assert.AreEqual(2, session.Samples.Count);
            Assert.AreEqual(expected[0], actual[0], 0.000000000001);
            Assert.AreEqual(expected[1], actual[1], 0.000000000001);
            CollectionAssert.AreEqual(new[] { 0.7, 0.3 }, session.Samples[1].Inputs);
            CollectionAssert.AreEqual(new[] { 1.0, 0.0 }, session.Samples[0].Targets);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SaveThenLoad_NoSamples_GivesAnEmptyList()
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = new MemoryStream();

            // ---
            // Act

            serializer.Save(CreateNetwork(), new List<TrainingSample>(), stream);

            stream.Position = 0;

            var session = serializer.Load(stream);

            // ------
            // Assert

            Assert.AreEqual(0, session.Samples.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NotJson_ThrowsJsonException()
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = ToStream("this is not json");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<JsonException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("null")]
        [DataRow("{}")]
        [DataRow("{\"Model\":5}")]
        public void Load_JsonThatIsNotASession_Throws(string json)
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = ToStream(json);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_SamplesAreNull_Throws()
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = ToStream("{\"Model\":" + SaveModelJson() + ",\"Samples\":null}");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        [DataRow("null")]
        [DataRow("{\"Inputs\":null,\"Targets\":[1,0]}")]
        [DataRow("{\"Inputs\":[1,2],\"Targets\":null}")]
        public void Load_SampleWithMissingValues_Throws(string sample)
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = ToStream("{\"Model\":" + SaveModelJson() + ",\"Samples\":[" + sample + "]}");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_SampleThatDoesNotFitTheNetwork_Throws()
        {
            // -------
            // Arrange

            var serializer = CreateSerializer();
            using var stream = new MemoryStream();
            var wrongTargets = new List<TrainingSample> { new TrainingSample(new[] { 0.1, 0.2 }, new[] { 0.0, 0.0, 1.0 }) };
            var wrongInputs = new List<TrainingSample> { new TrainingSample(new[] { 0.1, 0.2, 0.3 }, new[] { 1.0, 0.0 }) };
            using var stream2 = new MemoryStream();

            serializer.Save(CreateNetwork(), wrongTargets, stream);
            serializer.Save(CreateNetwork(), wrongInputs, stream2);

            stream.Position = 0;
            stream2.Position = 0;

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream));
            Assert.ThrowsExactly<InvalidDataException>(() => serializer.Load(stream2));
        }
    }
}
