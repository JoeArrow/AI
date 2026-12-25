#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Forgetting;

namespace AIWorkbench
{
    // ------------------------------------------------
    /// <summary>
    ///     Lets you watch the forgetting experiment. A network learns two categories of points, then a
    ///     third category in the corner. Replaying some earlier points while it learns the new one should
    ///     stop it forgetting the old ones. The chart shows, for each number of replayed points, how much
    ///     of the original task the networks still get right.
    /// </summary>

    public class ForgettingLabForm : Form
    {
        private static readonly Color _keptColor = Color.SeaGreen;
        private static readonly Color _lowestColor = Color.SteelBlue;
        private static readonly Color _highestColor = Color.MediumPurple;
        private static readonly Color _newColor = Color.OrangeRed;

        private readonly NumericUpDown _seeds = new NumericUpDown { Minimum = 1, Maximum = 50, Value = 10, Width = 70 };
        private readonly NumericUpDown _hidden = new NumericUpDown { Minimum = 1, Maximum = 64, Value = 4, Width = 60 };
        private readonly Button _run = new Button { Text = "&Run experiment", AutoSize = true };
        private readonly Label _status = new Label { AutoSize = true, Padding = new Padding(8, 6, 0, 0) };
        private readonly Label _summary = new Label { AutoSize = false, Height = 56, Dock = DockStyle.Top, Padding = new Padding(0, 8, 0, 8), Font = new Font(SystemFonts.MessageBoxFont!, FontStyle.Bold) };
        private readonly ListView _table = new ListView { View = View.Details, FullRowSelect = true, MultiSelect = false, Dock = DockStyle.Fill, HideSelection = false };
        private readonly OptimizerChartControl _chart = new OptimizerChartControl { Dock = DockStyle.Fill, LegendAtBottom = true };

        // ------------------------------------------------
        /// <summary>
        ///     Creates the form.
        /// </summary>

        public ForgettingLabForm()
        {
            Text = "Forgetting lab";
            ClientSize = new Size(1000, 620);
            StartPosition = FormStartPosition.Manual;
            Padding = new Padding(10);

            _run.Click += OnRun;

            _table.Columns.Add("Replayed", 70);
            _table.Columns.Add("Original kept", 90);
            _table.Columns.Add("Lowest", 70);
            _table.Columns.Add("Highest", 70);
            _table.Columns.Add("New learned", 90);
            _table.Columns.Add("Epochs", 70);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = false };

            bar.Controls.Add(new Label { Text = "Seeds", AutoSize = true, Padding = new Padding(0, 6, 4, 0) });
            bar.Controls.Add(_seeds);
            bar.Controls.Add(new Label { Text = "Hidden neurons", AutoSize = true, Padding = new Padding(8, 6, 4, 0) });
            bar.Controls.Add(_hidden);
            bar.Controls.Add(_run);
            bar.Controls.Add(_status);

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };

            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.Controls.Add(_table, 0, 0);
            body.Controls.Add(_chart, 1, 0);

            var note = new Label
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = 64,
                Padding = new Padding(0, 8, 0, 0),
                Text = "Replayed is how many earlier points are mixed into each round of the new lesson. "
                    + "Original kept is the average share of the first two categories still classified correctly afterwards; "
                    + "Lowest and Highest are the worst and best single network. New learned is the share of the new category's points right. "
                    + "Epochs is how many rounds the new lesson took."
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
            _seeds.Enabled = false;
            _hidden.Enabled = false;
            _status.Text = "Training networks...";

            try
            {
                var options = new ForgettingOptions { SeedCount = (int)_seeds.Value, HiddenCount = (int)_hidden.Value };
                var progress = new Action<int, int>((done, total) => BeginInvoke(() => _status.Text = $"Trained {done} of {total} networks..."));
                var experiment = new ForgettingExperiment((seed, hidden) => new PointExperiment(seed, hidden), new ClassificationAccuracy());

                var result = await Task.Run(() => experiment.Run(options, progress));

                ShowResult(result);

                _status.Text = "Done.";
            }
            catch(Exception ex)
            {
                _status.Text = ex.Message;
            }
            finally
            {
                _run.Enabled = true;
                _seeds.Enabled = true;
                _hidden.Enabled = true;
            }
        }

        // ------------------------------------------------
        private void ShowResult(ForgettingResult result)
        {
            var first = result.Summaries[0];
            var last = result.Summaries[^1];

            _summary.Text = $"With no replay the networks kept {first.MeanOriginalAfter:P0} of the original task (before the new lesson: {first.MeanOriginalBefore:P0}). "
                + $"Replaying {last.ReplayCount} points kept {last.MeanOriginalAfter:P0}.";

            _table.BeginUpdate();
            _table.Items.Clear();

            foreach(var summary in result.Summaries)
            {
                _table.Items.Add(new ListViewItem(new[]
                {
                    summary.ReplayCount.ToString(),
                    $"{summary.MeanOriginalAfter:P0}",
                    $"{summary.LowestOriginalAfter:P0}",
                    $"{summary.HighestOriginalAfter:P0}",
                    $"{summary.MeanNewTaskAccuracy:P0}",
                    $"{summary.MeanNewTaskEpochs:0}"
                }));
            }

            _table.EndUpdate();

            _chart.Show(
                "Share of the original task still right, by replayed points",
                "points replayed",
                first.ReplayCount,
                new[]
                {
                    new ChartSeries("Original kept", _keptColor, result.Summaries.Select(s => s.MeanOriginalAfter).ToArray()),
                    new ChartSeries("Lowest", _lowestColor, result.Summaries.Select(s => s.LowestOriginalAfter).ToArray(), true),
                    new ChartSeries("Highest", _highestColor, result.Summaries.Select(s => s.HighestOriginalAfter).ToArray(), true),
                    new ChartSeries("New learned", _newColor, result.Summaries.Select(s => s.MeanNewTaskAccuracy).ToArray())
                });
        }
    }
}
