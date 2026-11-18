#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     A picture as plain numbers: a width, a height, and three bytes
    ///     (red, green, blue) for every pixel, row by row from the top left.
    ///     Keeping it this simple means the core needs no imaging library.
    /// </summary>

    public class RawImage
    {
        // ------------------------------------------------
        /// <summary>
        ///     Creates a picture from its pixels.
        /// </summary>
        /// <param name="width">
        ///     The width in pixels. Must be at least 1.
        /// </param>
        /// <param name="height">
        ///     The height in pixels. Must be at least 1.
        /// </param>
        /// <param name="rgb">
        ///     Three bytes per pixel, so width * height * 3 bytes in all.
        /// </param>

        public RawImage(int width, int height, byte[] rgb)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
            ArgumentNullException.ThrowIfNull(rgb);

            if(rgb.Length != width * height * 3)
            {
                throw new ArgumentException("The pixel data must hold three bytes for every pixel.", nameof(rgb));
            }

            Width = width;
            Height = height;
            Rgb = rgb;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The width in pixels.
        /// </summary>

        public int Width { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The height in pixels.
        /// </summary>

        public int Height { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The pixel bytes: red, green, blue for each pixel in turn.
        /// </summary>

        public byte[] Rgb { get; }
    }
}
