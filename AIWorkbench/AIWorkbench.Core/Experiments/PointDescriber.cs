#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;

using AIWorkbench.Core.Network;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Experiments
{
    // ----------------------------------------------------
    /// <summary>
    ///     Turns a taught point into the text shown when the user hovers
    ///     over it: its position, the correct category, the network's
    ///     category, and the raw output the network gives for each category,
    ///     with a note on how to read those outputs.
    /// </summary>

    public class PointDescriber : IPointDescriber
    {
        // ------------------------------------------------
        /// <summary>
        ///     Describes a taught point.
        /// </summary>
        /// <param name="sample">
        ///     The taught point, with two inputs (x and y).
        /// </param>
        /// <param name="network">
        ///     The network to ask about the point.
        /// </param>
        /// <param name="classNames">
        ///     The names of the categories, in output order. A category with
        ///     no name is shown as "Category" and its number.
        /// </param>
        /// <returns>
        ///     A few lines of text.
        /// </returns>

        public string Describe(TrainingSample sample, INeuralNetwork network, IReadOnlyList<string> classNames)
        {
            return string.Join(Environment.NewLine, DescribeLines(sample, network, classNames).Select(l => l.Text));
        }

        // ------------------------------------------------
        /// <summary>
        ///     Describes a taught point as separate lines, each with a tone.
        /// </summary>
        /// <param name="sample">
        ///     The taught point, with two inputs (x and y).
        /// </param>
        /// <param name="network">
        ///     The network to ask about the point.
        /// </param>
        /// <param name="classNames">
        ///     The names of the categories, in output order. A category with
        ///     no name is shown as "Category" and its number.
        /// </param>
        /// <returns>
        ///     The lines. The line saying what the model answers is Good when
        ///     the model is right and Bad when it is wrong.
        /// </returns>

        public IReadOnlyList<DescribedLine> DescribeLines(TrainingSample sample, INeuralNetwork network, IReadOnlyList<string> classNames)
        {
            ArgumentNullException.ThrowIfNull(sample);
            ArgumentNullException.ThrowIfNull(network);
            ArgumentNullException.ThrowIfNull(classNames);

            if(sample.Inputs.Length != 2)
            {
                throw new ArgumentException("A point needs exactly two inputs.", nameof(sample));
            }

            var outputs = network.Predict(sample.Inputs);
            var said = IndexOfLargest(outputs);
            var correct = IndexOfLargest(sample.Targets);
            var isRight = said == correct;

            var retVal = new List<DescribedLine>
            {
                new($"Point: x = {Format(sample.Inputs[0], "0.00")}, y = {Format(sample.Inputs[1], "0.00")}", LineTone.Normal),
                new($"Correct answer: {NameOf(classNames, correct)}", LineTone.Normal),
                new($"Model says: {NameOf(classNames, said)} ({(isRight ? "right" : "WRONG")})", isRight ? LineTone.Good : LineTone.Bad),
                new("Model's output for each category (0 = no, 1 = yes; the highest wins):", LineTone.Normal)
            };

            for(var i = 0; i < outputs.Length; i++)
            {
                retVal.Add(new DescribedLine($"  {NameOf(classNames, i)}: {Format(outputs[i], "0.000")}", LineTone.Normal));
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Writes a number with a dot for the decimal point.
        /// </summary>

        private static string Format(double value, string format)
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the name of a category, or a numbered name when it has none.
        /// </summary>

        private static string NameOf(IReadOnlyList<string> classNames, int index)
        {
            return index < classNames.Count ? classNames[index] : $"Category {index + 1}";
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the index of the largest value.
        /// </summary>

        private static int IndexOfLargest(double[] values)
        {
            var retVal = 0;

            for(var i = 1; i < values.Length; i++)
            {
                if(values[i] > values[retVal])
                {
                    retVal = i;
                }
            }

            return retVal;
        }
    }
}
