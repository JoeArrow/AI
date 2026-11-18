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
    ///     A simple, fully visible feature extractor. It lays a square grid
    ///     over the picture and, for every cell, averages the red, green and
    ///     blue values. A 4 x 4 grid gives 48 numbers: a tiny colour thumbnail.
    ///     It can tell a red picture from a blue one, but not a cat from a dog.
    /// </summary>

    public class PixelGridFeatureExtractor : IFeatureExtractor
    {
        private readonly int _gridSize;

        // ------------------------------------------------
        /// <summary>
        ///     Creates an extractor.
        /// </summary>
        /// <param name="gridSize">
        ///     The number of cells along each side. Must be at least 1.
        /// </param>

        public PixelGridFeatureExtractor(int gridSize)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(gridSize, 1);

            _gridSize = gridSize;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Three numbers (red, green, blue) for every cell.
        /// </summary>

        public int FeatureCount => _gridSize * _gridSize * 3;

        // ------------------------------------------------
        /// <summary>
        ///     Averages the colour of each grid cell.
        /// </summary>
        /// <param name="image">
        ///     The picture. It must be at least as wide and tall as the grid.
        /// </param>
        /// <returns>
        ///     The cell averages, row by row, each between 0 and 1.
        /// </returns>

        public double[] Extract(RawImage image)
        {
            ArgumentNullException.ThrowIfNull(image);

            if(image.Width < _gridSize || image.Height < _gridSize)
            {
                throw new ArgumentException("The picture is smaller than the grid.", nameof(image));
            }

            var retVal = new double[FeatureCount];

            for(var row = 0; row < _gridSize; row++)
            {
                for(var column = 0; column < _gridSize; column++)
                {
                    AverageCell(image, row, column, retVal);
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Averages one cell and stores its three numbers.
        /// </summary>

        private void AverageCell(RawImage image, int row, int column, double[] features)
        {
            var top = row * image.Height / _gridSize;
            var bottom = (row + 1) * image.Height / _gridSize;
            var left = column * image.Width / _gridSize;
            var right = (column + 1) * image.Width / _gridSize;
            var sums = new double[3];

            for(var y = top; y < bottom; y++)
            {
                for(var x = left; x < right; x++)
                {
                    var at = (y * image.Width + x) * 3;

                    for(var channel = 0; channel < 3; channel++)
                    {
                        sums[channel] += image.Rgb[at + channel];
                    }
                }
            }

            var pixels = (bottom - top) * (right - left);
            var start = (row * _gridSize + column) * 3;

            for(var channel = 0; channel < 3; channel++)
            {
                features[start + channel] = sums[channel] / pixels / 255.0;
            }
        }
    }
}
