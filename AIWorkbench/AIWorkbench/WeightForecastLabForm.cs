#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Activation;
using AIWorkbench.Core.Loss;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.WeightForecast;

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     Lets you watch the weight forecast experiment. Many small networks learn the task
    ///     "is the first number larger?". A forecaster is shown each network's weights early in
    ///     its training and predicts the weights that training would reach. Pick a test network
    ///     in the list to see what it answers at its early weights, at the forecast weights and at
    ///     the weights real training gave it.
    /// </summary>

    public class WeightForecastLabForm : Form
    {
        private readonly NumericUpDown _seed = new NumericUpDown { Minimum = 1, Maximum = 9999, Value = 1, Width = 70 };
        private readonly Button _run = new Button { Text = "&Run experiment", AutoSize = true };
        private readonly Label _status = new Label { AutoSize = true, Padding = new Padding(8, 6, 0, 0) };
        private readonly Label _summary = new Label { AutoSize = false, Height = 56, Dock = DockStyle.Top, Padding = new Padding(0, 8, 0, 8), Font = new Font(SystemFonts.MessageBoxFont!, FontStyle.Bold) };
        private readonly ListView _networks = new ListView { View = View.Details, FullRowSelect = true, MultiSelect = false, Dock = DockStyle.Fill, HideSelection = false };
        private readonly WeightMapControl[] _maps = { new WeightMapControl(), new WeightMapControl(), new WeightMapControl() };
        private readonly Label[] _captions = { new Label(), new Label(), new Label() };
        private readonly IWeightSnapshotter _snapshotter = new WeightSnapshotter();
        private readonly WeightForecastOptions _options = new WeightForecastOptions();
        private WeightForecastResult? _result;

        // ------------------------------------------------
        /// <summary>
        ///     Creates the form.
        /// </summary>

        public WeightForecastLabForm()
        {
            Text = "Weight forecast lab";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.Manual;
            Padding = new Padding(10);

            _run.Click += OnRun;
            _networks.SelectedIndexChanged += OnNetworkSelected;
            _networks.Columns.Add("Test network", 90);
            _networks.Columns.Add("Early", 70);
            _networks.Columns.Add("Forecast", 70);
            _networks.Columns.Add("Trained", 70);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = false };

            bar.Controls.Add(new Label { Text = "Seed", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            bar.Controls.Add(_seed);
            bar.Controls.Add(_run);
            bar.Controls.Add(_status);

            var maps = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            var titles = new[] { "Early weights", "Forecast weights", "Trained weights" };

            maps.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            maps.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            for(var i = 0; i < 3; i++)
            {
                maps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f / 3));

                _maps[i].Dock = DockStyle.Fill;
                _maps[i].Margin = new Padding(6);
                _captions[i].AutoSize = true;
                _captions[i].Anchor = AnchorStyles.None;
                _captions[i].Text = titles[i];

                maps.Controls.Add(_maps[i], i, 0);
                maps.Controls.Add(_captions[i], i, 1);
            }

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };

            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.Controls.Add(_networks, 0, 0);
            body.Controls.Add(maps, 1, 0);

            var note = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 64,
                Padding = new Padding(0, 8, 0, 0),
                Text = "Each map shows what one small network answers at every point of the square: orange for 1, blue for 0. "
                    + "The white diagonal is the true dividing line, so a good network is orange below it and blue above it. "
                    + "Error is the average squared miss on the task's 40 examples; lower is better."
            };

            Controls.Add(body);
            Controls.Add(note);
            Controls.Add(_summary);
            Controls.Add(bar);

            _summary.Text = "Press Run experiment.";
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
            _run.Enabled = false;
            _seed.Enabled = false;
            _status.Text = "Training 130 small networks and the forecaster...";

            try
            {
                var seed = (int)_seed.Value;

                _result = await Task.Run(() => Execute(seed));

                ShowResult(_result);

                _status.Text = "Done.";
            }
            catch(Exception ex)
            {
                _status.Text = ex.Message;
            }
            finally
            {
                _run.Enabled = true;
                _seed.Enabled = true;
            }
        }

        // ------------------------------------------------
        private WeightForecastResult Execute(int seed)
        {
            var random = new Random(seed);
            var loss = new MeanSquaredErrorLoss();
            var experiment = new WeightForecastExperiment(new Trainer(loss, random), loss, _snapshotter);

            return experiment.Run(new FirstIsLargerTaskSource().Create(random), _options, random);
        }

        // ------------------------------------------------
        private void ShowResult(WeightForecastResult result)
        {
            _summary.Text = $"Average error: early weights {result.EarlyLoss:0.0000}, forecast weights {result.ForecastLoss:0.0000}, "
                + $"trained weights {result.TrainedLoss:0.0000}. The forecast covered {result.GapClosed:P0} of the distance from early to trained.";

            _networks.BeginUpdate();
            _networks.Items.Clear();

            for(var i = 0; i < result.Runs.Count; i++)
            {
                var run = result.Runs[i];

                _networks.Items.Add(new ListViewItem(new[] { (i + 1).ToString(), $"{run.EarlyLoss:0.0000}", $"{run.ForecastLoss:0.0000}", $"{run.TrainedLoss:0.0000}" }));
            }

            _networks.EndUpdate();
            _networks.Items[0].Selected = true;
        }

        // ------------------------------------------------
        private void OnNetworkSelected(object? sender, EventArgs e)
        {
            if(_result == null || _networks.SelectedIndices.Count == 0)
            {
                return;
            }

            var run = _result.Runs[_networks.SelectedIndices[0]];
            var activation = new SigmoidActivation();

            _maps[0].Network = _snapshotter.Restore(run.EarlyWeights, _options.LayerSizes, activation);
            _maps[1].Network = _snapshotter.Restore(run.ForecastWeights, _options.LayerSizes, activation);
            _maps[2].Network = _snapshotter.Restore(run.TrainedWeights, _options.LayerSizes, activation);

            _captions[0].Text = $"Early weights, error {run.EarlyLoss:0.0000}";
            _captions[1].Text = $"Forecast weights, error {run.ForecastLoss:0.0000}";
            _captions[2].Text = $"Trained weights, error {run.TrainedLoss:0.0000}";
        }
    }
}
