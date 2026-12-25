#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     How one optimizer did on new problems across several runs of the experiment, each with its own seed.
    /// </summary>

    public class OptimizerSeedSummary
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the summary.
        /// </summary>
        /// <param name="name">
        ///     The optimizer's name.
        /// </param>
        /// <param name="testLosses">
        ///     The error on new problems in each run. There must be at least one.
        /// </param>
        /// <param name="wins">
        ///     In how many runs this optimizer had the lowest error of all. It cannot be more than the
        ///     number of runs.
        /// </param>

        public OptimizerSeedSummary(string name, IReadOnlyList<double> testLosses, int wins)
        {
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(testLosses);

            if(testLosses.Count == 0)
            {
                throw new ArgumentException("At least one run is required.", nameof(testLosses));
            }

            ArgumentOutOfRangeException.ThrowIfNegative(wins);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(wins, testLosses.Count);

            Name = name;
            TestLosses = testLosses.ToList();
            Wins = wins;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the optimizer's name.
        /// </summary>

        public string Name { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error on new problems in each run.
        /// </summary>

        public IReadOnlyList<double> TestLosses { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets in how many runs this optimizer had the lowest error of all.
        /// </summary>

        public int Wins { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the average error across the runs.
        /// </summary>

        public double Mean => TestLosses.Average();

        // ----------------------------------------------------
        /// <summary>
        ///     Gets how much the error varied from run to run (the sample standard deviation). It is 0
        ///     when there was only one run.
        /// </summary>

        public double StandardDeviation
        {
            get
            {
                if(TestLosses.Count == 1)
                {
                    return 0.0;
                }

                var mean = Mean;

                return Math.Sqrt(TestLosses.Sum(loss => (loss - mean) * (loss - mean)) / (TestLosses.Count - 1));
            }
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the lowest error in any run.
        /// </summary>

        public double Lowest => TestLosses.Min();

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the highest error in any run.
        /// </summary>

        public double Highest => TestLosses.Max();
    }
}
