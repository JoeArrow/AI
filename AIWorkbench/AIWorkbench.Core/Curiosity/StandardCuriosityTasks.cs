#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Curiosity
{
    // ----------------------------------------------------
    /// <summary>
    ///     Four tasks on points in a unit square. Three can be learned: are both
    ///     coordinates high, is the first larger than the second, and are the two close
    ///     together. The fourth is pure noise: its answers are fresh random 0s and 1s
    ///     every time, so there is nothing to learn.
    /// </summary>

    public class StandardCuriosityTasks : ICuriosityTaskSource
    {
        private const int HiddenNeurons = 6;
        private const int TrainingPointCount = 40;
        private const int EvaluationPointCount = 100;

        // ----------------------------------------------------
        public IReadOnlyList<CuriosityTask> Create(Random random)
        {
            ArgumentNullException.ThrowIfNull(random);

            return new List<CuriosityTask>
            {
                CreateLearnable("Both inputs high", random, point => point[0] > 0.5 && point[1] > 0.5),
                CreateLearnable("First is larger", random, point => point[0] > point[1]),
                CreateLearnable("Close together", random, point => Math.Abs(point[0] - point[1]) < 0.25),
                CreateNoise(random)
            };
        }

        // ----------------------------------------------------
        private static CuriosityTask CreateLearnable(string name, Random random, Func<double[], bool> rule)
        {
            var training = Build(random, TrainingPointCount, rule);
            var evaluation = Build(random, EvaluationPointCount, rule);

            return new CuriosityTask(name, NewNetwork(random), () => training, evaluation);
        }

        // ----------------------------------------------------
        private static CuriosityTask CreateNoise(Random random)
        {
            Func<double[], bool> coinFlip = _ => random.NextDouble() < 0.5;

            var evaluation = Build(random, EvaluationPointCount, coinFlip);

            return new CuriosityTask("Pure noise", NewNetwork(random), () => Build(random, TrainingPointCount, coinFlip), evaluation);
        }

        // ----------------------------------------------------
        private static INeuralNetwork NewNetwork(Random random)
        {
            return new NeuralNetwork(new[] { 2, HiddenNeurons, 1 }, new SigmoidActivation(), new RandomWeightInitializer(random));
        }

        // ----------------------------------------------------
        private static List<TrainingSample> Build(Random random, int count, Func<double[], bool> rule)
        {
            var samples = new List<TrainingSample>();

            for(var i = 0; i < count; i++)
            {
                var point = new[] { random.NextDouble(), random.NextDouble() };

                samples.Add(new TrainingSample(point, new[] { rule(point) ? 1.0 : 0.0 }));
            }

            return samples;
        }
    }
}
