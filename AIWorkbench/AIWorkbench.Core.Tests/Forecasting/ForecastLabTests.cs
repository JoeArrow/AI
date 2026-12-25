#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Scaling;
using AIWorkbench.Core.Training;
using Moq;

namespace AIWorkbench.Core.Tests.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ForecastLab class.
    /// </summary>

    [TestClass]
    public class ForecastLabTests
    {
        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullDependency_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();
            var factory = () => rig.Learner.Object;

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(null!, rig.Builder.Object, rig.Splitter.Object, rig.Trainer.Object, rig.Evaluator.Object, rig.Finder.Object, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, null!, rig.Splitter.Object, rig.Trainer.Object, rig.Evaluator.Object, rig.Finder.Object, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, null!, rig.Trainer.Object, rig.Evaluator.Object, rig.Finder.Object, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, rig.Splitter.Object, null!, rig.Evaluator.Object, rig.Finder.Object, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, rig.Splitter.Object, rig.Trainer.Object, null!, rig.Finder.Object, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, rig.Splitter.Object, rig.Trainer.Object, rig.Evaluator.Object, null!, factory, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, rig.Splitter.Object, rig.Trainer.Object, rig.Evaluator.Object, rig.Finder.Object, null!, rig.Serializer.Object));
            Assert.ThrowsExactly<ArgumentNullException>(() => new ForecastLab(rig.Reader.Object, rig.Builder.Object, rig.Splitter.Object, rig.Trainer.Object, rig.Evaluator.Object, rig.Finder.Object, factory, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void NewLab_HasNothingLoaded()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------
            // Assert

            Assert.IsFalse(rig.Lab.HasPrices);
            Assert.IsFalse(rig.Lab.HasModel);
            Assert.AreEqual(0, rig.Lab.PriceCount);
            Assert.AreEqual(0, rig.Lab.TestCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LoadPrices_ReadsTheFile()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ---
            // Act

            rig.Lab.LoadPrices(new MemoryStream());

            // ------
            // Assert

            Assert.IsTrue(rig.Lab.HasPrices);
            Assert.AreEqual(3, rig.Lab.PriceCount);
            Assert.IsFalse(rig.Lab.HasModel);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LoadPrices_NullStream_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.LoadPrices(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LoadPrices_DropsTheModelSoFar()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            rig.Lab.LoadPrices(new MemoryStream());

            // ------
            // Assert

            Assert.IsFalse(rig.Lab.HasModel);
            Assert.AreEqual(0, rig.Lab.TestCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FirstDate_AndLastDate_AreTheEdgesOfTheFile()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 1, 2), rig.Lab.FirstDate);
            Assert.AreEqual(new DateOnly(2024, 1, 4), rig.Lab.LastDate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void FirstDate_WithoutPrices_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => _ = rig.Lab.FirstDate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void LastDate_WithoutPrices_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => _ = rig.Lab.LastDate);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_WithAStartYear_UsesOnlyPricesFromThatYearOn()
        {
            // -------
            // Arrange

            var rig = new Rig().WithYearEndBars().Loaded();

            // ---
            // Act

            rig.Lab.Train(5, 0.7, new ForecastOptions(), 2024);

            // ------
            // Assert

            rig.Builder.Verify(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 2 && x[0].Date.Year == 2024), 5), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_WithoutAStartYear_UsesAllThePrices()
        {
            // -------
            // Arrange

            var rig = new Rig().WithYearEndBars().Loaded();

            // ---
            // Act

            rig.Lab.Train(5, 0.7, new ForecastOptions());

            // ------
            // Assert

            rig.Builder.Verify(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 3), 5), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_StartYearAfterTheLastPrice_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().WithYearEndBars().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => rig.Lab.Train(5, 0.7, new ForecastOptions(), 2030));
            Assert.IsFalse(rig.Lab.HasModel);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_UsesTheStartYearOfTheLastTraining()
        {
            // -------
            // Arrange

            var rig = new Rig().WithYearEndBars().Loaded();

            rig.Lab.Train(5, 0.7, new ForecastOptions(), 2024);

            // ---
            // Act

            rig.Lab.Load(new MemoryStream());

            // ------
            // Assert

            rig.Builder.Verify(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 2), 5), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_WithoutPrices_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Train(5, 0.7, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_SplitsTrainsRemembersAndScores()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();
            var options = new ForecastOptions();

            // ---
            // Act

            var score = rig.Lab.Train(5, 0.7, options);

            // ------
            // Assert

            Assert.AreSame(rig.Score, score);
            Assert.IsTrue(rig.Lab.HasModel);
            Assert.AreEqual(5, rig.Lab.Horizon);
            Assert.AreEqual(3, rig.Lab.TestCount);
            rig.Builder.Verify(b => b.BuildExamples(It.IsAny<IReadOnlyList<PriceBar>>(), 5), Times.Once);
            rig.Splitter.Verify(s => s.Split(It.IsAny<IReadOnlyList<ForecastExample>>(), 0.7, 5), Times.Once);
            rig.Trainer.Verify(t => t.Train(rig.Train, 5, options), Times.Once);
            rig.Learner.Verify(l => l.Remember(rig.Model.Object, rig.Train), Times.Once);
            rig.Evaluator.Verify(e => e.Evaluate(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 3)), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Train_EveryTime_GetsAFreshLearner()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ---
            // Act

            rig.Lab.Train(5, 0.7, new ForecastOptions());
            rig.Lab.Train(5, 0.7, new ForecastOptions());

            // ------
            // Assert

            Assert.AreEqual(2, rig.LearnerMade);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Score_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Score());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Score_EvaluatesTheHeldBackDays()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            var score = rig.Lab.Score();

            // ------
            // Assert

            Assert.AreSame(rig.Score, score);
            rig.Evaluator.Verify(e => e.Evaluate(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 3)), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Score_NoHeldBackDaysLeft_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var options = new ForecastOptions();

            foreach(var example in rig.Test)
            {
                rig.Lab.Teach(example, 0, options);
            }

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Score());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Predictions_PairsPredictedAndActualCloses()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            var points = rig.Lab.Predictions();

            // ------
            // Assert

            Assert.HasCount(3, points);
            Assert.AreEqual(rig.Test[0].TargetDate, points[0].TargetDate);
            Assert.AreEqual(12.0, points[0].Predicted);
            Assert.AreEqual(100.0 * Math.Exp(0.02), points[0].Actual, 1e-9);
            Assert.AreEqual(100.0 * Math.Exp(-0.01), points[1].Actual, 1e-9);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Predictions_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Predictions());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Misses_AsksTheFinderAboutTheHeldBackDays()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            IReadOnlyList<ForecastMiss> misses = [new ForecastMiss(rig.Test[0], 0.0)];

            // ----------
            // Mock Setup

            rig.Finder.Setup(f => f.Largest(rig.Model.Object, It.IsAny<IReadOnlyList<ForecastExample>>(), 4)).Returns(misses);

            // ---
            // Act

            var result = rig.Lab.Misses(4);

            // ------
            // Assert

            Assert.AreSame(misses, result);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Misses_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Misses(3));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_LearnsTheDay_AndStopsHoldingItBack()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var options = new ForecastOptions();
            var expected = new TrainingResult(2, 0.1, [0.2, 0.1]);

            // ----------
            // Mock Setup

            rig.Learner.Setup(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 1 && ReferenceEquals(x[0], rig.Test[1])), 6, options)).Returns(expected);

            // ---
            // Act

            var result = rig.Lab.Teach(rig.Test[1], 6, options);

            // ------
            // Assert

            Assert.AreSame(expected, result);
            Assert.AreEqual(2, rig.Lab.TestCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_ADayThatIsNotHeldBack_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => rig.Lab.Teach(rig.Train[0], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Teach(rig.Test[0], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_NullExample_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.Teach(null!, 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_LearnsAllTheDaysInOneGo_AndStopsHoldingThemBack()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var options = new ForecastOptions();
            var expected = new TrainingResult(2, 0.1, [0.2, 0.1]);

            // ----------
            // Mock Setup

            rig.Learner.Setup(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 2 && ReferenceEquals(x[0], rig.Test[0]) && ReferenceEquals(x[1], rig.Test[2])), 6, options)).Returns(expected);

            // ---
            // Act

            var result = rig.Lab.TeachMany([rig.Test[0], rig.Test[2]], 6, options);

            // ------
            // Assert

            Assert.AreSame(expected, result);
            Assert.AreEqual(1, rig.Lab.TestCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_ADayListedTwice_CountsOnce()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            rig.Lab.TeachMany([rig.Test[1], rig.Test[1]], 0, new ForecastOptions());

            // ------
            // Assert

            Assert.AreEqual(2, rig.Lab.TestCount);
            rig.Learner.Verify(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 1), 0, It.IsAny<ForecastOptions>()), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_OneDayNotHeldBack_TeachesNothing()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => rig.Lab.TeachMany([rig.Test[0], rig.Train[0]], 0, new ForecastOptions()));
            Assert.AreEqual(3, rig.Lab.TestCount);
            rig.Learner.Verify(l => l.Learn(It.IsAny<IForecastModel>(), It.IsAny<IReadOnlyList<ForecastExample>>(), It.IsAny<int>(), It.IsAny<ForecastOptions>()), Times.Never);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_NoDays_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => rig.Lab.TeachMany([], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_NullDays_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.TeachMany(null!, 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void TeachMany_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.TeachMany([rig.Test[0]], 0, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Prices_AreTheLoadedPrices()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------
            // Assert

            Assert.HasCount(3, rig.Lab.Prices);
            Assert.AreEqual(new DateOnly(2024, 1, 4), rig.Lab.Prices[^1].Date);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Prices_WithNothingLoaded_IsEmpty()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------
            // Assert

            Assert.IsEmpty(rig.Lab.Prices);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_LearnsTheLessonTheDayCompletes()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var options = new ForecastOptions();
            var lesson = Example(5, 0.04);
            var expected = new TrainingResult(2, 0.1, [0.2, 0.1]);

            // ----------
            // Mock Setup

            rig.Model.Setup(m => m.PredictReturn(It.IsAny<double[]>())).Returns(0.01);
            rig.Builder.Setup(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 4), 5)).Returns([.. rig.Train, .. rig.Test, lesson]);
            rig.Learner.Setup(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 1 && ReferenceEquals(x[0], lesson)), 6, options)).Returns(expected);

            // ---
            // Act

            var addition = rig.Lab.AddDay(NextDay(), 6, options);

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 1, 5), addition.Date);
            Assert.AreEqual(1, addition.LessonsLearned);
            Assert.AreEqual(0.03, addition.ErrorBefore, 1e-12);
            Assert.AreSame(expected, addition.Training);
            Assert.AreEqual(4, rig.Lab.PriceCount);
            Assert.AreEqual(new DateOnly(2024, 1, 5), rig.Lab.LastDate);
            Assert.AreEqual(3, rig.Lab.TestCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_AskedTwice_LearnsOnlyTheNewestLesson()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var options = new ForecastOptions();
            var lesson = Example(5, 0.04);
            var second = Example(6, -0.02);
            var expected = new TrainingResult(2, 0.1, [0.2, 0.1]);

            // ----------
            // Mock Setup

            rig.Model.Setup(m => m.PredictReturn(It.IsAny<double[]>())).Returns(0.01);
            rig.Builder.Setup(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 4), 5)).Returns([.. rig.Train, .. rig.Test, lesson]);
            rig.Learner.Setup(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 1 && ReferenceEquals(x[0], lesson)), 6, options)).Returns(expected);
            rig.Builder.Setup(b => b.BuildExamples(It.Is<IReadOnlyList<PriceBar>>(x => x.Count == 5), 5)).Returns([.. rig.Train, .. rig.Test, lesson, second]);
            rig.Learner.Setup(l => l.Learn(rig.Model.Object, It.Is<IReadOnlyList<ForecastExample>>(x => x.Count == 1 && ReferenceEquals(x[0], second)), 6, options)).Returns(expected);

            // ---
            // Act

            rig.Lab.AddDay(NextDay(), 6, options);

            var addition = rig.Lab.AddDay(new PriceBar(new DateOnly(2024, 1, 8), 10, 12, 9, 11, 1000), 6, options);

            // ------
            // Assert

            Assert.AreEqual(1, addition.LessonsLearned);
            Assert.AreEqual(0.03, addition.ErrorBefore, 1e-12);
            Assert.AreEqual(5, rig.Lab.PriceCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_NoLessonCompleted_StillAddsTheDay()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            var addition = rig.Lab.AddDay(NextDay(), 6, new ForecastOptions());

            // ------
            // Assert

            Assert.AreEqual(0, addition.LessonsLearned);
            Assert.AreEqual(0.0, addition.ErrorBefore);
            Assert.IsNull(addition.Training);
            Assert.AreEqual(4, rig.Lab.PriceCount);
            rig.Learner.Verify(l => l.Learn(It.IsAny<IForecastModel>(), It.IsAny<IReadOnlyList<ForecastExample>>(), It.IsAny<int>(), It.IsAny<ForecastOptions>()), Times.Never);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_NotLaterThanTheNewestDay_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            var sameDay = new PriceBar(new DateOnly(2024, 1, 4), 10, 12, 9, 11, 1000);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => rig.Lab.AddDay(sameDay, 6, new ForecastOptions()));
            Assert.AreEqual(3, rig.Lab.PriceCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.AddDay(NextDay(), 6, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddDay_NullDay_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.AddDay(null!, 6, new ForecastOptions()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Latest_ForecastsFromTheNewestDay()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            var latest = rig.Lab.Latest();

            // ------
            // Assert

            Assert.AreEqual(new DateOnly(2024, 1, 4), latest.AsOf);
            Assert.AreEqual(10.0, latest.LastClose);
            Assert.AreEqual(12.0, latest.PredictedClose);
            Assert.AreEqual(5, latest.Horizon);
            rig.Model.Verify(m => m.PredictClose(It.Is<double[]>(a => a.Length == 2 && a[0] == 1.0 && a[1] == 2.0), 10.0), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Latest_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Latest());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Horizon_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => _ = rig.Lab.Horizon);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_WritesTheModel()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();
            using var stream = new MemoryStream();

            // ---
            // Act

            rig.Lab.Save(stream);

            // ------
            // Assert

            rig.Serializer.Verify(s => s.Save(rig.Model.Object, stream), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_WithoutModel_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Save(new MemoryStream()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullStream_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.Save(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_SetsTheDaysUpAroundTheModel()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ---
            // Act

            rig.Lab.Load(new MemoryStream());

            // ------
            // Assert

            Assert.IsTrue(rig.Lab.HasModel);
            Assert.AreEqual(3, rig.Lab.TestCount);
            rig.Builder.Verify(b => b.BuildExamples(It.IsAny<IReadOnlyList<PriceBar>>(), 5), Times.Once);
            rig.Splitter.Verify(s => s.Split(It.IsAny<IReadOnlyList<ForecastExample>>(), 0.8, 5), Times.Once);
            rig.Learner.Verify(l => l.Remember(rig.Model.Object, rig.Train), Times.Once);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_UsesTheFractionOfTheLastTraining()
        {
            // -------
            // Arrange

            var rig = new Rig().Trained();

            // ---
            // Act

            rig.Lab.Load(new MemoryStream());

            // ------
            // Assert

            rig.Splitter.Verify(s => s.Split(It.IsAny<IReadOnlyList<ForecastExample>>(), 0.7, 5), Times.Exactly(2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_WithoutPrices_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidOperationException>(() => rig.Lab.Load(new MemoryStream()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_ModelForDifferentInputs_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ----------
            // Mock Setup

            rig.Builder.SetupGet(b => b.FeatureNames).Returns(["a", "b", "c"]);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => rig.Lab.Load(new MemoryStream()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // -------
            // Arrange

            var rig = new Rig().Loaded();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => rig.Lab.Load(null!));
        }

        // ----------------------------------------------------

        private static PriceBar NextDay()
        {
            return new PriceBar(new DateOnly(2024, 1, 5), 10, 12, 9, 11, 1000);
        }

        // ----------------------------------------------------

        private sealed class Rig
        {
            public Mock<IPriceCsvReader> Reader { get; } = new();
            public Mock<IForecastFeatureBuilder> Builder { get; } = new();
            public Mock<IForecastSplitter> Splitter { get; } = new();
            public Mock<IForecastTrainer> Trainer { get; } = new();
            public Mock<IForecastEvaluator> Evaluator { get; } = new();
            public Mock<IForecastMissFinder> Finder { get; } = new();
            public Mock<IForecastLearner> Learner { get; } = new();
            public Mock<IForecastModelSerializer> Serializer { get; } = new();
            public Mock<IForecastModel> Model { get; } = new();
            public List<ForecastExample> Train { get; } = [Example(0), Example(1)];
            public List<ForecastExample> Test { get; } = [Example(2, 0.02), Example(3, -0.01), Example(4, 0.03)];
            public ForecastScore Score { get; } = new(3, 0.01, 0.02, 0.01, 0.02, 0.6, 0.5);
            public int LearnerMade { get; private set; }
            public ForecastLab Lab { get; }

            public Rig()
            {
                var date = new DateOnly(2024, 1, 2);
                IReadOnlyList<PriceBar> bars = [new PriceBar(date, 10, 11, 9, 10, 1000), new PriceBar(date.AddDays(1), 10, 12, 9, 10.5, 1000), new PriceBar(date.AddDays(2), 10, 12, 9, 10, 1000)];

                Reader.Setup(r => r.Read(It.IsAny<Stream>())).Returns(bars);
                Builder.SetupGet(b => b.FeatureNames).Returns(["a", "b"]);
                Builder.Setup(b => b.BuildExamples(It.IsAny<IReadOnlyList<PriceBar>>(), It.IsAny<int>())).Returns([.. Train, .. Test]);
                Builder.Setup(b => b.BuildLatestInputs(It.IsAny<IReadOnlyList<PriceBar>>())).Returns([1.0, 2.0]);
                Splitter.Setup(s => s.Split(It.IsAny<IReadOnlyList<ForecastExample>>(), It.IsAny<double>(), It.IsAny<int>())).Returns(new ForecastSplit(Train, Test));
                Model.SetupGet(m => m.Horizon).Returns(5);
                Model.SetupGet(m => m.InputScaler).Returns(new Standardizer([0.0, 0.0], [1.0, 1.0]));
                Model.Setup(m => m.PredictClose(It.IsAny<double[]>(), It.IsAny<double>())).Returns(12.0);
                Trainer.Setup(t => t.Train(It.IsAny<IReadOnlyList<ForecastExample>>(), It.IsAny<int>(), It.IsAny<ForecastOptions>())).Returns(new ForecastTrainingOutcome(Model.Object, new TrainingResult(1, 0.1, [0.1])));
                Evaluator.Setup(e => e.Evaluate(It.IsAny<IForecastModel>(), It.IsAny<IReadOnlyList<ForecastExample>>())).Returns(Score);
                Serializer.Setup(s => s.Load(It.IsAny<Stream>())).Returns(Model.Object);

                Lab = new ForecastLab(Reader.Object, Builder.Object, Splitter.Object, Trainer.Object, Evaluator.Object, Finder.Object, () => { LearnerMade++; return Learner.Object; }, Serializer.Object);
            }

            public Rig WithYearEndBars()
            {
                IReadOnlyList<PriceBar> bars = [new PriceBar(new DateOnly(2023, 12, 28), 10, 11, 9, 10, 1000), new PriceBar(new DateOnly(2024, 1, 2), 10, 12, 9, 10.5, 1000), new PriceBar(new DateOnly(2024, 1, 3), 10, 12, 9, 10, 1000)];

                Reader.Setup(r => r.Read(It.IsAny<Stream>())).Returns(bars);

                return this;
            }

            public Rig Loaded()
            {
                Lab.LoadPrices(new MemoryStream());

                return this;
            }

            public Rig Trained()
            {
                Loaded().Lab.Train(5, 0.7, new ForecastOptions());

                return this;
            }
        }
        // ----------------------------------------------------

        private static ForecastExample Example(int day, double target = 0.01, double[]? inputs = null)
        {
            var date = new DateOnly(2020, 1, 1).AddDays(day);

            return new ForecastExample(date, date.AddDays(1), inputs ?? [day], target, 100.0);
        }
    }
}
