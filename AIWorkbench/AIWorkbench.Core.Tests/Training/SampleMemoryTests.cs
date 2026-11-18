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
    ///     Tests the SampleMemory class.
    /// </summary>

    [TestClass]
    public class SampleMemoryTests
    {
        private static TrainingSample CreateSample(double input)
        {
            return new TrainingSample(new[] { input }, new[] { 1.0, 0.0 });
        }

        private static SampleMemory CreateMemoryWithFive(int seed)
        {
            var memory = new SampleMemory(new Random(seed));

            for(var i = 1; i <= 5; i++)
            {
                memory.Add(CreateSample(i));
            }

            return memory;
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Constructor_NullRandom_Throws()
        {
            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => new SampleMemory(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Add_NullSample_Throws()
        {
            // -------
            // Arrange

            ISampleMemory memory = new SampleMemory(new Random(1));

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentNullException>(() => memory.Add(null!));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Add_Samples_AreCounted()
        {
            // -------
            // Arrange

            ISampleMemory memory = new SampleMemory(new Random(1));

            // ---
            // Act

            memory.Add(CreateSample(1.0));
            memory.Add(CreateSample(2.0));

            // ------
            // Assert

            Assert.AreEqual(2, memory.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_NegativeCount_Throws()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ------------
            // Act & Assert

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => memory.Sample(-1));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_ReturnsTheRequestedNumber()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ---
            // Act

            var picked = memory.Sample(3);

            // ------
            // Assert

            Assert.AreEqual(3, picked.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_ZeroCount_ReturnsNothing()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ---
            // Act

            var picked = memory.Sample(0);

            // ------
            // Assert

            Assert.AreEqual(0, picked.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_NeverRepeatsASample()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ---
            // Act

            var picked = memory.Sample(5);

            // ------
            // Assert

            Assert.AreEqual(5, picked.Distinct().Count());
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_MoreThanRemembered_ReturnsEverything()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ---
            // Act

            var picked = memory.Sample(50);

            // ------
            // Assert

            Assert.AreEqual(5, picked.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_EmptyMemory_ReturnsNothing()
        {
            // -------
            // Arrange

            ISampleMemory memory = new SampleMemory(new Random(1));

            // ---
            // Act

            var picked = memory.Sample(3);

            // ------
            // Assert

            Assert.AreEqual(0, picked.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Sample_SameSeed_PicksTheSameSamples()
        {
            // -------
            // Arrange

            ISampleMemory first = CreateMemoryWithFive(9);
            ISampleMemory second = CreateMemoryWithFive(9);

            // ---
            // Act

            var firstInputs = first.Sample(3).Select(s => s.Inputs[0]).ToList();
            var secondInputs = second.Sample(3).Select(s => s.Inputs[0]).ToList();

            // ------
            // Assert

            CollectionAssert.AreEqual(firstInputs, secondInputs);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddClass_GivesEverySampleOneMoreTarget()
        {
            // -------
            // Arrange

            ISampleMemory memory = CreateMemoryWithFive(1);

            // ---
            // Act

            memory.AddClass();

            var picked = memory.Sample(5);

            // ------
            // Assert

            Assert.AreEqual(5, picked.Count);
            Assert.IsTrue(picked.All(s => s.Targets[2] == 0.0));
            Assert.IsTrue(picked.All(s => s.Targets.Length == 3));
        }

        // ----------------------------------------------------

        [TestMethod]
        public void AddClass_EmptyMemory_DoesNothing()
        {
            // -------
            // Arrange

            ISampleMemory memory = new SampleMemory(new Random(1));

            // ---
            // Act

            memory.AddClass();

            // ------
            // Assert

            Assert.AreEqual(0, memory.Count);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Samples_ReturnsEverythingRemembered_InOrder()
        {
            // -------
            // Arrange

            var first = CreateSample(1.0);
            var second = CreateSample(2.0);
            ISampleMemory memory = new SampleMemory(new Random(1));

            // ---
            // Act

            memory.Add(first);
            memory.Add(second);

            // ------
            // Assert

            Assert.AreEqual(2, memory.Samples.Count);
            Assert.AreSame(first, memory.Samples[0]);
            Assert.AreSame(second, memory.Samples[1]);
        }

        // ----------------------------------------------------

        [TestMethod]
        public void Samples_AfterAddClass_HaveTheExtraTarget()
        {
            // -------
            // Arrange

            ISampleMemory memory = new SampleMemory(new Random(1));

            memory.Add(CreateSample(1.0));

            // ---
            // Act

            memory.AddClass();

            // ------
            // Assert

            CollectionAssert.AreEqual(new[] { 1.0, 0.0, 0.0 }, memory.Samples[0].Targets);
        }
    }
}
