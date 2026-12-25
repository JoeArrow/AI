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
public class ViewportCalculatorTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void ToPlane_Corner_MapsWithYUpward()
    {
        // -------
        // Arrange


        var sut = new ViewportCalculator();

        // ---
        // Act


        var result = sut.ToPlane(new Viewport(0, 0, 2), 0, 0, 200, 100);

        // ------
        // Assert


        Assert.AreEqual(1.0,  result.Y, 1e-12);
        Assert.AreEqual(-2.0, result.X, 1e-12);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Zoom_KeepsPointUnderPointerFixed()
    {
        // -------
        // Arrange


        var sut = new ViewportCalculator();
        var view = new Viewport(-0.5, 0.25, 3);
        var before = sut.ToPlane(view, 30, 70, 400, 300);

        // ---
        // Act


        var zoomed = sut.Zoom(view, 2.0, 30, 70, 400, 300);
        var after = sut.ToPlane(zoomed, 30, 70, 400, 300);

        // ------
        // Assert


        Assert.AreEqual(1.5, zoomed.Span, 1e-12);
        Assert.AreEqual(before.X, after.X, 1e-12);
        Assert.AreEqual(before.Y, after.Y, 1e-12);
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(1e30,  ViewportCalculator.MinSpan)]
    [DataRow(1e-30, ViewportCalculator.MaxSpan)]
    public void Zoom_BeyondLimits_IsClamped(double factor, double expected)
    {
        // -------
        // Arrange


        var sut = new ViewportCalculator();

        // ---
        // Act


        var result = sut.Zoom(new Viewport(0, 0, 3), factor, 10, 10, 100, 100);

        // ------
        // Assert


        Assert.AreEqual(expected, result.Span);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Pan_DragRightAndDown_MovesCenterLeftAndUp()
    {
        // -------
        // Arrange


        var sut = new ViewportCalculator();

        // ---
        // Act


        var result = sut.Pan(new Viewport(0, 0, 2), 50, 25, 100, 100);

        // ------
        // Assert


        Assert.AreEqual(0.5,  result.CenterY, 1e-12);
        Assert.AreEqual(-1.0, result.CenterX, 1e-12);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void InvalidArguments_Throw()
    {
        // -------
        // Arrange


        var sut = new ViewportCalculator();
        var view = new Viewport(0, 0, 2);

        // ------------
        // Act & Assert


        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Pan(view, 1, 1, 0, 10));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.ToPlane(view, 1, 1, 10, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Zoom(view, 0, 1, 1, 10, 10));
    }
}
