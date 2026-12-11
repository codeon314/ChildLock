using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ChildLock.Services;

public static class TrayIconFactory
{
    public static Icon CreatePadlockIcon(bool locked)
    {
        using Bitmap bitmap = CreatePadlockBitmap(locked, 32);
        IntPtr hIcon = bitmap.GetHicon();
        try
        {
            using Icon temp = Icon.FromHandle(hIcon);
            return (Icon)temp.Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }

    public static void SavePadlockIcoFile(string filePath, bool locked = false)
    {
        int[] sizes = [256, 128, 96, 64, 48, 32, 24, 16];
        var pngEntries = new List<(int Size, byte[] Data)>(sizes.Length);

        foreach (int size in sizes)
        {
            using Bitmap bitmap = CreatePadlockBitmap(locked, size);
            using var ms = new MemoryStream();
            bitmap.Save(ms, ImageFormat.Png);
            pngEntries.Add((size, ms.ToArray()));
        }

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var writer = new BinaryWriter(fs);

        // ICONDIR header (6 bytes)
        writer.Write((ushort)0);                 // Reserved
        writer.Write((ushort)1);                 // Type: 1 = ICO
        writer.Write((ushort)pngEntries.Count);  // Image count

        // Image data starts after 6-byte header + 16 bytes per directory entry
        uint currentOffset = (uint)(6 + (16 * pngEntries.Count));

        // ICONDIRENTRY records
        foreach (var (size, data) in pngEntries)
        {
            writer.Write((byte)(size >= 256 ? 0 : size)); // Width (0 = 256)
            writer.Write((byte)(size >= 256 ? 0 : size)); // Height (0 = 256)
            writer.Write((byte)0);                        // Color count
            writer.Write((byte)0);                        // Reserved
            writer.Write((ushort)1);                      // Color planes
            writer.Write((ushort)32);                     // Bits per pixel
            writer.Write((uint)data.Length);              // Image data size
            writer.Write(currentOffset);                  // Offset in file

            currentOffset += (uint)data.Length;
        }

        // PNG image payloads
        foreach (var (_, data) in pngEntries)
        {
            writer.Write(data);
        }
    }

    private static Bitmap CreatePadlockBitmap(bool locked, int size)
    {
        const float baseSize = 32f;
        var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.Clear(Color.Transparent);

        if (size != 32)
        {
            float scale = size / baseSize;
            g.ScaleTransform(scale, scale);
        }

        Color badgeBg = locked ? Color.FromArgb(46, 20, 22) : Color.FromArgb(24, 34, 46);
        Color accent = locked ? Color.FromArgb(255, 92, 92) : Color.FromArgb(76, 194, 255);
        Color border = locked ? Color.FromArgb(200, 70, 70) : Color.FromArgb(60, 150, 210);

        using (var bgBrush = new SolidBrush(badgeBg))
        using (var borderPen = new Pen(border, 1.8f))
        using (var badgePath = CreateRoundedRect(new RectangleF(1f, 1f, baseSize - 2f, baseSize - 2f), 7f))
        {
            g.FillPath(bgBrush, badgePath);
            g.DrawPath(borderPen, badgePath);
        }

        // Draw shackle
        using (var shacklePen = new Pen(accent, 2.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            if (locked)
            {
                g.DrawArc(shacklePen, 10f, 5.5f, 12f, 12f, 180f, 180f);
                g.DrawLine(shacklePen, 10f, 11.5f, 10f, 15f);
                g.DrawLine(shacklePen, 22f, 11.5f, 22f, 15f);
            }
            else
            {
                // Open shackle shifted slightly up/right
                g.DrawArc(shacklePen, 12f, 4.5f, 12f, 11f, 180f, 180f);
                g.DrawLine(shacklePen, 12f, 10f, 12f, 15f);
                g.DrawLine(shacklePen, 24f, 10f, 24f, 12f);
            }
        }

        // Draw lock body
        using (var bodyBrush = new SolidBrush(accent))
        using (var bodyPath = CreateRoundedRect(new RectangleF(7.5f, 14.5f, 17f, 12.5f), 3f))
        {
            g.FillPath(bodyBrush, bodyPath);
        }

        // Keyhole
        using (var keyholeBrush = new SolidBrush(badgeBg))
        {
            g.FillEllipse(keyholeBrush, 14.2f, 18.2f, 3.6f, 3.6f);
            g.FillRectangle(keyholeBrush, 15.2f, 20.8f, 1.6f, 3.4f);
        }

        return bitmap;
    }

    private static GraphicsPath CreateRoundedRect(RectangleF bounds, float radius)
    {
        float diameter = radius * 2f;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}