using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Comparers;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.StochasticProcesses;

/// <summary>
/// Finite continuous-time chain with off-diagonal transition rates and zero input diagonal.
/// </summary>
public sealed class ContinuousMarkovChain<TState> where TState : notnull
{
    private readonly double[] _rates;
    private readonly DiscreteMarkovChain<TState, double> _jumps;

    /// <summary>
    /// Builds the embedded jump chain. An all-zero row represents an absorbing state.
    /// </summary>
    public ContinuousMarkovChain(ReadOnlySpan<TState> states, double[,] rates)
    {
        MathGuard.ThrowIfNull(rates);
        
        var n = states.Length;

        MathGuard.ThrowIfZero(n);
        MathGuard.ThrowIfNotEquals(rates.GetLength(0), n, nameof(n));
        MathGuard.ThrowIfNotEquals(rates.GetLength(1), n, nameof(n));

        _rates = new double[n];
        var probabilities = new double[n, n];
        
        for (var i = 0; i < n; i++)
        {
            for (var j = 0; j < n; j++)
            {
                var rate = rates[i, j];

                MathGuard.ThrowIfNotFinite(rate, nameof(rates));
                MathGuard.ThrowIfNegative(rate, nameof(rates));
               
                if (i == j && !NumericUtils.AreEqual(rate, 0))
                    throw new ArgumentOutOfRangeException(nameof(rates));

                _rates[i] += rate;
            }

            MathGuard.ThrowIfNotFinite(_rates[i], nameof(rates));
           
            if (NumericUtils.AreEqual(_rates[i], 0))
            {
                probabilities[i, i] = 1;
                continue;
            }

            for (var j = 0; j < n; j++)
                probabilities[i, j] = rates[i, j] / _rates[i];
        }

        _jumps = new DiscreteMarkovChain<TState, double>(states, new TransitionMatrix<double>(probabilities, FloatingPointComparer.DoubleAbsoluteTolerance));
    }

    /// <summary>
    /// Samples the next state and holding time. Absorbing states return infinite time.
    /// </summary>
    public (TState State, double WaitingTime) Next(TState current, IRandom random)
    {
        MathGuard.ThrowIfNull(random);
       
        var index = _jumps.GetIndex(current);
        var rate = _rates[index];
       
        if (NumericUtils.AreEqual(rate, 0))
            return (current, double.PositiveInfinity);

        var time = ExponentialSampler.Sample(random, rate);
        
        return (_jumps.GetState(_jumps.NextIndex(index, random)), time);
    }
}
