#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastTrainingOutcome class.
    /// </summary>

    [TestClass]
    public class ForecastTrainingOutcomeTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresModelAndResult()
        {
            // -------
            // Arrange

            var model = new Mock<IForecastModel>().Object;
            var result = new TrainingResult(3, 0.1, [0.5, 0.2, 0.1]);

            // ---
            // Act

            var outcome = new ForecastTrainingOutcome(model, result);

            // ------
            // Assert

            Assert.AreSame(model, outcome.Model);
            Assert.AreSame(result, outcome.Result);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullModel_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastTrainingOutcome(null!, new TrainingResult(1, 0.1, [0.1])));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullResult_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastTrainingOutcome(new Mock<IForecastModel>().Object, null!));
        }
    }
}
