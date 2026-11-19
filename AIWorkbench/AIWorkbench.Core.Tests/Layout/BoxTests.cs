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
    ///     Tests the Box struct.
    /// </summary>

    [TestClass]
    public class BoxTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void RightAndBottom_AreJustPastTheEdges()
        {
            // ---
            // Act

            var box = new Box(10, 20, 100, 50);

            // ------
            // Assert

            Assert.AreEqual(110, box.Right);
            Assert.AreEqual(70, box.Bottom);
        }
    }
}
