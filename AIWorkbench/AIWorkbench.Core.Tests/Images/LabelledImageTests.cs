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
    ///     Tests the LabelledImage class.
    /// </summary>

    [TestClass]
    public class LabelledImageTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresImageAndCategory()
        {
            // -------
            // Arrange

            var image = new RawImage(1, 1, new byte[3]);

            // ---
            // Act

            var example = new LabelledImage(image, "red");

            // ------
            // Assert

            Assert.AreSame(image, example.Image);
            Assert.AreEqual("red", example.Category);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullImage_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LabelledImage(null!, "red"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullCategory_Throws()
        {
            // -------
            // Arrange

            var image = new RawImage(1, 1, new byte[3]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new LabelledImage(image, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BlankCategory_Throws()
        {
            // -------
            // Arrange

            var image = new RawImage(1, 1, new byte[3]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new LabelledImage(image, "  "));
        }
    }
}
