#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     The task "is the first number larger than the second?". Each example is a point in
    ///     the unit square, and the answer is 1 where the first coordinate is larger and 0 where
    ///     it is not. The dividing line is the diagonal.
    /// </summary>

    public class FirstIsLargerTaskSource : IForecastTaskSource
    {
        private const int ExampleCount = 40;

        // ----------------------------------------------------
        public IReadOnlyList<TrainingSample> Create(Random random)
        {
            ArgumentNullException.ThrowIfNull(random);

            var retVal = new List<TrainingSample>();

            for(var i = 0; i < ExampleCount; i++)
            {
                var first = random.NextDouble();
                var second = random.NextDouble();

                retVal.Add(new TrainingSample(new[] { first, second }, new[] { first > second ? 1.0 : 0.0 }));
            }

            return retVal;
        }
    }
}
