#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Forecasting;
using AIWorkbench.Core.Initialization;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Market;
using AIWorkbench.Core.Persistence;
using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Training;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     The forecast lab: open a price file, train a model to predict a
    ///     later close, see how it did on days it never saw, and teach it the
    ///     real answer for days it got wrong.
    /// </summary>

    public partial class ForecastLabForm : Form
    {
        private static readonly int[] Horizons = [1, 5, 21];
        private const int MissCount = 15;
        private const string PriceFilter = "Price files (*.csv)|*.csv|All files|*.*";
        private const string ModelFilter = "Forecast model (*.json)|*.json";
        private readonly IForecastLab _lab;
        private readonly IForecastScoreDescriber _describer = new ForecastScoreDescriber();
        private readonly DocumentViewers _documents;
        private MainForm? _networkLab;
        private ImageLabForm? _imageLab;
        private WeightForecastLabForm? _weightLab;
        private OptimizerLabForm? _optimizerLab;
        private string _priceFileName = "";

        // ------------------------------------------------
        /// <summary>
        ///     Creates the window with a lab built from the real pieces.
        /// </summary>

        public ForecastLabForm()
        {
            InitializeComponent();

            // The weight forecast lab's menu item is added here, in code, so the designer file stays as it is.

            _optionsMenu.DropDownItems.Add(new ToolStripMenuItem("&Weight forecast lab", null, OnWeightForecastLab));
            _optionsMenu.DropDownItems.Add(new ToolStripMenuItem("&Optimizer lab", null, OnOptimizerLab));

            _horizonCombo.SelectedIndex = 1;
            _lab = CreateLab();
            _documents = new DocumentViewers(this);
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? Icon;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds the lab from the real reader, trainer and so on. Each
        ///     new model gets a learner with its own empty memory.
        /// </summary>

        private static IForecastLab CreateLab()
        {
            var seed = Environment.TickCount;
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(seed));
            var forecastTrainer = new ForecastTrainer(trainer, new RandomWeightInitializer(new Random(seed + 1)));
            var serializer = new ForecastModelSerializer(new ModelSerializer(new SigmoidActivation(), new LinearActivation()));

            return new ForecastLab(
                new PriceCsvReader(),
                new ForecastFeatureBuilder(),
                new ForecastSplitter(),
                forecastTrainer,
                new ForecastEvaluator(),
                new ForecastMissFinder(),
                () => NewLearner(seed + 2),
                serializer);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Makes a learner with a new, empty memory.
        /// </summary>

        private static IForecastLearner NewLearner(int seed)
        {
            var memory = new SampleMemory(new Random(seed));
            var trainer = new Trainer(new MeanSquaredErrorLoss(), new Random(seed + 1));

            return new ForecastLearner(new IncrementalLearner(trainer, memory), memory);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Closes the window, which ends the program.
        /// </summary>

        private void OnExit(object? sender, EventArgs e)
        {
            Close();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens the original network window, which shows a small
        ///     network learning on dots, in a window that does not block this
        ///     one. If it is already open, it is brought to the front.
        /// </summary>

        private void OnNetworkLab(object? sender, EventArgs e)
        {
            if(_networkLab is not null)
            {
                _networkLab.Activate();

                return;
            }

            _networkLab = new MainForm();

            _networkLab.FormClosed += (s, args) => _networkLab = null;

            _networkLab.Show(this);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens the image lab in a window that does not block this one.
        ///     If it is already open, it is brought to the front.
        /// </summary>

        private void OnImageLab(object? sender, EventArgs e)
        {
            if(_imageLab is not null)
            {
                _imageLab.Activate();

                return;
            }

            _imageLab = new ImageLabForm();

            _imageLab.FormClosed += (s, args) => _imageLab = null;

            _imageLab.Show(this);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens the weight forecast lab in a window that does not block this one.
        ///     If it is already open, it is brought to the front.
        /// </summary>

        private void OnWeightForecastLab(object? sender, EventArgs e)
        {
            if(_weightLab is not null)
            {
                _weightLab.Activate();

                return;
            }

            _weightLab = new WeightForecastLabForm();

            _weightLab.FormClosed += (s, args) => _weightLab = null;

            _weightLab.Show(this);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens the optimizer lab in a window that does not block this one.
        ///     If it is already open, it is brought to the front.
        /// </summary>

        private void OnOptimizerLab(object? sender, EventArgs e)
        {
            if(_optimizerLab is not null)
            {
                _optimizerLab.Activate();

                return;
            }

            _optimizerLab = new OptimizerLabForm();

            _optimizerLab.FormClosed += (s, args) => _optimizerLab = null;

            _optimizerLab.Show(this);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Shows how to use the labs.
        /// </summary>

        private void OnHelp(object? sender, EventArgs e)
        {
            _documents.Show("Help", "Help.md");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a price file.
        /// </summary>

        private void OnOpenPrices(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = PriceFilter, Title = "Open a price file" };

            if(dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(dialog.FileName);

                _lab.LoadPrices(stream);
            }
            catch(Exception ex) when(IsFileProblem(ex))
            {
                Report($"Could not read {Path.GetFileName(dialog.FileName)}: {ex.Message}");

                return;
            }

            _priceFileName = Path.GetFileName(dialog.FileName);
            _savePricesButton.Enabled = true;

            ShowPricesInfo();

            _startYearBox.Minimum = _lab.FirstDate.Year;
            _startYearBox.Maximum = _lab.LastDate.Year;
            _startYearBox.Value = _startYearBox.Minimum;
            _trainGroup.Enabled = true;
            _openModelButton.Enabled = true;

            ClearResults();

            Report($"Read {_lab.PriceCount} days from {Path.GetFileName(dialog.FileName)}. Choose what to predict and press Train.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Asks for a new trading day and teaches the model the lesson it
        ///     completes.
        /// </summary>

        private void OnAddDay(object? sender, EventArgs e)
        {
            using var dialog = new AddDayForm(_lab.LastDate, _lab.Prices[^1].Close);

            if(dialog.ShowDialog(this) != DialogResult.OK || dialog.Bar is null)
            {
                return;
            }

            ForecastAddition addition;

            Cursor = Cursors.WaitCursor;

            try
            {
                addition = _lab.AddDay(dialog.Bar, (int)_replayBox.Value, Options());
            }
            catch(Exception ex) when(ex is ArgumentException or InvalidOperationException)
            {
                Report($"Cannot add that day: {ex.Message}");

                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ShowPricesInfo();
            ShowResults();

            Report(addition.LessonsLearned == 0
                ? $"Added {addition.Date:yyyy-MM-dd}. It did not complete a new lesson, so there was nothing to learn yet."
                : $"Added {addition.Date:yyyy-MM-dd}. It completed {addition.LessonsLearned} lesson(s). Before learning them, the model's predictions were off by {addition.ErrorBefore:0.0%} on average; it has now learned them. Use Save prices to keep the new day in your file.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves all the prices, including added days, as a CSV file.
        /// </summary>

        private void OnSavePrices(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = PriceFilter, DefaultExt = "csv", FileName = _priceFileName, Title = "Save the prices" };

            if(!_lab.HasPrices || dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.Create(dialog.FileName);

                new PriceCsvWriter().Write(_lab.Prices, stream);

                Report($"Saved {_lab.PriceCount} days to {Path.GetFileName(dialog.FileName)}.");
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                Report($"Could not save: {ex.Message}");
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Trains a new model and shows how it did.
        /// </summary>

        private void OnTrain(object? sender, EventArgs e)
        {
            var horizon = Horizons[Math.Max(0, _horizonCombo.SelectedIndex)];

            Cursor = Cursors.WaitCursor;

            try
            {
                _lab.Train(horizon, (double)_fractionBox.Value / 100.0, Options(), (int)_startYearBox.Value);
            }
            catch(Exception ex) when(ex is ArgumentException or InvalidOperationException)
            {
                Report($"Cannot train: {ex.Message}");

                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ShowResults();

            Report($"Trained a model with {_hiddenBox.Value} hidden neurons for {_epochsBox.Value} rounds, predicting {horizon} trading day(s) ahead, using prices from {_startYearBox.Value} on. It was tested on {_lab.TestCount} days it never saw.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model the real answer for the chosen misses.
        /// </summary>

        private void OnTeach(object? sender, EventArgs e)
        {
            TeachMisses(_missList.SelectedItems.Cast<ListViewItem>());
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model the real answer for every miss in the list.
        /// </summary>

        private void OnTeachAll(object? sender, EventArgs e)
        {
            TeachMisses(_missList.Items.Cast<ListViewItem>());
        }

        // ------------------------------------------------
        /// <summary>
        ///     Teaches the model what really happened on the days of the
        ///     given list items, all in one go.
        /// </summary>

        private void TeachMisses(IEnumerable<ListViewItem> items)
        {
            var misses = items.Select(i => i.Tag).OfType<ForecastMiss>().ToList();

            if(misses.Count == 0)
            {
                return;
            }

            TrainingResult result;

            Cursor = Cursors.WaitCursor;

            try
            {
                result = _lab.TeachMany(misses.Select(m => m.Example).ToList(), (int)_replayBox.Value, Options());
            }
            catch(Exception ex) when(ex is ArgumentException or InvalidOperationException)
            {
                Report($"Cannot teach those days: {ex.Message}");

                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            ShowResults();

            Report($"Taught {misses.Count} day(s), {misses.Min(m => m.Example.TargetDate):yyyy-MM-dd} to {misses.Max(m => m.Example.TargetDate):yyyy-MM-dd}, in {result.EpochsRun} rounds. Those days are no longer held back, so they are no longer part of the test.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the model.
        /// </summary>

        private void OnSaveModel(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = ModelFilter, DefaultExt = "json", Title = "Save the forecast model" };

            if(!_lab.HasModel || dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.Create(dialog.FileName);

                _lab.Save(stream);

                Report($"Saved the model to {Path.GetFileName(dialog.FileName)}.");
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                Report($"Could not save: {ex.Message}");
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens a saved model and tests it on this price file.
        /// </summary>

        private void OnOpenModel(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = ModelFilter, Title = "Open a forecast model" };

            if(!_lab.HasPrices || dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(dialog.FileName);

                _lab.Load(stream);
            }
            catch(Exception ex) when(IsFileProblem(ex))
            {
                Report($"Could not open {Path.GetFileName(dialog.FileName)}: {ex.Message}");

                return;
            }

            ShowResults();

            Report($"Opened {Path.GetFileName(dialog.FileName)}: it predicts {_lab.Horizon} trading day(s) ahead. The newest days are held back to test it.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Lets a miss be taught only when one is chosen.
        /// </summary>

        private void OnMissSelected(object? sender, EventArgs e)
        {
            _teachButton.Enabled = _missList.SelectedItems.Count > 0;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Redraws the chart, the score, the misses and the forecast
        ///     from the lab's current model.
        /// </summary>

        private void ShowResults()
        {
            _chart.SetPoints(_lab.Predictions());

            _summaryLabel.Text = _lab.TestCount > 0 ? _describer.Describe(_lab.Score()) : "No held-back days are left to test the model on.";

            _missList.Items.Clear();

            foreach(var miss in _lab.Misses(MissCount))
            {
                var predicted = miss.Example.BaseClose * Math.Exp(miss.Predicted);
                var actual = miss.Example.BaseClose * Math.Exp(miss.Actual);
                var off = Math.Exp(miss.Error) - 1.0;
                var item = new ListViewItem(miss.Example.TargetDate.ToString("yyyy-MM-dd")) { Tag = miss };

                item.SubItems.Add(predicted.ToString("0.00"));
                item.SubItems.Add(actual.ToString("0.00"));
                item.SubItems.Add(off.ToString("+0.0%;-0.0%;0.0%"));
                _missList.Items.Add(item);
            }

            var latest = _lab.Latest();
            var change = latest.PredictedClose / latest.LastClose - 1.0;

            _latestLabel.Text = $"Newest day in the file: {latest.AsOf:yyyy-MM-dd}, close {latest.LastClose:0.00}.{Environment.NewLine}{Environment.NewLine}"
                + $"The model's forecast for {latest.Horizon} trading day(s) later: {latest.PredictedClose:0.00} ({change:+0.0%;-0.0%;0.0%}).{Environment.NewLine}{Environment.NewLine}"
                + "Compare the score with the \"no change\" guess before believing it. A teaching model, not investment advice.";

            _missGroup.Enabled = true;
            _teachButton.Enabled = false;
            _teachAllButton.Enabled = _missList.Items.Count > 0;
            _addDayButton.Enabled = true;
            _saveModelButton.Enabled = true;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Shows the price file's name, how many days it holds and the
        ///     dates it covers.
        /// </summary>

        private void ShowPricesInfo()
        {
            _pricesLabel.Text = $"{_priceFileName}: {_lab.PriceCount} days, {_lab.FirstDate:yyyy-MM-dd} to {_lab.LastDate:yyyy-MM-dd}.";
        }

        // ------------------------------------------------
        /// <summary>
        ///     Clears everything that belonged to the previous model.
        /// </summary>

        private void ClearResults()
        {
            _chart.SetPoints([]);
            _summaryLabel.Text = "";
            _missList.Items.Clear();
            _missGroup.Enabled = false;
            _teachButton.Enabled = false;
            _teachAllButton.Enabled = false;
            _addDayButton.Enabled = false;
            _saveModelButton.Enabled = false;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The training settings from the boxes.
        /// </summary>

        private ForecastOptions Options()
        {
            return new ForecastOptions { HiddenCount = (int)_hiddenBox.Value, Epochs = (int)_epochsBox.Value, LearningRate = (double)_rateBox.Value };
        }

        // ------------------------------------------------
        /// <summary>
        ///     True for the problems a bad or unreadable file can cause.
        /// </summary>

        private static bool IsFileProblem(Exception ex)
        {
            return ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException or FormatException or ArgumentException;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a line to the log.
        /// </summary>

        private void Report(string text)
        {
            _log.AppendText(text + Environment.NewLine);
        }
    }
}
