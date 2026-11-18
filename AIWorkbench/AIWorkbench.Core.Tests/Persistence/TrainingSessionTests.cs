#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using Moq;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Persistence
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the TrainingSession class.
    /// </summary>

    [TestClass]
    public class TrainingSessionTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullArguments_Throw()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new TrainingSession(null!, new List<TrainingSample>()));
            Assert.ThrowsExactly<ArgumentNullException>(() => new TrainingSession(new Mock<INeuralNetwork>().Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_Values_AreKept()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>().Object;
            var samples = new List<TrainingSample>();

            // ---
            // Act

            var session = new TrainingSession(network, samples);

            // ------
            // Assert

            Assert.AreSame(network, session.Network);
            Assert.AreSame(samples, session.Samples);
        }
    }
}
