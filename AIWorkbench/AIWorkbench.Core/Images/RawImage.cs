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
        ///     Builds a picture from the pixel layout used by Windows bitmaps:
        ///     blue, green, red for each pixel, with every row padded out to
        ///     a "stride" of bytes. The padding is dropped and the colours are
        ///     put in red, green, blue order.
        /// </summary>
        /// <param name="width">
        ///     The width in pixels. Must be at least 1.
        /// </param>
        /// <param name="height">
        ///     The height in pixels. Must be at least 1.
        /// </param>
        /// <param name="stride">
        ///     The number of bytes from the start of one row to the next. Must
        ///     be at least width * 3.
        /// </param>
        /// <param name="bgr">
        ///     The bitmap bytes. There must be at least stride * height.
        /// </param>
        /// <returns>
        ///     The picture.
        /// </returns>

        public static RawImage FromBgr(int width, int height, int stride, byte[] bgr)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(stride, width * 3);
            ArgumentNullException.ThrowIfNull(bgr);

            if(bgr.Length < stride * height)
            {
                throw new ArgumentException("The bitmap data is shorter than stride * height.", nameof(bgr));
            }

            var rgb = new byte[width * height * 3];

            for(var y = 0; y < height; y++)
            {
                for(var x = 0; x < width; x++)
                {
                    var from = y * stride + x * 3;
                    var to = (y * width + x) * 3;

                    rgb[to] = bgr[from + 2];
                    rgb[to + 1] = bgr[from + 1];
                    rgb[to + 2] = bgr[from];
                }
            }

            return new RawImage(width, height, rgb);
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
