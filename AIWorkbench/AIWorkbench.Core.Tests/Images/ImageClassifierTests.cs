#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text;
using System.Text.Json;

using AIWorkbench.Core.Images;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Tests.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     Tests the ImageClassifier class.
    /// </summary>

    [TestClass]
    public class ImageClassifierTests
    {
        // ----------------------------------------------------

        private static RawImage Solid(byte red, byte green, byte blue)
        {
            return new RawImage(1, 1, [red, green, blue]);
        }

        // ----------------------------------------------------

        private static ImageClassifier Build(params string[] categories)
        {
            return new ImageClassifier(new PixelGridFeatureExtractor(1), categories, 7, 8);
        }

        // ----------------------------------------------------

        private static TrainingOptions Options()
        {
            return new TrainingOptions { Epochs = 2000, TargetLoss = 0.02 };
        }

        // ----------------------------------------------------

        private static ImageClassifier Taught()
        {
            var classifier = Build("red", "blue");

            classifier.Teach(
            [
                new LabelledImage(Solid(255, 0, 0), "red"),
                new LabelledImage(Solid(0, 0, 255), "blue"),
                new LabelledImage(Solid(230, 25, 25), "red"),
                new LabelledImage(Solid(25, 25, 230), "blue")
            ], 0, Options());

            return classifier;
        }

        // ----------------------------------------------------

        private static string SaveToText(IImageClassifier classifier)
        {
            using var stream = new MemoryStream();

            classifier.Save(stream);

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        // ----------------------------------------------------

        private static ImageClassifier LoadFromText(string text, int gridSize = 1)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));

            return ImageClassifier.Load(stream, new PixelGridFeatureExtractor(gridSize), 99);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullExtractor_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ImageClassifier(null!, ["a", "b"], 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullCategories_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new ImageClassifier(new PixelGridFeatureExtractor(1), null!, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_FewerThanTwoCategories_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ImageClassifier(new PixelGridFeatureExtractor(1), ["a"], 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_HiddenCountBelowOne_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ImageClassifier(new PixelGridFeatureExtractor(1), ["a", "b"], 1, 0));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BlankCategoryName_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ImageClassifier(new PixelGridFeatureExtractor(1), ["a", " "], 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_DuplicateCategoryNames_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => new ImageClassifier(new PixelGridFeatureExtractor(1), ["a", "A"], 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_BuildsNetworkFromFeaturesAndCategories()
        {
            // ------------
            // Act & Assert

            IImageClassifier classifier = new ImageClassifier(new PixelGridFeatureExtractor(2), ["a", "b", "c"], 1, 5);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Score_NullImage_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.Score(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Score_GivesOneScorePerCategory()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue", "green");

            // ---
            // Act

            var scores = classifier.Score(Solid(255, 0, 0));

            // ------
            // Assert

            Assert.HasCount(3, scores);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Classify_NamesTheHighestScoringCategory()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var image = Solid(255, 0, 0);

            // ---
            // Act

            var scores = classifier.Score(image);
            var name = classifier.Classify(image);

            // ------
            // Assert

            Assert.AreEqual(classifier.Categories[scores[1] > scores[0] ? 1 : 0], name);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_NullExamples_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.Teach(null!, 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_NullOptions_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var examples = new[] { new LabelledImage(Solid(255, 0, 0), "red") };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.Teach(examples, 0, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_NoExamples_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => classifier.Teach([], 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_UnknownCategory_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var examples = new[] { new LabelledImage(Solid(0, 255, 0), "green") };

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => classifier.Teach(examples, 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_LearnsTheCategories_AndRemembersTheExamples()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var examples = new[]
            {
                new LabelledImage(Solid(255, 0, 0), "RED"),
                new LabelledImage(Solid(0, 0, 255), "blue"),
                new LabelledImage(Solid(230, 25, 25), "red"),
                new LabelledImage(Solid(25, 25, 230), "blue")
            };

            // ---
            // Act

            classifier.Teach(examples, 0, Options());

            // ------
            // Assert

            Assert.AreEqual("red", classifier.Classify(Solid(255, 0, 0)));
            Assert.AreEqual("blue", classifier.Classify(Solid(0, 0, 255)));
            Assert.AreEqual(4, classifier.MemoryCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_BlankName_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => classifier.AddCategory(" ", [Solid(0, 255, 0)], 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_NullImages_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.AddCategory("green", null!, 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_NullOptions_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.AddCategory("green", [Solid(0, 255, 0)], 0, null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_NoImages_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => classifier.AddCategory("green", [], 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_NullPicture_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.AddCategory("green", [null!], 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_ExistingName_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentException>(() => classifier.AddCategory("Red", [Solid(0, 255, 0)], 0, Options()));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddCategory_KeepsOldKnowledge_AndLearnsTheNewCategory()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var first = new[]
            {
                new LabelledImage(Solid(255, 0, 0), "red"),
                new LabelledImage(Solid(0, 0, 255), "blue"),
                new LabelledImage(Solid(230, 25, 25), "red"),
                new LabelledImage(Solid(25, 25, 230), "blue")
            };
            classifier.Teach(first, 0, Options());

            // ---
            // Act

            classifier.AddCategory("green", [Solid(0, 255, 0), Solid(25, 230, 25)], 100, Options());

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "red", "blue", "green" }, classifier.Categories.ToArray());
            Assert.AreEqual(3, classifier.Network.OutputCount);
            Assert.AreEqual("red", classifier.Classify(Solid(255, 0, 0)));
            Assert.AreEqual("blue", classifier.Classify(Solid(0, 0, 255)));
            Assert.AreEqual("green", classifier.Classify(Solid(0, 255, 0)));
            Assert.AreEqual(6, classifier.MemoryCount);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Teach_CorrectingAMiss_FixesItWithoutForgettingTheRest()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");
            var first = new[]
            {
                new LabelledImage(Solid(255, 0, 0), "red"),
                new LabelledImage(Solid(0, 0, 255), "blue"),
                new LabelledImage(Solid(230, 25, 25), "red"),
                new LabelledImage(Solid(25, 25, 230), "blue")
            };
            classifier.Teach(first, 0, Options());
            var miss = Solid(120, 0, 130);
            var before = classifier.Classify(miss);
            var answer = before == "red" ? "blue" : "red";

            // ---
            // Act

            classifier.Teach([new LabelledImage(miss, answer)], 100, Options());

            // ------
            // Assert

            Assert.AreEqual(answer, classifier.Classify(miss));
            Assert.AreEqual("red", classifier.Classify(Solid(255, 0, 0)));
            Assert.AreEqual("blue", classifier.Classify(Solid(0, 0, 255)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Save_NullStream_Throws()
        {
            // -------
            // Arrange

            IImageClassifier classifier = Build("red", "blue");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => classifier.Save(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullStream_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => ImageClassifier.Load(null!, new PixelGridFeatureExtractor(1), 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullExtractor_Throws()
        {
            // -------
            // Arrange

            using var stream = new MemoryStream();

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => ImageClassifier.Load(stream, null!, 1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void SaveThenLoad_RestoresCategoriesMemoryAndAnswers()
        {
            // -------
            // Arrange

            var classifier = Taught();
            var image = Solid(255, 0, 0);

            // ---
            // Act

            var text = SaveToText(classifier);
            var loaded = LoadFromText(text);

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "red", "blue" }, loaded.Categories.ToArray());
            Assert.AreEqual(4, loaded.MemoryCount);
            Assert.AreEqual(classifier.Classify(image), loaded.Classify(image));

            var before = classifier.Score(image);
            var after = loaded.Score(image);

            for(var i = 0; i < before.Length; i++)
            {
                Assert.AreEqual(before[i], after[i], 1e-12);
            }
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_ThenKeepLearning_AddsToTheRestoredModel()
        {
            // -------
            // Arrange

            var classifier = Taught();

            // ---
            // Act

            var loaded = LoadFromText(SaveToText(classifier));

            loaded.AddCategory("green", [Solid(0, 255, 0), Solid(25, 230, 25)], 100, Options());

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { "red", "blue", "green" }, loaded.Categories.ToArray());
            Assert.AreEqual(6, loaded.MemoryCount);
            Assert.AreEqual("green", loaded.Classify(Solid(0, 255, 0)));
            Assert.AreEqual("red", loaded.Classify(Solid(255, 0, 0)));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NotAnImageSession_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText("{}"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_JsonNull_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText("null"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_MalformedJson_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<JsonException>(() => LoadFromText("{ not json"));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_ExtractorWithDifferentFeatureCount_Throws()
        {
            // -------
            // Arrange

            var classifier = Taught();
            var text = SaveToText(classifier);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText(text, 2));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_CategoryCountDifferentFromNetwork_Throws()
        {
            // -------
            // Arrange

            var classifier = Taught();
            var text = SaveToText(classifier).Replace("\"Categories\":[\"red\",\"blue\"]", "\"Categories\":[\"red\"]");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText(text));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_DuplicateCategoryNames_Throws()
        {
            // -------
            // Arrange

            var classifier = Taught();
            var text = SaveToText(classifier).Replace("\"Categories\":[\"red\",\"blue\"]", "\"Categories\":[\"red\",\"RED\"]");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText(text));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Load_NullCategories_Throws()
        {
            // -------
            // Arrange

            var classifier = Taught();
            var text = SaveToText(classifier).Replace("\"Categories\":[\"red\",\"blue\"]", "\"Categories\":null");

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<InvalidDataException>(() => LoadFromText(text));
        }
    }
}
