#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Layout
{
    // ----------------------------------------------------
    /// <summary>
    ///     Places a helper window beside the main window: to the right when
    ///     there is room, otherwise to the left.
    /// </summary>

    public class WindowPlacer : IWindowPlacer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Places a window beside the owner.
        /// </summary>
        /// <param name="owner">
        ///     The main window.
        /// </param>
        /// <param name="width">
        ///     The width of the window to place.
        /// </param>
        /// <param name="height">
        ///     The height of the window to place.
        /// </param>
        /// <param name="area">
        ///     The usable part of the screen.
        /// </param>
        /// <returns>
        ///     The window's position and size.
        /// </returns>

        public Box PlaceBeside(Box owner, int width, int height, Box area)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);

            var left = owner.Right + width <= area.Right ? owner.Right : owner.Left - width;

            left = Math.Max(area.Left, Math.Min(left, area.Right - width));

            var top = Math.Max(area.Top, Math.Min(owner.Top, area.Bottom - height));

            return new Box(left, top, width, height);
        }
    }
}
