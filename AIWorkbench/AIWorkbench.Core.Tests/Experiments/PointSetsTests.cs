#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;

namespace AIWorkbench.Core.Tests.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PointSets class.
    /// </summary>

    [TestClass]
    public class PointSetsTests
    {
        // ----------------------------------------------------

        [TestMethod]
        [DataRow(0.8, -0.3, true)]
        [DataRow(0.0, 0.0, false)]
        [DataRow(0.8, -0.6, true)]
        [DataRow(0.5, -0.5, false)]
        [DataRow(-0.9, 0.8, false)]
        public void IsInCorner_Point_ReportsWhetherXMinusYExceedsOne(double x, double y, bool expected)
        {
            // ---
            // Act

            var actual = PointSets.IsInCorner(x, y);

            // ------
            // Assert

            Assert.AreEqual(expected, actual);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildOriginalSamples_GivesThirtyTwoCategorySamples()
        {
            // ---
            // Act

            var samples = PointSets.BuildOriginalSamples();

            // ------
            // Assert

            Assert.AreEqual(30, samples.Count);
            Assert.IsTrue(samples.All(s => s.Targets.Length == 2));
            Assert.IsTrue(samples.All(s => !PointSets.IsInCorner(s.Inputs[0], s.Inputs[1])));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildOriginalSamples_LabelsPointsByTheSumOfTheirCoordinates()
        {
            // ---
            // Act

            var samples = PointSets.BuildOriginalSamples();

            // ------
            // Assert

            Assert.IsTrue(samples.All(s => s.Targets.Sum() == 1.0));
            Assert.IsTrue(samples.All(s => (s.Targets[1] == 1.0) == (s.Inputs[0] + s.Inputs[1] > 0.0)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildCornerSamples_GivesSixThirdCategorySamples()
        {
            // ---
            // Act

            var samples = PointSets.BuildCornerSamples();

            // ------
            // Assert

            Assert.AreEqual(6, samples.Count);
            Assert.IsTrue(samples.All(s => PointSets.IsInCorner(s.Inputs[0], s.Inputs[1])));
            Assert.IsTrue(samples.All(s => s.Targets.SequenceEqual(new[] { 0.0, 0.0, 1.0 })));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void BuildSamples_TheTwoSetsNeverShareAPoint()
        {
            // ---
            // Act

            var original = PointSets.BuildOriginalSamples().Select(s => (s.Inputs[0], s.Inputs[1]));
            var corner = PointSets.BuildCornerSamples().Select(s => (s.Inputs[0], s.Inputs[1]));

            // ------
            // Assert

            Assert.AreEqual(0, original.Intersect(corner).Count());
        }
    }
}
