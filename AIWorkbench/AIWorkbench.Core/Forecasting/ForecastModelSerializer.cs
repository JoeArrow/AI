#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Scaling;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Saves a forecasting model as JSON, with its network inside.
    /// </summary>

    public class ForecastModelSerializer : IForecastModelSerializer
    {
        private readonly IModelSerializer _networkSerializer;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a serializer.
        /// </summary>
        /// <param name="networkSerializer">
        ///     Saves and loads the network. It must be set up for a linear
        ///     output layer.
        /// </param>

        public ForecastModelSerializer(IModelSerializer networkSerializer)
        {
            ArgumentNullException.ThrowIfNull(networkSerializer);

            _networkSerializer = networkSerializer;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes the model.
        /// </summary>

        public void Save(IForecastModel model, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(stream);

            using var network = new MemoryStream();

            _networkSerializer.Save(model.Network, network);

            var data = new ForecastModelData
            {
                Horizon = model.Horizon,
                InputMeans = model.InputScaler.Means.ToArray(),
                InputStandardDeviations = model.InputScaler.StandardDeviations.ToArray(),
                TargetMean = model.TargetScaler.Means[0],
                TargetStandardDeviation = model.TargetScaler.StandardDeviations[0],
                Network = Convert.ToBase64String(network.ToArray())
            };

            JsonSerializer.Serialize(stream, data);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads the model.
        /// </summary>

        public IForecastModel Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            try
            {
                var data = JsonSerializer.Deserialize<ForecastModelData>(stream) ?? throw new InvalidDataException("The stream does not hold a saved model.");
                using var network = new MemoryStream(Convert.FromBase64String(data.Network));

                return new ForecastModel(
                    _networkSerializer.Load(network),
                    new Standardizer(data.InputMeans, data.InputStandardDeviations),
                    new Standardizer([data.TargetMean], [data.TargetStandardDeviation]),
                    data.Horizon);
            }
            catch(Exception ex) when(ex is JsonException or FormatException or ArgumentException)
            {
                throw new InvalidDataException("The stream does not hold a saved model.", ex);
            }
        }
    }
}
