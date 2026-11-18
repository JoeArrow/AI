#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

using AIWorkbench.Core.Images;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Reads picture files for the image lab. The picture is shrunk to a
    ///     small square first (32 x 32), because the feature extractor only
    ///     keeps a coarse colour grid anyway, and a small picture is quick to
    ///     read. The shrinking squashes the picture to a square; nothing is
    ///     cropped.
    /// </summary>

    internal static class BitmapConverter
    {
        private const int Size = 32;

        // ------------------------------------------------
        /// <summary>
        ///     Reads a picture file as a small RawImage. The file is closed
        ///     again straight away, so it is never locked.
        /// </summary>
        /// <param name="path">
        ///     The picture file.
        /// </param>
        /// <returns>
        ///     The shrunken picture.
        /// </returns>

        public static RawImage Load(string path)
        {
            using var stream = File.OpenRead(path);
            using var original = Image.FromStream(stream);
            using var small = new Bitmap(Size, Size, PixelFormat.Format24bppRgb);

            using(var graphics = Graphics.FromImage(small))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(original, 0, 0, Size, Size);
            }

            var area = new Rectangle(0, 0, Size, Size);
            var data = small.LockBits(area, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            try
            {
                var bytes = new byte[data.Stride * Size];

                Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);

                return RawImage.FromBgr(Size, Size, data.Stride, bytes);
            }
            finally
            {
                small.UnlockBits(data);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a picture file for display, without keeping the file open.
        /// </summary>
        /// <param name="path">
        ///     The picture file.
        /// </param>
        /// <returns>
        ///     A bitmap the caller must dispose.
        /// </returns>

        public static Bitmap LoadForDisplay(string path)
        {
            using var stream = File.OpenRead(path);
            using var original = Image.FromStream(stream);

            return new Bitmap(original);
        }
    }
}
