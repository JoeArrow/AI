#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forgetting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Measures how often a network puts points in the right category.
    /// </summary>

    public interface IClassificationAccuracy
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Works out the share of the samples the network classifies correctly. A sample's right
        ///     category is the one with the largest target. A network with more outputs than a sample has
        ///     targets is judged on the same terms, so an output the sample never knew about counts as a
        ///     wrong answer.
        /// </summary>
        /// <param name="network">
        ///     The network to test.
        /// </param>
        /// <param name="samples">
        ///     The samples to test it on. There must be at least one.
        /// </param>
        /// <returns>
        ///     A number from 0 (none right) to 1 (all right).
        /// </returns>

        double Measure(INeuralNetwork network, IReadOnlyList<TrainingSample> samples);
    }
}
