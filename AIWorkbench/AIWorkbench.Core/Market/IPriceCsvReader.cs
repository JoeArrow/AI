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
    ///     Reads a file of daily stock prices.
    /// </summary>

    public interface IPriceCsvReader
    {
        // ------------------------------------------------
        /// <summary>
        ///     Reads daily prices from comma-separated text. The first line
        ///     names the columns: Date, Open, High, Low, Close and Volume, in
        ///     any order, with extra columns (such as "Adj Close") ignored.
        ///     Dates may be 2024-03-05 or 3/5/2024. Prices may carry a dollar
        ///     sign and numbers may carry thousands commas inside quotes.
        /// </summary>
        /// <param name="stream">
        ///     The stream to read. It is left open.
        /// </param>
        /// <returns>
        ///     The days, oldest first, whatever order the file had.
        /// </returns>
        /// <exception cref="InvalidDataException">
        ///     A column is missing, a value cannot be read, or a date appears
        ///     twice. The message names the line.
        /// </exception>

        IReadOnlyList<PriceBar> Read(Stream stream);
    }
}
