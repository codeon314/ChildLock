using System.Drawing.Drawing2D;

namespace ChildLock.UI;

public partial class LockOverlayForm : Form
{
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int WS_EX_NOACTIVATE = 0x08000000;

    public LockOverlayForm()
    {
        InitializeComponent();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            if (!DesignMode)
            {
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
            }
            return cp;
        }
    }

    public void ShowForUnlockTrigger(string unlockDisplay)
    {
        _messageLabel.Text = $"Child Lock Active  •  Unlock: {unlockDisplay}";

        int textWidth = TextRenderer.MeasureText(_messageLabel.Text, _messageLabel.Font).Width + 40;
        int targetWidth = Math.Clamp(textWidth, 280, 860);
        Size = new Size(targetWidth, 42);

        Rectangle workArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
        Location = new Point(
            workArea.Left + (workArea.Width - Width) / 2,
            workArea.Top + 18);

        if (!Visible)
        {
            Show();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(230, 88, 88), 1.5f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}