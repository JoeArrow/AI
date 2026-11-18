#nullable disable

namespace AIWorkbench
{
    partial class MarkdownViewerForm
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
            _viewer = new RichTextBox();
            SuspendLayout();
            // 
            // _viewer
            // 
            _viewer.BackColor = Color.White;
            _viewer.BorderStyle = BorderStyle.None;
            _viewer.BulletIndent = 18;
            _viewer.DetectUrls = false;
            _viewer.Dock = DockStyle.Fill;
            _viewer.Location = new Point(0, 0);
            _viewer.Name = "_viewer";
            _viewer.ReadOnly = true;
            _viewer.Size = new Size(640, 560);
            _viewer.TabIndex = 0;
            _viewer.Text = "";
            // 
            // MarkdownViewerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(640, 560);
            Controls.Add(_viewer);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(400, 300);
            Name = "MarkdownViewerForm";
            Padding = new Padding(18, 12, 12, 12);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "MarkdownViewerForm";
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox _viewer;
    }
}
