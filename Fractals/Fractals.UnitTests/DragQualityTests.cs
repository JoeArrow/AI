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
public class DragQualityTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void Report_SlowFrames_CoarsenUpToLimit()
    {
        // -------
        // Arrange


        var sut = new DragQuality();

        // ---
        // Act


        for(var i = 0; i < 5; i++)
        {
            sut.Report(TimeSpan.FromMilliseconds(200));
        }

        // ------
        // Assert


        Assert.AreEqual(DragQuality.MaxDivisor, sut.Divisor);
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(1,  1)]
    [DataRow(30, 2)]
    public void Report_RestoresDetailOnlyWhenFast(int milliseconds, int expected)
    {
        // -------
        // Arrange


        var sut = new DragQuality();
        sut.Report(TimeSpan.FromMilliseconds(200));

        // ---
        // Act


        sut.Report(TimeSpan.FromMilliseconds(milliseconds));

        // ------
        // Assert


        Assert.AreEqual(expected, sut.Divisor);
    }
}
