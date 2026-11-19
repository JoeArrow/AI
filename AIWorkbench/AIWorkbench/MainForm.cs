#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Text.Json;

using AIWorkbench.Core.Layout;
using AIWorkbench.Core.Training;
using AIWorkbench.Core.Experiments;
using AIWorkbench.Core.Loss;

namespace AIWorkbench
{
    // ----------------------------------------------------
    /// <summary>
    ///     Lets you watch a network learn. Teach it a first task, then
    ///     correct its misses and add a new category, and see on the map
    ///     what it keeps and what it forgets.
    /// </summary>

    public partial class MainForm : Form
    {
        private bool _busy;
        private bool _syncingHiddenBox;
        private bool _stopRequested;
        private const int ReportEvery = 10;
        private const string ModelFileFilter = "AIWorkbench model (*.json)|*.json";
        private IPointExperiment _experiment = null!;
        private readonly Random _random = new Random();
        private readonly Dictionary<string, MarkdownViewerForm> _viewers = new Dictionary<string, MarkdownViewerForm>();
        private ImageLabForm? _imageLab;
        private readonly IWindowSizeStore _sizes = new WindowSizeStore();
        private static readonly string _sizesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AIWorkbench", "window-sizes.json");
        private static readonly string[] _classNames = ["A (blue)", "B (orange)", "C (green)"];

        // ------------------------------------------------
        /// <summary>
        ///     Creates the form with a new, untrained network.
        /// </summary>

        public MainForm()
        {
            InitializeComponent();
            AddImageLabMenu();
            LoadSizes();
            StartNewExperiment();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Step 1: teaches the first task.
        /// </summary>

        private void OnTeach(object? sender, EventArgs e)
        {
            RunLesson("Taught two categories", options => _experiment.LearnOriginalTask(options), 0.02, 2000);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Step 2: turns a click on the map into a correction.
        /// </summary>

        private void OnPointClicked(object? sender, PointClickedEventArgs e)
        {
            if(_busy || _classBox.SelectedIndex < 0)
            {
                return;
            }

            var replay = (int)_replayBox.Value;
            var correct = _classBox.SelectedIndex;
            var said = _experiment.Network.Classify(new[] { e.X, e.Y });

            if(said == correct)
            {
                Report($"The model already says {_classNames[said]} there. Click where it is wrong.");

                return;
            }

            Report($"The model said {_classNames[said]}. You say {_classNames[correct]}. Learning from the miss...");

            RunLesson("Learned the miss", options => _experiment.LearnMiss(e.X, e.Y, correct, replay, options), 0.02, 5000);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Step 3: adds a third category.
        /// </summary>

        private void OnAddCorner(object? sender, EventArgs e)
        {
            var replay = (int)_replayBox.Value;

            RunLesson($"Added category C, replaying {replay} earlier samples", options => _experiment.AddCornerCategory(replay, options), 0.02, 1000);
            RefreshClassChoices();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Asks the running lesson to stop after the current epoch.
        /// </summary>

        private void OnStop(object? sender, EventArgs e)
        {
            _stopRequested = true;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Throws the network away and starts again.
        /// </summary>

        private void OnReset(object? sender, EventArgs e)
        {
            StartNewExperiment();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Builds a new, untrained network with the chosen number of
        ///     hidden neurons. The box is only enabled before the first
        ///     lesson, so nothing that was learned is lost.
        /// </summary>

        private void OnHiddenCountChanged(object? sender, EventArgs e)
        {
            if(_syncingHiddenBox)
            {
                return;
            }

            StartNewExperiment();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Saves the network and the samples it remembers to a file.
        /// </summary>

        private void OnSaveModel(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = ModelFileFilter, DefaultExt = "json", FileName = "model.json" };

            if(dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.Create(dialog.FileName);

                _experiment.Save(stream);

                Report($"Saved the network and {_experiment.MemoryCount} remembered samples to {Path.GetFileName(dialog.FileName)}.");
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "The model could not be saved", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Replaces the network with one loaded from a file, together with
        ///     the samples it remembered, so learning can carry on from there.
        /// </summary>

        private void OnOpenModel(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = ModelFileFilter, DefaultExt = "json" };

            if(dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var stream = File.OpenRead(dialog.FileName);

                _experiment = PointExperiment.Load(stream, _random.Next(), new BinaryCrossEntropyLoss());
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException || ex is System.Text.Json.JsonException || ex is InvalidDataException)
            {
                MessageBox.Show(this, ex.Message, "The model could not be opened", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            _logBox.Clear();
            _map.ShowExperiment(_experiment);
            ShowHiddenCount();

            RefreshClassChoices();
            SetBusy(false);
            Report($"Opened {Path.GetFileName(dialog.FileName)}: {_experiment.ClassCount} categories, {_experiment.MemoryCount} remembered samples. Corrections now replay from them.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Shows how to use this window.
        /// </summary>

        private void OnHelp(object? sender, EventArgs e)
        {
            ShowDocument("Help", "Help.md");
        }

        // ------------------------------------------------

        /// <summary>
        ///     Shows what the data on the map means.
        /// </summary>

        private void OnAboutData(object? sender, EventArgs e)
        {
            ShowDocument("About the data", "AboutData.md");
        }

        // ------------------------------------------------

        /// <summary>
        ///     Reads the remembered help-window sizes, if there are any. A
        ///     missing or damaged file just means the windows open at their
        ///     usual size.
        /// </summary>

        private void LoadSizes()
        {
            try
            {
                using var stream = File.OpenRead(_sizesPath);

                _sizes.Load(stream);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                // Nothing remembered yet, or the file cannot be used. Start fresh.
            }
        }

        // ------------------------------------------------

        /// <summary>
        ///     Writes the remembered help-window sizes. If the file cannot be
        ///     written, the sizes are simply not kept for next time.
        /// </summary>

        private void SaveSizes()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_sizesPath)!);

                using var stream = File.Create(_sizesPath);

                _sizes.Save(stream);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                // The sizes just will not be remembered next time.
            }
        }

        // ------------------------------------------------

        /// <summary>
        ///     Adds the "Image lab" menu between File and Help. It is added
        ///     here, in code, so the designer file stays as it is.
        /// </summary>

        private void AddImageLabMenu()
        {
            var item = new ToolStripMenuItem("&Image lab");

            item.Click += OnImageLab;

            _menuStrip.Items.Insert(_menuStrip.Items.IndexOf(_helpMenu), item);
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
        ///     Stops a running lesson when the window closes.
        /// </summary>

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            _stopRequested = true;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Runs a lesson on this thread. The map is redrawn every few
        ///     epochs, so the network can be watched while it learns.
        /// </summary>

        private void RunLesson(string title, Func<TrainingOptions, TrainingResult> lesson, double targetLoss, int maxEpochs)
        {
            var options = new TrainingOptions { Epochs = maxEpochs, TargetLoss = targetLoss, EpochCompleted = OnEpochCompleted };

            SetBusy(true);

            try
            {
                var result = lesson(options);

                if(!IsDisposed)
                {
                    Report($"{title}: {result.EpochsRun} epochs, final loss {result.FinalLoss:0.0000}.");
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Called after every epoch. Every few epochs the map is redrawn
        ///     and the window is given a chance to respond.
        /// </summary>

        private bool OnEpochCompleted(int epoch, double loss)
        {
            if(IsDisposed || _stopRequested)
            {
                return false;
            }

            if(epoch % ReportEvery == 0)
            {
                _statusLabel.Text = $"Epoch {epoch}, loss {loss:0.0000}";

                _map.Rebuild();

                Application.DoEvents();
            }

            return !_stopRequested;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Opens an embedded markdown document in a viewer window that does not
        ///     block this one. A document that is already open is brought to the front.
        /// </summary>

        private void ShowDocument(string title, string resourceName)
        {
            if(_viewers.TryGetValue(resourceName, out var existing))
            {
                existing.Activate();

                return;
            }

            using var stream = typeof(MainForm).Assembly.GetManifestResourceStream(resourceName) ?? throw new FileNotFoundException("Missing resource.", resourceName);
            using var reader = new StreamReader(stream);

            var viewer = new MarkdownViewerForm(title, reader.ReadToEnd(), _sizes, resourceName);

            viewer.FormClosed += (sender, e) =>
            {
                _viewers.Remove(resourceName);

                SaveSizes();
            };

            _viewers[resourceName] = viewer;

            viewer.Show(this);
        }

        // ------------------------------------------------

        /// <summary>
        ///     Starts a new, untrained network.
        /// </summary>

        private void StartNewExperiment()
        {
            _experiment = new PointExperiment(_random.Next(), (int)_hiddenBox.Value, new BinaryCrossEntropyLoss());

            _logBox.Clear();
            _map.ClassNames = _classNames;
            _map.ShowExperiment(_experiment);

            RefreshClassChoices();
            SetBusy(false);
            Report($"A new, untrained network with {_experiment.HiddenCount} hidden neurons. Step 1: teach it two categories.");
        }

        // ------------------------------------------------
        /// <summary>
        ///     Enables the buttons that make sense right now.
        /// </summary>

        private void SetBusy(bool busy)
        {
            if(IsDisposed)
            {
                return;
            }

            _busy = busy;
            _stopRequested = false;

            _stopButton.Enabled = busy;
            _menuStrip.Enabled = !busy;
            _classBox.Enabled = !busy;
            _replayBox.Enabled = !busy;
            _hiddenBox.Enabled = !busy && _experiment.Samples.Count == 0;
            _resetButton.Enabled = !busy;
            _teachButton.Enabled = !busy && _experiment.Samples.Count == 0;
            _cornerButton.Enabled = !busy && _experiment.ClassCount == 2;
            _statusLabel.Text = busy ? "Learning..." : $"{_experiment.MemoryCount} samples remembered for replay";

            _map.Rebuild();
        }

        // ------------------------------------------------
        /// <summary>
        ///     Shows the loaded network's hidden neuron count in the box
        ///     without building a new network.
        /// </summary>

        private void ShowHiddenCount()
        {
            _syncingHiddenBox = true;

            _hiddenBox.Maximum = Math.Max(_hiddenBox.Maximum, _experiment.HiddenCount);
            _hiddenBox.Value = _experiment.HiddenCount;

            _syncingHiddenBox = false;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Lists as many categories as the network can currently choose from.
        /// </summary>

        private void RefreshClassChoices()
        {
            var selected = Math.Max(_classBox.SelectedIndex, 0);

            _classBox.Items.Clear();

            for(var i = 0; i < _experiment.ClassCount; i++)
            {
                _classBox.Items.Add(_classNames[i]);
            }

            _classBox.SelectedIndex = Math.Min(selected, _classBox.Items.Count - 1);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Adds a line to the log.
        /// </summary>

        private void Report(string message)
        {
            _logBox.AppendText(message + Environment.NewLine);
        }
    }
}
