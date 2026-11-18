#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Images;

namespace AIWorkbench.Core.Tests.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PixelGridFeatureExtractor class.
    /// </summary>

    [TestClass]
    public class PixelGridFeatureExtractorTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_GridSizeBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PixelGridFeatureExtractor(0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FeatureCount_IsThreePerCell()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(4);

            // ---
            // Act

            var count = extractor.FeatureCount;

            // ------
            // Assert

            Assert.AreEqual(48, count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_NullImage_Throws()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => extractor.Extract(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_ImageSmallerThanGrid_Throws()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(3);
            var image = new RawImage(2, 5, Enumerable.Repeat(new byte[] { 0, 0, 0 }, 10).SelectMany(p => p).ToArray());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => extractor.Extract(image));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_ImageShorterThanGrid_Throws()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(3);
            var image = new RawImage(5, 2, Enumerable.Repeat(new byte[] { 0, 0, 0 }, 10).SelectMany(p => p).ToArray());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => extractor.Extract(image));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_SolidRedImage_GivesRedInEveryCell()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(2);
            var image = new RawImage(4, 4, Enumerable.Repeat(new byte[] { 255, 0, 0 }, 16).SelectMany(p => p).ToArray());

            // ---
            // Act

            var features = extractor.Extract(image);

            // ------
            // Assert

            Assert.HasCount(12, features);

            for(var cell = 0; cell < 4; cell++)
            {
                Assert.AreEqual(1.0, features[cell * 3 + 0], 1e-9);
                Assert.AreEqual(0.0, features[cell * 3 + 1], 1e-9);
                Assert.AreEqual(0.0, features[cell * 3 + 2], 1e-9);
            }
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_EachPixelItsOwnCell_ReadsRowByRow()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(2);
            byte[] rgb = [255, 0, 0,   0, 255, 0,
                          0, 0, 255,   255, 255, 255];
            var image = new RawImage(2, 2, rgb);

            // ---
            // Act

            var features = extractor.Extract(image);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 0.0, 0.0,   0.0, 1.0, 0.0,   0.0, 0.0, 1.0,   1.0, 1.0, 1.0 }, features);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_OneCellOverSeveralPixels_AveragesThem()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(1);
            byte[] rgb = [0, 0, 0,   255, 255, 255];
            var image = new RawImage(2, 1, rgb);

            // ---
            // Act

            var features = extractor.Extract(image);

            // ------
            // Assert

            Assert.AreEqual(0.5, features[0], 1e-9);
            Assert.AreEqual(0.5, features[1], 1e-9);
            Assert.AreEqual(0.5, features[2], 1e-9);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Extract_PictureNotDivisibleByGrid_StillCoversEveryPixel()
        {
            // -------
            // Arrange

            IFeatureExtractor extractor = new PixelGridFeatureExtractor(2);
            var image = new RawImage(5, 3, Enumerable.Repeat(new byte[] { 51, 102, 255 }, 15).SelectMany(p => p).ToArray());

            // ---
            // Act

            var features = extractor.Extract(image);

            // ------
            // Assert

            for(var cell = 0; cell < 4; cell++)
            {
                Assert.AreEqual(0.2, features[cell * 3 + 0], 1e-9);
                Assert.AreEqual(0.4, features[cell * 3 + 1], 1e-9);
                Assert.AreEqual(1.0, features[cell * 3 + 2], 1e-9);
            }
        }
    }
}
