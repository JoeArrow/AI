#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Problems that are all the same kind but never the same: points in the unit square are
    ///     split into two classes by a straight line, and each problem draws its own line. A small
    ///     network with two inputs, three hidden neurons and one output starts from fresh random weights.
    /// </summary>

    public class HyperplaneTaskSource : IOptimizerTaskSource
    {
        private const int ExampleCount = 40;
        private static readonly int[] _layerSizes = { 2, 3, 1 };
        private readonly IWeightSnapshotter _snapshotter;

        // ----------------------------------------------------
        /// <summary>
        ///     Creates the source.
        /// </summary>
        /// <param name="snapshotter">
        ///     Copies a new network's starting weights out as a snapshot.
        /// </param>

        public HyperplaneTaskSource(IWeightSnapshotter snapshotter)
        {
            ArgumentNullException.ThrowIfNull(snapshotter);

            _snapshotter = snapshotter;
        }

        // ----------------------------------------------------
        public IReadOnlyList<OptimizerTask> Create(Random random, int count)
        {
            ArgumentNullException.ThrowIfNull(random);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

            var retVal = new List<OptimizerTask>();

            for(var task = 0; task < count; task++)
            {
                var angle = random.NextDouble() * 2.0 * Math.PI;
                var directionX = Math.Cos(angle);
                var directionY = Math.Sin(angle);
                var threshold = 0.8 * (0.3 + 0.4 * random.NextDouble()) * (directionX + directionY);
                var samples = new List<TrainingSample>();

                for(var i = 0; i < ExampleCount; i++)
                {
                    var x = random.NextDouble();
                    var y = random.NextDouble();

                    samples.Add(new TrainingSample(new[] { x, y }, new[] { x * directionX + y * directionY > threshold ? 1.0 : 0.0 }));
                }

                var network = new NeuralNetwork(_layerSizes, new SigmoidActivation(), new RandomWeightInitializer(random));

                retVal.Add(new OptimizerTask(samples, _snapshotter.Capture(network), _layerSizes));
            }

            return retVal;
        }
    }
}
