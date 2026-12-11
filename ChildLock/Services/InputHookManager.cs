using System.ComponentModel;
using System.Runtime.InteropServices;
using ChildLock.Models;

namespace ChildLock.Services;

public sealed class InputHookManager : IDisposable
{
    private const int WH_KEYBOARD_LL = 13;
    private const int WH_MOUSE_LL = 14;

    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_RBUTTONUP = 0x0205;
    private const int WM_MBUTTONDOWN = 0x0207;
    private const int WM_MBUTTONUP = 0x0208;
    private const int WM_XBUTTONDOWN = 0x020B;
    private const int WM_XBUTTONUP = 0x020C;

    private const int VK_SHIFT = 0x10;
    private const int VK_CONTROL = 0x11;
    private const int VK_MENU = 0x12;
    private const int VK_LSHIFT = 0xA0;
    private const int VK_RSHIFT = 0xA1;
    private const int VK_LCONTROL = 0xA2;
    private const int VK_RCONTROL = 0xA3;
    private const int VK_LMENU = 0xA4;
    private const int VK_RMENU = 0xA5;
    private const int VK_LWIN = 0x5B;
    private const int VK_RWIN = 0x5C;

    private const long LockedModifierStaleTimeoutMs = 10000;

    private readonly SynchronizationContext? _syncContext;
    private readonly LowLevelProc _keyboardProc;
    private readonly LowLevelProc _mouseProc;

    private IntPtr _keyboardHook = IntPtr.Zero;
    private IntPtr _mouseHook = IntPtr.Zero;
    private bool _disposed;

    private AppSettings _settings;
    private volatile bool _isLocked;

    // Maps physically pressed vkCode -> last keydown TickCount64
    private readonly Dictionary<int, long> _physicallyDownKeys = new();
    private readonly HashSet<int> _allowedKeyUpsWhileLocked = new();
    private readonly HashSet<int> _swallowedDuringCapture = new();

    private readonly HashSet<int> _physicallyDownMouseButtons = new();
    private readonly HashSet<int> _allowedMouseUpsWhileLocked = new();

    // Independent rolling sequence buffers for lock, primary unlock, and fallback unlock
    private readonly SequenceTracker _lockSequenceTracker = new();
    private readonly SequenceTracker _primaryUnlockSequenceTracker = new();
    private readonly SequenceTracker _fallbackUnlockSequenceTracker = new();

    // Optional raw key capture callback for Settings UI
    private Action<Keys, bool, bool, bool, bool>? _captureCallback;

    public event Action? LockTriggered;
    public event Action? UnlockTriggered;

    public bool IsLocked => _isLocked;
    public bool IsTriggerDetectionPaused { get; set; }

    public InputHookManager(AppSettings settings)
    {
        _settings = settings.Clone();
        _syncContext = SynchronizationContext.Current;
        _keyboardProc = KeyboardHookCallback;
        _mouseProc = MouseHookCallback;
    }

    public void InstallHooks()
    {
        if (_keyboardHook != IntPtr.Zero || _mouseHook != IntPtr.Zero)
        {
            return;
        }

        IntPtr moduleHandle = GetModuleHandle(null);
        _keyboardHook = SetWindowsHookEx(WH_KEYBOARD_LL, _keyboardProc, moduleHandle, 0);
        if (_keyboardHook == IntPtr.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to install low-level keyboard hook.");
        }

        _mouseHook = SetWindowsHookEx(WH_MOUSE_LL, _mouseProc, moduleHandle, 0);
        if (_mouseHook == IntPtr.Zero)
        {
            int err = Marshal.GetLastWin32Error();
            UnhookWindowsHookEx(_keyboardHook);
            _keyboardHook = IntPtr.Zero;
            throw new Win32Exception(err, "Failed to install low-level mouse hook.");
        }
    }

    public void UpdateSettings(AppSettings settings)
    {
        _settings = settings.Clone();
        ResetSequenceBuffer();
    }

    public void SetLocked(bool locked)
    {
        if (_isLocked == locked)
        {
            return;
        }

        if (locked)
        {
            _allowedKeyUpsWhileLocked.Clear();
            foreach (int vk in _physicallyDownKeys.Keys)
            {
                _allowedKeyUpsWhileLocked.Add(vk);
            }

            _allowedMouseUpsWhileLocked.Clear();
            foreach (int btn in _physicallyDownMouseButtons)
            {
                _allowedMouseUpsWhileLocked.Add(btn);
            }

            ResetSequenceBuffer();
            _isLocked = true;
        }
        else
        {
            _isLocked = false;
            _allowedKeyUpsWhileLocked.Clear();
            _allowedMouseUpsWhileLocked.Clear();
            ResetSequenceBuffer();
        }
    }

    public void StartKeyCapture(Action<Keys, bool, bool, bool, bool> onKeyCaptured)
    {
        _swallowedDuringCapture.Clear();
        _captureCallback = onKeyCaptured;
    }

    public void StopKeyCapture()
    {
        _captureCallback = null;
    }

    private void ResetSequenceBuffer()
    {
        _lockSequenceTracker.Reset();
        _primaryUnlockSequenceTracker.Reset();
        _fallbackUnlockSequenceTracker.Reset();
    }

    private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode < 0)
        {
            return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
        }

        int msg = wParam.ToInt32();
        var kb = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
        int vkCode = unchecked((int)kb.vkCode);
        var key = (Keys)vkCode;

        bool isKeyDown = msg is WM_KEYDOWN or WM_SYSKEYDOWN;
        bool isKeyUp = msg is WM_KEYUP or WM_SYSKEYUP;

        if (isKeyUp)
        {
            _physicallyDownKeys.Remove(vkCode);

            if (_swallowedDuringCapture.Remove(vkCode))
            {
                return (IntPtr)1;
            }

            if (_isLocked)
            {
                if (_allowedKeyUpsWhileLocked.Remove(vkCode))
                {
                    return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
                }

                return (IntPtr)1;
            }

            return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
        }

        if (!isKeyDown)
        {
            return _isLocked ? (IntPtr)1 : CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
        }

        long now = Environment.TickCount64;
        bool isFreshPress = !_physicallyDownKeys.ContainsKey(vkCode);
        _physicallyDownKeys[vkCode] = now;
        ReconcileModifierKeyStates(vkCode, now);

        // If Ctrl+Alt+Del is invoked, Windows switches to the Secure Desktop and swallows KEYUPs
        if (key == Keys.Delete)
        {
            GetCurrentModifiers(out bool c, out bool a, out _, out _);
            if (c && a)
            {
                _physicallyDownKeys.Clear();
            }
        }

        // If Settings UI is actively recording a combo/sequence
        if (_captureCallback is not null)
        {
            if (TriggerDefinition.IsModifierKey(key))
            {
                return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
            }

            if (isFreshPress)
            {
                GetCurrentModifiers(out bool ctrl, out bool alt, out bool shift, out bool win);
                Action<Keys, bool, bool, bool, bool> callback = _captureCallback;
                PostToUi(() => callback(key, ctrl, alt, shift, win));
            }

            _swallowedDuringCapture.Add(vkCode);
            return (IntPtr)1;
        }

        if (_isLocked)
        {
            if (EvaluateUnlockTriggers(key, isFreshPress))
            {
                SetLocked(false);
                PostToUi(() => UnlockTriggered?.Invoke());
            }

            // Swallow all keydowns while locked (including the unlock trigger key)
            return (IntPtr)1;
        }

        // Unlocked state: watch for global lock trigger if enabled and not paused
        if (!IsTriggerDetectionPaused && _settings.EnableLockTrigger && isFreshPress)
        {
            if (EvaluateTrigger(_settings.LockTrigger, key, isFreshPress, _lockSequenceTracker))
            {
                SetLocked(true);
                PostToUi(() => LockTriggered?.Invoke());

                // Swallow the final key when triggered via combo so it doesn't type into focused app
                if (_settings.LockTrigger.Mode == TriggerMode.Combo)
                {
                    _allowedKeyUpsWhileLocked.Add(vkCode);
                    return (IntPtr)1;
                }
            }
        }

        return CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
    }

    private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode < 0)
        {
            return CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        int msg = wParam.ToInt32();
        int buttonId = GetMouseButtonId(msg, lParam, out bool isDown, out bool isUp);

        if (isDown && buttonId != 0)
        {
            _physicallyDownMouseButtons.Add(buttonId);
        }
        else if (isUp && buttonId != 0)
        {
            _physicallyDownMouseButtons.Remove(buttonId);
        }

        if (_isLocked)
        {
            if (isUp && buttonId != 0 && _allowedMouseUpsWhileLocked.Remove(buttonId))
            {
                return CallNextHookEx(_mouseHook, nCode, wParam, lParam);
            }

            return (IntPtr)1;
        }

        return CallNextHookEx(_mouseHook, nCode, wParam, lParam);
    }

    private static int GetMouseButtonId(int msg, IntPtr lParam, out bool isDown, out bool isUp)
    {
        isDown = false;
        isUp = false;

        switch (msg)
        {
            case WM_LBUTTONDOWN:
                isDown = true;
                return 1;
            case WM_LBUTTONUP:
                isUp = true;
                return 1;
            case WM_RBUTTONDOWN:
                isDown = true;
                return 2;
            case WM_RBUTTONUP:
                isUp = true;
                return 2;
            case WM_MBUTTONDOWN:
                isDown = true;
                return 3;
            case WM_MBUTTONUP:
                isUp = true;
                return 3;
            case WM_XBUTTONDOWN:
            {
                isDown = true;
                var ms = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                int xButton = unchecked((int)(ms.mouseData >> 16));
                return 10 + xButton;
            }
            case WM_XBUTTONUP:
            {
                isUp = true;
                var ms = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                int xButton = unchecked((int)(ms.mouseData >> 16));
                return 10 + xButton;
            }
            default:
                return 0;
        }
    }

    private bool EvaluateUnlockTriggers(Keys key, bool isFreshPress)
    {
        if (EvaluateTrigger(_settings.UnlockTrigger, key, isFreshPress, _primaryUnlockSequenceTracker))
        {
            return true;
        }

        if (_settings.EnableFallbackUnlockTrigger)
        {
            TriggerDefinition fallback = _settings.FallbackUnlockTrigger;
            TriggerMode expectedMode = AppSettings.GetOppositeMode(_settings.UnlockTrigger.Mode);
            if (fallback.Mode == expectedMode &&
                EvaluateTrigger(fallback, key, isFreshPress, _fallbackUnlockSequenceTracker))
            {
                return true;
            }
        }

        return false;
    }

    private bool EvaluateTrigger(TriggerDefinition trigger, Keys key, bool isFreshPress, SequenceTracker sequenceTracker)
    {
        if (!trigger.IsValid() || TriggerDefinition.IsModifierKey(key))
        {
            return false;
        }

        if (trigger.Mode == TriggerMode.Combo)
        {
            if (key != trigger.ComboKey)
            {
                return false;
            }

            GetCurrentModifiers(out bool ctrl, out bool alt, out bool shift, out bool win);
            return ctrl == trigger.Ctrl
                && alt == trigger.Alt
                && shift == trigger.Shift
                && win == trigger.Win;
        }

        if (!isFreshPress)
        {
            return false;
        }

        return sequenceTracker.AddAndCheckMatch(key, trigger.SequenceKeys, trigger.SequenceTimeoutMs);
    }

    private void GetCurrentModifiers(out bool ctrl, out bool alt, out bool shift, out bool win)
    {
        ctrl = _physicallyDownKeys.ContainsKey(VK_LCONTROL)
            || _physicallyDownKeys.ContainsKey(VK_RCONTROL)
            || _physicallyDownKeys.ContainsKey(VK_CONTROL);
        alt = _physicallyDownKeys.ContainsKey(VK_LMENU)
            || _physicallyDownKeys.ContainsKey(VK_RMENU)
            || _physicallyDownKeys.ContainsKey(VK_MENU);
        shift = _physicallyDownKeys.ContainsKey(VK_LSHIFT)
            || _physicallyDownKeys.ContainsKey(VK_RSHIFT)
            || _physicallyDownKeys.ContainsKey(VK_SHIFT);
        win = _physicallyDownKeys.ContainsKey(VK_LWIN)
            || _physicallyDownKeys.ContainsKey(VK_RWIN);
    }

    private void ReconcileModifierKeyStates(int currentVkCode, long now)
    {
        // Clean up modifiers if a secure desktop switch (e.g. Ctrl+Alt+Del / UAC) swallowed their KEYUP
        PruneIfReleased(VK_CONTROL, currentVkCode, now);
        PruneIfReleased(VK_LCONTROL, currentVkCode, now);
        PruneIfReleased(VK_RCONTROL, currentVkCode, now);
        PruneIfReleased(VK_MENU, currentVkCode, now);
        PruneIfReleased(VK_LMENU, currentVkCode, now);
        PruneIfReleased(VK_RMENU, currentVkCode, now);
        PruneIfReleased(VK_SHIFT, currentVkCode, now);
        PruneIfReleased(VK_LSHIFT, currentVkCode, now);
        PruneIfReleased(VK_RSHIFT, currentVkCode, now);
        PruneIfReleased(VK_LWIN, currentVkCode, now);
        PruneIfReleased(VK_RWIN, currentVkCode, now);
    }

    private void PruneIfReleased(int vk, int currentVkCode, long now)
    {
        if (vk == currentVkCode || !_physicallyDownKeys.TryGetValue(vk, out long lastDownTick))
        {
            return;
        }

        if (_isLocked)
        {
            // While locked, swallowed modifier keys do NOT update Windows GetAsyncKeyState.
            // Only expire a modifier if it has had no keydown event for > 10 seconds.
            if ((now - lastDownTick) > LockedModifierStaleTimeoutMs)
            {
                _physicallyDownKeys.Remove(vk);
            }

            return;
        }

        if ((GetAsyncKeyState(vk) & 0x8000) == 0)
        {
            _physicallyDownKeys.Remove(vk);
        }
    }

    private sealed class SequenceTracker
    {
        private readonly List<Keys> _buffer = new();
        private long _lastTick;

        public void Reset()
        {
            _buffer.Clear();
            _lastTick = 0;
        }

        public bool AddAndCheckMatch(Keys key, List<Keys> targetSequence, int sequenceTimeoutMs)
        {
            long now = Environment.TickCount64;
            int timeoutMs = Math.Clamp(sequenceTimeoutMs, 500, 30000);
            if (_buffer.Count > 0 && (now - _lastTick) > timeoutMs)
            {
                _buffer.Clear();
            }

            _lastTick = now;
            _buffer.Add(key);

            int targetCount = targetSequence.Count;
            while (_buffer.Count > targetCount)
            {
                _buffer.RemoveAt(0);
            }

            if (_buffer.Count < targetCount)
            {
                return false;
            }

            for (int i = 0; i < targetCount; i++)
            {
                if (_buffer[i] != targetSequence[i])
                {
                    return false;
                }
            }

            _buffer.Clear();
            return true;
        }
    }

    private void PostToUi(Action action)
    {
        if (_syncContext is not null)
        {
            _syncContext.Post(_ => action(), null);
        }
        else
        {
            action();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _isLocked = false;
        _captureCallback = null;

        if (_keyboardHook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_keyboardHook);
            _keyboardHook = IntPtr.Zero;
        }

        if (_mouseHook != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_mouseHook);
            _mouseHook = IntPtr.Zero;
        }
    }

    private delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public UIntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public uint mouseData;
        public uint flags;
        public uint time;
        public UIntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}