namespace ChildLock.UI
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            _mainLayout = new TableLayoutPanel();
            _lockGroup = new GroupBox();
            _lockGroupLayout = new TableLayoutPanel();
            _enableLockTriggerCheckBox = new CheckBox();
            _lockTriggerEditor = new TriggerEditorControl();
            _unlockGroup = new GroupBox();
            _unlockGroupLayout = new TableLayoutPanel();
            _unlockTriggerEditor = new TriggerEditorControl();
            _fallbackUnlockGroup = new GroupBox();
            _fallbackGroupLayout = new TableLayoutPanel();
            _enableFallbackUnlockCheckBox = new CheckBox();
            _fallbackUnlockTriggerEditor = new TriggerEditorControl();
            _emergencyNoteLabel = new Label();
            _behaviorGroup = new GroupBox();
            _behaviorLayout = new FlowLayoutPanel();
            _showNotificationsCheckBox = new CheckBox();
            _showOverlayCheckBox = new CheckBox();
            _buttonBar = new TableLayoutPanel();
            _resetDefaultsButton = new Button();
            _saveButton = new Button();
            _cancelButton = new Button();
            _mainLayout.SuspendLayout();
            _lockGroup.SuspendLayout();
            _lockGroupLayout.SuspendLayout();
            _unlockGroup.SuspendLayout();
            _unlockGroupLayout.SuspendLayout();
            _fallbackUnlockGroup.SuspendLayout();
            _fallbackGroupLayout.SuspendLayout();
            _behaviorGroup.SuspendLayout();
            _behaviorLayout.SuspendLayout();
            _buttonBar.SuspendLayout();
            SuspendLayout();
            // 
            // _mainLayout
            // 
            _mainLayout.AutoSize = true;
            _mainLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _mainLayout.ColumnCount = 1;
            _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _mainLayout.Controls.Add(_lockGroup, 0, 0);
            _mainLayout.Controls.Add(_unlockGroup, 0, 1);
            _mainLayout.Controls.Add(_fallbackUnlockGroup, 0, 2);
            _mainLayout.Controls.Add(_behaviorGroup, 0, 3);
            _mainLayout.Controls.Add(_buttonBar, 0, 4);
            _mainLayout.Dock = DockStyle.Fill;
            _mainLayout.Location = new Point(24, 24);
            _mainLayout.Margin = new Padding(4, 4, 4, 4);
            _mainLayout.Name = "_mainLayout";
            _mainLayout.RowCount = 5;
            _mainLayout.RowStyles.Add(new RowStyle());
            _mainLayout.RowStyles.Add(new RowStyle());
            _mainLayout.RowStyles.Add(new RowStyle());
            _mainLayout.RowStyles.Add(new RowStyle());
            _mainLayout.RowStyles.Add(new RowStyle());
            _mainLayout.Size = new Size(828, 930);
            _mainLayout.TabIndex = 0;
            // 
            // _lockGroup
            // 
            _lockGroup.AutoSize = true;
            _lockGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _lockGroup.Controls.Add(_lockGroupLayout);
            _lockGroup.Dock = DockStyle.Top;
            _lockGroup.Location = new Point(0, 0);
            _lockGroup.Margin = new Padding(0, 0, 0, 18);
            _lockGroup.Name = "_lockGroup";
            _lockGroup.Padding = new Padding(18, 18, 18, 18);
            _lockGroup.Size = new Size(828, 279);
            _lockGroup.TabIndex = 0;
            _lockGroup.TabStop = false;
            _lockGroup.Text = "Activate Child Lock Trigger";
            // 
            // _lockGroupLayout
            // 
            _lockGroupLayout.AutoSize = true;
            _lockGroupLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _lockGroupLayout.ColumnCount = 1;
            _lockGroupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _lockGroupLayout.Controls.Add(_enableLockTriggerCheckBox, 0, 0);
            _lockGroupLayout.Controls.Add(_lockTriggerEditor, 0, 1);
            _lockGroupLayout.Dock = DockStyle.Fill;
            _lockGroupLayout.Location = new Point(18, 42);
            _lockGroupLayout.Margin = new Padding(4, 4, 4, 4);
            _lockGroupLayout.Name = "_lockGroupLayout";
            _lockGroupLayout.RowCount = 2;
            _lockGroupLayout.RowStyles.Add(new RowStyle());
            _lockGroupLayout.RowStyles.Add(new RowStyle());
            _lockGroupLayout.Size = new Size(792, 219);
            _lockGroupLayout.TabIndex = 0;
            // 
            // _enableLockTriggerCheckBox
            // 
            _enableLockTriggerCheckBox.AutoSize = true;
            _enableLockTriggerCheckBox.Checked = true;
            _enableLockTriggerCheckBox.CheckState = CheckState.Checked;
            _enableLockTriggerCheckBox.Location = new Point(0, 0);
            _enableLockTriggerCheckBox.Margin = new Padding(0, 0, 0, 12);
            _enableLockTriggerCheckBox.Name = "_enableLockTriggerCheckBox";
            _enableLockTriggerCheckBox.Size = new Size(456, 29);
            _enableLockTriggerCheckBox.TabIndex = 0;
            _enableLockTriggerCheckBox.Text = "Enable global keyboard trigger to activate Child Lock";
            _enableLockTriggerCheckBox.UseVisualStyleBackColor = true;
            _enableLockTriggerCheckBox.CheckedChanged += OnEnableLockTriggerCheckedChanged;
            // 
            // _lockTriggerEditor
            // 
            _lockTriggerEditor.AutoSize = true;
            _lockTriggerEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _lockTriggerEditor.Dock = DockStyle.Top;
            _lockTriggerEditor.Location = new Point(0, 41);
            _lockTriggerEditor.Margin = new Padding(0);
            _lockTriggerEditor.Name = "_lockTriggerEditor";
            _lockTriggerEditor.Size = new Size(792, 178);
            _lockTriggerEditor.TabIndex = 1;
            _lockTriggerEditor.RecordingStateChanged += OnLockTriggerRecordingStateChanged;
            // 
            // _unlockGroup
            // 
            _unlockGroup.AutoSize = true;
            _unlockGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _unlockGroup.Controls.Add(_unlockGroupLayout);
            _unlockGroup.Dock = DockStyle.Top;
            _unlockGroup.Location = new Point(0, 297);
            _unlockGroup.Margin = new Padding(0, 0, 0, 18);
            _unlockGroup.Name = "_unlockGroup";
            _unlockGroup.Padding = new Padding(18, 18, 18, 18);
            _unlockGroup.Size = new Size(828, 238);
            _unlockGroup.TabIndex = 1;
            _unlockGroup.TabStop = false;
            _unlockGroup.Text = "Primary Deactivate (Unlock) Trigger";
            // 
            // _unlockGroupLayout
            // 
            _unlockGroupLayout.AutoSize = true;
            _unlockGroupLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _unlockGroupLayout.ColumnCount = 1;
            _unlockGroupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _unlockGroupLayout.Controls.Add(_unlockTriggerEditor, 0, 0);
            _unlockGroupLayout.Dock = DockStyle.Fill;
            _unlockGroupLayout.Location = new Point(18, 42);
            _unlockGroupLayout.Margin = new Padding(4, 4, 4, 4);
            _unlockGroupLayout.Name = "_unlockGroupLayout";
            _unlockGroupLayout.RowCount = 1;
            _unlockGroupLayout.RowStyles.Add(new RowStyle());
            _unlockGroupLayout.Size = new Size(792, 178);
            _unlockGroupLayout.TabIndex = 0;
            // 
            // _unlockTriggerEditor
            // 
            _unlockTriggerEditor.AutoSize = true;
            _unlockTriggerEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _unlockTriggerEditor.Dock = DockStyle.Top;
            _unlockTriggerEditor.Location = new Point(0, 0);
            _unlockTriggerEditor.Margin = new Padding(0);
            _unlockTriggerEditor.Name = "_unlockTriggerEditor";
            _unlockTriggerEditor.Size = new Size(792, 178);
            _unlockTriggerEditor.TabIndex = 0;
            _unlockTriggerEditor.RecordingStateChanged += OnUnlockTriggerRecordingStateChanged;
            _unlockTriggerEditor.ModeChanged += OnUnlockTriggerModeChanged;
            // 
            // _fallbackUnlockGroup
            // 
            _fallbackUnlockGroup.AutoSize = true;
            _fallbackUnlockGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _fallbackUnlockGroup.Controls.Add(_fallbackGroupLayout);
            _fallbackUnlockGroup.Dock = DockStyle.Top;
            _fallbackUnlockGroup.Location = new Point(0, 553);
            _fallbackUnlockGroup.Margin = new Padding(0, 0, 0, 18);
            _fallbackUnlockGroup.Name = "_fallbackUnlockGroup";
            _fallbackUnlockGroup.Padding = new Padding(18, 18, 18, 18);
            _fallbackUnlockGroup.Size = new Size(828, 311);
            _fallbackUnlockGroup.TabIndex = 2;
            _fallbackUnlockGroup.TabStop = false;
            _fallbackUnlockGroup.Text = "Fallback (Secondary) Unlock Trigger";
            // 
            // _fallbackGroupLayout
            // 
            _fallbackGroupLayout.AutoSize = true;
            _fallbackGroupLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _fallbackGroupLayout.ColumnCount = 1;
            _fallbackGroupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _fallbackGroupLayout.Controls.Add(_enableFallbackUnlockCheckBox, 0, 0);
            _fallbackGroupLayout.Controls.Add(_fallbackUnlockTriggerEditor, 0, 1);
            _fallbackGroupLayout.Controls.Add(_emergencyNoteLabel, 0, 2);
            _fallbackGroupLayout.Dock = DockStyle.Fill;
            _fallbackGroupLayout.Location = new Point(18, 42);
            _fallbackGroupLayout.Margin = new Padding(4, 4, 4, 4);
            _fallbackGroupLayout.Name = "_fallbackGroupLayout";
            _fallbackGroupLayout.RowCount = 3;
            _fallbackGroupLayout.RowStyles.Add(new RowStyle());
            _fallbackGroupLayout.RowStyles.Add(new RowStyle());
            _fallbackGroupLayout.RowStyles.Add(new RowStyle());
            _fallbackGroupLayout.Size = new Size(792, 251);
            _fallbackGroupLayout.TabIndex = 0;
            // 
            // _enableFallbackUnlockCheckBox
            // 
            _enableFallbackUnlockCheckBox.AutoSize = true;
            _enableFallbackUnlockCheckBox.Checked = true;
            _enableFallbackUnlockCheckBox.CheckState = CheckState.Checked;
            _enableFallbackUnlockCheckBox.Location = new Point(0, 0);
            _enableFallbackUnlockCheckBox.Margin = new Padding(0, 0, 0, 12);
            _enableFallbackUnlockCheckBox.Name = "_enableFallbackUnlockCheckBox";
            _enableFallbackUnlockCheckBox.Size = new Size(792, 29);
            _enableFallbackUnlockCheckBox.TabIndex = 0;
            _enableFallbackUnlockCheckBox.Text = "Enable secondary fallback unlock trigger (automatically set to the opposite type of primary unlock)";
            _enableFallbackUnlockCheckBox.UseVisualStyleBackColor = true;
            _enableFallbackUnlockCheckBox.CheckedChanged += OnEnableFallbackUnlockCheckedChanged;
            // 
            // _fallbackUnlockTriggerEditor
            // 
            _fallbackUnlockTriggerEditor.AutoSize = true;
            _fallbackUnlockTriggerEditor.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _fallbackUnlockTriggerEditor.Dock = DockStyle.Top;
            _fallbackUnlockTriggerEditor.Location = new Point(0, 41);
            _fallbackUnlockTriggerEditor.Margin = new Padding(0);
            _fallbackUnlockTriggerEditor.Name = "_fallbackUnlockTriggerEditor";
            _fallbackUnlockTriggerEditor.Size = new Size(792, 178);
            _fallbackUnlockTriggerEditor.TabIndex = 1;
            _fallbackUnlockTriggerEditor.RecordingStateChanged += OnFallbackUnlockTriggerRecordingStateChanged;
            // 
            // _emergencyNoteLabel
            // 
            _emergencyNoteLabel.AutoSize = true;
            _emergencyNoteLabel.Font = new Font("Segoe UI", 8.5F);
            _emergencyNoteLabel.ForeColor = Color.FromArgb(165, 172, 184);
            _emergencyNoteLabel.Location = new Point(0, 228);
            _emergencyNoteLabel.Margin = new Padding(0, 9, 0, 0);
            _emergencyNoteLabel.Name = "_emergencyNoteLabel";
            _emergencyNoteLabel.Size = new Size(782, 46);
            _emergencyNoteLabel.TabIndex = 2;
            _emergencyNoteLabel.Text = "Note: Windows Ctrl+Alt+Del cannot be blocked by applications and always acts as an OS emergency fallback.";
            // 
            // _behaviorGroup
            // 
            _behaviorGroup.AutoSize = true;
            _behaviorGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _behaviorGroup.Controls.Add(_behaviorLayout);
            _behaviorGroup.Dock = DockStyle.Top;
            _behaviorGroup.Location = new Point(0, 882);
            _behaviorGroup.Margin = new Padding(0, 0, 0, 21);
            _behaviorGroup.Name = "_behaviorGroup";
            _behaviorGroup.Padding = new Padding(18, 18, 18, 18);
            _behaviorGroup.Size = new Size(828, 127);
            _behaviorGroup.TabIndex = 3;
            _behaviorGroup.TabStop = false;
            _behaviorGroup.Text = "Behavior & Visual Feedback";
            // 
            // _behaviorLayout
            // 
            _behaviorLayout.AutoSize = true;
            _behaviorLayout.Controls.Add(_showNotificationsCheckBox);
            _behaviorLayout.Controls.Add(_showOverlayCheckBox);
            _behaviorLayout.Dock = DockStyle.Fill;
            _behaviorLayout.FlowDirection = FlowDirection.TopDown;
            _behaviorLayout.Location = new Point(18, 42);
            _behaviorLayout.Margin = new Padding(4, 4, 4, 4);
            _behaviorLayout.Name = "_behaviorLayout";
            _behaviorLayout.Size = new Size(792, 67);
            _behaviorLayout.TabIndex = 0;
            _behaviorLayout.WrapContents = false;
            // 
            // _showNotificationsCheckBox
            // 
            _showNotificationsCheckBox.AutoSize = true;
            _showNotificationsCheckBox.Location = new Point(0, 0);
            _showNotificationsCheckBox.Margin = new Padding(0, 0, 0, 9);
            _showNotificationsCheckBox.Name = "_showNotificationsCheckBox";
            _showNotificationsCheckBox.Size = new Size(514, 29);
            _showNotificationsCheckBox.TabIndex = 0;
            _showNotificationsCheckBox.Text = "Show system tray notifications when Child Lock turns on/off";
            _showNotificationsCheckBox.UseVisualStyleBackColor = true;
            // 
            // _showOverlayCheckBox
            // 
            _showOverlayCheckBox.AutoSize = true;
            _showOverlayCheckBox.Checked = true;
            _showOverlayCheckBox.CheckState = CheckState.Checked;
            _showOverlayCheckBox.Location = new Point(0, 38);
            _showOverlayCheckBox.Margin = new Padding(0);
            _showOverlayCheckBox.Name = "_showOverlayCheckBox";
            _showOverlayCheckBox.Size = new Size(614, 29);
            _showOverlayCheckBox.TabIndex = 1;
            _showOverlayCheckBox.Text = "Show non-intrusive floating 'Child Lock Active' status badge while locked";
            _showOverlayCheckBox.UseVisualStyleBackColor = true;
            // 
            // _buttonBar
            // 
            _buttonBar.AutoSize = true;
            _buttonBar.ColumnCount = 3;
            _buttonBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _buttonBar.ColumnStyles.Add(new ColumnStyle());
            _buttonBar.ColumnStyles.Add(new ColumnStyle());
            _buttonBar.Controls.Add(_resetDefaultsButton, 0, 0);
            _buttonBar.Controls.Add(_saveButton, 1, 0);
            _buttonBar.Controls.Add(_cancelButton, 2, 0);
            _buttonBar.Dock = DockStyle.Top;
            _buttonBar.Location = new Point(0, 1030);
            _buttonBar.Margin = new Padding(0);
            _buttonBar.Name = "_buttonBar";
            _buttonBar.RowCount = 1;
            _buttonBar.RowStyles.Add(new RowStyle());
            _buttonBar.Size = new Size(828, 52);
            _buttonBar.TabIndex = 4;
            // 
            // _resetDefaultsButton
            // 
            _resetDefaultsButton.Anchor = AnchorStyles.Left;
            _resetDefaultsButton.AutoSize = true;
            _resetDefaultsButton.Location = new Point(0, 0);
            _resetDefaultsButton.Margin = new Padding(0);
            _resetDefaultsButton.MinimumSize = new Size(165, 45);
            _resetDefaultsButton.Name = "_resetDefaultsButton";
            _resetDefaultsButton.Size = new Size(201, 52);
            _resetDefaultsButton.TabIndex = 0;
            _resetDefaultsButton.Text = "Reset Defaults";
            _resetDefaultsButton.UseVisualStyleBackColor = true;
            _resetDefaultsButton.Click += OnResetDefaultsClick;
            // 
            // _saveButton
            // 
            _saveButton.AutoSize = true;
            _saveButton.Location = new Point(540, 0);
            _saveButton.Margin = new Padding(0, 0, 12, 0);
            _saveButton.MinimumSize = new Size(138, 45);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(138, 52);
            _saveButton.TabIndex = 1;
            _saveButton.Text = "Save";
            _saveButton.UseVisualStyleBackColor = true;
            _saveButton.Click += OnSaveClick;
            // 
            // _cancelButton
            // 
            _cancelButton.AutoSize = true;
            _cancelButton.DialogResult = DialogResult.Cancel;
            _cancelButton.Location = new Point(690, 0);
            _cancelButton.Margin = new Padding(0);
            _cancelButton.MinimumSize = new Size(138, 45);
            _cancelButton.Name = "_cancelButton";
            _cancelButton.Size = new Size(138, 52);
            _cancelButton.TabIndex = 2;
            _cancelButton.Text = "Cancel";
            _cancelButton.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            CancelButton = _cancelButton;
            ClientSize = new Size(876, 978);
            Controls.Add(_mainLayout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(829, 56);
            Name = "SettingsForm";
            Padding = new Padding(24, 24, 24, 24);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Child Lock Settings";
            _mainLayout.ResumeLayout(false);
            _mainLayout.PerformLayout();
            _lockGroup.ResumeLayout(false);
            _lockGroup.PerformLayout();
            _lockGroupLayout.ResumeLayout(false);
            _lockGroupLayout.PerformLayout();
            _unlockGroup.ResumeLayout(false);
            _unlockGroup.PerformLayout();
            _unlockGroupLayout.ResumeLayout(false);
            _unlockGroupLayout.PerformLayout();
            _fallbackUnlockGroup.ResumeLayout(false);
            _fallbackUnlockGroup.PerformLayout();
            _fallbackGroupLayout.ResumeLayout(false);
            _fallbackGroupLayout.PerformLayout();
            _behaviorGroup.ResumeLayout(false);
            _behaviorGroup.PerformLayout();
            _behaviorLayout.ResumeLayout(false);
            _behaviorLayout.PerformLayout();
            _buttonBar.ResumeLayout(false);
            _buttonBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _mainLayout = null!;
        private System.Windows.Forms.GroupBox _lockGroup = null!;
        private System.Windows.Forms.TableLayoutPanel _lockGroupLayout = null!;
        private System.Windows.Forms.CheckBox _enableLockTriggerCheckBox = null!;
        private ChildLock.UI.TriggerEditorControl _lockTriggerEditor = null!;
        private System.Windows.Forms.GroupBox _unlockGroup = null!;
        private System.Windows.Forms.TableLayoutPanel _unlockGroupLayout = null!;
        private ChildLock.UI.TriggerEditorControl _unlockTriggerEditor = null!;
        private System.Windows.Forms.GroupBox _fallbackUnlockGroup = null!;
        private System.Windows.Forms.TableLayoutPanel _fallbackGroupLayout = null!;
        private System.Windows.Forms.CheckBox _enableFallbackUnlockCheckBox = null!;
        private ChildLock.UI.TriggerEditorControl _fallbackUnlockTriggerEditor = null!;
        private System.Windows.Forms.Label _emergencyNoteLabel = null!;
        private System.Windows.Forms.GroupBox _behaviorGroup = null!;
        private System.Windows.Forms.FlowLayoutPanel _behaviorLayout = null!;
        private System.Windows.Forms.CheckBox _showNotificationsCheckBox = null!;
        private System.Windows.Forms.CheckBox _showOverlayCheckBox = null!;
        private System.Windows.Forms.TableLayoutPanel _buttonBar = null!;
        private System.Windows.Forms.Button _resetDefaultsButton = null!;
        private System.Windows.Forms.Button _saveButton = null!;
        private System.Windows.Forms.Button _cancelButton = null!;
    }
}