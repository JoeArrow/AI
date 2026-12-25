#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Writes daily prices as a CSV file that the price reader can read
    ///     back.
    /// </summary>

    public interface IPriceCsvWriter
    {
        // ------------------------------------------------
        /// <summary>
        ///     Writes a header line and one line per day: Date, Open, High,
        ///     Low, Close, Volume. Dates are written as yyyy-MM-dd and
        ///     numbers with a decimal point whatever the computer's language
        ///     settings. The stream is left open.
        /// </summary>
        /// <param name="bars">
        ///     The days to write, in the order to write them.
        /// </param>
        /// <param name="stream">
        ///     Where to write them.
        /// </param>

        void Write(IReadOnlyList<PriceBar> bars, Stream stream);
    }
}
