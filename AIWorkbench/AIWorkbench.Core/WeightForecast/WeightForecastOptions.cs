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
    ///     The settings for a weight forecast experiment.
    /// </summary>

    public class WeightForecastOptions
    {
        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the size of the input, then of each layer after it, for the
        ///     small networks whose weights are forecast.
        /// </summary>

        public int[] LayerSizes { get; set; } = new[] { 2, 3, 1 };

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many epochs a network trains before its early weights are saved.
        /// </summary>

        public int EarlyEpochs { get; set; } = 10;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many epochs a network trains before its late weights are saved.
        /// </summary>

        public int LateEpochs { get; set; } = 150;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the size of each adjustment step while the small networks train.
        /// </summary>

        public double LearningRate { get; set; } = 0.5;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many networks the forecaster learns from.
        /// </summary>

        public int TrainingRuns { get; set; } = 100;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many further networks the forecaster is judged on.
        /// </summary>

        public int TestRuns { get; set; } = 30;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many neurons the forecaster has in its hidden layer.
        /// </summary>

        public int ForecasterHiddenSize { get; set; } = 16;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets how many epochs the forecaster trains for.
        /// </summary>

        public int ForecasterEpochs { get; set; } = 200;

        // ----------------------------------------------------
        /// <summary>
        ///     Gets or sets the size of each adjustment step while the forecaster trains.
        /// </summary>

        public double ForecasterLearningRate { get; set; } = 0.5;
    }
}
