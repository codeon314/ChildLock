using System.Text.Json.Serialization;

namespace ChildLock.Models;

public enum TriggerMode
{
    Combo = 0,
    Sequence = 1
}

public sealed class TriggerDefinition
{
    public TriggerMode Mode { get; set; } = TriggerMode.Combo;

    // Combo properties
    public bool Ctrl { get; set; }
    public bool Alt { get; set; }
    public bool Shift { get; set; }
    public bool Win { get; set; }
    public Keys ComboKey { get; set; } = Keys.None;

    // Sequence properties
    public List<Keys> SequenceKeys { get; set; } = new();
    public int SequenceTimeoutMs { get; set; } = 3500;

    public TriggerDefinition Clone()
    {
        return new TriggerDefinition
        {
            Mode = Mode,
            Ctrl = Ctrl,
            Alt = Alt,
            Shift = Shift,
            Win = Win,
            ComboKey = ComboKey,
            SequenceKeys = new List<Keys>(SequenceKeys),
            SequenceTimeoutMs = SequenceTimeoutMs
        };
    }

    public bool IsValid()
    {
        return Mode switch
        {
            TriggerMode.Combo => ComboKey != Keys.None && !IsModifierKey(ComboKey),
            TriggerMode.Sequence => SequenceKeys.Count >= 1 && SequenceKeys.All(k => k != Keys.None && !IsModifierKey(k)),
            _ => false
        };
    }

    public string FormatDisplay()
    {
        if (Mode == TriggerMode.Combo)
        {
            if (ComboKey == Keys.None)
            {
                return "(Not Set)";
            }

            var parts = new List<string>();
            if (Ctrl) parts.Add("Ctrl");
            if (Alt) parts.Add("Alt");
            if (Shift) parts.Add("Shift");
            if (Win) parts.Add("Win");
            parts.Add(FormatKeyName(ComboKey));
            return string.Join(" + ", parts);
        }

        if (SequenceKeys.Count == 0)
        {
            return "(Not Set)";
        }

        return string.Join(" → ", SequenceKeys.Select(FormatKeyName));
    }

    public static bool IsModifierKey(Keys key)
    {
        return key is Keys.ControlKey or Keys.LControlKey or Keys.RControlKey
            or Keys.Menu or Keys.LMenu or Keys.RMenu
            or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey
            or Keys.LWin or Keys.RWin;
    }

    public static string FormatKeyName(Keys key)
    {
        return key switch
        {
            >= Keys.D0 and <= Keys.D9 => ((char)('0' + (key - Keys.D0))).ToString(),
            >= Keys.NumPad0 and <= Keys.NumPad9 => $"Num{key - Keys.NumPad0}",
            Keys.Return => "Enter",
            Keys.Escape => "Esc",
            Keys.Capital => "CapsLock",
            Keys.Back => "Backspace",
            Keys.Prior => "PageUp",
            Keys.Next => "PageDown",
            Keys.Oemtilde => "`",
            Keys.OemMinus => "-",
            Keys.Oemplus => "=",
            Keys.OemOpenBrackets => "[",
            Keys.OemCloseBrackets => "]",
            Keys.OemPipe => "\\",
            Keys.OemSemicolon => ";",
            Keys.OemQuotes => "'",
            Keys.Oemcomma => ",",
            Keys.OemPeriod => ".",
            Keys.OemQuestion => "/",
            Keys.Snapshot => "PrintScreen",
            _ => key.ToString()
        };
    }
}

public sealed class AppSettings
{
    public bool EnableLockTrigger { get; set; } = true;
    public TriggerDefinition LockTrigger { get; set; } = CreateDefaultLockTrigger();
    public TriggerDefinition UnlockTrigger { get; set; } = CreateDefaultUnlockTrigger();
    public bool EnableFallbackUnlockTrigger { get; set; } = true;
    public TriggerDefinition FallbackUnlockTrigger { get; set; } = CreateDefaultFallbackUnlockTrigger();
    public bool ShowTrayNotifications { get; set; } = false;
    public bool ShowLockStatusOverlay { get; set; } = true;

    [JsonIgnore]
    public static AppSettings Defaults => new();

    public AppSettings Clone()
    {
        return new AppSettings
        {
            EnableLockTrigger = EnableLockTrigger,
            LockTrigger = LockTrigger.Clone(),
            UnlockTrigger = UnlockTrigger.Clone(),
            EnableFallbackUnlockTrigger = EnableFallbackUnlockTrigger,
            FallbackUnlockTrigger = FallbackUnlockTrigger.Clone(),
            ShowTrayNotifications = ShowTrayNotifications,
            ShowLockStatusOverlay = ShowLockStatusOverlay
        };
    }

    public static TriggerMode GetOppositeMode(TriggerMode mode)
    {
        return mode == TriggerMode.Combo ? TriggerMode.Sequence : TriggerMode.Combo;
    }

    public string FormatUnlockTriggersDisplay()
    {
        string primary = UnlockTrigger.FormatDisplay();
        if (EnableFallbackUnlockTrigger && FallbackUnlockTrigger.IsValid())
        {
            return $"{primary}  (Fallback: {FallbackUnlockTrigger.FormatDisplay()})";
        }

        return primary;
    }

    public static TriggerDefinition CreateDefaultLockTrigger()
    {
        return new TriggerDefinition
        {
            Mode = TriggerMode.Combo,
            Ctrl = true,
            Alt = true,
            ComboKey = Keys.L
        };
    }

    public static TriggerDefinition CreateDefaultUnlockTrigger()
    {
        return new TriggerDefinition
        {
            Mode = TriggerMode.Combo,
            Ctrl = true,
            Alt = true,
            ComboKey = Keys.U
        };
    }

    public static TriggerDefinition CreateDefaultFallbackUnlockTrigger(TriggerMode primaryMode = TriggerMode.Combo)
    {
        return new TriggerDefinition
        {
            Mode = GetOppositeMode(primaryMode),
            Ctrl = true,
            Shift = true,
            ComboKey = Keys.U,
            SequenceKeys = new List<Keys> { Keys.U, Keys.N, Keys.L, Keys.O, Keys.C, Keys.K },
            SequenceTimeoutMs = 3500
        };
    }
}