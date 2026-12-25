#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Network;

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     Copies a network's weights into a flat list and builds a network from one.
    /// </summary>

    public class WeightSnapshotter : IWeightSnapshotter
    {
        // ----------------------------------------------------
        public int Count(IReadOnlyList<int> layerSizes)
        {
            ValidateLayerSizes(layerSizes);

            var retVal = 0;

            for(var i = 1; i < layerSizes.Count; i++)
            {
                retVal += layerSizes[i] * layerSizes[i - 1] + layerSizes[i];
            }

            return retVal;
        }

        // ----------------------------------------------------
        public double[] Capture(INeuralNetwork network)
        {
            ArgumentNullException.ThrowIfNull(network);

            var retVal = new List<double>();

            foreach(var layer in network.Layers)
            {
                for(var neuron = 0; neuron < layer.OutputCount; neuron++)
                {
                    for(var input = 0; input < layer.InputCount; input++)
                    {
                        retVal.Add(layer.GetWeight(neuron, input));
                    }
                }

                for(var neuron = 0; neuron < layer.OutputCount; neuron++)
                {
                    retVal.Add(layer.GetBias(neuron));
                }
            }

            return retVal.ToArray();
        }

        // ----------------------------------------------------
        public INeuralNetwork Restore(double[] snapshot, IReadOnlyList<int> layerSizes, IActivationFunction activation)
        {
            ArgumentNullException.ThrowIfNull(snapshot);
            ArgumentNullException.ThrowIfNull(activation);

            if(snapshot.Length != Count(layerSizes))
            {
                throw new ArgumentException($"The snapshot holds {snapshot.Length} numbers but these layers need {Count(layerSizes)}.", nameof(snapshot));
            }

            var layers = new List<ILayer>();
            var position = 0;

            for(var i = 1; i < layerSizes.Count; i++)
            {
                var weights = new double[layerSizes[i]][];
                var biases = new double[layerSizes[i]];

                for(var neuron = 0; neuron < layerSizes[i]; neuron++)
                {
                    weights[neuron] = new double[layerSizes[i - 1]];

                    for(var input = 0; input < layerSizes[i - 1]; input++)
                    {
                        weights[neuron][input] = snapshot[position++];
                    }
                }

                for(var neuron = 0; neuron < layerSizes[i]; neuron++)
                {
                    biases[neuron] = snapshot[position++];
                }

                layers.Add(new Layer(weights, biases, activation));
            }

            return new NeuralNetwork(layers);
        }

        // ----------------------------------------------------
        private static void ValidateLayerSizes(IReadOnlyList<int> layerSizes)
        {
            ArgumentNullException.ThrowIfNull(layerSizes);

            if(layerSizes.Count < 2 || layerSizes.Any(size => size <= 0))
            {
                throw new ArgumentException("At least an input size and an output size are required, and every size must be positive.", nameof(layerSizes));
            }
        }
    }
}
