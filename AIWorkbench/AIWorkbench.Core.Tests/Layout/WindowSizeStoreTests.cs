#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text;
using System.Text.Json;

using AIWorkbench.Core.Layout;

namespace AIWorkbench.Core.Tests.Layout
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WindowSizeStore class.
    /// </summary>

    [TestClass]
    public class WindowSizeStoreTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void TryGetSize_NothingRemembered_ReturnsFalse()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ---
            // Act

            var found = store.TryGetSize("Help.md", out var width, out var height);

            // ------
            // Assert

            Assert.IsFalse(found);
            Assert.AreEqual(0, width);
            Assert.AreEqual(0, height);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TryGetSize_NullKey_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => store.TryGetSize(null!, out _, out _));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_ThenTryGetSize_ReturnsIt()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ---
            // Act

            store.SetSize("Help.md", 700, 500);

            var found = store.TryGetSize("Help.md", out var width, out var height);

            // ------
            // Assert

            Assert.IsTrue(found);
            Assert.AreEqual(700, width);
            Assert.AreEqual(500, height);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_SecondTime_ReplacesTheFirst()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            store.SetSize("Help.md", 700, 500);

            // ---
            // Act

            store.SetSize("Help.md", 800, 600);

            store.TryGetSize("Help.md", out var width, out var height);

            // ------
            // Assert

            Assert.AreEqual(800, width);
            Assert.AreEqual(600, height);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_KeepsEachWindowSeparate()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ---
            // Act

            store.SetSize("Help.md", 700, 500);
            store.SetSize("AboutData.md", 400, 300);

            store.TryGetSize("AboutData.md", out var width, out var height);

            // ------
            // Assert

            Assert.AreEqual(400, width);
            Assert.AreEqual(300, height);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_BlankKey_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => store.SetSize(" ", 10, 10));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_WidthBelowOne_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => store.SetSize("a", 0, 10));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SetSize_HeightBelowOne_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => store.SetSize("a", 10, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullStream_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => store.Save(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => store.Load(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SaveThenLoad_RestoresTheSizes()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            IWindowSizeStore other = new WindowSizeStore();
            using var stream = new MemoryStream();
            store.SetSize("Help.md", 700, 500);
            store.SetSize("AboutData.md", 400, 300);

            // ---
            // Act

            store.Save(stream);

            stream.Position = 0;

            other.Load(stream);

            var helpFound = other.TryGetSize("Help.md", out var helpWidth, out var helpHeight);
            var aboutFound = other.TryGetSize("AboutData.md", out var aboutWidth, out var aboutHeight);

            // ------
            // Assert

            Assert.IsTrue(helpFound);
            Assert.IsTrue(aboutFound);
            Assert.AreEqual((700, 500), (helpWidth, helpHeight));
            Assert.AreEqual((400, 300), (aboutWidth, aboutHeight));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_ReplacesWhatWasThere()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            store.SetSize("Old", 10, 10);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"New\":[20,30]}"));

            // ---
            // Act

            store.Load(stream);

            var oldFound = store.TryGetSize("Old", out _, out _);
            var newFound = store.TryGetSize("New", out var width, out var height);

            // ------
            // Assert

            Assert.IsFalse(oldFound);
            Assert.IsTrue(newFound);
            Assert.AreEqual((20, 30), (width, height));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_JsonNull_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("null"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_EntryWithThreeNumbers_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"a\":[1,2,3]}"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_EntryWithZeroWidth_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"a\":[0,5]}"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullEntry_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"a\":null}"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_BlankName_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\" \":[5,5]}"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_MalformedJson_Throws()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{ not json"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<JsonException>(() => store.Load(stream));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_InvalidStream_KeepsTheSizesAlreadyHeld()
        {
            // -------
            // Arrange

            IWindowSizeStore store = new WindowSizeStore();
            store.SetSize("Help.md", 700, 500);
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"a\":[0,5]}"));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => store.Load(stream));

            var found = store.TryGetSize("Help.md", out var width, out _);

            Assert.IsTrue(found);
            Assert.AreEqual(700, width);
        }
    }
}
