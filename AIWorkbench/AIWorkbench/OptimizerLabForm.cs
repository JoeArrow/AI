#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Optimizers;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     Lets you watch the optimizer experiment. A tiny network is trained, by evolution alone, to be
    ///     an optimizer: the thing that decides how far to move each weight of another network. Its
    ///     training error falls as the generations pass. Then it, plain SGD and Adam each train networks
    ///     on new problems, and the lower chart shows how fast the error falls for each.
    /// </summary>

    public class OptimizerLabForm : Form
    {
        private static readonly Color _sgdColor = Color.SteelBlue;
        private static readonly Color _adamColor = Color.SeaGreen;
        private static readonly Color _learnedColor = Color.OrangeRed;
        private const string AllProblems = "All new problems (average)";
        private readonly NumericUpDown _seed = new NumericUpDown { Minimum = 1, Maximum = 9999, Value = 1, Width = 70 };
        private readonly NumericUpDown _generations = new NumericUpDown { Minimum = 10, Maximum = 500, Value = 150, Width = 70 };
        private readonly NumericUpDown _seedCount = new NumericUpDown { Minimum = 2, Maximum = 20, Value = 5, Width = 60 };
        private readonly Button _run = new Button { Text = "&Run experiment", AutoSize = true };
        private readonly Button _runSeeds = new Button { Text = "Run &several seeds", AutoSize = true };
        private readonly Label _status = new Label { AutoSize = true, Padding = new Padding(8, 6, 0, 0) };
        private readonly Label _summary = new Label { AutoSize = false, Height = 48, Dock = DockStyle.Top, Padding = new Padding(0, 8, 0, 4), Font = new Font(SystemFonts.MessageBoxFont!, FontStyle.Bold) };
        private readonly ListView _scores = new ListView { View = View.Details, FullRowSelect = true, Dock = DockStyle.Fill, Height = 100 };
        private readonly OptimizerChartControl _trainingChart = new OptimizerChartControl { Dock = DockStyle.Fill };
        private readonly OptimizerChartControl _curveChart = new OptimizerChartControl { Dock = DockStyle.Fill };
        private readonly ComboBox _problem = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top, Enabled = false };
        private readonly List<double> _history = new List<double>();
        private readonly OptimizerExperimentOptions _options = new OptimizerExperimentOptions();
        private IOptimizerBenchmark? _benchmark;
        private OptimizerExperimentResult? _result;
        private double[][][]? _curves;
        private int _firstSeed;
        private int _totalRuns = 1;
        private int _currentRun;

        // ------------------------------------------------
        /// <summary>
        ///     Creates the form.
        /// </summary>

        public OptimizerLabForm()
        {
            Text = "Optimizer lab";
            ClientSize = new Size(1100, 700);
            StartPosition = FormStartPosition.Manual;
            Padding = new Padding(10);

            _run.Click += OnRun;
            _runSeeds.Click += OnRunSeeds;
            _problem.SelectedIndexChanged += OnProblemChanged;
            SetColumns(("Optimizer", 100), ("Memory per weight", 130), ("Learning rate", 100), ("Training problems", 130), ("New problems", 110));

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = false };

            bar.Controls.Add(new Label { Text = "Seed", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            bar.Controls.Add(_seed);
            bar.Controls.Add(new Label { Text = "Generations", AutoSize = true, Padding = new Padding(12, 6, 4, 0) });
            bar.Controls.Add(_generations);
            bar.Controls.Add(_run);
            bar.Controls.Add(new Label { Text = "Seeds", AutoSize = true, Padding = new Padding(16, 6, 4, 0) });
            bar.Controls.Add(_seedCount);
            bar.Controls.Add(_runSeeds);
            bar.Controls.Add(_status);

            var curves = new Panel { Dock = DockStyle.Fill };

            curves.Controls.Add(_curveChart);
            curves.Controls.Add(_problem);

            var charts = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };

            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            charts.Controls.Add(_trainingChart, 0, 0);
            charts.Controls.Add(curves, 1, 0);

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };

            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.Controls.Add(_scores, 0, 0);
            body.Controls.Add(charts, 0, 1);

            var note = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 100,
                Padding = new Padding(0, 8, 0, 0),
                Text = "Left: the learned optimizer is a tiny network that is never told how to optimize. Each generation it is changed at random, "
                    + "the changes that helped are kept, and its error on the training problems falls. The dashed lines are plain SGD and Adam, each at its best learning rate. "
                    + "Right: on problems none of them has seen, how fast each one lowers the error of a fresh network. Memory per weight is how many extra numbers "
                    + "the optimizer must keep for every weight of the network it trains. Run several seeds repeats the whole experiment with the next seed numbers in turn, "
                    + "and shows the average error, how much it varied, and how often each optimizer was the best, so that one lucky run cannot mislead."
            };

            Controls.Add(body);
            Controls.Add(note);
            Controls.Add(_summary);
            Controls.Add(bar);

            _summary.Text = "Press Run experiment.";
            _trainingChart.Show("Learned optimizer: error on the training problems", "generation", 1, Array.Empty<ChartSeries>());
            _curveChart.Show("Error while training a network on a new problem", "step", 0, Array.Empty<ChartSeries>());
        }

        // ------------------------------------------------
        /// <summary>
        ///     Centres the window on the window that opened it, kept on the screen
        ///     that window is on.
        /// </summary>

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if(Owner != null)
            {
                var area = Screen.FromControl(Owner).WorkingArea;
                var left = Owner.Left + (Owner.Width - Width) / 2;
                var top = Owner.Top + (Owner.Height - Height) / 2;

                Location = new Point(
                    Math.Max(area.Left, Math.Min(left, area.Right - Width)),
                    Math.Max(area.Top, Math.Min(top, area.Bottom - Height)));
            }
        }

        // ------------------------------------------------
        private async void OnRun(object? sender, EventArgs e)
        {
            SetBusy(true);
            ResetDisplay();

            _summary.Text = "Training the learned optimizer...";
            _status.Text = "Choosing the baselines' learning rates, then training...";

            try
            {
                var seed = (int)_seed.Value;
                var generations = (int)_generations.Value;

                _firstSeed = seed;
                _totalRuns = 1;

                var result = await Task.Run(() => Execute(seed, generations));

                _result = result;
                _status.Text = "Measuring the learning curves...";
                _curves = await Task.Run(() => MeasureCurves(result));

                ShowResult(result);

                _status.Text = "Done.";
            }
            catch(Exception ex)
            {
                _status.Text = ex.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ------------------------------------------------
        private async void OnRunSeeds(object? sender, EventArgs e)
        {
            SetBusy(true);
            ResetDisplay();

            _summary.Text = "Running the experiment for several seeds...";

            try
            {
                var first = (int)_seed.Value;
                var count = (int)_seedCount.Value;
                var generations = (int)_generations.Value;

                _firstSeed = first;
                _totalRuns = count;

                var study = await Task.Run(() => ExecuteSeeds(first, count, generations));

                ShowStudy(study);

                _status.Text = "Done.";
            }
            catch(Exception ex)
            {
                _status.Text = ex.Message;
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ------------------------------------------------
        private void ResetDisplay()
        {
            _result = null;
            _curves = null;
            _currentRun = 0;
            _history.Clear();
            _scores.Items.Clear();
            _problem.Items.Clear();
            _problem.Enabled = false;
            _trainingChart.Show("Learned optimizer: error on the training problems", "generation", 1, Array.Empty<ChartSeries>());
            _curveChart.Show("Error while training a network on a new problem", "step", 0, Array.Empty<ChartSeries>());
            _status.Text = "Choosing the baselines' learning rates, then training...";
        }

        private OptimizerExperimentResult Execute(int seed, int generations)
        {
            _options.Learned.Generations = generations;

            return CreateExperiment().Run(_options, new Random(seed), (generation, loss) => ShowProgress(0, generation, loss));
        }

        // ------------------------------------------------
        private OptimizerSeedStudyResult ExecuteSeeds(int firstSeed, int count, int generations)
        {
            _options.Learned.Generations = generations;

            return new OptimizerSeedStudy(CreateExperiment()).Run(_options, firstSeed, count, ShowProgress);
        }

        // ------------------------------------------------
        private OptimizerExperiment CreateExperiment()
        {
            var snapshotter = new WeightSnapshotter();
            var loss = new MeanSquaredErrorLoss();
            var activation = new SigmoidActivation();
            var benchmark = new OptimizerBenchmark(new GradientCalculator(loss, snapshotter, activation), loss, snapshotter, activation);

            _benchmark = benchmark;

            return new OptimizerExperiment(new HyperplaneTaskSource(snapshotter), benchmark, new LearnedOptimizerTrainer(benchmark, snapshotter), snapshotter);
        }

        // ------------------------------------------------
        private void ShowProgress(int run, int generation, double loss)
        {
            if(IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(() =>
                {
                    if(run != _currentRun)
                    {
                        _currentRun = run;
                        _history.Clear();
                    }

                    _history.Add(loss);
                    _trainingChart.Show("Learned optimizer: error on the training problems", "generation", 1, new[] { new ChartSeries("Learned optimizer", _learnedColor, _history.ToArray()) });

                    var progress = $"generation {generation} of {_options.Learned.Generations}";

                    _status.Text = _totalRuns == 1 ? char.ToUpper(progress[0]) + progress.Substring(1) : $"Seed {_firstSeed + run} ({run + 1} of {_totalRuns}): {progress}";
                });
            }
        }

        private double[][][] MeasureCurves(OptimizerExperimentResult result)
        {
            return result.Scores
                .Select(score => result.TestTasks.Select(task => _benchmark!.LossCurve(score.CreateOptimizer(), task, _options.Steps)).ToArray())
                .ToArray();
        }

        // ------------------------------------------------
        private void ShowResult(OptimizerExperimentResult result)
        {
            _scores.Items.Clear();

            SetColumns(("Optimizer", 100), ("Memory per weight", 130), ("Learning rate", 100), ("Training problems", 130), ("New problems", 110));

            foreach(var score in result.Scores)
            {
                var rate = score.LearningRate.HasValue ? score.LearningRate.Value.ToString("0.###") : "-";

                _scores.Items.Add(new ListViewItem(new[] { score.Name, score.MemoryPerWeight.ToString(), rate, score.TrainingLoss.ToString("0.0000"), score.TestLoss.ToString("0.0000") }));
            }

            var learned = result.Scores[2];
            var adam = result.Scores[1];
            var sgd = result.Scores[0];

            _summary.Text = $"On {result.TestTasks.Count} new problems after {_options.Steps} steps, the average error is SGD {sgd.TestLoss:0.0000}, "
                + $"learned {learned.TestLoss:0.0000}, Adam {adam.TestLoss:0.0000}. The learned optimizer keeps {learned.MemoryPerWeight} number per weight; Adam keeps {adam.MemoryPerWeight}."
                + BestNote(result.Learned);

            _trainingChart.Show(
                "Learned optimizer: error on the training problems",
                "generation",
                1,
                new[]
                {
                    new ChartSeries("Learned optimizer", _learnedColor, result.Learned.History),
                    new ChartSeries("SGD, best rate", _sgdColor, Enumerable.Repeat(sgd.TrainingLoss, result.Learned.History.Count).ToArray(), true),
                    new ChartSeries("Adam, best rate", _adamColor, Enumerable.Repeat(adam.TrainingLoss, result.Learned.History.Count).ToArray(), true)
                });

            _problem.Items.Add(AllProblems);

            for(var i = 0; i < result.TestTasks.Count; i++)
            {
                _problem.Items.Add($"New problem {i + 1}");
            }

            _problem.Enabled = true;
            _problem.SelectedIndex = 0;
        }

        // ------------------------------------------------
        private static string BestNote(LearnedOptimizerResult learned)
        {
            if(learned.BestGeneration == learned.History.Count)
            {
                return "";
            }

            return learned.BestGeneration == 0
                ? " No generation beat the random start, so that was kept."
                : $" The optimizer kept is the best one, from generation {learned.BestGeneration}.";
        }

        // ------------------------------------------------
        private void ShowStudy(OptimizerSeedStudyResult study)
        {
            SetColumns(("Optimizer", 100), ("Average error", 110), ("Spread", 90), ("Lowest", 90), ("Highest", 90), ("Seeds won", 100));

            foreach(var summary in study.Summaries)
            {
                _scores.Items.Add(new ListViewItem(new[]
                {
                    summary.Name,
                    summary.Mean.ToString("0.0000"),
                    "± " + summary.StandardDeviation.ToString("0.0000"),
                    summary.Lowest.ToString("0.0000"),
                    summary.Highest.ToString("0.0000"),
                    $"{summary.Wins} of {study.Runs.Count}"
                }));
            }

            var colors = new[] { _sgdColor, _adamColor, _learnedColor };
            var learned = study.Summaries[2];

            _summary.Text = $"Over {study.Runs.Count} seeds ({study.FirstSeed} to {study.FirstSeed + study.Runs.Count - 1}) the average error on new problems is "
                + string.Join(", ", study.Summaries.Select(summary => $"{summary.Name} {summary.Mean:0.0000}"))
                + $". {learned.Name} had the lowest error on {learned.Wins} of {study.Runs.Count} seeds.";

            _curveChart.Show(
                "New-problem error for each seed",
                "seed",
                study.FirstSeed,
                study.Summaries.Select((summary, i) => new ChartSeries(summary.Name, colors[i], summary.TestLosses)).ToArray());
        }

        // ------------------------------------------------
        private void SetColumns(params (string Title, int Width)[] columns)
        {
            _scores.Columns.Clear();

            foreach(var column in columns)
            {
                _scores.Columns.Add(column.Title, column.Width);
            }
        }

        // ------------------------------------------------
        private void OnProblemChanged(object? sender, EventArgs e)
        {
            if(_result == null || _curves == null || _problem.SelectedIndex < 0)
            {
                return;
            }

            var colors = new[] { _sgdColor, _adamColor, _learnedColor };
            var series = new List<ChartSeries>();

            for(var i = 0; i < _result.Scores.Count; i++)
            {
                var curves = _curves[i];
                var values = _problem.SelectedIndex == 0
                    ? Enumerable.Range(0, curves[0].Length).Select(step => curves.Average(curve => curve[step])).ToArray()
                    : curves[_problem.SelectedIndex - 1];

                series.Add(new ChartSeries(_result.Scores[i].Name, colors[i], values));
            }

            _curveChart.Show($"Error while training a network: {_problem.SelectedItem}", "step", 0, series);
        }

        // ------------------------------------------------
        private void SetBusy(bool busy)
        {
            _run.Enabled = !busy;
            _runSeeds.Enabled = !busy;
            _seedCount.Enabled = !busy;
            _seed.Enabled = !busy;
            _generations.Enabled = !busy;
        }
    }
}
