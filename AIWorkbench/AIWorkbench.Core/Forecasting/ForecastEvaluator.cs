#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Scores a model by comparing its predictions with what happened.
    /// </summary>

    public class ForecastEvaluator : IForecastEvaluator
    {
        // ------------------------------------------------
        /// <summary>
        ///     Scores the model.
        /// </summary>

        public ForecastScore Evaluate(IForecastModel model, IReadOnlyList<ForecastExample> examples)
        {
            ArgumentNullException.ThrowIfNull(model);
            ArgumentNullException.ThrowIfNull(examples);

            if(examples.Count == 0)
            {
                throw new ArgumentException("At least one lesson is needed.", nameof(examples));
            }

            double modelAbsolute = 0, baselineAbsolute = 0, modelSquared = 0, baselineSquared = 0;
            var rightDirection = 0;
            var wentUp = 0;

            foreach(var example in examples)
            {
                var predicted = model.PredictReturn(example.Inputs);
                var actual = example.Target;
                var error = predicted - actual;

                modelAbsolute += Math.Abs(error);
                baselineAbsolute += Math.Abs(actual);
                modelSquared += error * error;
                baselineSquared += actual * actual;

                if((predicted > 0) == (actual > 0))
                {
                    rightDirection++;
                }

                if(actual > 0)
                {
                    wentUp++;
                }
            }

            var count = examples.Count;

            return new ForecastScore(count, modelAbsolute / count, baselineAbsolute / count, Math.Sqrt(modelSquared / count), Math.Sqrt(baselineSquared / count), (double)rightDirection / count, (double)wentUp / count);
        }
    }
}
