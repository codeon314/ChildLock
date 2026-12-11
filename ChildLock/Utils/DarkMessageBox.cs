using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ChildLock.Utils
{
    public static class DarkMessageBox

    {
        #region PInvoke and Structures for Dark Title Bar and Modern System Icons
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, DWMWINDOWATTRIBUTE attr, ref int attrValue, int attrSize);

        [DllImport("comctl32.dll", SetLastError = false)]
        private static extern int LoadIconWithScaleDown(IntPtr hinst, IntPtr pszName, int cx, int cy, out IntPtr phico);

        [DllImport("shell32.dll", SetLastError = false)]
        private static extern int SHGetStockIconInfo(uint siid, uint uFlags, ref SHSTOCKICONINFO psii);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private enum DWMWINDOWATTRIBUTE
        {
            DWMWA_USE_IMMERSIVE_DARK_MODE = 20
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHSTOCKICONINFO
        {
            public uint cbSize;
            public IntPtr hIcon;
            public int iSysIconIndex;
            public int iIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szPath;
        }

        private const int IDI_ERROR = 32513;
        private const int IDI_QUESTION = 32514;
        private const int IDI_WARNING = 32515;
        private const int IDI_INFORMATION = 32516;

        private const uint SHGSI_ICON = 0x000000100;
        private const uint SHGSI_LARGEICON = 0x000000000;
        private const uint SIID_HELP = 23;
        private const uint SIID_WARNING = 78;
        private const uint SIID_INFO = 79;
        private const uint SIID_ERROR = 80;
        #endregion

        #region Private Fields - Theming Colors
        private static readonly Color DarkModeContentBack = Color.FromArgb(43, 43, 43);
        private static readonly Color DarkModeActionBarBack = Color.FromArgb(32, 32, 32);
        private static readonly Color DarkModeFore = Color.White;
        private static readonly Color DarkModeButtonBorder = Color.FromArgb(80, 80, 80);
        private static readonly Color DefaultButtonBack = Color.FromArgb(0, 120, 215);
        #endregion

        #region Public Show Methods (Mirrors System.Windows.Forms.MessageBox)
        // All 12 overloads are included for drop-in replacement
        public static DialogResult Show(string text) => ShowMessageBox(null, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(string text, string caption) => ShowMessageBox(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) => ShowMessageBox(null, text, caption, buttons, MessageBoxIcon.None);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => ShowMessageBox(null, text, caption, buttons, icon);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, Icon ico) => ShowMessageBox(null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1, ico);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) => ShowMessageBox(null, text, caption, buttons, icon, defaultButton);
        public static DialogResult Show(Form owner, string text) => ShowMessageBox(owner, text, string.Empty, MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(Form owner, string text, string caption) => ShowMessageBox(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(Form owner, string text, string caption, MessageBoxButtons buttons) => ShowMessageBox(owner, text, caption, buttons, MessageBoxIcon.None);
        public static DialogResult Show(Form owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => ShowMessageBox(owner, text, caption, buttons, icon);
        public static DialogResult Show(Form owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) => ShowMessageBox(owner, text, caption, buttons, icon, defaultButton);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options) => ShowMessageBox(null, text, caption, buttons, icon, defaultButton, null, options);
        public static DialogResult Show(Form owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options) => ShowMessageBox(owner, text, caption, buttons, icon, defaultButton, null, options);
        #endregion

        #region Core Logic

        private static bool IsSystemInDarkMode()
        {
            try
            {
                return (int?)Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")?.GetValue("AppsUseLightTheme") == 0;
            }
            catch { return false; }
        }

        private static DialogResult ShowMessageBox(Form owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon = MessageBoxIcon.Information, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1, Icon ico = null, MessageBoxOptions options = 0)
        {
            text = text ?? string.Empty;
            caption = caption ?? string.Empty;

            using (var msgBox = new Form())
            {
                // Prevent WinForms from double-scaling our manually calculated pixel values
                msgBox.AutoScaleMode = AutoScaleMode.None;

                // Calculate the DPI scaling factor (e.g., 1.75 for 175% scaling)
                float scaleFactor = 1.0f;
                using (Graphics g = msgBox.CreateGraphics())
                {
                    scaleFactor = g.DpiX / 96f;
                }

                // Helper function to scale 96-DPI logical pixel values
                int Scale(int value) => (int)Math.Round(value * scaleFactor);

                msgBox.Text = caption;
                msgBox.BackColor = DarkModeContentBack;
                msgBox.ForeColor = DarkModeFore;
                msgBox.FormBorderStyle = FormBorderStyle.FixedDialog;
                msgBox.StartPosition = owner == null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent;
                msgBox.MaximizeBox = false;
                msgBox.MinimizeBox = false;
                msgBox.ShowInTaskbar = false;
                msgBox.Font = SystemFonts.MessageBoxFont;

                if (owner != null && owner.Icon != null)
                {
                    msgBox.Icon = owner.Icon;
                }

                if (ico != null)
                {
                    msgBox.Icon = ico;
                }

                int useImmersiveDarkMode = 1;
                DwmSetWindowAttribute(msgBox.Handle, DWMWINDOWATTRIBUTE.DWMWA_USE_IMMERSIVE_DARK_MODE, ref useImmersiveDarkMode, sizeof(int));

                // Native Windows 11 MessageBox layout metrics (scaled from 96 DPI)
                int leftPadding = Scale(24);
                int rightPadding = Scale(34);
                int topPadding = Scale(26);
                int bottomPadding = Scale(26);
                int iconSize = Scale(32);
                int iconTextGap = Scale(8);
                int actionBarSidePadding = Scale(24);
                int actionBarVerticalPadding = Scale(11);
                int buttonSpacing = Scale(8);

                var actionBarPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    BackColor = DarkModeActionBarBack
                };

                var contentPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = DarkModeContentBack
                };

                msgBox.Controls.Add(contentPanel);
                msgBox.Controls.Add(actionBarPanel);

                using (Bitmap iconBitmap = LoadModernIconBitmap(icon, iconSize))
                {
                    bool hasIcon = iconBitmap != null;
                    PictureBox iconPictureBox = null;

                    if (hasIcon)
                    {
                        iconPictureBox = new PictureBox
                        {
                            Image = iconBitmap,
                            SizeMode = PictureBoxSizeMode.Normal,
                            Size = new Size(iconSize, iconSize),
                            Location = new Point(leftPadding, topPadding),
                            BackColor = Color.Transparent
                        };
                        contentPanel.Controls.Add(iconPictureBox);
                    }

                    List<Button> actionButtons = AddButtons(actionBarPanel, buttons, defaultButton, msgBox, Scale);

                    int maxButtonHeight = actionButtons.Select(b => b.Height).DefaultIfEmpty(Scale(26)).Max();
                    actionBarPanel.Height = maxButtonHeight + (actionBarVerticalPadding * 2);

                    // --- SCALED NATIVE-LIKE SIZING LOGIC ---
                    int minWidth = Scale(200);
                    int maxWidth = Scale(650); // Prevent ultra-wide boxes on high-res screens

                    int buttonsWidth = actionButtons.Sum(b => b.Width)
                        + Math.Max(0, actionButtons.Count - 1) * buttonSpacing
                        + (actionBarSidePadding * 2);
                    int captionWidth = string.IsNullOrEmpty(caption)
                        ? 0
                        : TextRenderer.MeasureText(caption, SystemFonts.CaptionFont).Width + Scale(80);

                    int textLeft = hasIcon ? leftPadding + iconSize + iconTextGap : leftPadding;

                    TextFormatFlags singleLineFlags = TextFormatFlags.NoPrefix;
                    TextFormatFlags wrappedFlags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;

                    // Measure natural (unwrapped) width so short/medium messages stay on one line like native MessageBox
                    Size naturalTextSize = TextRenderer.MeasureText(text, msgBox.Font, new Size(int.MaxValue, int.MaxValue), singleLineFlags);
                    int textWidthBuffer = Scale(4);
                    int desiredWidth = textLeft + naturalTextSize.Width + textWidthBuffer + rightPadding;

                    int finalWidth = Math.Max(minWidth, Math.Max(captionWidth, Math.Max(buttonsWidth, Math.Min(desiredWidth, maxWidth))));

                    int labelWidth = Math.Max(Scale(40), finalWidth - textLeft - rightPadding);
                    Size textSize = TextRenderer.MeasureText(text, msgBox.Font, new Size(labelWidth, int.MaxValue), wrappedFlags);
                    int measuredTextHeight = Math.Max(textSize.Height, msgBox.Font.Height);

                    int contentInnerHeight = Math.Max(hasIcon ? iconSize : 0, measuredTextHeight);
                    int contentHeight = topPadding + contentInnerHeight + bottomPadding;

                    // Center single/short text vertically with the icon; top-align taller multi-line text
                    int textTop = (hasIcon && measuredTextHeight <= iconSize)
                        ? topPadding + (iconSize - measuredTextHeight) / 2
                        : topPadding;

                    var messageLabel = new Label
                    {
                        Text = text,
                        UseMnemonic = false,
                        AutoSize = false,
                        TextAlign = ContentAlignment.TopLeft,
                        BackColor = DarkModeContentBack,
                        ForeColor = DarkModeFore,
                        Location = new Point(textLeft, textTop),
                        Size = new Size(labelWidth, measuredTextHeight + Scale(2))
                    };
                    contentPanel.Controls.Add(messageLabel);

                    msgBox.ClientSize = new Size(finalWidth, contentHeight + actionBarPanel.Height);

                    // Explicitly position buttons right-to-left for exact pixel alignment
                    int currentRight = finalWidth - actionBarSidePadding;
                    for (int i = 0; i < actionButtons.Count; i++)
                    {
                        Button button = actionButtons[i];
                        int buttonX = currentRight - button.Width;
                        int buttonY = (actionBarPanel.Height - button.Height) / 2;
                        button.Location = new Point(buttonX, buttonY);
                        button.TabIndex = actionButtons.Count - 1 - i;
                        currentRight = buttonX - buttonSpacing;
                    }

                    ReThemer.ThemeAllControls(msgBox);

                    PlayIconSound(icon);

                    return owner == null ? msgBox.ShowDialog() : msgBox.ShowDialog(owner);
                }
            }
        }

        private static Bitmap LoadModernIconBitmap(MessageBoxIcon icon, int iconSize)
        {
            if (icon == MessageBoxIcon.None)
            {
                return null;
            }

            int idi;
            uint siid;
            Icon fallbackIcon;

            switch (icon)
            {
                case MessageBoxIcon.Information:
                    idi = IDI_INFORMATION;
                    siid = SIID_INFO;
                    fallbackIcon = SystemIcons.Information;
                    break;
                case MessageBoxIcon.Question:
                    idi = IDI_QUESTION;
                    siid = SIID_HELP;
                    fallbackIcon = SystemIcons.Question;
                    break;
                case MessageBoxIcon.Warning:
                    idi = IDI_WARNING;
                    siid = SIID_WARNING;
                    fallbackIcon = SystemIcons.Warning;
                    break;
                case MessageBoxIcon.Error:
                    idi = IDI_ERROR;
                    siid = SIID_ERROR;
                    fallbackIcon = SystemIcons.Error;
                    break;
                default:
                    return null;
            }

            // Primary: LoadIconWithScaleDown (same API used by Win32 MessageBoxW, loads modern imageres.dll icons at exact DPI size)
            IntPtr hIcon = IntPtr.Zero;
            try
            {
                if (LoadIconWithScaleDown(IntPtr.Zero, new IntPtr(idi), iconSize, iconSize, out hIcon) == 0 && hIcon != IntPtr.Zero)
                {
                    using (Icon loadedIcon = Icon.FromHandle(hIcon))
                    {
                        return ResizeBitmap(loadedIcon.ToBitmap(), iconSize);
                    }
                }
            }
            catch
            {
                // Fallback to SHGetStockIconInfo if LoadIconWithScaleDown is unavailable
            }
            finally
            {
                if (hIcon != IntPtr.Zero)
                {
                    DestroyIcon(hIcon);
                }
            }

            // Secondary: SHGetStockIconInfo (modern shell stock icons)
            var stockInfo = new SHSTOCKICONINFO { cbSize = (uint)Marshal.SizeOf(typeof(SHSTOCKICONINFO)) };
            try
            {
                if (SHGetStockIconInfo(siid, SHGSI_ICON | SHGSI_LARGEICON, ref stockInfo) == 0 && stockInfo.hIcon != IntPtr.Zero)
                {
                    using (Icon stockIcon = Icon.FromHandle(stockInfo.hIcon))
                    {
                        return ResizeBitmap(stockIcon.ToBitmap(), iconSize);
                    }
                }
            }
            catch
            {
                // Fallback to legacy SystemIcons
            }
            finally
            {
                if (stockInfo.hIcon != IntPtr.Zero)
                {
                    DestroyIcon(stockInfo.hIcon);
                }
            }

            return ResizeBitmap(fallbackIcon.ToBitmap(), iconSize);
        }

        private static Bitmap ResizeBitmap(Bitmap source, int size)
        {
            if (source.Width == size && source.Height == size)
            {
                return source;
            }

            var resized = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.DrawImage(source, 0, 0, size, size);
            }
            source.Dispose();
            return resized;
        }

        private static List<Button> AddButtons(Panel panel, MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton, Form parentForm, Func<int, int> scale)
        {
            var createdButtons = new List<Button>();
            int defaultButtonWidth = scale(77);
            int defaultButtonHeight = Math.Max(scale(26), parentForm.Font.Height + scale(10));

            Button CreateButton(string text, DialogResult result, bool isDefault, bool isCancel = false)
            {
                int textWidth = TextRenderer.MeasureText(text, parentForm.Font).Width + scale(24);
                int buttonWidth = Math.Max(defaultButtonWidth, textWidth);

                var button = new Button
                {
                    Text = text,
                    DialogResult = result,
                    FlatStyle = FlatStyle.System,
                    AutoSize = false,
                    Size = new Size(buttonWidth, defaultButtonHeight),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };

                button.FlatAppearance.BorderColor = DarkModeButtonBorder;
                button.FlatAppearance.BorderSize = 1;

                int useImmersiveDarkMode = 1;
                DwmSetWindowAttribute(button.Handle, DWMWINDOWATTRIBUTE.DWMWA_USE_IMMERSIVE_DARK_MODE, ref useImmersiveDarkMode, sizeof(int));

                if (isDefault)
                {
                    button.BackColor = DefaultButtonBack;
                    button.ForeColor = DarkModeFore;
                    parentForm.AcceptButton = button;
                    parentForm.Shown += (sender, e) => { button.Focus(); };
                }
                else
                {
                    button.BackColor = panel.BackColor;
                    button.ForeColor = DarkModeFore;
                }

                if (isCancel)
                {
                    parentForm.CancelButton = button;
                }

                button.Click += (sender, e) => { parentForm.Close(); };
                panel.Controls.Add(button);
                createdButtons.Add(button);
                return button;
            }

            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    CreateButton("OK", DialogResult.OK, true, isCancel: true);
                    break;
                case MessageBoxButtons.OKCancel:
                    CreateButton("Cancel", DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button2, isCancel: true);
                    CreateButton("OK", DialogResult.OK, defaultButton == MessageBoxDefaultButton.Button1);
                    break;
                case MessageBoxButtons.YesNo:
                    CreateButton("No", DialogResult.No, defaultButton == MessageBoxDefaultButton.Button2);
                    CreateButton("Yes", DialogResult.Yes, defaultButton == MessageBoxDefaultButton.Button1);
                    break;
                case MessageBoxButtons.YesNoCancel:
                    CreateButton("Cancel", DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button3, isCancel: true);
                    CreateButton("No", DialogResult.No, defaultButton == MessageBoxDefaultButton.Button2);
                    CreateButton("Yes", DialogResult.Yes, defaultButton == MessageBoxDefaultButton.Button1);
                    break;
                case MessageBoxButtons.RetryCancel:
                    CreateButton("Cancel", DialogResult.Cancel, defaultButton == MessageBoxDefaultButton.Button2, isCancel: true);
                    CreateButton("Retry", DialogResult.Retry, defaultButton == MessageBoxDefaultButton.Button1);
                    break;
                case MessageBoxButtons.AbortRetryIgnore:
                    CreateButton("Ignore", DialogResult.Ignore, defaultButton == MessageBoxDefaultButton.Button3);
                    CreateButton("Retry", DialogResult.Retry, defaultButton == MessageBoxDefaultButton.Button2);
                    CreateButton("Abort", DialogResult.Abort, defaultButton == MessageBoxDefaultButton.Button1);
                    break;
            }

            return createdButtons;
        }

        private static void PlayIconSound(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Information: SystemSounds.Asterisk.Play(); break;
                case MessageBoxIcon.Question: SystemSounds.Question.Play(); break;
                case MessageBoxIcon.Warning: SystemSounds.Exclamation.Play(); break;
                case MessageBoxIcon.Error: SystemSounds.Hand.Play(); break;
            }
        }

        #endregion
    }
}