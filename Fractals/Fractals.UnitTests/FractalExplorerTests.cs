#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fractals.UnitTests;

// --------------------------------------------------------

[TestClass]
public class FractalExplorerTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void New_SelectsFirstEquationAtHome()
    {
        // ---
        // Act


        var sut = Create(new Mock<IFractalRenderer>().Object);

        // ------
        // Assert


        Assert.AreEqual(1.0, sut.Magnification);
        Assert.AreSame(sut.Equations[0], sut.Selected);
        Assert.AreEqual(sut.Selected.Home, sut.View);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void ZoomPanSelectReset_UpdateTheView()
    {
        // -------
        // Arrange


        var sut = Create(new Mock<IFractalRenderer>().Object);

        // ------------
        // Act & Assert


        sut.Zoom(2, 50, 50, 100, 100);
        Assert.AreEqual(2.0, sut.Magnification, 1e-12);

        sut.Pan(10, 0, 100, 100);
        Assert.AreNotEqual(sut.Selected.Home.CenterX, sut.View.CenterX);

        sut.Reset();
        Assert.AreEqual(sut.Selected.Home, sut.View);

        sut.Select(sut.Equations[4]);
        Assert.AreEqual(sut.Equations[4].Home, sut.View);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void RenderAndIterations_UseTheRenderer()
    {
        // -------
        // Arrange


        var renderer = new Mock<IFractalRenderer>();
        var sut = Create(renderer.Object);
        int[] pixels = [1, 2];

        // ----------
        // Mock Setup


        renderer.Setup(r => r.IterationsFor(sut.View)).Returns(42);
        renderer.Setup(r => r.Render(sut.Selected, sut.View, 2, 1, CancellationToken.None)).Returns(pixels);

        // ---
        // Act


        var result = sut.Render(2, 1, CancellationToken.None);

        // ------
        // Assert


        Assert.AreSame(pixels, result);
        Assert.AreEqual(42, sut.Iterations);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void NullArguments_Throw()
    {
        // -------
        // Arrange


        var catalog = new FractalCatalog();
        var calculator = new ViewportCalculator();
        var renderer = new Mock<IFractalRenderer>().Object;

        // ------------
        // Act & Assert


        Assert.ThrowsExactly<ArgumentNullException>(() => Create(renderer).Select(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new FractalExplorer(catalog, null!, renderer));
        Assert.ThrowsExactly<ArgumentNullException>(() => new FractalExplorer(catalog, calculator, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new FractalExplorer(null!, calculator, renderer));
    }

    // ----------------------------------------------------

    private static FractalExplorer Create(IFractalRenderer renderer)
    {
        return new FractalExplorer(new FractalCatalog(), new ViewportCalculator(), renderer);
    }
}
