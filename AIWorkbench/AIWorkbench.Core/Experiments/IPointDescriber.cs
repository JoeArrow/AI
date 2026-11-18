#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Describes one taught point in words: where it is, what the correct
    ///     answer is, and what the network currently says about it.
    /// </summary>

    public interface IPointDescriber
    {
        // ------------------------------------------------
        /// <summary>
        ///     Describes a taught point.
        /// </summary>
        /// <param name="sample">
        ///     The taught point, with two inputs (x and y).
        /// </param>
        /// <param name="network">
        ///     The network to ask about the point.
        /// </param>
        /// <param name="classNames">
        ///     The names of the categories, in output order. A category with
        ///     no name is shown as "Category" and its number.
        /// </param>
        /// <returns>
        ///     A few lines of text.
        /// </returns>

        string Describe(TrainingSample sample, INeuralNetwork network, IReadOnlyList<string> classNames);
    }
}
