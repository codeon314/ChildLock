using ChildLock.Models;
using ChildLock.Services;
using ChildLock.UI;

namespace ChildLock;

public sealed class TrayApplicationContext : ApplicationContext
{
    private readonly SettingsService _settingsService;
    private readonly InputHookManager _hookManager;
    private readonly SystemCursorHider _cursorHider;
    private readonly NotifyIcon _notifyIcon;
    private readonly ContextMenuStrip _contextMenu;
    private readonly ToolStripMenuItem _statusMenuItem;
    private readonly ToolStripMenuItem _lockNowMenuItem;
    private readonly ToolStripMenuItem _settingsMenuItem;
    private readonly ToolStripMenuItem _exitMenuItem;

    private readonly Icon _unlockedIcon;
    private readonly Icon _lockedIcon;

    private AppSettings _settings;
    private LockOverlayForm? _overlayForm;
    private SettingsForm? _openSettingsForm;
    private bool _disposed;

    public TrayApplicationContext()
    {
        _settingsService = new SettingsService();
        _settings = _settingsService.Load();
        _cursorHider = new SystemCursorHider();

        _unlockedIcon = TrayIconFactory.CreatePadlockIcon(locked: false);
        _lockedIcon = TrayIconFactory.CreatePadlockIcon(locked: true);

        _statusMenuItem = new ToolStripMenuItem("Status: Unlocked")
        {
            Enabled = false,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        _lockNowMenuItem = new ToolStripMenuItem("Enable Child Lock Now");
        _settingsMenuItem = new ToolStripMenuItem("Settings...");
        _exitMenuItem = new ToolStripMenuItem("Exit");

        _lockNowMenuItem.Click += (_, _) => ActivateChildLock();
        _settingsMenuItem.Click += (_, _) => OpenSettingsDialog();
        _exitMenuItem.Click += (_, _) => ExitApplication();

        _contextMenu = new ContextMenuStrip
        {
            Renderer = new DarkMenuRenderer(),
            ShowImageMargin = false
        };
        _contextMenu.Items.AddRange(new ToolStripItem[]
        {
            _statusMenuItem,
            new ToolStripSeparator(),
            _lockNowMenuItem,
            _settingsMenuItem,
            new ToolStripSeparator(),
            _exitMenuItem
        });

        _notifyIcon = new NotifyIcon
        {
            Icon = _unlockedIcon,
            ContextMenuStrip = _contextMenu,
            Visible = true
        };
        _notifyIcon.DoubleClick += (_, _) =>
        {
            if (!_hookManager!.IsLocked)
            {
                OpenSettingsDialog();
            }
        };

        _hookManager = new InputHookManager(_settings);
        _hookManager.LockTriggered += OnLockTriggered;
        _hookManager.UnlockTriggered += OnUnlockTriggered;
        _hookManager.InstallHooks();

        UpdateUiForState(isLocked: false);
    }

    private void ActivateChildLock()
    {
        if (_hookManager.IsLocked)
        {
            return;
        }

        if (_openSettingsForm is not null && !_openSettingsForm.IsDisposed)
        {
            _openSettingsForm.Close();
        }

        _hookManager.SetLocked(true);
        OnLockTriggered();
    }

    private void OnLockTriggered()
    {
        _cursorHider.HideCursor();
        UpdateUiForState(isLocked: true);

        string unlockDisplay = _settings.FormatUnlockTriggersDisplay();

        if (_settings.ShowLockStatusOverlay)
        {
            _overlayForm ??= new LockOverlayForm();
            _overlayForm.ShowForUnlockTrigger(unlockDisplay);
        }

        if (_settings.ShowTrayNotifications)
        {
            _notifyIcon.ShowBalloonTip(
                2500,
                "Child Lock Enabled",
                $"Keyboard and mouse are locked.\nUnlock with: {unlockDisplay}",
                ToolTipIcon.Info);
        }
    }

    private void OnUnlockTriggered()
    {
        _cursorHider.RestoreCursor();

        if (_overlayForm is not null && _overlayForm.Visible)
        {
            _overlayForm.Hide();
        }

        UpdateUiForState(isLocked: false);

        if (_settings.ShowTrayNotifications)
        {
            _notifyIcon.ShowBalloonTip(
                2000,
                "Child Lock Disabled",
                "Keyboard and mouse input restored.",
                ToolTipIcon.Info);
        }
    }

    private void OpenSettingsDialog()
    {
        if (_hookManager.IsLocked)
        {
            return;
        }

        if (_openSettingsForm is not null && !_openSettingsForm.IsDisposed)
        {
            _openSettingsForm.BringToFront();
            _openSettingsForm.Activate();
            return;
        }

        using var form = new SettingsForm(_settings, _hookManager);
        _openSettingsForm = form;
        if (form.ShowDialog() == DialogResult.OK)
        {
            _settings = form.ResultSettings;
            _settingsService.Save(_settings);
            _hookManager.UpdateSettings(_settings);
            UpdateUiForState(isLocked: _hookManager.IsLocked);
        }

        _openSettingsForm = null;
    }

    private void UpdateUiForState(bool isLocked)
    {
        _notifyIcon.Icon = isLocked ? _lockedIcon : _unlockedIcon;
        _statusMenuItem.Text = isLocked ? "Status: LOCKED" : "Status: Unlocked";
        _lockNowMenuItem.Enabled = !isLocked;
        _settingsMenuItem.Enabled = !isLocked;

        string lockText = _settings.EnableLockTrigger
            ? _settings.LockTrigger.FormatDisplay()
            : "Tray Only";

        string tooltip = isLocked
            ? $"Child Lock: LOCKED\nUnlock: {_settings.UnlockTrigger.FormatDisplay()}"
            : $"Child Lock: Ready\nLock: {lockText}";

        // NotifyIcon.Text has a strict 63-character limit on Windows
        _notifyIcon.Text = tooltip.Length > 63 ? tooltip[..60] + "..." : tooltip;
    }

    private void ExitApplication()
    {
        _hookManager.SetLocked(false);
        _cursorHider.RestoreCursor();
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _disposed = true;
            _hookManager.Dispose();
            _cursorHider.Dispose();
            _overlayForm?.Dispose();
            _notifyIcon.Visible = false;
            _notifyIcon.Dispose();
            _contextMenu.Dispose();
            _unlockedIcon.Dispose();
            _lockedIcon.Dispose();
        }

        base.Dispose(disposing);
    }

    private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable())
        {
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled
                ? Color.FromArgb(240, 242, 246)
                : Color.FromArgb(145, 152, 164);
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using var pen = new Pen(Color.FromArgb(62, 66, 76));
            e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
        }
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Color.FromArgb(32, 35, 42);
        public override Color MenuBorder => Color.FromArgb(68, 73, 84);
        public override Color MenuItemBorder => Color.FromArgb(80, 130, 195);
        public override Color MenuItemSelected => Color.FromArgb(52, 58, 70);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(52, 58, 70);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(52, 58, 70);
        public override Color ImageMarginGradientBegin => Color.FromArgb(32, 35, 42);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(32, 35, 42);
        public override Color ImageMarginGradientEnd => Color.FromArgb(32, 35, 42);
    }
}