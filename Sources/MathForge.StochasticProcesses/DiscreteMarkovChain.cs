using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses;

/// <summary>Associates state labels with the rows and columns of a transition matrix.</summary>
/// <typeparam name="TState">Type identifying the state.</typeparam>
/// <typeparam name="T">Floating-point representation of transition probabilities.</typeparam>
public sealed class DiscreteMarkovChain<TState, T>
    where TState : notnull
    where T : IFloatingPointIeee754<T>
{
    private readonly TState[] _states;
    private readonly Dictionary<TState, int> _indices;
    
    /// <summary>Associates each state label with the corresponding transition row and column.</summary>
    /// <param name="states">Labels in the same order as the transition matrix.</param>
    /// <param name="transitions">One row of next-state probabilities per state.</param>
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
    
    /// <summary>Gets the matrix indexed by current state and then by next state.</summary>
    public TransitionMatrix<T> Transitions { get; }

    /// <summary>Gets the number of states.</summary>
    public int Count => _states.Length;

    /// <summary>Gets the state labels in matrix index order.</summary>
    public ReadOnlySpan<TState> States => _states;
    
    /// <summary>Returns the row-major offset of a valid cell.</summary>
    /// <param name="state">State whose outgoing transitions or index are requested.</param>
    public int GetIndex(TState state)
        => _indices[state];

    /// <summary>Returns the state label at a zero-based matrix index.</summary>
    /// <param name="index">Zero-based index in matrix order.</param>
    public TState GetState(int index)
        => _states[index];

    /// <summary>Returns the one-step transition probability from the source state to the destination.</summary>
    /// <param name="from">Source state index.</param>
    /// <param name="to">Destination state index.</param>
    public T GetProbability(TState from, TState to)
        => Transitions[GetIndex(from), GetIndex(to)];

    /// <summary>Returns the outgoing probabilities in state index order.</summary>
    /// <param name="state">State whose outgoing transitions or index are requested.</param>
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

    /// <summary>Samples the next state label using the transition probabilities of the current state.</summary>
    /// <param name="current">Current state or its index.</param>
    /// <param name="random">Random stream from which to draw samples.</param>
    public TState Next(TState current, IRandom random)
        => GetState(NextIndex(GetIndex(current), random));

    /// <summary>Samples the next state index from the current transition row.</summary>
    /// <param name="current">Current state or its index.</param>
    /// <param name="random">Random stream from which to draw samples.</param>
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