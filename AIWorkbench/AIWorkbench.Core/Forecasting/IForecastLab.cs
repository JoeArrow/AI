#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Market;
using AIWorkbench.Core.Training;

namespace AIWorkbench.Core.Forecasting
{
    // ----------------------------------------------------
    /// <summary>
    ///     Everything the forecasting window does, apart from drawing it:
    ///     load prices, train, score, find misses, correct them, save and
    ///     load the model, and forecast from the newest day.
    /// </summary>

    public interface IForecastLab
    {
        // ------------------------------------------------
        /// <summary>
        ///     True once a price file has been loaded.
        /// </summary>

        bool HasPrices { get; }

        // ------------------------------------------------
        /// <summary>
        ///     True once there is a trained or loaded model.
        /// </summary>

        bool HasModel { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many prices have been loaded.
        /// </summary>

        int PriceCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     How many days are left to test the model on.
        /// </summary>

        int TestCount { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The model's horizon in trading days. Needs a model.
        /// </summary>

        int Horizon { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The prices loaded so far, oldest first, including any days
        ///     added since.
        /// </summary>

        IReadOnlyList<PriceBar> Prices { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The date of the oldest price loaded. Needs prices.
        /// </summary>

        DateOnly FirstDate { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The date of the newest price loaded. Needs prices.
        /// </summary>

        DateOnly LastDate { get; }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a price file. Any model so far is dropped.
        /// </summary>
        /// <param name="stream">
        ///     The CSV file.
        /// </param>

        void LoadPrices(Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Splits the days by date, trains a new model on the older ones
        ///     and scores it on the newer ones.
        /// </summary>
        /// <param name="horizon">
        ///     How many trading days ahead to predict.
        /// </param>
        /// <param name="trainFraction">
        ///     The fraction of days to train on, above 0 and below 1.
        /// </param>
        /// <param name="options">
        ///     How to build and train.
        /// </param>
        /// <param name="startYear">
        ///     The first calendar year of prices to use, or null for all of
        ///     them. Leaving out the oldest years shows whether they help or
        ///     only confuse the model. The newest prices are always kept.
        /// </param>
        /// <returns>
        ///     The score on days the model did not train on.
        /// </returns>
        /// <exception cref="ArgumentException">
        ///     There are no prices from the start year on, or too few to
        ///     leave both training and test days.
        /// </exception>

        ForecastScore Train(int horizon, double trainFraction, ForecastOptions options, int? startYear = null);

        // ------------------------------------------------
        /// <summary>
        ///     Scores the model on the days that are still held back.
        /// </summary>
        /// <returns>
        ///     The score.
        /// </returns>

        ForecastScore Score();

        // ------------------------------------------------
        /// <summary>
        ///     The predicted and actual close for every held-back day.
        /// </summary>
        /// <returns>
        ///     One point per day, oldest first.
        /// </returns>

        IReadOnlyList<ForecastPoint> Predictions();

        // ------------------------------------------------
        /// <summary>
        ///     The held-back days the model got most wrong.
        /// </summary>
        /// <param name="count">
        ///     How many to return at most.
        /// </param>
        /// <returns>
        ///     The misses, biggest first.
        /// </returns>

        IReadOnlyList<ForecastMiss> Misses(int count);

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model what really happened on a day it got wrong.
        ///     The day is then no longer held back, because the model has
        ///     seen it and can no longer be fairly tested on it.
        /// </summary>
        /// <param name="example">
        ///     A held-back day, such as one from Misses.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier days to show again alongside it.
        /// </param>
        /// <param name="options">
        ///     Epochs and learning rate.
        /// </param>
        /// <returns>
        ///     How the learning went.
        /// </returns>

        TrainingResult Teach(ForecastExample example, int replayCount, ForecastOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model what really happened on several days it got
        ///     wrong, all in one go. Every one of them stops being held back.
        ///     If any of them is not a held-back day, nothing is taught.
        /// </summary>
        /// <param name="examples">
        ///     The held-back days, such as some or all of Misses. At least
        ///     one. A day listed twice counts once.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier days to show again alongside them.
        /// </param>
        /// <param name="options">
        ///     Epochs and learning rate.
        /// </param>
        /// <returns>
        ///     How the learning went.
        /// </returns>

        TrainingResult TeachMany(IReadOnlyList<ForecastExample> examples, int replayCount, ForecastOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     Adds a new trading day, such as today's after the close, and
        ///     teaches the model the lesson that day completes. Before
        ///     learning it, the model is asked about that lesson, so the
        ///     result shows how wrong it was on a day it had never seen. The
        ///     new lesson is learned, not held back for testing.
        /// </summary>
        /// <param name="bar">
        ///     The day's prices. It must be later than the newest day so far.
        /// </param>
        /// <param name="replayCount">
        ///     How many earlier days to show again alongside the new lesson.
        /// </param>
        /// <param name="options">
        ///     Epochs and learning rate.
        /// </param>
        /// <returns>
        ///     What happened.
        /// </returns>

        ForecastAddition AddDay(PriceBar bar, int replayCount, ForecastOptions options);

        // ------------------------------------------------
        /// <summary>
        ///     The forecast from the newest day in the price file.
        /// </summary>
        /// <returns>
        ///     The forecast.
        /// </returns>

        ForecastLatest Latest();

        // ------------------------------------------------
        /// <summary>
        ///     Saves the model.
        /// </summary>
        /// <param name="stream">
        ///     Where to write it.
        /// </param>

        void Save(Stream stream);

        // ------------------------------------------------
        /// <summary>
        ///     Loads a saved model and sets the days up around it again.
        ///     Prices must be loaded first.
        /// </summary>
        /// <param name="stream">
        ///     Where to read it from.
        /// </param>
        /// <exception cref="InvalidDataException">
        ///     The stream is not a saved model, or it does not fit this
        ///     program's inputs.
        /// </exception>

        void Load(Stream stream);
    }
}
