#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Activation;

namespace AIWorkbench.Core.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Saves and restores a network as JSON. Only the weights and
    ///     biases are stored, because that is everything a network has
    ///     learned. The activation functions are supplied when loading:
    ///     one for the hidden layers and, if the last layer is different
    ///     (as it is for a network that predicts a number), one for that.
    /// </summary>

    public class ModelSerializer : IModelSerializer
    {
        private readonly IActivationFunction _activation;
        private readonly IActivationFunction _outputActivation;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a serializer.
        /// </summary>
        /// <param name="activation">
        ///     The activation function given to every restored layer, except
        ///     the last when an output activation is also supplied.
        /// </param>
        /// <param name="outputActivation">
        ///     The activation function for the last layer. When omitted, the
        ///     last layer uses the same one as the others.
        /// </param>

        public ModelSerializer(IActivationFunction activation, IActivationFunction? outputActivation = null)
        {
            ArgumentNullException.ThrowIfNull(activation);

            _activation = activation;
            _outputActivation = outputActivation ?? activation;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes the network to the stream as JSON.
        /// </summary>
        /// <param name="network">
        ///     The network to save.
        /// </param>
        /// <param name="stream">
        ///     The stream to write to.
        /// </param>

        public void Save(INeuralNetwork network, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(stream);

            var layers = new LayerData[network.Layers.Count];

            for(var i = 0; i < layers.Length; i++)
            {
                var layer = network.Layers[i];
                var weights = new double[layer.OutputCount][];
                var biases = new double[layer.OutputCount];

                for(var neuron = 0; neuron < layer.OutputCount; neuron++)
                {
                    weights[neuron] = new double[layer.InputCount];

                    for(var input = 0; input < layer.InputCount; input++)
                    {
                        weights[neuron][input] = layer.GetWeight(neuron, input);
                    }

                    biases[neuron] = layer.GetBias(neuron);
                }

                layers[i] = new LayerData { Weights = weights, Biases = biases };
            }

            JsonSerializer.Serialize(stream, new ModelData { Layers = layers });
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a network from a stream of JSON. Malformed JSON
        ///     throws a JsonException; well-formed JSON that does not
        ///     describe a network throws an InvalidDataException.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read from.
        /// </param>
        /// <returns>
        ///     The restored network.
        /// </returns>

        public INeuralNetwork Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            var data = JsonSerializer.Deserialize<ModelData>(stream);

            if(data == null || data.Layers == null || data.Layers.Length == 0)
            {
                throw new InvalidDataException("The stream does not contain a saved network.");
            }

            var layers = new List<ILayer>();

            foreach(var layerData in data.Layers)
            {
                if(layerData == null || layerData.Weights == null || layerData.Biases == null)
                {
                    throw new InvalidDataException("The stream contains a layer with missing weights or biases.");
                }

                layers.Add(new Layer(layerData.Weights, layerData.Biases, ReferenceEquals(layerData, data.Layers[^1]) ? _outputActivation : _activation));
            }

            return new NeuralNetwork(layers);
        }
    }
}
