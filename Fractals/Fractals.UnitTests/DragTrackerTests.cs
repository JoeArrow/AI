#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Fractals.UnitTests;

// --------------------------------------------------------

[TestClass]
public class DragTrackerTests
{
    // ----------------------------------------------------

    [TestMethod]
    public void TakeStep_ReturnsOnlyNewMovement()
    {
        // -------
        // Arrange


        var sut = new DragTracker();
        sut.Begin(new Point(10, 10));

        // ---
        // Act


        sut.MoveTo(new Point(15, 12));
        var first = sut.TakeStep();
        sut.MoveTo(new Point(18, 12));
        var second = sut.TakeStep();

        // ------
        // Assert


        Assert.IsTrue(sut.HasMoved);
        Assert.AreEqual(new Vector(5, 2), first);
        Assert.AreEqual(new Vector(3, 0), second);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void Offset_IsMovementNotYetOnScreen()
    {
        // -------
        // Arrange


        var sut = new DragTracker();
        sut.Begin(new Point(0, 0));
        sut.MoveTo(new Point(4, 0));
        sut.TakeStep();
        sut.MoveTo(new Point(10, 0));

        // ------------
        // Act & Assert


        Assert.AreEqual(new Vector(10, 0), sut.Offset);
        sut.MarkShown();
        Assert.AreEqual(new Vector(6, 0), sut.Offset);
    }

    // ----------------------------------------------------

    [TestMethod]
    public void NotDragging_HasNoMovement()
    {
        // -------
        // Arrange


        var sut = new DragTracker();
        sut.Begin(new Point(0, 0));
        sut.MoveTo(new Point(4, 4));

        // ---
        // Act


        sut.End();

        // ------
        // Assert


        Assert.IsFalse(sut.HasMoved);
        Assert.IsFalse(sut.IsDragging);
        Assert.AreEqual(new Vector(), sut.Offset);
        Assert.AreEqual(new Vector(), sut.TakeStep());
    }
}
