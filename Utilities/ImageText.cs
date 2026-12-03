using System.Drawing;

namespace WinFormsUtilities;

public static class ImageText
{
    /// <summary>Draws text in place around a pixel anchor, bounded by the image.</summary>
    public static void Draw(Bitmap image, string text, Font font, Color color, Point anchor)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(font);
        using var graphics = Graphics.FromImage(image);
        using var brush = new SolidBrush(color);
        using var format = new StringFormat { Alignment = StringAlignment.Center };
        var overlaySize = graphics.MeasureString(text, font, image.Width, format);
        var width = Math.Min(image.Width, overlaySize.Width);
        var height = Math.Min(image.Height, overlaySize.Height);
        var left = Math.Clamp(anchor.X - width / 2, 0, image.Width - width);
        var top = Math.Clamp(anchor.Y - height / 2, 0, image.Height - height);
        graphics.DrawString(text, font, brush, new RectangleF(left, top, width, height), format);
    }
}
