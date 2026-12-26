using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.StochasticProcesses;

/// <summary>Stores one row of transition probabilities per source state.</summary>
/// <typeparam name="T">Floating-point representation of transition probabilities.</typeparam>
public sealed class TransitionMatrix<T> where T : IFloatingPointIeee754<T>
{
    private readonly T[] _values;

    /// <summary>Gets the number of rows and columns in the square transition matrix.</summary>
    public int Size { get; }

    /// <summary>Validates a square matrix of probabilities using the supplied row-sum tolerance.</summary>
    /// <param name="values">Square matrix indexed by current state and then by next state.</param>
    /// <param name="tolerance">Allowed deviation of each row sum from one.</param>
    public TransitionMatrix(T[,] values, T tolerance)
    {
        MathGuard.ThrowIfNull(values);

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

    /// <summary>Gets the probability of moving from the row state to the column state.</summary>
    /// <param name="from">Source state index.</param>
    /// <param name="to">Destination state index.</param>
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

    /// <summary>Returns the outgoing probabilities of the selected state.</summary>
    /// <param name="state">State whose outgoing transitions or index are requested.</param>
    public ReadOnlySpan<T> GetRow(int state)
    {
        MathGuard.ThrowIfNegative(state);
        MathGuard.ThrowIfGreaterThanOrEqual(state, Size);

        return _values.AsSpan(state * Size, Size);
    }
}