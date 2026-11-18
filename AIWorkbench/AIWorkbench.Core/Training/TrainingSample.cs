#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     One example to learn from: the inputs, and the outputs the
    ///     network should produce for them. A "miss" becomes a new
    ///     training sample once the correct answer is known.
    /// </summary>

    public class TrainingSample
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a training sample. The arrays are copied.
        /// </summary>
        /// <param name="inputs">
        ///     The values given to the network.
        /// </param>
        /// <param name="targets">
        ///     The values the network should produce.
        /// </param>

        public TrainingSample(double[] inputs, double[] targets)
        {
            ArgumentNullException.ThrowIfNull(inputs);
            ArgumentNullException.ThrowIfNull(targets);

            if(inputs.Length == 0)
            {
                throw new ArgumentException("At least one input is required.", nameof(inputs));
            }

            if(targets.Length == 0)
            {
                throw new ArgumentException("At least one target is required.", nameof(targets));
            }

            Inputs = (double[])inputs.Clone();
            Targets = (double[])targets.Clone();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the values given to the network.
        /// </summary>

        public double[] Inputs { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the values the network should produce.
        /// </summary>

        public double[] Targets { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Creates a sample for a classifier. The target is "one-hot":
        ///     1 for the correct category and 0 for every other one.
        /// </summary>
        /// <param name="inputs">
        ///     The values given to the network.
        /// </param>
        /// <param name="classIndex">
        ///     The zero-based index of the correct category.
        /// </param>
        /// <param name="classCount">
        ///     The number of categories the network can choose from.
        /// </param>
        /// <returns>
        ///     The training sample.
        /// </returns>

        public static TrainingSample ForClass(double[] inputs, int classIndex, int classCount)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(classCount);
            ArgumentOutOfRangeException.ThrowIfNegative(classIndex);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(classIndex, classCount);

            var targets = new double[classCount];

            targets[classIndex] = 1.0;

            return new TrainingSample(inputs, targets);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Creates a copy with one more target, set to zero. When a
        ///     network gains a new possible answer, older samples describe
        ///     it as "not this one".
        /// </summary>
        /// <returns>
        ///     The longer sample.
        /// </returns>

        public TrainingSample WithAddedClass()
        {
            var longer = new double[Targets.Length + 1];

            Array.Copy(Targets, longer, Targets.Length);

            return new TrainingSample(Inputs, longer);
        }
    }
}
