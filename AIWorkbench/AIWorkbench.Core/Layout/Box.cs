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
    ///     A rectangle on the screen, in pixels: where its left and top edges
    ///     are, and how wide and tall it is. The core uses it to work out where
    ///     windows go without needing any drawing library.
    /// </summary>
    /// <param name="Left">
    ///     The x position of the left edge.
    /// </param>
    /// <param name="Top">
    ///     The y position of the top edge.
    /// </param>
    /// <param name="Width">
    ///     The width.
    /// </param>
    /// <param name="Height">
    ///     The height.
    /// </param>

    public readonly record struct Box(int Left, int Top, int Width, int Height)
    {
        // ------------------------------------------------
        /// <summary>
        ///     The x position just past the right edge.
        /// </summary>

        public int Right => Left + Width;

        // ------------------------------------------------
        /// <summary>
        ///     The y position just past the bottom edge.
        /// </summary>

        public int Bottom => Top + Height;
    }
}
