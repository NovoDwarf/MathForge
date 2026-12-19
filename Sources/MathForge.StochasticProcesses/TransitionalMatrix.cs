using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.StochasticProcesses;

public sealed class TransitionMatrix<T> where T : IFloatingPointIeee754<T>
{
    private readonly T[] _values;

    public int Size { get; }

    public TransitionMatrix(T[,] values, T tolerance)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (!T.IsFinite(tolerance) || tolerance < T.Zero || tolerance >= T.One)
            throw new ArgumentOutOfRangeException(nameof(tolerance));

        Size = values.GetLength(0);

        if (Size == 0 || Size != values.GetLength(1))
            throw new ArgumentException("Transition matrix must be non-empty and square.", nameof(values));

        _values = new T[checked(Size * Size)];

        for (var i = 0; i < Size; i++)
        {
            var sum = T.Zero;

            for (var j = 0; j < Size; j++)
            {
                var value = values[i, j];

                if (!T.IsFinite(value) || value < T.Zero || value > T.One)
                    throw new ArgumentException("Invalid transition probability.", nameof(values));

                _values[i * Size + j] = value;
                sum += value;
            }

            MathGuard.ThrowIfGreaterThan(T.Abs(sum - T.One), tolerance, nameof(values), $"Row {i} must sum to one.");
        }
    }

    public T this[int from, int to]
    {
        get
        {
            MathGuard.ThrowIfNegative(from);
            MathGuard.ThrowIfGreaterThanOrEqual(from, Size);
            MathGuard.ThrowIfNegative(to);
            MathGuard.ThrowIfGreaterThanOrEqual(to, Size);

            return _values[from * Size + to];
        }
    }

    public ReadOnlySpan<T> GetRow(int state)
    {
        MathGuard.ThrowIfNegative(state);
        MathGuard.ThrowIfGreaterThanOrEqual(state, Size);

        return _values.AsSpan(state * Size, Size);
    }
}