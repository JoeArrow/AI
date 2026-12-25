#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;
using System.Text;

namespace AIWorkbench.Core.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Writes daily prices as CSV.
    /// </summary>

    public class PriceCsvWriter : IPriceCsvWriter
    {
        // ------------------------------------------------
        /// <summary>
        ///     Writes the days.
        /// </summary>

        public void Write(IReadOnlyList<PriceBar> bars, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(bars);
            ArgumentNullException.ThrowIfNull(stream);

            using var writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, leaveOpen: true);

            writer.WriteLine("Date,Open,High,Low,Close,Volume");

            foreach(var bar in bars)
            {
                writer.WriteLine(string.Join(",", bar.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Number(bar.Open), Number(bar.High), Number(bar.Low), Number(bar.Close), Number(bar.Volume)));
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Formats a number so that it reads back as exactly itself.
        /// </summary>

        private static string Number(double value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }
    }
}
