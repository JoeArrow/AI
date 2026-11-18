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
    ///     Keeps every sample in memory and hands back a random selection
    ///     of them on request.
    /// </summary>

    public class SampleMemory : ISampleMemory
    {
        private readonly Random _random;
        private readonly List<TrainingSample> _samples = new List<TrainingSample>();

        // ------------------------------------------------
        /// <summary>
        ///     Creates an empty memory.
        /// </summary>
        /// <param name="random">
        ///     Chooses which samples to return. Supply a seeded
        ///     generator for repeatable results.
        /// </param>

        public SampleMemory(Random random)
        {
            ArgumentNullException.ThrowIfNull(random);

            _random = random;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the number of remembered samples.
        /// </summary>

        public int Count => _samples.Count;

        // ------------------------------------------------
        /// <summary>
        ///     Gets every remembered sample, in the order they were remembered.
        /// </summary>

        public IReadOnlyList<TrainingSample> Samples => _samples;

        // ------------------------------------------------
        /// <summary>
        ///     Remembers a sample.
        /// </summary>
        /// <param name="sample">
        ///     The sample to remember.
        /// </param>

        public void Add(TrainingSample sample)
        {
            ArgumentNullException.ThrowIfNull(sample);

            _samples.Add(sample);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Picks remembered samples at random, without repeats.
        /// </summary>
        /// <param name="count">
        ///     How many to pick. If fewer are remembered, all are returned.
        /// </param>
        /// <returns>
        ///     The chosen samples.
        /// </returns>

        public IReadOnlyList<TrainingSample> Sample(int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            var retVal = new List<TrainingSample>();
            var candidates = new List<TrainingSample>(_samples);

            while(retVal.Count < count && candidates.Count > 0)
            {
                var index = _random.Next(candidates.Count);

                retVal.Add(candidates[index]);
                candidates.RemoveAt(index);
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gives every remembered sample one more target.
        /// </summary>

        public void AddClass()
        {
            for(var i = 0; i < _samples.Count; i++)
            {
                _samples[i] = _samples[i].WithAddedClass();
            }
        }
    }
}
