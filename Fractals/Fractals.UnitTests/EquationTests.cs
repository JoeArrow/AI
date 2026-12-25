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
public class EquationTests
{
    // ----------------------------------------------------

    [TestMethod]
    [DataRow(0, 0.0,  0.0)]
    [DataRow(1, 0.0,  0.0)]
    [DataRow(4, 0.0,  0.0)]
    [DataRow(5, 0.0,  0.0)]
    [DataRow(6, 0.0,  0.0)]
    public void Evaluate_PointInsideSet_IsNegative(int index, double x, double y)
    {
        // -------
        // Arrange


        var sut = new FractalCatalog().Equations[index];

        // ---
        // Act


        var result = sut.Evaluate(x, y, 200);

        // ------
        // Assert


        Assert.AreEqual(-1.0, result.Value);
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    public void Evaluate_FarPoint_EscapesQuickly(int index)
    {
        // -------
        // Arrange


        var sut = new FractalCatalog().Equations[index];

        // ---
        // Act


        var result = sut.Evaluate(10.0, 10.0, 200);

        // ------
        // Assert


        Assert.IsGreaterThanOrEqualTo(0.0, result.Value);
        Assert.IsLessThan(10.0, result.Value);
    }

    // ----------------------------------------------------

    [TestMethod]
    [DataRow(1.0,   0.0, 0)]
    [DataRow(-0.6,  0.8, 1)]
    [DataRow(-0.6, -0.8, 2)]
    public void Newton_NearRoot_ReportsThatRoot(double x, double y, int root)
    {
        // -------
        // Arrange


        var sut = new NewtonEquation();

        // ---
        // Act


        var result = sut.Evaluate(x, y, 100);

        // ------
        // Assert


        Assert.AreEqual(root, result.Band);
        Assert.IsGreaterThanOrEqualTo(0.0, result.Value);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Newton_AtOrigin_DoesNotConverge()
    {
        // -------
        // Arrange


        var sut = new NewtonEquation();

        // ---
        // Act


        var result = sut.Evaluate(0.0, 0.0, 100);

        // ------
        // Assert


        Assert.AreEqual(-1.0, result.Value);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Julia_BlankTitle_Throws()
    {
        // ------------
        // Act & Assert


        Assert.ThrowsExactly<ArgumentException>(() => new JuliaEquation(" ", 0.0, 0.0));
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Catalog_Equations_AreFullyDescribed()
    {
        // -------
        // Arrange


        var sut = new FractalCatalog();

        // ---
        // Act


        var names = sut.Equations.Select(e => e.Name).ToList();

        // ------
        // Assert


        Assert.HasCount(8, names);
        Assert.HasCount(8, names.Distinct().ToList());
        Assert.IsTrue(sut.Equations.All(e => e.Home.Span > 0));
        Assert.IsTrue(sut.Equations.All(e => !string.IsNullOrWhiteSpace(e.Formula)));
    }
}
