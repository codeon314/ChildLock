using System.ComponentModel;
using ChildLock.Models;
using ChildLock.Services;
using ChildLock.Utils;

namespace ChildLock.UI;

public partial class SettingsForm : Form
{
    private readonly InputHookManager? _hookManager;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public AppSettings ResultSettings { get; private set; }

    public SettingsForm()
    {
        InitializeComponent();
        ResultSettings = AppSettings.Defaults;
    }

    public SettingsForm(AppSettings currentSettings, InputHookManager hookManager) : this()
    {
        _hookManager = hookManager;
        ResultSettings = currentSettings.Clone();

        _enableLockTriggerCheckBox.Checked = ResultSettings.EnableLockTrigger;
        _lockTriggerEditor.Enabled = ResultSettings.EnableLockTrigger;
        _lockTriggerEditor.Initialize(_hookManager, ResultSettings.LockTrigger);

        _unlockTriggerEditor.Initialize(_hookManager, ResultSettings.UnlockTrigger);

        _enableFallbackUnlockCheckBox.Checked = ResultSettings.EnableFallbackUnlockTrigger;
        _fallbackUnlockTriggerEditor.Enabled = ResultSettings.EnableFallbackUnlockTrigger;
        _fallbackUnlockTriggerEditor.Initialize(_hookManager, ResultSettings.FallbackUnlockTrigger);
        _fallbackUnlockTriggerEditor.SetForcedMode(AppSettings.GetOppositeMode(_unlockTriggerEditor.CurrentMode));

        _showNotificationsCheckBox.Checked = ResultSettings.ShowTrayNotifications;
        _showOverlayCheckBox.Checked = ResultSettings.ShowLockStatusOverlay;

        _hookManager.IsTriggerDetectionPaused = true;
    }

    private void OnEnableLockTriggerCheckedChanged(object? sender, EventArgs e)
    {
        if (!_enableLockTriggerCheckBox.Checked)
        {
            _lockTriggerEditor.StopRecording();
        }

        _lockTriggerEditor.Enabled = _enableLockTriggerCheckBox.Checked;
    }

    private void OnEnableFallbackUnlockCheckedChanged(object? sender, EventArgs e)
    {
        if (!_enableFallbackUnlockCheckBox.Checked)
        {
            _fallbackUnlockTriggerEditor.StopRecording();
        }

        _fallbackUnlockTriggerEditor.Enabled = _enableFallbackUnlockCheckBox.Checked;
    }

    private void OnUnlockTriggerModeChanged(object? sender, EventArgs e)
    {
        // Keep fallback unlock mode strictly opposite to the primary unlock mode
        TriggerMode oppositeMode = AppSettings.GetOppositeMode(_unlockTriggerEditor.CurrentMode);
        _fallbackUnlockTriggerEditor.SetForcedMode(oppositeMode);
    }

    private void OnLockTriggerRecordingStateChanged(object? sender, EventArgs e)
    {
        if (_lockTriggerEditor.IsRecording)
        {
            _unlockTriggerEditor.StopRecording();
            _fallbackUnlockTriggerEditor.StopRecording();
        }
    }

    private void OnUnlockTriggerRecordingStateChanged(object? sender, EventArgs e)
    {
        if (_unlockTriggerEditor.IsRecording)
        {
            _lockTriggerEditor.StopRecording();
            _fallbackUnlockTriggerEditor.StopRecording();
        }
    }

    private void OnFallbackUnlockTriggerRecordingStateChanged(object? sender, EventArgs e)
    {
        if (_fallbackUnlockTriggerEditor.IsRecording)
        {
            _lockTriggerEditor.StopRecording();
            _unlockTriggerEditor.StopRecording();
        }
    }

    private void OnResetDefaultsClick(object? sender, EventArgs e)
    {
        AppSettings defaults = AppSettings.Defaults;
        _enableLockTriggerCheckBox.Checked = defaults.EnableLockTrigger;
        _lockTriggerEditor.SetValue(defaults.LockTrigger);
        _unlockTriggerEditor.SetValue(defaults.UnlockTrigger);
        _enableFallbackUnlockCheckBox.Checked = defaults.EnableFallbackUnlockTrigger;
        _fallbackUnlockTriggerEditor.SetValue(defaults.FallbackUnlockTrigger);
        _fallbackUnlockTriggerEditor.SetForcedMode(AppSettings.GetOppositeMode(_unlockTriggerEditor.CurrentMode));
        _showNotificationsCheckBox.Checked = defaults.ShowTrayNotifications;
        _showOverlayCheckBox.Checked = defaults.ShowLockStatusOverlay;
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        _lockTriggerEditor.StopRecording();
        _unlockTriggerEditor.StopRecording();
        _fallbackUnlockTriggerEditor.StopRecording();

        TriggerDefinition lockTrigger = _lockTriggerEditor.GetValue();
        TriggerDefinition unlockTrigger = _unlockTriggerEditor.GetValue();
        TriggerDefinition fallbackUnlockTrigger = _fallbackUnlockTriggerEditor.GetValue();
        fallbackUnlockTrigger.Mode = AppSettings.GetOppositeMode(unlockTrigger.Mode);

        if (_enableLockTriggerCheckBox.Checked && !lockTrigger.IsValid())
        {
            DarkMessageBox.Show(
                this,
                "Please record a valid Lock trigger, or uncheck 'Enable global keyboard trigger'.",
                "Invalid Lock Trigger",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!unlockTrigger.IsValid())
        {
            DarkMessageBox.Show(
                this,
                "You must configure a valid primary Unlock combo or sequence before saving.",
                "Invalid Primary Unlock Trigger",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (_enableFallbackUnlockCheckBox.Checked && !fallbackUnlockTrigger.IsValid())
        {
            DarkMessageBox.Show(
                this,
                "Please record a valid Fallback Unlock trigger, or uncheck 'Enable secondary fallback unlock trigger'.",
                "Invalid Fallback Unlock Trigger",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        ResultSettings = new AppSettings
        {
            EnableLockTrigger = _enableLockTriggerCheckBox.Checked,
            LockTrigger = lockTrigger,
            UnlockTrigger = unlockTrigger,
            EnableFallbackUnlockTrigger = _enableFallbackUnlockCheckBox.Checked,
            FallbackUnlockTrigger = fallbackUnlockTrigger,
            ShowTrayNotifications = _showNotificationsCheckBox.Checked,
            ShowLockStatusOverlay = _showOverlayCheckBox.Checked
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _lockTriggerEditor.StopRecording();
        _unlockTriggerEditor.StopRecording();
        _fallbackUnlockTriggerEditor.StopRecording();
        if (_hookManager is not null)
        {
            _hookManager.IsTriggerDetectionPaused = false;
        }
        base.OnFormClosing(e);
    }
}