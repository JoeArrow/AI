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
    ///     Works out where a helper window should appear next to the main one.
    /// </summary>

    public interface IWindowPlacer
    {
        // ------------------------------------------------
        /// <summary>
        ///     Places a window directly to the right of the owner, with their
        ///     tops level. If it will not fit on the screen there, it goes to
        ///     the left of the owner instead. If it fits on neither side it
        ///     is pushed as far into the screen as it can go.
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

        Box PlaceBeside(Box owner, int width, int height, Box area);
    }
}
