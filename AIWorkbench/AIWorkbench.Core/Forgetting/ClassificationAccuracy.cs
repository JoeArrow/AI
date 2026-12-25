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

    public class ClassificationAccuracy : IClassificationAccuracy
    {
        // ----------------------------------------------------
        public double Measure(INeuralNetwork network, IReadOnlyList<TrainingSample> samples)
        {
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(samples);

            if(samples.Count == 0)
            {
                throw new ArgumentException("At least one sample is required.", nameof(samples));
            }

            var right = 0;

            foreach(var sample in samples)
            {
                if(network.Classify(sample.Inputs) == CategoryOf(sample))
                {
                    right++;
                }
            }

            return (double)right / samples.Count;
        }

        // ----------------------------------------------------
        private static int CategoryOf(TrainingSample sample)
        {
            var retVal = 0;

            for(var i = 1; i < sample.Targets.Length; i++)
            {
                if(sample.Targets[i] > sample.Targets[retVal])
                {
                    retVal = i;
                }
            }

            return retVal;
        }
    }
}
