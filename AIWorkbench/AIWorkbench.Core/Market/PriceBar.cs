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
    ///     One trading day of a stock: the day, the four prices (open, high,
    ///     low, close) and how many shares changed hands.
    /// </summary>

    public class PriceBar
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a trading day.
        /// </summary>
        /// <param name="date">
        ///     The day.
        /// </param>
        /// <param name="open">
        ///     The first price of the day. Must be above zero.
        /// </param>
        /// <param name="high">
        ///     The highest price. Must be above zero.
        /// </param>
        /// <param name="low">
        ///     The lowest price. Must be above zero.
        /// </param>
        /// <param name="close">
        ///     The last price of the day. Must be above zero.
        /// </param>
        /// <param name="volume">
        ///     The number of shares traded. Must not be negative.
        /// </param>

        public PriceBar(DateOnly date, double open, double high, double low, double close, double volume)
        {
            RequirePositive(open, nameof(open));
            RequirePositive(high, nameof(high));
            RequirePositive(low, nameof(low));
            RequirePositive(close, nameof(close));

            if(double.IsNaN(volume) || double.IsInfinity(volume) || volume < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(volume), "The volume must be a number that is not negative.");
            }

            Date = date;
            Open = open;
            High = high;
            Low = low;
            Close = close;
            Volume = volume;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The day.
        /// </summary>

        public DateOnly Date { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The first price of the day.
        /// </summary>

        public double Open { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The highest price of the day.
        /// </summary>

        public double High { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The lowest price of the day.
        /// </summary>

        public double Low { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The last price of the day.
        /// </summary>

        public double Close { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The number of shares traded.
        /// </summary>

        public double Volume { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Rejects a price that is not a number above zero.
        /// </summary>

        private static void RequirePositive(double price, string name)
        {
            if(double.IsNaN(price) || double.IsInfinity(price) || price <= 0)
            {
                throw new ArgumentOutOfRangeException(name, "A price must be a number above zero.");
            }
        }
    }
}
