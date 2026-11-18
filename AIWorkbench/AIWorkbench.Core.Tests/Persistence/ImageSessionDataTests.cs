#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Persistence;

namespace AIWorkbench.Core.Tests.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ImageSessionData class.
    /// </summary>

    [TestClass]
    public class ImageSessionDataTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void NewData_HasNoCategories_AndNoSession()
        {
            // ---
            // Act

            var data = new ImageSessionData();

            // ------
            // Assert

            Assert.IsEmpty(data.Categories);
            Assert.AreEqual(System.Text.Json.JsonValueKind.Undefined, data.Session.ValueKind);
        }
    }
}
