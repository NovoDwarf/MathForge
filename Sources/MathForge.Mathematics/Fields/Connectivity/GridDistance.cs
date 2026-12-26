using MathForge.Numerics.Exceptions;

namespace MathForge.Fields.Connectivity;

/// <summary>Computes nearest-source Manhattan distances on an unobstructed rectangular grid.</summary>
public static class GridDistance
{
    /// <summary>Fills the row-major grid with distance to the nearest source using four-neighbor moves.</summary>
    /// <typeparam name="TState">State supplied to the source predicate.</typeparam>
    /// <param name="destination">Output buffer; elements after the grid are not written.</param>
    /// <param name="width">Number of columns.</param>
    /// <param name="height">Number of rows.</param>
    /// <param name="maxDistance">Maximum reported distance. More distant cells receive maxDistance + 1.</param>
    /// <param name="state">State passed to the source predicate.</param>
    /// <param name="isSource">Identifies source cells; evaluated once per cell.</param>
    public static void Fill<TState>(Span<int> destination, int width, int height, int maxDistance, TState state, Func<TState, int, int, bool> isSource)
    {
        MathGuard.ThrowIfNegative(width);
        MathGuard.ThrowIfNegative(height);
        MathGuard.ThrowIfNegative(maxDistance);
        MathGuard.ThrowIfEquals(maxDistance, int.MaxValue);
        MathGuard.ThrowIfNull(isSource);

        var length = checked(width * height);
        MathGuard.ThrowIfLessThan(destination.Length, length, nameof(destination), "The destination must cover the whole grid.");

        if (length == 0)
            return;

        var distances = destination[..length];
        var sentinel = maxDistance + 1;

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            distances[y * width + x] = isSource(state, x, y) ? 0 : sentinel;

        if (maxDistance == 0)
            return;

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
        {
            var index = y * width + x;
            var distance = distances[index];

            if (x > 0 && distances[index - 1] < distance - 1)
                distance = distances[index - 1] + 1;
           
            if (y > 0 && distances[index - width] < distance - 1)
                distance = distances[index - width] + 1;

            distances[index] = distance;
        }

        for (var y = height - 1; y >= 0; y--)
        for (var x = width - 1; x >= 0; x--)
        {
            var index = y * width + x;
            var distance = distances[index];

            if (x < width - 1 && distances[index + 1] < distance - 1)
                distance = distances[index + 1] + 1;
           
            if (y < height - 1 && distances[index + width] < distance - 1)
                distance = distances[index + width] + 1;

            distances[index] = distance;
        }
    }
}
