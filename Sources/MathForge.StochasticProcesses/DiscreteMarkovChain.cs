using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses;

public sealed class DiscreteMarkovChain<TState, T>
    where TState : notnull
    where T : IFloatingPointIeee754<T>
{
    private readonly TState[] _states;
    private readonly Dictionary<TState, int> _indices;

    public TransitionMatrix<T> Transitions { get; }

    public int Count => _states.Length;

    public ReadOnlySpan<TState> States => _states;

    public DiscreteMarkovChain(ReadOnlySpan<TState> states, TransitionMatrix<T> transitions)
    {
        ArgumentNullException.ThrowIfNull(transitions);
        MathGuard.ThrowIfNotEquals(states.Length, transitions.Size, nameof(states), "State count must match matrix size.");

        _states = states.ToArray();
        _indices = new Dictionary<TState, int>(states.Length);

        Transitions = transitions;

        for (var i = 0; i < _states.Length; i++)
        {
            if (!_indices.TryAdd(_states[i], i))
                throw new ArgumentException("States must be unique.", nameof(states));
        }
    }

    public int GetIndex(TState state)
        => _indices[state];

    public TState GetState(int index)
        => _states[index];

    public T GetProbability(TState from, TState to)
        => Transitions[GetIndex(from), GetIndex(to)];

    public ReadOnlySpan<T> GetTransitions(TState state)
        => Transitions.GetRow(GetIndex(state));

    public TState Next(TState current, IRandom random)
        => GetState(NextIndex(GetIndex(current), random));

    public int NextIndex(int current, IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var row = Transitions.GetRow(current);

        var total = 0.0;

        foreach (var probability in row)
            total += double.CreateChecked(probability);

        var sample = random.NextDouble() * total;
        var cumulative = 0.0;
        var lastPositive = -1;

        for (var i = 0; i < row.Length; i++)
        {
            if (row[i] == T.Zero)
                continue;

            lastPositive = i;
            cumulative += double.CreateChecked(row[i]);

            if (sample < cumulative)
                return i;
        }

        return lastPositive;
    }
}