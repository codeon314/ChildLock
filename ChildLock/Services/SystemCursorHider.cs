using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ChildLock.Services;

public sealed class SystemCursorHider : IDisposable
{
    private const uint SPI_SETCURSORS = 0x0057;

    private static readonly uint[] SystemCursorIds =
    [
        32512, // OCR_NORMAL
        32513, // OCR_IBEAM
        32514, // OCR_WAIT
        32515, // OCR_CROSS
        32516, // OCR_UP
        32642, // OCR_SIZENWSE
        32643, // OCR_SIZENESW
        32644, // OCR_SIZEWE
        32645, // OCR_SIZENS
        32646, // OCR_SIZEALL
        32648, // OCR_NO
        32649, // OCR_HAND
        32650, // OCR_APPSTARTING
        32651, // OCR_HELP
        32671, // OCR_PIN
        32672  // OCR_PERSON
    ];

    // 32x32 completely transparent monochrome cursor masks (AND = 1, XOR = 0 -> screen unchanged)
    private static readonly byte[] BlankAndMask = CreateFilledMask(0xFF);
    private static readonly byte[] BlankXorMask = CreateFilledMask(0x00);

    private CursorShieldForm? _shieldForm;
    private volatile bool _isHidden;
    private bool _disposed;

    public SystemCursorHider()
    {
        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        SystemEvents.SessionEnding += OnSessionEnding;
    }

    public void HideCursor()
    {
        if (_disposed || _isHidden)
        {
            return;
        }

        _isHidden = true;

        foreach (uint cursorId in SystemCursorIds)
        {
            IntPtr hCursor = CreateCursor(IntPtr.Zero, 0, 0, 32, 32, BlankAndMask, BlankXorMask);
            if (hCursor != IntPtr.Zero)
            {
                // SetSystemCursor destroys hCursor on success; destroy manually if it fails
                if (!SetSystemCursor(hCursor, cursorId))
                {
                    DestroyCursor(hCursor);
                }
            }
        }

        if (GetCursorPos(out POINT pt))
        {
            _shieldForm ??= new CursorShieldForm();
            _shieldForm.ShowAt(pt.X, pt.Y);

            // Force Windows to immediately re-evaluate WM_SETCURSOR (handles custom app cursors)
            SetCursorPos(pt.X, pt.Y);
        }
    }

    public void RestoreCursor()
    {
        if (!_isHidden)
        {
            return;
        }

        _isHidden = false;

        if (_shieldForm is not null && !_shieldForm.IsDisposed && _shieldForm.Visible)
        {
            _shieldForm.Hide();
        }

        SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, 0);

        if (GetCursorPos(out POINT pt))
        {
            SetCursorPos(pt.X, pt.Y);
        }
    }

    private void RestoreSystemCursorsOnly()
    {
        if (!_isHidden)
        {
            return;
        }

        _isHidden = false;
        SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, 0);
    }

    private void OnProcessExit(object? sender, EventArgs e)
    {
        RestoreSystemCursorsOnly();
    }

    private void OnSessionEnding(object? sender, SessionEndingEventArgs e)
    {
        RestoreSystemCursorsOnly();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;
        SystemEvents.SessionEnding -= OnSessionEnding;

        RestoreCursor();
        _shieldForm?.Dispose();
        _shieldForm = null;
    }

    private static byte[] CreateFilledMask(byte value)
    {
        byte[] mask = new byte[128]; // 32 * 32 / 8
        Array.Fill(mask, value);
        return mask;
    }

    private sealed class CursorShieldForm : Form
    {
        private const int WM_SETCURSOR = 0x0020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private static readonly IntPtr HWND_TOPMOST = new(-1);

        public CursorShieldForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;
            Opacity = 0.01;
            AutoSize = false;
            MinimumSize = Size.Empty;
            Size = new Size(1, 1);
        }

        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public void ShowAt(int x, int y)
        {
            Location = new Point(x, y);
            if (!Visible)
            {
                Show();
            }

            SetWindowPos(Handle, HWND_TOPMOST, x, y, 1, 1, SWP_NOACTIVATE | SWP_SHOWWINDOW);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SETCURSOR)
            {
                SetCursor(IntPtr.Zero);
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr CreateCursor(
        IntPtr hInst,
        int xHotSpot,
        int yHotSpot,
        int nWidth,
        int nHeight,
        byte[] pvANDPlane,
        byte[] pvXORPlane);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetSystemCursor(IntPtr hcur, uint id);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyCursor(IntPtr hCursor);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    private static extern IntPtr SetCursor(IntPtr hCursor);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int X,
        int Y,
        int cx,
        int cy,
        uint uFlags);
}