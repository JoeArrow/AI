#nullable disable

namespace AIWorkbench
{
    partial class AddDayForm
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
            _dateLabel = new Label();
            _datePicker = new DateTimePicker();
            _openLabel = new Label();
            _openBox = new NumericUpDown();
            _highLabel = new Label();
            _highBox = new NumericUpDown();
            _lowLabel = new Label();
            _lowBox = new NumericUpDown();
            _closeLabel = new Label();
            _closeBox = new NumericUpDown();
            _volumeLabel = new Label();
            _volumeBox = new NumericUpDown();
            _messageLabel = new Label();
            _addButton = new Button();
            _cancelButton = new Button();
            ((System.ComponentModel.ISupportInitialize)_openBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_highBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_lowBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_closeBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_volumeBox).BeginInit();
            SuspendLayout();
            // 
            // _dateLabel
            // 
            _dateLabel.Location = new Point(12, 19);
            _dateLabel.Name = "_dateLabel";
            _dateLabel.Size = new Size(52, 15);
            _dateLabel.TabIndex = 0;
            _dateLabel.Text = "Date:";
            // 
            // _datePicker
            // 
            _datePicker.Format = DateTimePickerFormat.Short;
            _datePicker.Location = new Point(70, 15);
            _datePicker.Name = "_datePicker";
            _datePicker.Size = new Size(120, 23);
            _datePicker.TabIndex = 1;
            // 
            // _openLabel
            // 
            _openLabel.Location = new Point(12, 55);
            _openLabel.Name = "_openLabel";
            _openLabel.Size = new Size(52, 15);
            _openLabel.TabIndex = 2;
            _openLabel.Text = "Open:";
            // 
            // _openBox
            // 
            _openBox.DecimalPlaces = 2;
            _openBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            _openBox.Location = new Point(70, 51);
            _openBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            _openBox.Name = "_openBox";
            _openBox.Size = new Size(100, 23);
            _openBox.TabIndex = 3;
            _openBox.TextAlign = HorizontalAlignment.Right;
            _openBox.ThousandsSeparator = true;
            // 
            // _highLabel
            // 
            _highLabel.Location = new Point(190, 55);
            _highLabel.Name = "_highLabel";
            _highLabel.Size = new Size(52, 15);
            _highLabel.TabIndex = 4;
            _highLabel.Text = "High:";
            // 
            // _highBox
            // 
            _highBox.DecimalPlaces = 2;
            _highBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            _highBox.Location = new Point(244, 51);
            _highBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            _highBox.Name = "_highBox";
            _highBox.Size = new Size(100, 23);
            _highBox.TabIndex = 5;
            _highBox.TextAlign = HorizontalAlignment.Right;
            _highBox.ThousandsSeparator = true;
            // 
            // _lowLabel
            // 
            _lowLabel.Location = new Point(12, 87);
            _lowLabel.Name = "_lowLabel";
            _lowLabel.Size = new Size(52, 15);
            _lowLabel.TabIndex = 6;
            _lowLabel.Text = "Low:";
            // 
            // _lowBox
            // 
            _lowBox.DecimalPlaces = 2;
            _lowBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            _lowBox.Location = new Point(70, 83);
            _lowBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            _lowBox.Name = "_lowBox";
            _lowBox.Size = new Size(100, 23);
            _lowBox.TabIndex = 7;
            _lowBox.TextAlign = HorizontalAlignment.Right;
            _lowBox.ThousandsSeparator = true;
            // 
            // _closeLabel
            // 
            _closeLabel.Location = new Point(190, 87);
            _closeLabel.Name = "_closeLabel";
            _closeLabel.Size = new Size(52, 15);
            _closeLabel.TabIndex = 8;
            _closeLabel.Text = "Close:";
            // 
            // _closeBox
            // 
            _closeBox.DecimalPlaces = 2;
            _closeBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            _closeBox.Location = new Point(244, 83);
            _closeBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            _closeBox.Name = "_closeBox";
            _closeBox.Size = new Size(100, 23);
            _closeBox.TabIndex = 9;
            _closeBox.TextAlign = HorizontalAlignment.Right;
            _closeBox.ThousandsSeparator = true;
            // 
            // _volumeLabel
            // 
            _volumeLabel.Location = new Point(12, 119);
            _volumeLabel.Name = "_volumeLabel";
            _volumeLabel.Size = new Size(52, 15);
            _volumeLabel.TabIndex = 10;
            _volumeLabel.Text = "Volume:";
            // 
            // _volumeBox
            // 
            _volumeBox.Location = new Point(70, 115);
            _volumeBox.Maximum = new decimal(new int[] { -727379968, 232, 0, 0 });
            _volumeBox.Name = "_volumeBox";
            _volumeBox.Size = new Size(140, 23);
            _volumeBox.TabIndex = 11;
            _volumeBox.TextAlign = HorizontalAlignment.Right;
            _volumeBox.ThousandsSeparator = true;
            // 
            // _messageLabel
            // 
            _messageLabel.ForeColor = Color.FromArgb(200, 0, 0);
            _messageLabel.Location = new Point(12, 150);
            _messageLabel.Name = "_messageLabel";
            _messageLabel.Size = new Size(332, 32);
            _messageLabel.TabIndex = 12;
            // 
            // _addButton
            // 
            _addButton.Location = new Point(132, 190);
            _addButton.Name = "_addButton";
            _addButton.Size = new Size(104, 27);
            _addButton.TabIndex = 13;
            _addButton.Text = "Add and learn";
            _addButton.UseVisualStyleBackColor = true;
            _addButton.Click += OnAdd;
            // 
            // _cancelButton
            // 
            _cancelButton.DialogResult = DialogResult.Cancel;
            _cancelButton.Location = new Point(244, 190);
            _cancelButton.Name = "_cancelButton";
            _cancelButton.Size = new Size(100, 27);
            _cancelButton.TabIndex = 14;
            _cancelButton.Text = "Cancel";
            _cancelButton.UseVisualStyleBackColor = true;
            // 
            // AddDayForm
            // 
            AcceptButton = _addButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = _cancelButton;
            ClientSize = new Size(356, 230);
            Controls.Add(_dateLabel);
            Controls.Add(_datePicker);
            Controls.Add(_openLabel);
            Controls.Add(_openBox);
            Controls.Add(_highLabel);
            Controls.Add(_highBox);
            Controls.Add(_lowLabel);
            Controls.Add(_lowBox);
            Controls.Add(_closeLabel);
            Controls.Add(_closeBox);
            Controls.Add(_volumeLabel);
            Controls.Add(_volumeBox);
            Controls.Add(_messageLabel);
            Controls.Add(_addButton);
            Controls.Add(_cancelButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddDayForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add a trading day";
            ((System.ComponentModel.ISupportInitialize)_openBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_highBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_lowBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_closeBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)_volumeBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label _dateLabel;
        private DateTimePicker _datePicker;
        private Label _openLabel;
        private NumericUpDown _openBox;
        private Label _highLabel;
        private NumericUpDown _highBox;
        private Label _lowLabel;
        private NumericUpDown _lowBox;
        private Label _closeLabel;
        private NumericUpDown _closeBox;
        private Label _volumeLabel;
        private NumericUpDown _volumeBox;
        private Label _messageLabel;
        private Button _addButton;
        private Button _cancelButton;
    }
}
