#nullable disable

namespace AIWorkbench
{
    partial class ImageLabForm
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
            _picture = new PictureBox();
            _answerLabel = new Label();
            _setupGroup = new GroupBox();
            _firstLabel = new Label();
            _firstBox = new TextBox();
            _secondLabel = new Label();
            _secondBox = new TextBox();
            _startButton = new Button();
            _teachGroup = new GroupBox();
            _teachLabel = new Label();
            _teachCombo = new ComboBox();
            _teachButton = new Button();
            _newGroup = new GroupBox();
            _newBox = new TextBox();
            _newButton = new Button();
            _askGroup = new GroupBox();
            _askButton = new Button();
            _actualLabel = new Label();
            _actualCombo = new ComboBox();
            _fixButton = new Button();
            _replayLabel = new Label();
            _replayBox = new NumericUpDown();
            _openButton = new Button();
            _saveButton = new Button();
            _log = new TextBox();
            ((System.ComponentModel.ISupportInitialize)_picture).BeginInit();
            _setupGroup.SuspendLayout();
            _teachGroup.SuspendLayout();
            _newGroup.SuspendLayout();
            _askGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_replayBox).BeginInit();
            SuspendLayout();
            // 
            // _picture
            // 
            _picture.BackColor = Color.White;
            _picture.BorderStyle = BorderStyle.FixedSingle;
            _picture.Location = new Point(12, 12);
            _picture.Name = "_picture";
            _picture.Size = new Size(360, 360);
            _picture.SizeMode = PictureBoxSizeMode.Zoom;
            _picture.TabIndex = 0;
            _picture.TabStop = false;
            // 
            // _answerLabel
            // 
            _answerLabel.Location = new Point(12, 382);
            _answerLabel.Name = "_answerLabel";
            _answerLabel.Size = new Size(360, 200);
            _answerLabel.TabIndex = 1;
            _answerLabel.Text = "Choose a picture to ask the model about it.";
            // 
            // _setupGroup
            // 
            _setupGroup.Controls.Add(_firstLabel);
            _setupGroup.Controls.Add(_firstBox);
            _setupGroup.Controls.Add(_secondLabel);
            _setupGroup.Controls.Add(_secondBox);
            _setupGroup.Controls.Add(_startButton);
            _setupGroup.Location = new Point(390, 12);
            _setupGroup.Name = "_setupGroup";
            _setupGroup.Size = new Size(498, 78);
            _setupGroup.TabIndex = 2;
            _setupGroup.TabStop = false;
            _setupGroup.Text = "1. Start with two categories";
            // 
            // _firstLabel
            // 
            _firstLabel.AutoSize = true;
            _firstLabel.Location = new Point(12, 24);
            _firstLabel.Name = "_firstLabel";
            _firstLabel.Size = new Size(35, 15);
            _firstLabel.TabIndex = 0;
            _firstLabel.Text = "First:";
            // 
            // _firstBox
            // 
            _firstBox.Location = new Point(70, 21);
            _firstBox.Name = "_firstBox";
            _firstBox.Size = new Size(150, 23);
            _firstBox.TabIndex = 1;
            _firstBox.Text = "Category 1";
            // 
            // _secondLabel
            // 
            _secondLabel.AutoSize = true;
            _secondLabel.Location = new Point(12, 50);
            _secondLabel.Name = "_secondLabel";
            _secondLabel.Size = new Size(54, 15);
            _secondLabel.TabIndex = 2;
            _secondLabel.Text = "Second:";
            // 
            // _secondBox
            // 
            _secondBox.Location = new Point(70, 47);
            _secondBox.Name = "_secondBox";
            _secondBox.Size = new Size(150, 23);
            _secondBox.TabIndex = 3;
            _secondBox.Text = "Category 2";
            // 
            // _startButton
            // 
            _startButton.Location = new Point(240, 21);
            _startButton.Name = "_startButton";
            _startButton.Size = new Size(120, 49);
            _startButton.TabIndex = 4;
            _startButton.Text = "Start";
            _startButton.UseVisualStyleBackColor = true;
            _startButton.Click += OnStart;
            // 
            // _teachGroup
            // 
            _teachGroup.Controls.Add(_teachLabel);
            _teachGroup.Controls.Add(_teachCombo);
            _teachGroup.Controls.Add(_teachButton);
            _teachGroup.Enabled = false;
            _teachGroup.Location = new Point(390, 98);
            _teachGroup.Name = "_teachGroup";
            _teachGroup.Size = new Size(498, 58);
            _teachGroup.TabIndex = 3;
            _teachGroup.TabStop = false;
            _teachGroup.Text = "2. Teach pictures of a category";
            // 
            // _teachLabel
            // 
            _teachLabel.AutoSize = true;
            _teachLabel.Location = new Point(12, 27);
            _teachLabel.Name = "_teachLabel";
            _teachLabel.Size = new Size(58, 15);
            _teachLabel.TabIndex = 0;
            _teachLabel.Text = "Category:";
            // 
            // _teachCombo
            // 
            _teachCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _teachCombo.Location = new Point(76, 24);
            _teachCombo.Name = "_teachCombo";
            _teachCombo.Size = new Size(184, 23);
            _teachCombo.TabIndex = 1;
            // 
            // _teachButton
            // 
            _teachButton.Location = new Point(280, 22);
            _teachButton.Name = "_teachButton";
            _teachButton.Size = new Size(120, 27);
            _teachButton.TabIndex = 2;
            _teachButton.Text = "Add pictures...";
            _teachButton.UseVisualStyleBackColor = true;
            _teachButton.Click += OnTeach;
            // 
            // _newGroup
            // 
            _newGroup.Controls.Add(_newBox);
            _newGroup.Controls.Add(_newButton);
            _newGroup.Enabled = false;
            _newGroup.Location = new Point(390, 164);
            _newGroup.Name = "_newGroup";
            _newGroup.Size = new Size(498, 58);
            _newGroup.TabIndex = 4;
            _newGroup.TabStop = false;
            _newGroup.Text = "3. Add a new category";
            // 
            // _newBox
            // 
            _newBox.Location = new Point(12, 24);
            _newBox.Name = "_newBox";
            _newBox.PlaceholderText = "Name of the new category";
            _newBox.Size = new Size(248, 23);
            _newBox.TabIndex = 0;
            // 
            // _newButton
            // 
            _newButton.Location = new Point(280, 22);
            _newButton.Name = "_newButton";
            _newButton.Size = new Size(120, 27);
            _newButton.TabIndex = 1;
            _newButton.Text = "Add pictures...";
            _newButton.UseVisualStyleBackColor = true;
            _newButton.Click += OnNewCategory;
            // 
            // _askGroup
            // 
            _askGroup.Controls.Add(_askButton);
            _askGroup.Controls.Add(_actualLabel);
            _askGroup.Controls.Add(_actualCombo);
            _askGroup.Controls.Add(_fixButton);
            _askGroup.Enabled = false;
            _askGroup.Location = new Point(390, 230);
            _askGroup.Name = "_askGroup";
            _askGroup.Size = new Size(498, 90);
            _askGroup.TabIndex = 5;
            _askGroup.TabStop = false;
            _askGroup.Text = "4. Ask the model, and correct a miss";
            // 
            // _askButton
            // 
            _askButton.Location = new Point(12, 22);
            _askButton.Name = "_askButton";
            _askButton.Size = new Size(160, 27);
            _askButton.TabIndex = 0;
            _askButton.Text = "Choose a picture...";
            _askButton.UseVisualStyleBackColor = true;
            _askButton.Click += OnAsk;
            // 
            // _actualLabel
            // 
            _actualLabel.AutoSize = true;
            _actualLabel.Location = new Point(12, 60);
            _actualLabel.Name = "_actualLabel";
            _actualLabel.Size = new Size(88, 15);
            _actualLabel.TabIndex = 1;
            _actualLabel.Text = "It is actually:";
            // 
            // _actualCombo
            // 
            _actualCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _actualCombo.Enabled = false;
            _actualCombo.Location = new Point(106, 57);
            _actualCombo.Name = "_actualCombo";
            _actualCombo.Size = new Size(154, 23);
            _actualCombo.TabIndex = 2;
            // 
            // _fixButton
            // 
            _fixButton.Enabled = false;
            _fixButton.Location = new Point(280, 55);
            _fixButton.Name = "_fixButton";
            _fixButton.Size = new Size(120, 27);
            _fixButton.TabIndex = 3;
            _fixButton.Text = "Teach this one";
            _fixButton.UseVisualStyleBackColor = true;
            _fixButton.Click += OnFix;
            // 
            // _replayLabel
            // 
            _replayLabel.AutoSize = true;
            _replayLabel.Location = new Point(390, 335);
            _replayLabel.Name = "_replayLabel";
            _replayLabel.Size = new Size(263, 15);
            _replayLabel.TabIndex = 6;
            _replayLabel.Text = "Old examples replayed in each round of learning:";
            // 
            // _replayBox
            // 
            _replayBox.Location = new Point(700, 332);
            _replayBox.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            _replayBox.Name = "_replayBox";
            _replayBox.Size = new Size(70, 23);
            _replayBox.TabIndex = 7;
            _replayBox.TextAlign = HorizontalAlignment.Center;
            _replayBox.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // _openButton
            // 
            _openButton.Location = new Point(390, 366);
            _openButton.Name = "_openButton";
            _openButton.Size = new Size(140, 27);
            _openButton.TabIndex = 8;
            _openButton.Text = "Open session...";
            _openButton.UseVisualStyleBackColor = true;
            _openButton.Click += OnOpenSession;
            // 
            // _saveButton
            // 
            _saveButton.Enabled = false;
            _saveButton.Location = new Point(540, 366);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(140, 27);
            _saveButton.TabIndex = 9;
            _saveButton.Text = "Save session...";
            _saveButton.UseVisualStyleBackColor = true;
            _saveButton.Click += OnSaveSession;
            // 
            // _log
            // 
            _log.Location = new Point(390, 404);
            _log.Multiline = true;
            _log.Name = "_log";
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Size = new Size(498, 178);
            _log.TabIndex = 10;
            // 
            // ImageLabForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 594);
            Controls.Add(_picture);
            Controls.Add(_answerLabel);
            Controls.Add(_setupGroup);
            Controls.Add(_teachGroup);
            Controls.Add(_newGroup);
            Controls.Add(_askGroup);
            Controls.Add(_replayLabel);
            Controls.Add(_replayBox);
            Controls.Add(_openButton);
            Controls.Add(_saveButton);
            Controls.Add(_log);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ImageLabForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "Image lab";
            ((System.ComponentModel.ISupportInitialize)_picture).EndInit();
            _setupGroup.ResumeLayout(false);
            _setupGroup.PerformLayout();
            _teachGroup.ResumeLayout(false);
            _teachGroup.PerformLayout();
            _newGroup.ResumeLayout(false);
            _newGroup.PerformLayout();
            _askGroup.ResumeLayout(false);
            _askGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_replayBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox _picture;
        private Label _answerLabel;
        private GroupBox _setupGroup;
        private Label _firstLabel;
        private TextBox _firstBox;
        private Label _secondLabel;
        private TextBox _secondBox;
        private Button _startButton;
        private GroupBox _teachGroup;
        private Label _teachLabel;
        private ComboBox _teachCombo;
        private Button _teachButton;
        private GroupBox _newGroup;
        private TextBox _newBox;
        private Button _newButton;
        private GroupBox _askGroup;
        private Button _askButton;
        private Label _actualLabel;
        private ComboBox _actualCombo;
        private Button _fixButton;
        private Label _replayLabel;
        private NumericUpDown _replayBox;
        private Button _openButton;
        private Button _saveButton;
        private TextBox _log;
    }
}
