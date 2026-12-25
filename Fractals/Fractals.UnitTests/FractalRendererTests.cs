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
public class FractalRendererTests
{
    private static readonly Viewport View = new(0, 0, 3);

    // ----------------------------------------------------

    [TestMethod]
    public void Render_ColorsEveryPixel()
    {
        // -------
        // Arrange


        var palette = new Mock<IPalette>();
        var equation = new Mock<IFractalEquation>();

        // ----------
        // Mock Setup


        palette.Setup(p => p.ColorFor(It.IsAny<FractalSample>())).Returns(7);

        // ---
        // Act


        var result = new FractalRenderer(palette.Object, new ViewportCalculator()).Render(equation.Object, View, 4, 3, CancellationToken.None);

        // ------
        // Assert


        Assert.HasCount(12, result);
        Assert.IsTrue(result.All(p => p == 7));
        equation.Verify(e => e.Evaluate(It.IsAny<double>(), It.IsAny<double>(), FractalRenderer.BaseIterations), Times.Exactly(12));
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(3.0,    200)]
    [DataRow(16.0,   200)]
    [DataRow(3e-3,   800)]
    [DataRow(1e-100, FractalRenderer.MaxIterations)]
    public void IterationsFor_GrowsWithDepth(double span, int expected)
    {
        // -------
        // Arrange


        var sut = new FractalRenderer(new Palette(), new ViewportCalculator());

        // ---
        // Act


        var result = sut.IterationsFor(new Viewport(0, 0, span));

        // ------
        // Assert


        Assert.AreEqual(expected, result, 1);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Render_Cancelled_Throws()
    {
        // -------
        // Arrange


        var sut = new FractalRenderer(new Palette(), new ViewportCalculator());
        var token = new CancellationToken(true);

        // ------------
        // Act & Assert


        Assert.ThrowsExactly<OperationCanceledException>(() => sut.Render(new MandelbrotEquation(), View, 4, 4, token));
    }

    // ----------------------------------------------------

    [TestMethod]
    public void InvalidArguments_Throw()
    {
        // -------
        // Arrange


        var sut = new FractalRenderer(new Palette(), new ViewportCalculator());
        var equation = new MandelbrotEquation();

        // ------------
        // Act & Assert


        Assert.ThrowsExactly<ArgumentNullException>(() => new FractalRenderer(new Palette(), null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new FractalRenderer(null!, new ViewportCalculator()));
        Assert.ThrowsExactly<ArgumentNullException>(() => sut.Render(null!, View, 4, 4, CancellationToken.None));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Render(equation, View, 0, 4, CancellationToken.None));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.Render(equation, View, 4, 0, CancellationToken.None));
    }
}
