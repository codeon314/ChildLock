using System.ComponentModel;
using ChildLock.Models;
using ChildLock.Services;

namespace ChildLock.UI;

public partial class TriggerEditorControl : UserControl
{
    private InputHookManager? _hookManager;
    private TriggerDefinition _value = new();
    private bool _isRecording;
    private bool _isModeLocked;

    public event EventHandler? RecordingStateChanged;
    public event EventHandler? ModeChanged;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsRecording => _isRecording;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TriggerMode CurrentMode => _value.Mode;

    public TriggerEditorControl()
    {
        InitializeComponent();
        Disposed += (_, _) => StopRecording();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!DesignMode)
        {
            RefreshDisplayAndControls();
        }
    }

    public void Initialize(InputHookManager hookManager, TriggerDefinition initialValue)
    {
        _hookManager = hookManager;
        SetValue(initialValue);
    }

    public TriggerDefinition GetValue()
    {
        return _value.Clone();
    }

    public void SetValue(TriggerDefinition definition)
    {
        StopRecording();
        _value = definition.Clone();

        _comboRadio.CheckedChanged -= OnModeRadioChanged;
        _sequenceRadio.CheckedChanged -= OnModeRadioChanged;

        _comboRadio.Checked = _value.Mode == TriggerMode.Combo;
        _sequenceRadio.Checked = _value.Mode == TriggerMode.Sequence;

        _comboRadio.CheckedChanged += OnModeRadioChanged;
        _sequenceRadio.CheckedChanged += OnModeRadioChanged;

        _comboRadio.Enabled = !_isModeLocked;
        _sequenceRadio.Enabled = !_isModeLocked;

        decimal seconds = Math.Clamp((decimal)_value.SequenceTimeoutMs / 1000m, 1.0m, 15.0m);
        _timeoutSecondsUpDown.Value = seconds;

        RefreshDisplayAndControls();
    }

    public void SetForcedMode(TriggerMode forcedMode)
    {
        _isModeLocked = true;
        if (_value.Mode != forcedMode)
        {
            StopRecording();
            _value.Mode = forcedMode;
        }

        _comboRadio.CheckedChanged -= OnModeRadioChanged;
        _sequenceRadio.CheckedChanged -= OnModeRadioChanged;

        _comboRadio.Checked = forcedMode == TriggerMode.Combo;
        _sequenceRadio.Checked = forcedMode == TriggerMode.Sequence;
        _comboRadio.Enabled = false;
        _sequenceRadio.Enabled = false;

        _comboRadio.CheckedChanged += OnModeRadioChanged;
        _sequenceRadio.CheckedChanged += OnModeRadioChanged;

        RefreshDisplayAndControls();
    }

    public void StopRecording()
    {
        if (!_isRecording)
        {
            return;
        }

        _isRecording = false;
        _hookManager?.StopKeyCapture();
        RefreshDisplayAndControls();
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnModeRadioChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton rb && !rb.Checked)
        {
            return;
        }

        StopRecording();
        _value.Mode = _comboRadio.Checked ? TriggerMode.Combo : TriggerMode.Sequence;
        RefreshDisplayAndControls();
        ModeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnTimeoutChanged(object? sender, EventArgs e)
    {
        _value.SequenceTimeoutMs = (int)(_timeoutSecondsUpDown.Value * 1000m);
    }

    private void OnClearButtonClick(object? sender, EventArgs e)
    {
        if (_value.Mode == TriggerMode.Combo)
        {
            _value.Ctrl = false;
            _value.Alt = false;
            _value.Shift = false;
            _value.Win = false;
            _value.ComboKey = Keys.None;
        }
        else
        {
            _value.SequenceKeys.Clear();
        }

        RefreshDisplayAndControls();
    }

    private void OnRecordButtonClick(object? sender, EventArgs e)
    {
        if (_isRecording)
        {
            StopRecording();
            return;
        }

        if (_hookManager is null)
        {
            return;
        }

        if (_value.Mode == TriggerMode.Sequence)
        {
            _value.SequenceKeys.Clear();
        }

        _isRecording = true;
        RefreshDisplayAndControls();
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);

        _hookManager.StartKeyCapture(OnKeyCaptured);
    }

    private void OnKeyCaptured(Keys key, bool ctrl, bool alt, bool shift, bool win)
    {
        if (!_isRecording || IsDisposed)
        {
            return;
        }

        if (_value.Mode == TriggerMode.Combo)
        {
            _value.Ctrl = ctrl;
            _value.Alt = alt;
            _value.Shift = shift;
            _value.Win = win;
            _value.ComboKey = key;
            StopRecording();
        }
        else
        {
            if (_value.SequenceKeys.Count < 16)
            {
                _value.SequenceKeys.Add(key);
            }

            RefreshDisplayAndControls();

            if (_value.SequenceKeys.Count >= 16)
            {
                StopRecording();
            }
        }
    }

    private void RefreshDisplayAndControls()
    {
        bool isSequence = _value.Mode == TriggerMode.Sequence;
        _timeoutLabel.Visible = isSequence;
        _timeoutSecondsUpDown.Visible = isSequence;

        if (_isRecording)
        {
            _recordButton.Text = isSequence ? "Stop Recording" : "Waiting...";
            _displayTextBox.Text = isSequence
                ? (_value.SequenceKeys.Count == 0
                    ? "Press keys in sequence, then click Stop Recording..."
                    : $"{_value.FormatDisplay()}  (recording...)")
                : "Press a key combination now...";
            _hintLabel.Text = isSequence
                ? "Click 'Stop Recording' when finished (max 16 keys). Modifiers alone are ignored."
                : "Press your desired modifiers + key (e.g. Ctrl + Alt + L). Avoid Win + L (reserved by Windows).";
        }
        else
        {
            _recordButton.Text = isSequence ? "Record Sequence" : "Record Combo";
            _displayTextBox.Text = _value.FormatDisplay();
            _hintLabel.Text = isSequence
                ? "Sequence keys are matched in order regardless of prior keystrokes."
                : "Combo requires holding the selected modifiers while pressing the trigger key.";
        }
    }

}