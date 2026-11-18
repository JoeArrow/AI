#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the PointDescriber class.
    /// </summary>

    [TestClass]
    public class PointDescriberTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Describe_NullSample_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => describer.Describe(null!, network.Object, ["A"]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_NullNetwork_Throws()
        {
            // -------
            // Arrange

            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => describer.Describe(sample, null!, ["A"]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_NullClassNames_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => describer.Describe(sample, network.Object, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_SampleWithoutTwoInputs_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6, 0.1], 1, 2);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => describer.Describe(sample, network.Object, ["A", "B"]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ModelAgrees_ShowsPositionAnswerAndOutputs()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var names = new[] { "A (blue)", "B (orange)" };
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.03, 0.97 });

            // ---
            // Act

            var text = describer.Describe(sample, network.Object, names);

            // ------
            // Assert

            Assert.Contains("Point: x = 0.20, y = -0.60", text);
            Assert.Contains("Correct answer: B (orange)", text);
            Assert.Contains("Model says: B (orange) (right)", text);
            Assert.Contains("  A (blue): 0.030", text);
            Assert.Contains("  B (orange): 0.970", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ModelDisagrees_SaysWrong()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var names = new[] { "A (blue)", "B (orange)" };
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.8, 0.1 });

            // ---
            // Act

            var text = describer.Describe(sample, network.Object, names);

            // ------
            // Assert

            Assert.Contains("Correct answer: B (orange)", text);
            Assert.Contains("Model says: A (blue) (WRONG)", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_ExplainsHowToReadTheOutputs()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.8, 0.1 });

            // ---
            // Act

            var text = describer.Describe(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            Assert.Contains("(0 = no, 1 = yes; the highest wins)", text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void DescribeLines_ModelRight_MarksTheVerdictGood()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.03, 0.97 });

            // ---
            // Act

            var lines = describer.DescribeLines(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            var verdict = lines.Single(l => l.Text.StartsWith("Model says"));

            Assert.AreEqual("Model says: B (right)", verdict.Text);
            Assert.AreEqual(LineTone.Good, verdict.Tone);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void DescribeLines_ModelWrong_MarksTheVerdictBad()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.8, 0.1 });

            // ---
            // Act

            var lines = describer.DescribeLines(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            var verdict = lines.Single(l => l.Text.StartsWith("Model says"));

            Assert.AreEqual("Model says: A (WRONG)", verdict.Text);
            Assert.AreEqual(LineTone.Bad, verdict.Tone);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void DescribeLines_EveryOtherLine_IsNormal()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.8, 0.1 });

            // ---
            // Act

            var lines = describer.DescribeLines(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            Assert.HasCount(6, lines);
            Assert.AreEqual(5, lines.Count(l => l.Tone == LineTone.Normal));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_IsTheLinesJoinedTogether()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.2, -0.6], 1, 2);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.8, 0.1 });

            // ---
            // Act

            var text = describer.Describe(sample, network.Object, ["A", "B"]);
            var lines = describer.DescribeLines(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            Assert.AreEqual(string.Join(Environment.NewLine, lines.Select(l => l.Text)), text);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void DescribeLines_NullSample_Throws()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => describer.DescribeLines(null!, network.Object, ["A", "B"]));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Describe_CategoryWithoutAName_IsNumbered()
        {
            // -------
            // Arrange

            var network = new Mock<INeuralNetwork>();
            IPointDescriber describer = new PointDescriber();
            var sample = TrainingSample.ForClass([0.8, -0.8], 2, 3);

            // ----------
            // Mock Setup

            network.Setup(n => n.Predict(It.IsAny<double[]>())).Returns(new[] { 0.1, 0.2, 0.9 });

            // ---
            // Act

            var text = describer.Describe(sample, network.Object, ["A", "B"]);

            // ------
            // Assert

            Assert.Contains("Correct answer: Category 3", text);
            Assert.Contains("  Category 3: 0.900", text);
        }
    }
}
