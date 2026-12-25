#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Scaling;

namespace AIWorkbench.Core.Tests.Scaling
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the Standardizer class.
    /// </summary>

    [TestClass]
    public class StandardizerTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Fit_FindsTheMeanAndSpreadOfEachPosition()
        {
            // ---
            // Act

            var standardizer = Standardizer.Fit(new[] { new[] { 1.0, 10.0 }, new[] { 3.0, 10.0 }, new[] { 5.0, 10.0 } });

            // ------
            // Assert

            Assert.AreEqual(2, standardizer.Count);
            Assert.AreEqual(3.0, standardizer.Means[0], 1e-12);
            Assert.AreEqual(10.0, standardizer.Means[1], 1e-12);
            Assert.AreEqual(Math.Sqrt(8.0 / 3.0), standardizer.StandardDeviations[0], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_PositionThatNeverChanges_GetsASpreadOfOne()
        {
            // ---
            // Act

            var standardizer = Standardizer.Fit(new[] { new[] { 1.0, 10.0 }, new[] { 3.0, 10.0 } });

            // ------
            // Assert

            Assert.AreEqual(1.0, standardizer.StandardDeviations[1]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_NullRows_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => Standardizer.Fit(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_NoRows_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Standardizer.Fit(new List<double[]>()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_RowsOfDifferentLengths_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Standardizer.Fit(new[] { new[] { 1.0, 2.0 }, new[] { 1.0 } }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_EmptyRows_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Standardizer.Fit(new[] { new double[0] }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Fit_NullRow_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => Standardizer.Fit(new double[][] { [1.0], null! }));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_StoresCopiesOfTheArrays()
        {
            // -------
            // Arrange

            var means = new[] { 1.0, 2.0 };
            var spreads = new[] { 3.0, 4.0 };

            // ---
            // Act

            var standardizer = new Standardizer(means, spreads);

            means[0] = 99.0;
            spreads[0] = 99.0;

            // ------
            // Assert

            Assert.AreEqual(1.0, standardizer.Means[0]);
            Assert.AreEqual(3.0, standardizer.StandardDeviations[0]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullMeans_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new Standardizer(null!, [1.0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSpreads_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new Standardizer([1.0], null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NoPositions_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Standardizer([], []));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_DifferentLengths_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Standardizer([1.0, 2.0], [1.0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SpreadOfZero_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Standardizer([1.0], [0.0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_MeanNotANumber_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Standardizer([double.NaN], [1.0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_SpreadInfinite_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new Standardizer([1.0], [double.PositiveInfinity]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Transform_SubtractsTheMeanAndDividesBySpread()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([3.0, 10.0], [2.0, 5.0]);

            // ---
            // Act

            var scaled = standardizer.Transform([5.0, 0.0]);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, -2.0 }, scaled);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Inverse_UndoesTransform()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([3.0, 10.0], [2.0, 5.0]);
            double[] original = [7.25, -4.5];

            // ---
            // Act

            var back = standardizer.Inverse(standardizer.Transform(original));

            // ------
            // Assert

            Assert.AreEqual(original[0], back[0], 1e-12);
            Assert.AreEqual(original[1], back[1], 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Transform_OfTheFittedData_HasMeanZeroAndSpreadOne()
        {
            // ---
            // Act

            var rows = new[] { new[] { 1.0 }, new[] { 2.0 }, new[] { 4.0 }, new[] { 9.0 } };
            var standardizer = Standardizer.Fit(rows);
            var scaled = rows.Select(r => standardizer.Transform(r)[0]).ToList();

            // ------
            // Assert

            Assert.AreEqual(0.0, scaled.Average(), 1e-12);
            Assert.AreEqual(1.0, Math.Sqrt(scaled.Average(v => v * v)), 1e-12);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Transform_NullValues_Throws()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([0.0], [1.0]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => standardizer.Transform(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Transform_WrongLength_Throws()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([0.0], [1.0]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => standardizer.Transform([1.0, 2.0]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Inverse_NullValues_Throws()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([0.0], [1.0]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => standardizer.Inverse(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Inverse_WrongLength_Throws()
        {
            // -------
            // Arrange

            IStandardizer standardizer = new Standardizer([0.0], [1.0]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => standardizer.Inverse([1.0, 2.0]));
        }
    }
}
