using System.Drawing;

namespace WinFormsUtilities;

public static class WindowGrid
{
    /// <summary>Returns row-major cells within the supplied screen bounds.</summary>
    public static Rectangle[] Create(Rectangle bounds, int columns, int rows)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfLessThan(bounds.Width, columns);
        ArgumentOutOfRangeException.ThrowIfLessThan(bounds.Height, rows);

        var cells = new Rectangle[checked(columns * rows)];
        for (var row = 0; row < rows; row++)
        {
            var top = bounds.Top + (int)((long)row * bounds.Height / rows);
            var bottom = bounds.Top + (int)((long)(row + 1) * bounds.Height / rows);
            for (var column = 0; column < columns; column++)
            {
                var left = bounds.Left + (int)((long)column * bounds.Width / columns);
                var right = bounds.Left + (int)((long)(column + 1) * bounds.Width / columns);
                cells[row * columns + column] = Rectangle.FromLTRB(left, top, right, bottom);
            }
        }
        return cells;
    }
}
