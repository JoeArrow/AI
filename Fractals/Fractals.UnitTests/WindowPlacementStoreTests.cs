#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fractals.UnitTests;

// --------------------------------------------------------

[TestClass]
public class WindowPlacementStoreTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void SaveThenLoad_ReturnsSamePlacement()
    {
        // -------
        // Arrange


        var folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var sut = new WindowPlacementStore(Path.Combine(folder, "window.json"));
        var expected = new WindowPlacement(1, 2, 300, 400, true);

        // ---
        // Act


        sut.Save(expected);
        var result = sut.Load();
        Directory.Delete(folder, true);

        // ------
        // Assert


        Assert.AreEqual(expected, result);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Load_MissingOrCorruptFile_ReturnsNull()
    {
        // -------
        // Arrange


        var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var sut = new WindowPlacementStore(path);

        // ---
        // Act


        var missing = sut.Load();
        File.WriteAllText(path, "not json");
        var corrupt = sut.Load();
        File.Delete(path);

        // ------
        // Assert


        Assert.IsNull(missing);
        Assert.IsNull(corrupt);
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(10,    10,    100, true)]
    [DataRow(5000,  10,    100, false)]
    [DataRow(10,    5000,  100, false)]
    [DataRow(-500,  10,    100, false)]
    [DataRow(10,    -500,  100, false)]
    [DataRow(10,    10,    0,   false)]
    public void IsOnScreen_ChecksForOverlap(double left, double top, double size, bool expected)
    {
        // -------
        // Arrange


        var sut = new WindowPlacementStore("window.json");

        // ---
        // Act


        var result = sut.IsOnScreen(new WindowPlacement(left, top, size, size, false), 0, 0, 1920, 1080);

        // ------
        // Assert


        Assert.AreEqual(expected, result);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void InvalidArguments_Throw()
    {
        // -------
        // Arrange


        var sut = new WindowPlacementStore("window.json");

        // ------------
        // Act & Assert


        Assert.ThrowsExactly<ArgumentNullException>(() => sut.Save(null!));
        Assert.ThrowsExactly<ArgumentException>(() => new WindowPlacementStore(" "));
        Assert.ThrowsExactly<ArgumentNullException>(() => sut.IsOnScreen(null!, 0, 0, 1, 1));
    }
}
