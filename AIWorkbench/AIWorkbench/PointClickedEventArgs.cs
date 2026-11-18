#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Describes where on the map the user clicked, as a point
    ///     on the plane rather than as screen pixels.
    /// </summary>

    public class PointClickedEventArgs : EventArgs
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates the event data.
        /// </summary>
        /// <param name="x">
        ///     The horizontal position, from -1 (left) to 1 (right).
        /// </param>
        /// <param name="y">
        ///     The vertical position, from -1 (bottom) to 1 (top).
        /// </param>

        public PointClickedEventArgs(double x, double y)
        {
            X = x;
            Y = y;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the horizontal position, from -1 to 1.
        /// </summary>

        public double X { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Gets the vertical position, from -1 to 1.
        /// </summary>

        public double Y { get; }
    }
}
