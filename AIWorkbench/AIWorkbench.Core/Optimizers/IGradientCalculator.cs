#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Works out which way, and how steeply, a network's error rises as each weight grows.
    /// </summary>

    public interface IGradientCalculator
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Calculates the gradient of the average error over a set of examples. The gradient has
        ///     one number for each weight and bias, in the order the weight snapshotter lists them.
        /// </summary>
        /// <param name="weights">
        ///     The network's weights and biases, as a snapshot.
        /// </param>
        /// <param name="layerSizes">
        ///     The size of the input, then of each layer after it.
        /// </param>
        /// <param name="samples">
        ///     The examples the error is averaged over.
        /// </param>
        /// <returns>
        ///     The gradient.
        /// </returns>

        double[] Calculate(double[] weights, IReadOnlyList<int> layerSizes, IReadOnlyList<TrainingSample> samples);
    }
}
