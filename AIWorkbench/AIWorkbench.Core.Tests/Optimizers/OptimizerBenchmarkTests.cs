#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;
using Moq;

namespace AIWorkbench.Core.Tests.Optimizers
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the OptimizerBenchmark class.
    /// </summary>

    [TestClass]
    public class OptimizerBenchmarkTests
    {
        private static List<OptimizerTask> Tasks(int count)
        {
            var samples = new List<TrainingSample> { new TrainingSample(new[] { 0.5, 0.5 }, new[] { 1.0 }) };

            return Enumerable.Range(0, count).Select(i => new OptimizerTask(samples, new double[13], new[] { 2, 3, 1 })).ToList();
        }

        // ------------------------------------------------

        private static OptimizerBenchmark Build(Mock<IGradientCalculator> gradients, Mock<ILossFunction> loss)
        {
            return new OptimizerBenchmark(gradients.Object, loss.Object, new WeightSnapshotter(), new SigmoidActivation());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullGradients_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerBenchmark(null!, new Mock<ILossFunction>().Object, new WeightSnapshotter(), new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullLossFunction_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerBenchmark(new Mock<IGradientCalculator>().Object, null!, new WeightSnapshotter(), new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullSnapshotter_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerBenchmark(new Mock<IGradientCalculator>().Object, new Mock<ILossFunction>().Object, null!, new SigmoidActivation()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullActivation_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new OptimizerBenchmark(new Mock<IGradientCalculator>().Object, new Mock<ILossFunction>().Object, new WeightSnapshotter(), null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_NullCreate_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.AverageFinalLoss(null!, Tasks(1), 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_NullTasks_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.AverageFinalLoss(() => new SgdOptimizer(0.1), null!, 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_ZeroSteps_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.AverageFinalLoss(() => new SgdOptimizer(0.1), Tasks(1), 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_NoTasks_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => sut.AverageFinalLoss(() => new SgdOptimizer(0.1), new List<OptimizerTask>(), 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_UsesANewOptimizerForEachTaskAndStepsItTheRequestedNumberOfTimes()
        {
            // -------
            // Arrange

            var made = new List<Mock<IOptimizer>>();

            // ----------
            // Mock Setup

            var gradients = new Mock<IGradientCalculator>();
            var loss = new Mock<ILossFunction>();

            gradients.Setup(g => g.Calculate(It.IsAny<double[]>(), It.IsAny<IReadOnlyList<int>>(), It.IsAny<IReadOnlyList<TrainingSample>>())).Returns(new double[13]);
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.25);

            // ---
            // Act

            var result = Build(gradients, loss).AverageFinalLoss(() =>
            {
                var optimizer = new Mock<IOptimizer>();

                optimizer.Setup(o => o.Step(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new double[13]);
                made.Add(optimizer);

                return optimizer.Object;
            }, Tasks(3), 4);

            // ------
            // Assert

            Assert.AreEqual(0.25, result, 0.0000001);
            Assert.AreEqual(3, made.Count);

            foreach(var optimizer in made)
            {
                optimizer.Verify(o => o.Reset(), Times.Once);
                optimizer.Verify(o => o.Step(It.IsAny<double[]>(), It.IsAny<double[]>()), Times.Exactly(4));
            }

            gradients.Verify(g => g.Calculate(It.IsAny<double[]>(), It.IsAny<IReadOnlyList<int>>(), It.IsAny<IReadOnlyList<TrainingSample>>()), Times.Exactly(12));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AverageFinalLoss_FeedsEachStepTheWeightsTheLastStepGave()
        {
            // ----------
            // Mock Setup

            var gradients = new Mock<IGradientCalculator>();
            var loss = new Mock<ILossFunction>();
            var optimizer = new Mock<IOptimizer>();
            var seen = new List<double>();

            gradients.Setup(g => g.Calculate(It.IsAny<double[]>(), It.IsAny<IReadOnlyList<int>>(), It.IsAny<IReadOnlyList<TrainingSample>>()))
                .Callback<double[], IReadOnlyList<int>, IReadOnlyList<TrainingSample>>((weights, sizes, samples) => seen.Add(weights[0]))
                .Returns(new double[13]);
            optimizer.Setup(o => o.Step(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns<double[], double[]>((weights, gradient) =>
            {
                var next = (double[])weights.Clone();

                next[0] += 1.0;

                return next;
            });
            loss.Setup(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.0);

            // ---
            // Act

            Build(gradients, loss).AverageFinalLoss(() => optimizer.Object, Tasks(1), 3);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 0.0, 1.0, 2.0 }, seen);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LossCurve_NullOptimizer_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.LossCurve(null!, Tasks(1)[0], 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LossCurve_NullTask_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => sut.LossCurve(new SgdOptimizer(0.1), null!, 5));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LossCurve_ZeroSteps_Throws()
        {
            // -------
            // Arrange

            var sut = Build(new Mock<IGradientCalculator>(), new Mock<ILossFunction>());

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => sut.LossCurve(new SgdOptimizer(0.1), Tasks(1)[0], 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LossCurve_MeasuresBeforeTheFirstStepAndAfterEveryStep()
        {
            // ----------
            // Mock Setup

            var gradients = new Mock<IGradientCalculator>();
            var loss = new Mock<ILossFunction>();
            var optimizer = new Mock<IOptimizer>();

            gradients.Setup(g => g.Calculate(It.IsAny<double[]>(), It.IsAny<IReadOnlyList<int>>(), It.IsAny<IReadOnlyList<TrainingSample>>())).Returns(new double[13]);
            optimizer.Setup(o => o.Step(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(new double[13]);
            loss.SetupSequence(l => l.Calculate(It.IsAny<double[]>(), It.IsAny<double[]>())).Returns(0.9).Returns(0.5).Returns(0.3);

            // ---
            // Act

            var result = Build(gradients, loss).LossCurve(optimizer.Object, Tasks(1)[0], 2);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 0.9, 0.5, 0.3 }, result);
            optimizer.Verify(o => o.Reset(), Times.Once);
            optimizer.Verify(o => o.Step(It.IsAny<double[]>(), It.IsAny<double[]>()), Times.Exactly(2));
        }
    }
}
