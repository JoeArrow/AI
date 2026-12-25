#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fractals.UnitTests;

// --------------------------------------------------------

[TestClass]
public class PaletteTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void ColorFor_InsidePoint_IsBlack()
    {
        // ---
        // Act


        var result = new Palette().ColorFor(new FractalSample(-1, 0));

        // ------
        // Assert


        Assert.AreEqual(Palette.Inside, result);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void ColorFor_DifferentBands_Differ()
    {
        // -------
        // Arrange


        var sut = new Palette();

        // ---
        // Act


        var first = sut.ColorFor(new FractalSample(5, 0));
        var second = sut.ColorFor(new FractalSample(5, 1));

        // ------
        // Assert


        Assert.AreNotEqual(first, second);
        Assert.AreEqual(Palette.Inside, first & Palette.Inside);
    }
}
