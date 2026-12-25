#nullable disable

namespace AIWorkbench
{
    partial class ForecastLabForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if(disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _menuStrip = new MenuStrip();
            _fileMenu = new ToolStripMenuItem();
            _exitItem = new ToolStripMenuItem();
            _optionsMenu = new ToolStripMenuItem();
            _networkLabItem = new ToolStripMenuItem();
            _imageLabItem = new ToolStripMenuItem();
            _helpMenu = new ToolStripMenuItem();
            _helpItem = new ToolStripMenuItem();
            _pricesGroup = new GroupBox();
            _openPricesButton = new Button();
            _addDayButton = new Button();
            _savePricesButton = new Button();
            _pricesLabel = new Label();
            _trainGroup = new GroupBox();
            _horizonLabel = new Label();
            _horizonCombo = new ComboBox();
            _startYearLabel = new Label();
            _startYearBox = new NumericUpDown();
            _fractionLabel = new Label();
            _fractionBox = new NumericUpDown();
            _hiddenLabel = new Label();
            _hiddenBox = new NumericUpDown();
            _epochsLabel = new Label();
            _epochsBox = new NumericUpDown();
            _rateLabel = new Label();
            _rateBox = new NumericUpDown();
            _trainButton = new Button();
            _modelGroup = new GroupBox();
            _saveModelButton = new Button();
            _openModelButton = new Button();
            _latestLabel = new Label();
            _chart = new ForecastChartControl();
            _summaryLabel = new Label();
            _missGroup = new GroupBox();
            _missList = new ListView();
            _dateColumn = new ColumnHeader();
            _predictedColumn = new ColumnHeader();
            _actualColumn = new ColumnHeader();
            _offColumn = new ColumnHeader();
            _replayLabel = new Label();
            _replayBox = new NumericUpDown();
            _teachButton = new Button();
            _teachAllButton = new Button();
            _log = new TextBox();
            _menuStrip.SuspendLayout();
            _pricesGroup.SuspendLayout();
            _trainGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_startYearBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_fractionBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_hiddenBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_epochsBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_rateBox).BeginInit();
            _modelGroup.SuspendLayout();
            _missGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_replayBox).BeginInit();
            SuspendLayout();
            // 
            // _menuStrip
            // 
            _menuStrip.Items.AddRange(new ToolStripItem[] { _fileMenu, _optionsMenu, _helpMenu });
            _menuStrip.Location = new Point(0, 0);
            _menuStrip.Name = "_menuStrip";
            _menuStrip.Size = new Size(1020, 24);
            _menuStrip.TabIndex = 8;
            // 
            // _fileMenu
            // 
            _fileMenu.DropDownItems.AddRange(new ToolStripItem[] { _exitItem });
            _fileMenu.Name = "_fileMenu";
            _fileMenu.Size = new Size(37, 20);
            _fileMenu.Text = "&File";
            // 
            // _exitItem
            // 
            _exitItem.Name = "_exitItem";
            _exitItem.Size = new Size(93, 22);
            _exitItem.Text = "E&xit";
            _exitItem.Click += OnExit;
            // 
            // _optionsMenu
            // 
            _optionsMenu.DropDownItems.AddRange(new ToolStripItem[] { _networkLabItem, _imageLabItem });
            _optionsMenu.Name = "_optionsMenu";
            _optionsMenu.Size = new Size(61, 20);
            _optionsMenu.Text = "&Options";
            // 
            // _networkLabItem
            // 
            _networkLabItem.Name = "_networkLabItem";
            _networkLabItem.Size = new Size(215, 22);
            _networkLabItem.Text = "&Watch a network learn";
            _networkLabItem.Click += OnNetworkLab;
            // 
            // _imageLabItem
            // 
            _imageLabItem.Name = "_imageLabItem";
            _imageLabItem.Size = new Size(215, 22);
            _imageLabItem.Text = "&Image lab";
            _imageLabItem.Click += OnImageLab;
            // 
            // _helpMenu
            // 
            _helpMenu.DropDownItems.AddRange(new ToolStripItem[] { _helpItem });
            _helpMenu.Name = "_helpMenu";
            _helpMenu.Size = new Size(44, 20);
            _helpMenu.Text = "&Help";
            // 
            // _helpItem
            // 
            _helpItem.Name = "_helpItem";
            _helpItem.Size = new Size(107, 22);
            _helpItem.Text = "&Help";
            _helpItem.Click += OnHelp;
            // 
            // _pricesGroup
            // 
            _pricesGroup.Controls.Add(_openPricesButton);
            _pricesGroup.Controls.Add(_addDayButton);
            _pricesGroup.Controls.Add(_savePricesButton);
            _pricesGroup.Controls.Add(_pricesLabel);
            _pricesGroup.Location = new Point(12, 36);
            _pricesGroup.Name = "_pricesGroup";
            _pricesGroup.Size = new Size(330, 100);
            _pricesGroup.TabIndex = 0;
            _pricesGroup.TabStop = false;
            _pricesGroup.Text = "1. Price file";
            // 
            // _openPricesButton
            // 
            _openPricesButton.Location = new Point(12, 24);
            _openPricesButton.Name = "_openPricesButton";
            _openPricesButton.Size = new Size(100, 27);
            _openPricesButton.TabIndex = 0;
            _openPricesButton.Text = "Open prices...";
            _openPricesButton.UseVisualStyleBackColor = true;
            _openPricesButton.Click += OnOpenPrices;
            // 
            // _addDayButton
            // 
            _addDayButton.Enabled = false;
            _addDayButton.Location = new Point(118, 24);
            _addDayButton.Name = "_addDayButton";
            _addDayButton.Size = new Size(100, 27);
            _addDayButton.TabIndex = 1;
            _addDayButton.Text = "Add a day...";
            _addDayButton.UseVisualStyleBackColor = true;
            _addDayButton.Click += OnAddDay;
            // 
            // _savePricesButton
            // 
            _savePricesButton.Enabled = false;
            _savePricesButton.Location = new Point(224, 24);
            _savePricesButton.Name = "_savePricesButton";
            _savePricesButton.Size = new Size(100, 27);
            _savePricesButton.TabIndex = 2;
            _savePricesButton.Text = "Save prices...";
            _savePricesButton.UseVisualStyleBackColor = true;
            _savePricesButton.Click += OnSavePrices;
            // 
            // _pricesLabel
            // 
            _pricesLabel.Location = new Point(12, 58);
            _pricesLabel.Name = "_pricesLabel";
            _pricesLabel.Size = new Size(306, 34);
            _pricesLabel.TabIndex = 3;
            _pricesLabel.Text = "No prices loaded.";
            _pricesLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _trainGroup
            // 
            _trainGroup.Controls.Add(_horizonLabel);
            _trainGroup.Controls.Add(_horizonCombo);
            _trainGroup.Controls.Add(_startYearLabel);
            _trainGroup.Controls.Add(_startYearBox);
            _trainGroup.Controls.Add(_fractionLabel);
            _trainGroup.Controls.Add(_fractionBox);
            _trainGroup.Controls.Add(_hiddenLabel);
            _trainGroup.Controls.Add(_hiddenBox);
            _trainGroup.Controls.Add(_epochsLabel);
            _trainGroup.Controls.Add(_epochsBox);
            _trainGroup.Controls.Add(_rateLabel);
            _trainGroup.Controls.Add(_rateBox);
            _trainGroup.Controls.Add(_trainButton);
            _trainGroup.Enabled = false;
            _trainGroup.Location = new Point(12, 142);
            _trainGroup.Name = "_trainGroup";
            _trainGroup.Size = new Size(330, 228);
            _trainGroup.TabIndex = 1;
            _trainGroup.TabStop = false;
            _trainGroup.Text = "2. Train a model";
            // 
            // _horizonLabel
            // 
            _horizonLabel.Location = new Point(12, 27);
            _horizonLabel.Name = "_horizonLabel";
            _horizonLabel.Size = new Size(100, 15);
            _horizonLabel.TabIndex = 0;
            _horizonLabel.Text = "Predict the close:";
            // 
            // _horizonCombo
            // 
            _horizonCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _horizonCombo.Items.AddRange(new object[] { "Next trading day", "A week ahead (5 days)", "A month ahead (21 days)" });
            _horizonCombo.Location = new Point(120, 23);
            _horizonCombo.Name = "_horizonCombo";
            _horizonCombo.Size = new Size(196, 23);
            _horizonCombo.TabIndex = 1;
            // 
            // _startYearLabel
            // 
            _startYearLabel.Location = new Point(12, 59);
            _startYearLabel.Name = "_startYearLabel";
            _startYearLabel.Size = new Size(106, 15);
            _startYearLabel.TabIndex = 2;
            _startYearLabel.Text = "Start year:";
            // 
            // _startYearBox
            // 
            _startYearBox.Location = new Point(120, 55);
            _startYearBox.Maximum = new decimal(new int[] { 2200, 0, 0, 0 });
            _startYearBox.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            _startYearBox.Name = "_startYearBox";
            _startYearBox.Size = new Size(70, 23);
            _startYearBox.TabIndex = 3;
            _startYearBox.TextAlign = HorizontalAlignment.Center;
            _startYearBox.Value = new decimal(new int[] { 2010, 0, 0, 0 });
            // 
            // _fractionLabel
            // 
            _fractionLabel.Location = new Point(12, 91);
            _fractionLabel.Name = "_fractionLabel";
            _fractionLabel.Size = new Size(106, 15);
            _fractionLabel.TabIndex = 4;
            _fractionLabel.Text = "Train on first (%):";
            // 
            // _fractionBox
            // 
            _fractionBox.Location = new Point(120, 87);
            _fractionBox.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            _fractionBox.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            _fractionBox.Name = "_fractionBox";
            _fractionBox.Size = new Size(70, 23);
            _fractionBox.TabIndex = 5;
            _fractionBox.TextAlign = HorizontalAlignment.Center;
            _fractionBox.Value = new decimal(new int[] { 80, 0, 0, 0 });
            // 
            // _hiddenLabel
            // 
            _hiddenLabel.Location = new Point(12, 123);
            _hiddenLabel.Name = "_hiddenLabel";
            _hiddenLabel.Size = new Size(106, 15);
            _hiddenLabel.TabIndex = 6;
            _hiddenLabel.Text = "Hidden neurons:";
            // 
            // _hiddenBox
            // 
            _hiddenBox.Location = new Point(120, 119);
            _hiddenBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _hiddenBox.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            _hiddenBox.Name = "_hiddenBox";
            _hiddenBox.Size = new Size(70, 23);
            _hiddenBox.TabIndex = 7;
            _hiddenBox.TextAlign = HorizontalAlignment.Center;
            _hiddenBox.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // _epochsLabel
            // 
            _epochsLabel.Location = new Point(12, 155);
            _epochsLabel.Name = "_epochsLabel";
            _epochsLabel.Size = new Size(106, 15);
            _epochsLabel.TabIndex = 8;
            _epochsLabel.Text = "Rounds (epochs):";
            // 
            // _epochsBox
            // 
            _epochsBox.Location = new Point(120, 151);
            _epochsBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _epochsBox.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            _epochsBox.Name = "_epochsBox";
            _epochsBox.Size = new Size(70, 23);
            _epochsBox.TabIndex = 9;
            _epochsBox.TextAlign = HorizontalAlignment.Center;
            _epochsBox.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // _rateLabel
            // 
            _rateLabel.Location = new Point(12, 187);
            _rateLabel.Name = "_rateLabel";
            _rateLabel.Size = new Size(106, 15);
            _rateLabel.TabIndex = 10;
            _rateLabel.Text = "Learning rate:";
            // 
            // _rateBox
            // 
            _rateBox.DecimalPlaces = 3;
            _rateBox.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
            _rateBox.Location = new Point(120, 183);
            _rateBox.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });
            _rateBox.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            _rateBox.Name = "_rateBox";
            _rateBox.Size = new Size(70, 23);
            _rateBox.TabIndex = 11;
            _rateBox.TextAlign = HorizontalAlignment.Center;
            _rateBox.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            // 
            // _trainButton
            // 
            _trainButton.Location = new Point(210, 181);
            _trainButton.Name = "_trainButton";
            _trainButton.Size = new Size(106, 27);
            _trainButton.TabIndex = 12;
            _trainButton.Text = "Train";
            _trainButton.UseVisualStyleBackColor = true;
            _trainButton.Click += OnTrain;
            // 
            // _modelGroup
            // 
            _modelGroup.Controls.Add(_saveModelButton);
            _modelGroup.Controls.Add(_openModelButton);
            _modelGroup.Location = new Point(12, 378);
            _modelGroup.Name = "_modelGroup";
            _modelGroup.Size = new Size(330, 66);
            _modelGroup.TabIndex = 2;
            _modelGroup.TabStop = false;
            _modelGroup.Text = "Keep a trained model";
            // 
            // _saveModelButton
            // 
            _saveModelButton.Enabled = false;
            _saveModelButton.Location = new Point(12, 24);
            _saveModelButton.Name = "_saveModelButton";
            _saveModelButton.Size = new Size(150, 27);
            _saveModelButton.TabIndex = 0;
            _saveModelButton.Text = "Save model...";
            _saveModelButton.UseVisualStyleBackColor = true;
            _saveModelButton.Click += OnSaveModel;
            // 
            // _openModelButton
            // 
            _openModelButton.Enabled = false;
            _openModelButton.Location = new Point(168, 24);
            _openModelButton.Name = "_openModelButton";
            _openModelButton.Size = new Size(150, 27);
            _openModelButton.TabIndex = 1;
            _openModelButton.Text = "Open model...";
            _openModelButton.UseVisualStyleBackColor = true;
            _openModelButton.Click += OnOpenModel;
            // 
            // _latestLabel
            // 
            _latestLabel.BorderStyle = BorderStyle.FixedSingle;
            _latestLabel.Location = new Point(12, 452);
            _latestLabel.Name = "_latestLabel";
            _latestLabel.Padding = new Padding(6);
            _latestLabel.Size = new Size(330, 174);
            _latestLabel.TabIndex = 3;
            _latestLabel.Text = "Open a price file, then train a model. The model learns from the older days and is tested on the newer days it has never seen. This is a teaching model, not investment advice.";
            // 
            // _chart
            // 
            _chart.Location = new Point(354, 36);
            _chart.Name = "_chart";
            _chart.Size = new Size(654, 296);
            _chart.TabIndex = 4;
            // 
            // _summaryLabel
            // 
            _summaryLabel.Location = new Point(354, 338);
            _summaryLabel.Name = "_summaryLabel";
            _summaryLabel.Size = new Size(654, 78);
            _summaryLabel.TabIndex = 5;
            // 
            // _missGroup
            // 
            _missGroup.Controls.Add(_missList);
            _missGroup.Controls.Add(_replayLabel);
            _missGroup.Controls.Add(_replayBox);
            _missGroup.Controls.Add(_teachButton);
            _missGroup.Controls.Add(_teachAllButton);
            _missGroup.Enabled = false;
            _missGroup.Location = new Point(354, 422);
            _missGroup.Name = "_missGroup";
            _missGroup.Size = new Size(654, 204);
            _missGroup.TabIndex = 6;
            _missGroup.TabStop = false;
            _missGroup.Text = "3. Biggest misses: pick some (Ctrl or Shift) or all, and teach the model what really happened";
            // 
            // _missList
            // 
            _missList.Columns.AddRange(new ColumnHeader[] { _dateColumn, _predictedColumn, _actualColumn, _offColumn });
            _missList.FullRowSelect = true;
            _missList.Location = new Point(12, 22);
            _missList.MultiSelect = true;
            _missList.Name = "_missList";
            _missList.Size = new Size(630, 136);
            _missList.TabIndex = 0;
            _missList.UseCompatibleStateImageBehavior = false;
            _missList.View = View.Details;
            _missList.SelectedIndexChanged += OnMissSelected;
            // 
            // _dateColumn
            // 
            _dateColumn.Text = "Date";
            _dateColumn.Width = 130;
            // 
            // _predictedColumn
            // 
            _predictedColumn.Text = "Predicted close";
            _predictedColumn.TextAlign = HorizontalAlignment.Right;
            _predictedColumn.Width = 150;
            // 
            // _actualColumn
            // 
            _actualColumn.Text = "Actual close";
            _actualColumn.TextAlign = HorizontalAlignment.Right;
            _actualColumn.Width = 150;
            // 
            // _offColumn
            // 
            _offColumn.Text = "Model was off by";
            _offColumn.TextAlign = HorizontalAlignment.Right;
            _offColumn.Width = 170;
            // 
            // _replayLabel
            // 
            _replayLabel.Location = new Point(12, 169);
            _replayLabel.Name = "_replayLabel";
            _replayLabel.Size = new Size(260, 15);
            _replayLabel.TabIndex = 1;
            _replayLabel.Text = "Old days replayed in each round of learning:";
            // 
            // _replayBox
            // 
            _replayBox.Location = new Point(276, 165);
            _replayBox.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            _replayBox.Name = "_replayBox";
            _replayBox.Size = new Size(70, 23);
            _replayBox.TabIndex = 2;
            _replayBox.TextAlign = HorizontalAlignment.Center;
            _replayBox.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // _teachButton
            // 
            _teachButton.Enabled = false;
            _teachButton.Location = new Point(356, 163);
            _teachButton.Name = "_teachButton";
            _teachButton.Size = new Size(140, 27);
            _teachButton.TabIndex = 3;
            _teachButton.Text = "Teach selected";
            _teachButton.UseVisualStyleBackColor = true;
            _teachButton.Click += OnTeach;
            // 
            // _teachAllButton
            // 
            _teachAllButton.Enabled = false;
            _teachAllButton.Location = new Point(502, 163);
            _teachAllButton.Name = "_teachAllButton";
            _teachAllButton.Size = new Size(140, 27);
            _teachAllButton.TabIndex = 4;
            _teachAllButton.Text = "Teach all listed";
            _teachAllButton.UseVisualStyleBackColor = true;
            _teachAllButton.Click += OnTeachAll;
            // 
            // _log
            // 
            _log.Location = new Point(12, 634);
            _log.Multiline = true;
            _log.Name = "_log";
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Size = new Size(996, 68);
            _log.TabIndex = 7;
            // 
            // ForecastLabForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 714);
            Controls.Add(_menuStrip);
            Controls.Add(_pricesGroup);
            Controls.Add(_trainGroup);
            Controls.Add(_modelGroup);
            Controls.Add(_latestLabel);
            Controls.Add(_chart);
            Controls.Add(_summaryLabel);
            Controls.Add(_missGroup);
            Controls.Add(_log);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = _menuStrip;
            MaximizeBox = false;
            Name = "ForecastLabForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AIWorkbench - Forecast lab";
            _menuStrip.ResumeLayout(false);
            _menuStrip.PerformLayout();
            _pricesGroup.ResumeLayout(false);
            _trainGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_startYearBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_fractionBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_hiddenBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_epochsBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_rateBox).EndInit();
            _modelGroup.ResumeLayout(false);
            _missGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_replayBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip _menuStrip;
        private ToolStripMenuItem _fileMenu;
        private ToolStripMenuItem _exitItem;
        private ToolStripMenuItem _optionsMenu;
        private ToolStripMenuItem _networkLabItem;
        private ToolStripMenuItem _imageLabItem;
        private ToolStripMenuItem _helpMenu;
        private ToolStripMenuItem _helpItem;
        private GroupBox _pricesGroup;
        private Button _openPricesButton;
        private Button _addDayButton;
        private Button _savePricesButton;
        private Label _pricesLabel;
        private GroupBox _trainGroup;
        private Label _horizonLabel;
        private ComboBox _horizonCombo;
        private Label _startYearLabel;
        private NumericUpDown _startYearBox;
        private Label _fractionLabel;
        private NumericUpDown _fractionBox;
        private Label _hiddenLabel;
        private NumericUpDown _hiddenBox;
        private Label _epochsLabel;
        private NumericUpDown _epochsBox;
        private Label _rateLabel;
        private NumericUpDown _rateBox;
        private Button _trainButton;
        private GroupBox _modelGroup;
        private Button _saveModelButton;
        private Button _openModelButton;
        private Label _latestLabel;
        private ForecastChartControl _chart;
        private Label _summaryLabel;
        private GroupBox _missGroup;
        private ListView _missList;
        private ColumnHeader _dateColumn;
        private ColumnHeader _predictedColumn;
        private ColumnHeader _actualColumn;
        private ColumnHeader _offColumn;
        private Label _replayLabel;
        private NumericUpDown _replayBox;
        private Button _teachButton;
        private Button _teachAllButton;
        private TextBox _log;
    }
}
