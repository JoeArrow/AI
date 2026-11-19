#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Training
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the TrainingOptions class.
    /// </summary>

    [TestClass]
    public class TrainingOptionsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Defaults_AreSensible()
        {
            // ---
            // Act

            var options = new TrainingOptions();

            // ------
            // Assert

            Assert.AreEqual(1000, options.Epochs);
            Assert.IsNull(options.EpochCompleted);
            Assert.AreEqual(0.0, options.TargetLoss, 0.0000001);
            Assert.AreEqual(0.5, options.LearningRate, 0.0000001);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Properties_CanBeChanged()
        {
            // ---
            // Act

            var options = new TrainingOptions
            {
                LearningRate = 0.1,
                Epochs = 7,
                TargetLoss = 0.02
            };

            // ------
            // Assert

            Assert.AreEqual(7, options.Epochs);
            Assert.AreEqual(0.02, options.TargetLoss, 0.0000001);
            Assert.AreEqual(0.1, options.LearningRate, 0.0000001);
        }
    }
}
