#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Layout;

namespace AIWorkbench.Core.Tests.Layout
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the WindowPlacer class.
    /// </summary>

    [TestClass]
    public class WindowPlacerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_RoomOnTheRight_GoesRightWithTopsLevel()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(100, 50, 400, 600);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 300, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(500, 50, 300, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_ExactlyFitsOnTheRight_StillGoesRight()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(100, 50, 400, 600);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 500, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(500, 50, 500, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_OnePixelTooWideForTheRight_GoesLeft()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(400, 50, 400, 600);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 201, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(199, 50, 201, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_NoRoomOnEitherSide_IsPushedToTheLeftOfTheScreen()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(100, 50, 800, 600);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 640, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(0, 50, 640, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_OwnerNearTheBottom_IsPulledUpToFit()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(100, 700, 400, 100);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 300, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(500, 400, 300, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_OwnerAboveTheScreenTop_IsPushedDown()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(100, -50, 400, 600);
            var area = new Box(0, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 300, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(500, 0, 300, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_OnASecondMonitor_UsesThatMonitorsEdges()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();
            var owner = new Box(1500, 50, 400, 600);
            var area = new Box(1000, 0, 1000, 800);

            // ---
            // Act

            var placed = placer.PlaceBeside(owner, 300, 400, area);

            // ------
            // Assert

            Assert.AreEqual(new Box(1200, 50, 300, 400), placed);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_WidthBelowOne_Throws()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => placer.PlaceBeside(new Box(0, 0, 10, 10), 0, 10, new Box(0, 0, 100, 100)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void PlaceBeside_HeightBelowOne_Throws()
        {
            // -------
            // Arrange

            IWindowPlacer placer = new WindowPlacer();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => placer.PlaceBeside(new Box(0, 0, 10, 10), 10, 0, new Box(0, 0, 100, 100)));
        }
    }
}
