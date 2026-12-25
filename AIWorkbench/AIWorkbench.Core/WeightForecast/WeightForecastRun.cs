#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.WeightForecast
{
    // ----------------------------------------------------
    /// <summary>
    ///     What happened to one test network: its weights early in training, the weights the
    ///     forecaster predicted for it, the weights real training gave it, and the error on the
    ///     task at each of them.
    /// </summary>

    public class WeightForecastRun
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Creates the record.
        /// </summary>
        /// <param name="earlyWeights">
        ///     The network's weights early in training, as a snapshot.
        /// </param>
        /// <param name="forecastWeights">
        ///     The weights the forecaster predicted, as a snapshot.
        /// </param>
        /// <param name="trainedWeights">
        ///     The weights after real training, as a snapshot.
        /// </param>
        /// <param name="earlyLoss">
        ///     The error at the early weights.
        /// </param>
        /// <param name="forecastLoss">
        ///     The error at the forecast weights.
        /// </param>
        /// <param name="trainedLoss">
        ///     The error at the trained weights.
        /// </param>

        public WeightForecastRun(double[] earlyWeights, double[] forecastWeights, double[] trainedWeights, double earlyLoss, double forecastLoss, double trainedLoss)
        {
            ArgumentNullException.ThrowIfNull(earlyWeights);
            ArgumentNullException.ThrowIfNull(forecastWeights);
            ArgumentNullException.ThrowIfNull(trainedWeights);

            EarlyWeights = (double[])earlyWeights.Clone();
            ForecastWeights = (double[])forecastWeights.Clone();
            TrainedWeights = (double[])trainedWeights.Clone();
            EarlyLoss = earlyLoss;
            ForecastLoss = forecastLoss;
            TrainedLoss = trainedLoss;
        }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the weights early in training.
        /// </summary>

        public double[] EarlyWeights { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the weights the forecaster predicted.
        /// </summary>

        public double[] ForecastWeights { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the weights after real training.
        /// </summary>

        public double[] TrainedWeights { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error at the early weights.
        /// </summary>

        public double EarlyLoss { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error at the forecast weights.
        /// </summary>

        public double ForecastLoss { get; }

        // ----------------------------------------------------
        /// <summary>
        ///     Gets the error at the trained weights.
        /// </summary>

        public double TrainedLoss { get; }
    }
}
