#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Scaling
{
    // ----------------------------------------------------
    /// <summary>
    ///     Rescales rows of numbers using an average and a spread for each
    ///     position. Build one from training data with Fit, or restore one
    ///     from saved averages and spreads.
    /// </summary>

    public class Standardizer : IStandardizer
    {
        private const double MinimumSpread = 1e-12;
        private readonly double[] _means;
        private readonly double[] _spreads;

        // ------------------------------------------------
        /// <summary>
        ///     Restores a standardizer from averages and spreads worked out
        ///     earlier.
        /// </summary>
        /// <param name="means">
        ///     The average of each position. At least one, all real numbers.
        /// </param>
        /// <param name="standardDeviations">
        ///     The spread of each position. As many as the averages, each
        ///     above zero.
        /// </param>

        public Standardizer(double[] means, double[] standardDeviations)
        {
            ArgumentNullException.ThrowIfNull(means);
            ArgumentNullException.ThrowIfNull(standardDeviations);

            if(means.Length == 0 || means.Length != standardDeviations.Length)
            {
                throw new ArgumentException("There must be at least one position, with a mean and a spread for each.");
            }

            if(means.Any(m => double.IsNaN(m) || double.IsInfinity(m)) || standardDeviations.Any(s => double.IsNaN(s) || double.IsInfinity(s) || s <= 0))
            {
                throw new ArgumentException("Means must be real numbers and spreads must be real numbers above zero.");
            }

            _means = (double[])means.Clone();
            _spreads = (double[])standardDeviations.Clone();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Works out the average and spread of every position in a set
        ///     of rows. A position whose values never change gets a spread
        ///     of 1, so scaling it cannot divide by zero.
        /// </summary>
        /// <param name="rows">
        ///     At least one row. Every row must have the same number of
        ///     values, and at least one.
        /// </param>
        /// <returns>
        ///     A standardizer for that data.
        /// </returns>

        public static Standardizer Fit(IReadOnlyList<double[]> rows)
        {
            ArgumentNullException.ThrowIfNull(rows);

            if(rows.Count == 0)
            {
                throw new ArgumentException("At least one row is needed.", nameof(rows));
            }

            var count = rows[0]?.Length ?? 0;

            if(count == 0 || rows.Any(r => r == null || r.Length != count))
            {
                throw new ArgumentException("Every row must have the same, non-zero number of values.", nameof(rows));
            }

            var means = new double[count];
            var spreads = new double[count];

            for(var i = 0; i < count; i++)
            {
                means[i] = rows.Average(r => r[i]);

                var mean = means[i];
                var spread = Math.Sqrt(rows.Average(r => (r[i] - mean) * (r[i] - mean)));

                spreads[i] = spread < MinimumSpread ? 1.0 : spread;
            }

            return new Standardizer(means, spreads);
        }

        // ------------------------------------------------
        /// <summary>
        ///     How many numbers make up one row.
        /// </summary>

        public int Count => _means.Length;

        // ------------------------------------------------
        /// <summary>
        ///     The average of each position.
        /// </summary>

        public IReadOnlyList<double> Means => _means;

        // ------------------------------------------------
        /// <summary>
        ///     The spread of each position.
        /// </summary>

        public IReadOnlyList<double> StandardDeviations => _spreads;

        // ------------------------------------------------
        /// <summary>
        ///     Converts real values to scaled ones.
        /// </summary>

        public double[] Transform(double[] values)
        {
            RequireCount(values);

            var retVal = new double[Count];

            for(var i = 0; i < Count; i++)
            {
                retVal[i] = (values[i] - _means[i]) / _spreads[i];
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Converts scaled values back to real ones.
        /// </summary>

        public double[] Inverse(double[] values)
        {
            RequireCount(values);

            var retVal = new double[Count];

            for(var i = 0; i < Count; i++)
            {
                retVal[i] = values[i] * _spreads[i] + _means[i];
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Rejects a row of the wrong length.
        /// </summary>

        private void RequireCount(double[] values)
        {
            ArgumentNullException.ThrowIfNull(values);

            if(values.Length != Count)
            {
                throw new ArgumentException($"Expected {Count} values but received {values.Length}.", nameof(values));
            }
        }
    }
}
