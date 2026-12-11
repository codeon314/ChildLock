namespace ChildLock.UI
{
    partial class LockOverlayForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._messageLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // _messageLabel
            // 
            this._messageLabel.AutoEllipsis = true;
            this._messageLabel.BackColor = System.Drawing.Color.Transparent;
            this._messageLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._messageLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this._messageLabel.ForeColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this._messageLabel.Location = new System.Drawing.Point(16, 8);
            this._messageLabel.Name = "_messageLabel";
            this._messageLabel.Size = new System.Drawing.Size(388, 28);
            this._messageLabel.TabIndex = 0;
            this._messageLabel.Text = "Child Lock Active  •  Unlock: Ctrl + Alt + U";
            this._messageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LockOverlayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = false;
            this.BackColor = System.Drawing.Color.FromArgb(26, 28, 35);
            this.ClientSize = new System.Drawing.Size(420, 44);
            this.Controls.Add(this._messageLabel);
            this.ForeColor = System.Drawing.Color.FromArgb(242, 244, 248);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "LockOverlayForm";
            this.Opacity = 0.92D;
            this.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.TopMost = true;
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _messageLabel = null!;
    }
}