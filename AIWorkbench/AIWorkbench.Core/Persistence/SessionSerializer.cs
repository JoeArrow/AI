#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Saves a network and its remembered samples as one JSON document.
    ///     The network part is written by the model serializer, so there is
    ///     one place that knows how a network is stored.
    /// </summary>

    public class SessionSerializer : ISessionSerializer
    {
        private readonly IModelSerializer _modelSerializer;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a serializer.
        /// </summary>
        /// <param name="modelSerializer">
        ///     Writes and reads the network part.
        /// </param>

        public SessionSerializer(IModelSerializer modelSerializer)
        {
            ArgumentNullException.ThrowIfNull(modelSerializer);

            _modelSerializer = modelSerializer;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes a network and its remembered samples to a stream.
        /// </summary>
        /// <param name="network">
        ///     The network to save.
        /// </param>
        /// <param name="samples">
        ///     The samples remembered for replay.
        /// </param>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        public void Save(INeuralNetwork network, IReadOnlyList<TrainingSample> samples, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(samples);
            ArgumentNullException.ThrowIfNull(stream);

            using var modelStream = new MemoryStream();

            _modelSerializer.Save(network, modelStream);

            modelStream.Position = 0;

            using var model = JsonDocument.Parse(modelStream);

            var data = new SessionData { Model = model.RootElement, Samples = new SampleData[samples.Count] };

            for(var i = 0; i < samples.Count; i++)
            {
                data.Samples[i] = new SampleData { Inputs = samples[i].Inputs, Targets = samples[i].Targets };
            }

            JsonSerializer.Serialize(stream, data);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a network and its remembered samples from a stream.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read from.
        /// </param>
        /// <returns>
        ///     The network and samples.
        /// </returns>

        public TrainingSession Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var data = JsonSerializer.Deserialize<SessionData>(stream);

            if(data == null || data.Model.ValueKind != JsonValueKind.Object || data.Samples == null)
            {
                throw new InvalidDataException("The stream does not contain a saved session.");
            }

            using var modelStream = new MemoryStream();

            using(var writer = new Utf8JsonWriter(modelStream))
            {
                data.Model.WriteTo(writer);
            }

            modelStream.Position = 0;

            var network = _modelSerializer.Load(modelStream);
            var samples = new List<TrainingSample>();

            foreach(var sampleData in data.Samples)
            {
                if(sampleData == null || sampleData.Inputs == null || sampleData.Targets == null)
                {
                    throw new InvalidDataException("The session contains a sample with missing values.");
                }

                if(sampleData.Inputs.Length != network.InputCount || sampleData.Targets.Length != network.OutputCount)
                {
                    throw new InvalidDataException("A remembered sample does not fit the saved network.");
                }

                samples.Add(new TrainingSample(sampleData.Inputs, sampleData.Targets));
            }

            return new TrainingSession(network, samples);
        }
    }
}
