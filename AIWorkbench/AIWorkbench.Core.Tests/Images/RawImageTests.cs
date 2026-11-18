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
    ///     Tests the RawImage class.
    /// </summary>

    [TestClass]
    public class RawImageTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresWidthHeightAndPixels()
        {
            // -------
            // Arrange

            var rgb = new byte[2 * 3 * 3];

            // ---
            // Act

            var image = new RawImage(2, 3, rgb);

            // ------
            // Assert

            Assert.AreEqual(2, image.Width);
            Assert.AreEqual(3, image.Height);
            Assert.AreSame(rgb, image.Rgb);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_WidthBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RawImage(0, 1, new byte[0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_HeightBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RawImage(1, 0, new byte[0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullPixels_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new RawImage(1, 1, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_WrongPixelCount_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new RawImage(2, 2, new byte[11]));
        }
    }
}
