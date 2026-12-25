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

        MathGuard.ThrowIfNotInRange(tolerance, global::MathForge.Intervals.Interval.ClosedOpen(T.Zero, T.One), MathGuardExceptionKind.OutOfRangeDefault, nameof(tolerance), null);

        Size = values.GetLength(0);

        MathGuard.ThrowIfZero(Size, MathGuardExceptionKind.Argument, nameof(values), "Transition matrix must be non-empty and square.");
        MathGuard.ThrowIfNotEquals(Size, values.GetLength(1), MathGuardExceptionKind.Argument, nameof(values), "Transition matrix must be non-empty and square.");

        _values = new T[checked(Size * Size)];

        for (var i = 0; i < Size; i++)
        {
            var sum = T.Zero;

            for (var j = 0; j < Size; j++)
            {
                var value = values[i, j];

                MathGuard.ThrowIfNotProbability(value, MathGuardExceptionKind.Argument, nameof(values), "Invalid transition probability.");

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