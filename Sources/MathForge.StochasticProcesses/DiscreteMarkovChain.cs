using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses;

public sealed class DiscreteMarkovChain<TState, T>
    where TState : notnull
    where T : IFloatingPointIeee754<T>
{
    private readonly TState[] _states;
    private readonly Dictionary<TState, int> _indices;
    
    public DiscreteMarkovChain(ReadOnlySpan<TState> states, TransitionMatrix<T> transitions)
    {
        MathGuard.ThrowIfNull(transitions);
        MathGuard.ThrowIfNotEquals(states.Length, transitions.Size, nameof(states), "State count must match matrix size.");

        _states = states.ToArray();
        _indices = new Dictionary<TState, int>(states.Length);

        Transitions = transitions;

        for (var i = 0; i < _states.Length; i++)
        {
            MathGuard.ThrowIfArgumentInvalid(!_indices.TryAdd(_states[i], i), nameof(states), "States must be unique.");
        }
    }
    
    public TransitionMatrix<T> Transitions { get; }

    public int Count => _states.Length;

    public ReadOnlySpan<TState> States => _states;
    
    public int GetIndex(TState state)
        => _indices[state];

    public TState GetState(int index)
        => _states[index];

    public T GetProbability(TState from, TState to)
        => Transitions[GetIndex(from), GetIndex(to)];

    public ReadOnlySpan<T> GetTransitions(TState state)
        => Transitions.GetRow(GetIndex(state));

    /// <summary>
    /// Returns state probabilities in States order after the specified number of transitions.</summary>
    public T[] DistributionAfter(TState initial, int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        
        var current = new T[Count];
       
        Array.Fill(current, T.Zero);
       
        current[GetIndex(initial)] = T.One;
       
        if (steps == 0)
            return current;

        var next = new T[Count];
       
        for (var step = 0; step < steps; step++)
        {
            Array.Fill(next, T.Zero);
          
            for (var from = 0; from < Count; from++)
            {
                if (NumericUtils.AreEqual(current[from], T.Zero))
                    continue;

                var row = Transitions.GetRow(from);
                var sum = T.Zero;
              
                foreach (var probability in row)
                    sum += probability;

                var mass = current[from] / sum;
                
                for (var to = 0; to < Count; to++)
                    next[to] = T.FusedMultiplyAdd(mass, row[to], next[to]);
            }

            (current, next) = (next, current);
        }

        return current;
    }

    public TState Next(TState current, IRandom random)
        => GetState(NextIndex(GetIndex(current), random));

    public int NextIndex(int current, IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var row = Transitions.GetRow(current);
        var total = 0.0;

        foreach (var probability in row)
            total += double.CreateChecked(probability);

        var sample = random.NextDouble() * total;
        var cumulative = 0.0;
        var lastPositive = -1;

        for (var i = 0; i < row.Length; i++)
        {
            if (NumericUtils.AreEqual(row[i], T.Zero))
                continue;

            lastPositive = i;
            cumulative += double.CreateChecked(row[i]);

            if (NumericUtils.LessThan(sample, cumulative))
                return i;
        }

        return lastPositive;
    }
}