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
    ///     Holds the prices, the model and the held-back days, and ties the
    ///     forecasting pieces together.
    /// </summary>

    public class ForecastLab : IForecastLab
    {
        private const double DefaultTrainFraction = 0.8;

        private readonly IPriceCsvReader _reader;
        private readonly IForecastFeatureBuilder _builder;
        private readonly IForecastSplitter _splitter;
        private readonly IForecastTrainer _trainer;
        private readonly IForecastEvaluator _evaluator;
        private readonly IForecastMissFinder _missFinder;
        private readonly Func<IForecastLearner> _learnerFactory;
        private readonly IForecastModelSerializer _serializer;
        private IReadOnlyList<PriceBar> _bars = [];
        private List<ForecastExample> _test = [];
        private IForecastModel? _model;
        private IForecastLearner? _learner;
        private double _trainFraction = DefaultTrainFraction;
        private int? _startYear;
        private DateOnly _lastLessonDate = DateOnly.MinValue;

        // ------------------------------------------------
        /// <summary>
        ///     Creates a lab.
        /// </summary>
        /// <param name="reader">
        ///     Reads the price file.
        /// </param>
        /// <param name="builder">
        ///     Turns prices into lessons.
        /// </param>
        /// <param name="splitter">
        ///     Divides lessons into training and test days.
        /// </param>
        /// <param name="trainer">
        ///     Builds and trains a model.
        /// </param>
        /// <param name="evaluator">
        ///     Scores a model.
        /// </param>
        /// <param name="missFinder">
        ///     Finds the biggest misses.
        /// </param>
        /// <param name="learnerFactory">
        ///     Makes a learner with a new, empty memory. It is called every
        ///     time a model is trained or loaded, so that days remembered for
        ///     an earlier model never leak into a new one.
        /// </param>
        /// <param name="serializer">
        ///     Saves and loads models.
        /// </param>

        public ForecastLab(
            IPriceCsvReader reader,
            IForecastFeatureBuilder builder,
            IForecastSplitter splitter,
            IForecastTrainer trainer,
            IForecastEvaluator evaluator,
            IForecastMissFinder missFinder,
            Func<IForecastLearner> learnerFactory,
            IForecastModelSerializer serializer)
        {
            ArgumentNullException.ThrowIfNull(reader);
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(splitter);
            ArgumentNullException.ThrowIfNull(trainer);
            ArgumentNullException.ThrowIfNull(evaluator);
            ArgumentNullException.ThrowIfNull(missFinder);
            ArgumentNullException.ThrowIfNull(learnerFactory);
            ArgumentNullException.ThrowIfNull(serializer);

            _reader = reader;
            _builder = builder;
            _splitter = splitter;
            _trainer = trainer;
            _evaluator = evaluator;
            _missFinder = missFinder;
            _learnerFactory = learnerFactory;
            _serializer = serializer;
        }

        // ------------------------------------------------
        /// <summary>
        ///     True once a price file has been loaded.
        /// </summary>

        public bool HasPrices => _bars.Count > 0;

        // ------------------------------------------------
        /// <summary>
        ///     True once there is a model.
        /// </summary>

        public bool HasModel => _model is not null;

        // ------------------------------------------------
        /// <summary>
        ///     How many prices have been loaded.
        /// </summary>

        public int PriceCount => _bars.Count;

        // ------------------------------------------------
        /// <summary>
        ///     How many days are left to test on.
        /// </summary>

        public int TestCount => _test.Count;

        // ------------------------------------------------
        /// <summary>
        ///     The model's horizon in trading days.
        /// </summary>

        public int Horizon => RequireModel().Horizon;

        // ------------------------------------------------
        /// <summary>
        ///     The prices loaded so far.
        /// </summary>

        public IReadOnlyList<PriceBar> Prices => _bars;

        // ------------------------------------------------
        /// <summary>
        ///     The date of the oldest price loaded.
        /// </summary>

        public DateOnly FirstDate
        {
            get
            {
                RequirePrices();

                return _bars[0].Date;
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     The date of the newest price loaded.
        /// </summary>

        public DateOnly LastDate
        {
            get
            {
                RequirePrices();

                return _bars[^1].Date;
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a price file and drops any model.
        /// </summary>

        public void LoadPrices(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            _bars = _reader.Read(stream);
            _model = null;
            _learner = null;
            _test = [];
            _startYear = null;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Trains a new model and scores it.
        /// </summary>

        public ForecastScore Train(int horizon, double trainFraction, ForecastOptions options, int? startYear = null)
        {
            RequirePrices();

            var split = _splitter.Split(_builder.BuildExamples(BarsFrom(_bars, startYear), horizon), trainFraction, horizon);
            var model = _trainer.Train(split.Train, horizon, options).Model;

            Adopt(model, split, trainFraction, startYear);

            return _evaluator.Evaluate(model, _test);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Scores the model on the held-back days.
        /// </summary>

        public ForecastScore Score()
        {
            var model = RequireModel();

            if(_test.Count == 0)
            {
                throw new InvalidOperationException("There are no held-back days left to test on.");
            }

            return _evaluator.Evaluate(model, _test);
        }

        // ------------------------------------------------
        /// <summary>
        ///     The predicted and actual close for every held-back day.
        /// </summary>

        public IReadOnlyList<ForecastPoint> Predictions()
        {
            var model = RequireModel();

            return _test.Select(e => new ForecastPoint(e.TargetDate, model.PredictClose(e.Inputs, e.BaseClose), e.BaseClose * Math.Exp(e.Target))).ToList();
        }

        // ------------------------------------------------
        /// <summary>
        ///     The held-back days the model got most wrong.
        /// </summary>

        public IReadOnlyList<ForecastMiss> Misses(int count)
        {
            var model = RequireModel();

            return _missFinder.Largest(model, _test, count);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model a held-back day, which then stops being
        ///     held back.
        /// </summary>

        public TrainingResult Teach(ForecastExample example, int replayCount, ForecastOptions options)
        {
            ArgumentNullException.ThrowIfNull(example);

            return TeachMany([example], replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model several held-back days, which then stop
        ///     being held back.
        /// </summary>

        public TrainingResult TeachMany(IReadOnlyList<ForecastExample> examples, int replayCount, ForecastOptions options)
        {
            ArgumentNullException.ThrowIfNull(examples);

            var model = RequireModel();
            var days = examples.Distinct().ToList();

            if(days.Count == 0)
            {
                throw new ArgumentException("At least one day is needed.", nameof(examples));
            }

            if(days.Any(d => !_test.Contains(d)))
            {
                throw new ArgumentException("Every day must be one of the held-back days.", nameof(examples));
            }

            _test.RemoveAll(days.Contains);

            return _learner!.Learn(model, days, replayCount, options);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a new day and learns the lesson it completes.
        /// </summary>

        public ForecastAddition AddDay(PriceBar bar, int replayCount, ForecastOptions options)
        {
            ArgumentNullException.ThrowIfNull(bar);

            var model = RequireModel();

            if(bar.Date <= _bars[^1].Date)
            {
                throw new ArgumentException("The new day must be later than the newest day already loaded.", nameof(bar));
            }

            var bars = _bars.Append(bar).ToList();
            var lessons = _builder.BuildExamples(BarsFrom(bars, _startYear), model.Horizon).Where(e => e.Date > _lastLessonDate).ToList();
            var errorBefore = lessons.Count == 0 ? 0.0 : lessons.Average(e => Math.Abs(model.PredictReturn(e.Inputs) - e.Target));
            var training = lessons.Count == 0 ? null : _learner!.Learn(model, lessons, replayCount, options);

            _bars = bars;

            if(lessons.Count > 0)
            {
                _lastLessonDate = lessons.Max(e => e.Date);
            }

            return new ForecastAddition(bar.Date, lessons.Count, errorBefore, training);
        }

        // ------------------------------------------------
        /// <summary>
        ///     The forecast from the newest day.
        /// </summary>

        public ForecastLatest Latest()
        {
            var model = RequireModel();
            var last = _bars[^1];

            return new ForecastLatest(last.Date, last.Close, model.PredictClose(_builder.BuildLatestInputs(_bars), last.Close), model.Horizon);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the model.
        /// </summary>

        public void Save(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            _serializer.Save(RequireModel(), stream);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Loads a model and sets the days up around it.
        /// </summary>

        public void Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            RequirePrices();

            var model = _serializer.Load(stream);

            if(model.InputScaler.Count != _builder.FeatureNames.Count)
            {
                throw new InvalidDataException("That model was made for a different set of inputs.");
            }

            var split = _splitter.Split(_builder.BuildExamples(BarsFrom(_bars, _startYear), model.Horizon), _trainFraction, model.Horizon);

            Adopt(model, split, _trainFraction, _startYear);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Makes the model current: a fresh learner remembers the
        ///     training days, and the test days are held back.
        /// </summary>

        private void Adopt(IForecastModel model, ForecastSplit split, double trainFraction, int? startYear)
        {
            var learner = _learnerFactory();

            learner.Remember(model, split.Train);

            _model = model;
            _learner = learner;
            _test = split.Test.ToList();
            _trainFraction = trainFraction;
            _startYear = startYear;
            _lastLessonDate = split.Train.Concat(split.Test).Select(e => e.Date).DefaultIfEmpty(DateOnly.MinValue).Max();
        }

        // ------------------------------------------------
        /// <summary>
        ///     The prices from the start year on, or all of them when there
        ///     is no start year.
        /// </summary>

        private static IReadOnlyList<PriceBar> BarsFrom(IReadOnlyList<PriceBar> all, int? startYear)
        {
            if(startYear is null)
            {
                return all;
            }

            var bars = all.Where(b => b.Date.Year >= startYear).ToList();

            if(bars.Count == 0)
            {
                throw new ArgumentException("There are no prices from that year on.", nameof(startYear));
            }

            return bars;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Stops if no prices are loaded.
        /// </summary>

        private void RequirePrices()
        {
            if(!HasPrices)
            {
                throw new InvalidOperationException("Load a price file first.");
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the model, or stops if there is none.
        /// </summary>

        private IForecastModel RequireModel()
        {
            return _model ?? throw new InvalidOperationException("Train or load a model first.");
        }
    }
}
