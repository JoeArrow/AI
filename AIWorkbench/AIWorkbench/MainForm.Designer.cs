#nullable disable

namespace AIWorkbench
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            _map = new DecisionMapControl();
            _menuStrip = new MenuStrip();
            _fileMenu = new ToolStripMenuItem();
            _openItem = new ToolStripMenuItem();
            _saveItem = new ToolStripMenuItem();
            _helpMenu = new ToolStripMenuItem();
            _helpItem = new ToolStripMenuItem();
            _aboutDataItem = new ToolStripMenuItem();
            _missNote = new Label();
            _logBox = new TextBox();
            _teachNote = new Label();
            _cornerNote = new Label();
            _replayNote = new Label();
            _classBox = new ComboBox();
            _stopButton = new Button();
            _statusLabel = new Label();
            _teachButton = new Button();
            _missGroup = new GroupBox();
            _resetButton = new Button();
            _sizeGroup = new GroupBox();
            _sizeNote = new Label();
            _hiddenBox = new NumericUpDown();
            _teachGroup = new GroupBox();
            _cornerButton = new Button();
            _cornerGroup = new GroupBox();
            _replayGroup = new GroupBox();
            _replayBox = new NumericUpDown();
            _sidePanel = new FlowLayoutPanel();
            _buttonPanel = new FlowLayoutPanel();
            _menuStrip.SuspendLayout();
            _missGroup.SuspendLayout();
            _sizeGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_hiddenBox).BeginInit();
            _teachGroup.SuspendLayout();
            _cornerGroup.SuspendLayout();
            _replayGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_replayBox).BeginInit();
            _sidePanel.SuspendLayout();
            _buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // _map
            // 
            _map.BackColor = Color.White;
            _map.Cursor = Cursors.Cross;
            _map.Dock = DockStyle.Fill;
            _map.Location = new Point(0, 24);
            _map.Name = "_map";
            _map.Size = new Size(640, 816);
            _map.TabIndex = 0;
            _map.PointClicked += OnPointClicked;
            // 
            // _menuStrip
            // 
            _menuStrip.Items.AddRange(new ToolStripItem[] { _fileMenu, _helpMenu });
            _menuStrip.Location = new Point(0, 0);
            _menuStrip.Name = "_menuStrip";
            _menuStrip.Size = new Size(950, 24);
            _menuStrip.TabIndex = 2;
            // 
            // _fileMenu
            // 
            _fileMenu.DropDownItems.AddRange(new ToolStripItem[] { _openItem, _saveItem });
            _fileMenu.Name = "_fileMenu";
            _fileMenu.Size = new Size(37, 20);
            _fileMenu.Text = "&File";
            // 
            // _openItem
            // 
            _openItem.Name = "_openItem";
            _openItem.ShortcutKeys = Keys.Control | Keys.O;
            _openItem.Size = new Size(192, 22);
            _openItem.Text = "&Open model...";
            _openItem.Click += OnOpenModel;
            // 
            // _saveItem
            // 
            _saveItem.Name = "_saveItem";
            _saveItem.ShortcutKeys = Keys.Control | Keys.S;
            _saveItem.Size = new Size(192, 22);
            _saveItem.Text = "&Save model...";
            _saveItem.Click += OnSaveModel;
            // 
            // _helpMenu
            // 
            _helpMenu.DropDownItems.AddRange(new ToolStripItem[] { _helpItem, _aboutDataItem });
            _helpMenu.Name = "_helpMenu";
            _helpMenu.Size = new Size(44, 20);
            _helpMenu.Text = "&Help";
            // 
            // _helpItem
            // 
            _helpItem.Name = "_helpItem";
            _helpItem.ShortcutKeys = Keys.F1;
            _helpItem.Size = new Size(220, 22);
            _helpItem.Text = "&How to use this window";
            _helpItem.Click += OnHelp;
            // 
            // _aboutDataItem
            // 
            _aboutDataItem.Name = "_aboutDataItem";
            _aboutDataItem.Size = new Size(220, 22);
            _aboutDataItem.Text = "About &data";
            _aboutDataItem.Click += OnAboutData;
            // 
            // _missNote
            // 
            _missNote.Location = new Point(10, 20);
            _missNote.Name = "_missNote";
            _missNote.Size = new Size(256, 50);
            _missNote.TabIndex = 0;
            _missNote.Text = "Choose the right category here, then click the map where the model is wrong. The click becomes new training data.";
            // 
            // _logBox
            // 
            _logBox.Location = new Point(9, 635);
            _logBox.Multiline = true;
            _logBox.Name = "_logBox";
            _logBox.ReadOnly = true;
            _logBox.ScrollBars = ScrollBars.Vertical;
            _logBox.Size = new Size(276, 190);
            _logBox.TabIndex = 6;
            // 
            // _teachNote
            // 
            _teachNote.Location = new Point(10, 20);
            _teachNote.Name = "_teachNote";
            _teachNote.Size = new Size(256, 36);
            _teachNote.TabIndex = 0;
            _teachNote.Text = "Separate blue from orange. A point is orange when x + y is above zero.";
            // 
            // _cornerNote
            // 
            _cornerNote.Location = new Point(10, 20);
            _cornerNote.Name = "_cornerNote";
            _cornerNote.Size = new Size(256, 36);
            _cornerNote.TabIndex = 0;
            _cornerNote.Text = "Teaches green in the lower-right corner without starting over.";
            // 
            // _replayNote
            // 
            _replayNote.Location = new Point(10, 20);
            _replayNote.Name = "_replayNote";
            _replayNote.Size = new Size(256, 50);
            _replayNote.TabIndex = 0;
            _replayNote.Text = "Earlier samples shown again with each lesson. Set to 0 and watch the model forget.";
            // 
            // _classBox
            // 
            _classBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _classBox.FormattingEnabled = true;
            _classBox.Location = new Point(10, 78);
            _classBox.Name = "_classBox";
            _classBox.Size = new Size(256, 23);
            _classBox.TabIndex = 1;
            // 
            // _stopButton
            // 
            _stopButton.Enabled = false;
            _stopButton.Location = new Point(3, 3);
            _stopButton.Name = "_stopButton";
            _stopButton.Size = new Size(130, 28);
            _stopButton.TabIndex = 0;
            _stopButton.Text = "Stop";
            _stopButton.UseVisualStyleBackColor = true;
            _stopButton.Click += OnStop;
            // 
            // _statusLabel
            // 
            _statusLabel.Location = new Point(9, 612);
            _statusLabel.Name = "_statusLabel";
            _statusLabel.Size = new Size(276, 20);
            _statusLabel.TabIndex = 5;
            _statusLabel.Text = "Ready";
            // 
            // _teachButton
            // 
            _teachButton.Location = new Point(10, 62);
            _teachButton.Name = "_teachButton";
            _teachButton.Size = new Size(256, 28);
            _teachButton.TabIndex = 1;
            _teachButton.Text = "Teach two categories";
            _teachButton.UseVisualStyleBackColor = true;
            _teachButton.Click += OnTeach;
            // 
            // _missGroup
            // 
            _missGroup.Controls.Add(_missNote);
            _missGroup.Controls.Add(_classBox);
            _missGroup.Location = new Point(9, 233);
            _missGroup.Name = "_missGroup";
            _missGroup.Size = new Size(276, 112);
            _missGroup.TabIndex = 1;
            _missGroup.TabStop = false;
            _missGroup.Text = "2. Correct a miss";
            // 
            // _resetButton
            // 
            _resetButton.Location = new Point(139, 3);
            _resetButton.Name = "_resetButton";
            _resetButton.Size = new Size(130, 28);
            _resetButton.TabIndex = 1;
            _resetButton.Text = "Start over";
            _resetButton.UseVisualStyleBackColor = true;
            _resetButton.Click += OnReset;
            // 
            // _sizeGroup
            // 
            _sizeGroup.Controls.Add(_sizeNote);
            _sizeGroup.Controls.Add(_hiddenBox);
            _sizeGroup.Location = new Point(9, 9);
            _sizeGroup.Name = "_sizeGroup";
            _sizeGroup.Size = new Size(276, 112);
            _sizeGroup.TabIndex = 7;
            _sizeGroup.TabStop = false;
            _sizeGroup.Text = "Network size";
            // 
            // _sizeNote
            // 
            _sizeNote.Location = new Point(10, 20);
            _sizeNote.Name = "_sizeNote";
            _sizeNote.Size = new Size(256, 50);
            _sizeNote.TabIndex = 0;
            _sizeNote.Text = "Hidden neurons: more of them let the boundary bend in more ways. Changeable only before the first lesson; use Start over to change it later.";
            // 
            // _hiddenBox
            // 
            _hiddenBox.Location = new Point(10, 78);
            _hiddenBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            _hiddenBox.Name = "_hiddenBox";
            _hiddenBox.Size = new Size(80, 23);
            _hiddenBox.TabIndex = 1;
            _hiddenBox.TextAlign = HorizontalAlignment.Center;
            _hiddenBox.Value = new decimal(new int[] { 8, 0, 0, 0 });
            _hiddenBox.ValueChanged += OnHiddenCountChanged;
            // 
            // _teachGroup
            // 
            _teachGroup.Controls.Add(_teachNote);
            _teachGroup.Controls.Add(_teachButton);
            _teachGroup.Location = new Point(9, 127);
            _teachGroup.Name = "_teachGroup";
            _teachGroup.Size = new Size(276, 100);
            _teachGroup.TabIndex = 0;
            _teachGroup.TabStop = false;
            _teachGroup.Text = "1. Teach the first task";
            // 
            // _cornerButton
            // 
            _cornerButton.Location = new Point(10, 62);
            _cornerButton.Name = "_cornerButton";
            _cornerButton.Size = new Size(256, 28);
            _cornerButton.TabIndex = 1;
            _cornerButton.Text = "Add the green corner";
            _cornerButton.UseVisualStyleBackColor = true;
            _cornerButton.Click += OnAddCorner;
            // 
            // _cornerGroup
            // 
            _cornerGroup.Controls.Add(_cornerNote);
            _cornerGroup.Controls.Add(_cornerButton);
            _cornerGroup.Location = new Point(9, 351);
            _cornerGroup.Name = "_cornerGroup";
            _cornerGroup.Size = new Size(276, 100);
            _cornerGroup.TabIndex = 2;
            _cornerGroup.TabStop = false;
            _cornerGroup.Text = "3. Add a third category";
            // 
            // _replayGroup
            // 
            _replayGroup.Controls.Add(_replayNote);
            _replayGroup.Controls.Add(_replayBox);
            _replayGroup.Location = new Point(9, 457);
            _replayGroup.Name = "_replayGroup";
            _replayGroup.Size = new Size(276, 112);
            _replayGroup.TabIndex = 3;
            _replayGroup.TabStop = false;
            _replayGroup.Text = "Replay";
            // 
            // _replayBox
            // 
            _replayBox.Location = new Point(10, 78);
            _replayBox.Name = "_replayBox";
            _replayBox.Size = new Size(80, 23);
            _replayBox.TabIndex = 1;
            _replayBox.TextAlign = HorizontalAlignment.Center;
            _replayBox.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // _sidePanel
            // 
            _sidePanel.AutoScroll = true;
            _sidePanel.Controls.Add(_sizeGroup);
            _sidePanel.Controls.Add(_teachGroup);
            _sidePanel.Controls.Add(_missGroup);
            _sidePanel.Controls.Add(_cornerGroup);
            _sidePanel.Controls.Add(_replayGroup);
            _sidePanel.Controls.Add(_buttonPanel);
            _sidePanel.Controls.Add(_statusLabel);
            _sidePanel.Controls.Add(_logBox);
            _sidePanel.Dock = DockStyle.Right;
            _sidePanel.FlowDirection = FlowDirection.TopDown;
            _sidePanel.Location = new Point(640, 24);
            _sidePanel.Name = "_sidePanel";
            _sidePanel.Padding = new Padding(6);
            _sidePanel.Size = new Size(310, 816);
            _sidePanel.TabIndex = 1;
            _sidePanel.WrapContents = false;
            // 
            // _buttonPanel
            // 
            _buttonPanel.AutoSize = true;
            _buttonPanel.Controls.Add(_stopButton);
            _buttonPanel.Controls.Add(_resetButton);
            _buttonPanel.Location = new Point(9, 575);
            _buttonPanel.Name = "_buttonPanel";
            _buttonPanel.Size = new Size(272, 34);
            _buttonPanel.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 840);
            Controls.Add(_map);
            Controls.Add(_sidePanel);
            Controls.Add(_menuStrip);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = _menuStrip;
            MinimumSize = new Size(760, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AIWorkbench - Watch a network learn";
            FormClosing += OnFormClosing;
            _menuStrip.ResumeLayout(false);
            _menuStrip.PerformLayout();
            _missGroup.ResumeLayout(false);
            _sizeGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_hiddenBox).EndInit();
            _teachGroup.ResumeLayout(false);
            _cornerGroup.ResumeLayout(false);
            _replayGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_replayBox).EndInit();
            _sidePanel.ResumeLayout(false);
            _sidePanel.PerformLayout();
            _buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _missNote;
        private TextBox _logBox;
        private Label _teachNote;
        private Label _cornerNote;
        private Label _replayNote;
        private ComboBox _classBox;
        private Button _stopButton;
        private Label _statusLabel;
        private Button _teachButton;
        private GroupBox _missGroup;
        private Button _resetButton;
        private GroupBox _sizeGroup;
        private Label _sizeNote;
        private NumericUpDown _hiddenBox;
        private GroupBox _teachGroup;
        private Button _cornerButton;
        private GroupBox _cornerGroup;
        private GroupBox _replayGroup;
        private DecisionMapControl _map;
        private MenuStrip _menuStrip;
        private ToolStripMenuItem _fileMenu;
        private ToolStripMenuItem _openItem;
        private ToolStripMenuItem _saveItem;
        private ToolStripMenuItem _helpMenu;
        private ToolStripMenuItem _helpItem;
        private ToolStripMenuItem _aboutDataItem;
        private NumericUpDown _replayBox;
        private FlowLayoutPanel _sidePanel;
        private FlowLayoutPanel _buttonPanel;
    }
}
