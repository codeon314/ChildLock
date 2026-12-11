namespace ChildLock.UI
{
    partial class TriggerEditorControl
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this._modePanel = new System.Windows.Forms.FlowLayoutPanel();
            this._comboRadio = new System.Windows.Forms.RadioButton();
            this._sequenceRadio = new System.Windows.Forms.RadioButton();
            this._captureRowLayout = new System.Windows.Forms.TableLayoutPanel();
            this._displayTextBox = new System.Windows.Forms.TextBox();
            this._recordButton = new System.Windows.Forms.Button();
            this._clearButton = new System.Windows.Forms.Button();
            this._timeoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._timeoutLabel = new System.Windows.Forms.Label();
            this._timeoutSecondsUpDown = new System.Windows.Forms.NumericUpDown();
            this._hintLabel = new System.Windows.Forms.Label();
            this._rootLayout.SuspendLayout();
            this._modePanel.SuspendLayout();
            this._captureRowLayout.SuspendLayout();
            this._timeoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._timeoutSecondsUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // _rootLayout
            // 
            this._rootLayout.AutoSize = true;
            this._rootLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._modePanel, 0, 0);
            this._rootLayout.Controls.Add(this._captureRowLayout, 0, 1);
            this._rootLayout.Controls.Add(this._timeoutPanel, 0, 2);
            this._rootLayout.Controls.Add(this._hintLabel, 0, 3);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Location = new System.Drawing.Point(0, 0);
            this._rootLayout.Margin = new System.Windows.Forms.Padding(0);
            this._rootLayout.Name = "_rootLayout";
            this._rootLayout.RowCount = 4;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._rootLayout.Size = new System.Drawing.Size(528, 114);
            this._rootLayout.TabIndex = 0;
            // 
            // _modePanel
            // 
            this._modePanel.AutoSize = true;
            this._modePanel.Controls.Add(this._comboRadio);
            this._modePanel.Controls.Add(this._sequenceRadio);
            this._modePanel.Location = new System.Drawing.Point(0, 0);
            this._modePanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._modePanel.Name = "_modePanel";
            this._modePanel.Size = new System.Drawing.Size(375, 19);
            this._modePanel.TabIndex = 0;
            this._modePanel.WrapContents = false;
            // 
            // _comboRadio
            // 
            this._comboRadio.AutoSize = true;
            this._comboRadio.Checked = true;
            this._comboRadio.Location = new System.Drawing.Point(0, 0);
            this._comboRadio.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this._comboRadio.Name = "_comboRadio";
            this._comboRadio.Size = new System.Drawing.Size(166, 19);
            this._comboRadio.TabIndex = 0;
            this._comboRadio.TabStop = true;
            this._comboRadio.Text = "Key Combo (simultaneous)";
            this._comboRadio.UseVisualStyleBackColor = true;
            this._comboRadio.CheckedChanged += this.OnModeRadioChanged;
            // 
            // _sequenceRadio
            // 
            this._sequenceRadio.AutoSize = true;
            this._sequenceRadio.Location = new System.Drawing.Point(184, 0);
            this._sequenceRadio.Margin = new System.Windows.Forms.Padding(0);
            this._sequenceRadio.Name = "_sequenceRadio";
            this._sequenceRadio.Size = new System.Drawing.Size(191, 19);
            this._sequenceRadio.TabIndex = 1;
            this._sequenceRadio.Text = "Key Sequence (pressed in order)";
            this._sequenceRadio.UseVisualStyleBackColor = true;
            this._sequenceRadio.CheckedChanged += this.OnModeRadioChanged;
            // 
            // _captureRowLayout
            // 
            this._captureRowLayout.AutoSize = true;
            this._captureRowLayout.ColumnCount = 3;
            this._captureRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._captureRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this._captureRowLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this._captureRowLayout.Controls.Add(this._displayTextBox, 0, 0);
            this._captureRowLayout.Controls.Add(this._recordButton, 1, 0);
            this._captureRowLayout.Controls.Add(this._clearButton, 2, 0);
            this._captureRowLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this._captureRowLayout.Location = new System.Drawing.Point(0, 25);
            this._captureRowLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._captureRowLayout.Name = "_captureRowLayout";
            this._captureRowLayout.RowCount = 1;
            this._captureRowLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._captureRowLayout.Size = new System.Drawing.Size(528, 28);
            this._captureRowLayout.TabIndex = 1;
            // 
            // _displayTextBox
            // 
            this._displayTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._displayTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._displayTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this._displayTextBox.Location = new System.Drawing.Point(0, 2);
            this._displayTextBox.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            this._displayTextBox.Name = "_displayTextBox";
            this._displayTextBox.ReadOnly = true;
            this._displayTextBox.Size = new System.Drawing.Size(327, 24);
            this._displayTextBox.TabIndex = 0;
            this._displayTextBox.TabStop = false;
            this._displayTextBox.Text = "(Not Set)";
            // 
            // _recordButton
            // 
            this._recordButton.AutoSize = true;
            this._recordButton.Location = new System.Drawing.Point(335, 0);
            this._recordButton.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this._recordButton.MinimumSize = new System.Drawing.Size(115, 28);
            this._recordButton.Name = "_recordButton";
            this._recordButton.Size = new System.Drawing.Size(115, 28);
            this._recordButton.TabIndex = 1;
            this._recordButton.Text = "Record Combo";
            this._recordButton.UseVisualStyleBackColor = true;
            this._recordButton.Click += this.OnRecordButtonClick;
            // 
            // _clearButton
            // 
            this._clearButton.AutoSize = true;
            this._clearButton.Location = new System.Drawing.Point(456, 0);
            this._clearButton.Margin = new System.Windows.Forms.Padding(0);
            this._clearButton.MinimumSize = new System.Drawing.Size(72, 28);
            this._clearButton.Name = "_clearButton";
            this._clearButton.Size = new System.Drawing.Size(72, 28);
            this._clearButton.TabIndex = 2;
            this._clearButton.Text = "Clear";
            this._clearButton.UseVisualStyleBackColor = true;
            this._clearButton.Click += this.OnClearButtonClick;
            // 
            // _timeoutPanel
            // 
            this._timeoutPanel.AutoSize = true;
            this._timeoutPanel.Controls.Add(this._timeoutLabel);
            this._timeoutPanel.Controls.Add(this._timeoutSecondsUpDown);
            this._timeoutPanel.Location = new System.Drawing.Point(0, 59);
            this._timeoutPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._timeoutPanel.Name = "_timeoutPanel";
            this._timeoutPanel.Size = new System.Drawing.Size(316, 29);
            this._timeoutPanel.TabIndex = 2;
            this._timeoutPanel.WrapContents = false;
            // 
            // _timeoutLabel
            // 
            this._timeoutLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._timeoutLabel.AutoSize = true;
            this._timeoutLabel.Location = new System.Drawing.Point(0, 7);
            this._timeoutLabel.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this._timeoutLabel.Name = "_timeoutLabel";
            this._timeoutLabel.Size = new System.Drawing.Size(234, 15);
            this._timeoutLabel.TabIndex = 0;
            this._timeoutLabel.Text = "Max time between sequence keys (seconds):";
            // 
            // _timeoutSecondsUpDown
            // 
            this._timeoutSecondsUpDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._timeoutSecondsUpDown.DecimalPlaces = 1;
            this._timeoutSecondsUpDown.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this._timeoutSecondsUpDown.Location = new System.Drawing.Point(245, 3);
            this._timeoutSecondsUpDown.Maximum = new decimal(new int[] { 150, 0, 0, 65536 });
            this._timeoutSecondsUpDown.Minimum = new decimal(new int[] { 10, 0, 0, 65536 });
            this._timeoutSecondsUpDown.Name = "_timeoutSecondsUpDown";
            this._timeoutSecondsUpDown.Size = new System.Drawing.Size(68, 23);
            this._timeoutSecondsUpDown.TabIndex = 1;
            this._timeoutSecondsUpDown.Value = new decimal(new int[] { 35, 0, 0, 65536 });
            this._timeoutSecondsUpDown.ValueChanged += this.OnTimeoutChanged;
            // 
            // _hintLabel
            // 
            this._hintLabel.AutoSize = true;
            this._hintLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this._hintLabel.ForeColor = System.Drawing.Color.FromArgb(165, 172, 184);
            this._hintLabel.Location = new System.Drawing.Point(0, 94);
            this._hintLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this._hintLabel.Name = "_hintLabel";
            this._hintLabel.Size = new System.Drawing.Size(371, 15);
            this._hintLabel.TabIndex = 3;
            this._hintLabel.Text = "Combo requires holding the selected modifiers while pressing the trigger key.";
            // 
            // TriggerEditorControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this._rootLayout);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "TriggerEditorControl";
            this.Size = new System.Drawing.Size(528, 114);
            this._rootLayout.ResumeLayout(false);
            this._rootLayout.PerformLayout();
            this._modePanel.ResumeLayout(false);
            this._modePanel.PerformLayout();
            this._captureRowLayout.ResumeLayout(false);
            this._captureRowLayout.PerformLayout();
            this._timeoutPanel.ResumeLayout(false);
            this._timeoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._timeoutSecondsUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _rootLayout = null!;
        private System.Windows.Forms.FlowLayoutPanel _modePanel = null!;
        private System.Windows.Forms.RadioButton _comboRadio = null!;
        private System.Windows.Forms.RadioButton _sequenceRadio = null!;
        private System.Windows.Forms.TableLayoutPanel _captureRowLayout = null!;
        private System.Windows.Forms.TextBox _displayTextBox = null!;
        private System.Windows.Forms.Button _recordButton = null!;
        private System.Windows.Forms.Button _clearButton = null!;
        private System.Windows.Forms.FlowLayoutPanel _timeoutPanel = null!;
        private System.Windows.Forms.Label _timeoutLabel = null!;
        private System.Windows.Forms.NumericUpDown _timeoutSecondsUpDown = null!;
        private System.Windows.Forms.Label _hintLabel = null!;
    }
}