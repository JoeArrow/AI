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

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_DropsPaddingAndSwapsToRgb()
        {
            // -------
            // Arrange

            // Two pixels per row, stride 8 (two bytes of padding), two rows.
            byte[] bgr = [10, 20, 30,   40, 50, 60,   0, 0,
                          70, 80, 90,   100, 110, 120,   0, 0];

            // ---
            // Act

            var image = RawImage.FromBgr(2, 2, 8, bgr);

            // ------
            // Assert

            Assert.AreEqual(2, image.Width);
            Assert.AreEqual(2, image.Height);
            CollectionAssert.AreEqual(new byte[] { 30, 20, 10,   60, 50, 40,   90, 80, 70,   120, 110, 100 }, image.Rgb);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_WidthBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RawImage.FromBgr(0, 1, 3, new byte[3]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_HeightBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RawImage.FromBgr(1, 0, 3, new byte[3]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_StrideTooSmall_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RawImage.FromBgr(2, 1, 5, new byte[6]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_NullBytes_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => RawImage.FromBgr(1, 1, 3, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FromBgr_DataTooShort_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => RawImage.FromBgr(1, 2, 4, new byte[7]));
        }
    }
}
