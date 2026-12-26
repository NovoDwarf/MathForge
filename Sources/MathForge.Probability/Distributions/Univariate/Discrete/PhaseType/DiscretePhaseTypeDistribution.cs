using System.Numerics;
using MathForge.Characteristics.Support;
using MathForge.Characteristics.Moments;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Distributions.Univariate.Discrete.PhaseType;

/// <summary>
/// Represents the number of transitions until absorption in a finite discrete-time Markov chain.
/// </summary>
/// <typeparam name="TInteger">Integer outcome type.</typeparam>
/// <typeparam name="TReal">Floating-point representation.</typeparam>
/// <remarks>
/// The initial probability not assigned to a transient state represents immediate absorption. Each row of
/// the transient transition matrix is substochastic; its missing probability leads to absorption.
/// Every transient state must be able to reach absorption. Matrix powers evaluate probabilities without
/// iterating through each individual transition.
/// </remarks>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class DiscretePhaseTypeDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>, ILowerBoundedSupport<TInteger>, ISurvivalFunction<TInteger, TReal>, IUnivariateMoments<TReal>
    where TInteger : IBinaryInteger<TInteger>, IMinMaxValue<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly TReal[] _initial;
    private readonly TReal[,] _transition;
    private readonly TReal[] _exit;
   
    private readonly int? _maximum;
   
    private readonly Lazy<UnivariateMoments<TReal>> _moments;

    /// <summary>Creates a geometric waiting time with success probability one half.</summary>
    public DiscretePhaseTypeDistribution() : this([TReal.One], new TReal[,] { { TReal.One / (TReal.One + TReal.One) } }) { }

    /// <summary>Creates an absorption-time distribution with a specified initial state and transition law.</summary>
    /// <param name="initialProbabilities">Nonnegative probabilities summing to at most one; the remainder is absorbed at time zero.</param>
    /// <param name="transientTransitions">Square matrix of transient transition probabilities with row sums at most one.</param>
    public DiscretePhaseTypeDistribution(TReal[] initialProbabilities, TReal[,] transientTransitions)
    {
        MathGuard.ThrowIfNull(initialProbabilities);
        MathGuard.ThrowIfNull(transientTransitions);
        MathGuard.ThrowIfEmpty(initialProbabilities);
       
        var size = initialProbabilities.Length;
       
        MathGuard.ThrowIfNotEquals(transientTransitions.GetLength(0), size, MathGuardExceptionKind.Argument, nameof(transientTransitions), "Expected one row per transient state.");
        MathGuard.ThrowIfNotEquals(transientTransitions.GetLength(1), size, MathGuardExceptionKind.Argument, nameof(transientTransitions), "Expected one column per transient state.");

        _initial = new TReal[size + 1];
        _transition = new TReal[size + 1, size + 1];
        _exit = new TReal[size];

        var initialTotal = new CompensatedSum<TReal>();
        for (var index = 0; index < size; index++)
        {
            MathGuard.ThrowIfNotProbability(initialProbabilities[index], nameof(initialProbabilities));
            initialTotal.Add(initialProbabilities[index]);
        }
        
        MathGuard.ThrowIfGreaterThan(initialTotal.Value, TReal.One, MathGuardExceptionKind.Argument, nameof(initialProbabilities), "The initial state probabilities must sum to at most one.");

        for (var row = 0; row < size; row++)
        {
            _initial[row] = initialProbabilities[row];
            var rowTotal = new CompensatedSum<TReal>();
            
            for (var column = 0; column < size; column++)
            {
                var value = transientTransitions[row, column];
                MathGuard.ThrowIfNotProbability(value, nameof(transientTransitions));
                _transition[row, column] = value;
                rowTotal.Add(value);
            }

            MathGuard.ThrowIfGreaterThan(rowTotal.Value, TReal.One, MathGuardExceptionKind.Argument, nameof(transientTransitions), "Transient transition probabilities must sum to at most one per row.");
            
            _exit[row] = TReal.One - rowTotal.Value;
            _transition[row, size] = _exit[row];
        }
        _initial[size] = TReal.One - initialTotal.Value;
        _transition[size, size] = TReal.One;

        ValidateAbsorption();
       
        var (minimum, maximum) = CalculateSupport();
      
        Minimum = TInteger.CreateChecked(minimum);
       
        _maximum = maximum;
        _moments = new Lazy<UnivariateMoments<TReal>>(CalculateMoments);
    }

    /// <inheritdoc />
    public TReal Mean => _moments.Value.Mean;

    /// <inheritdoc />
    public TReal Variance => _moments.Value.Variance;

    /// <inheritdoc />
    public TReal StandardDeviation => TReal.Sqrt(Variance);

    /// <inheritdoc />
    public TReal Skewness => _moments.Value.Skewness;

    /// <inheritdoc />
    public TReal ExcessKurtosis => _moments.Value.ExcessKurtosis;

    /// <summary>Number of transient states in the chain.</summary>
    public int StateCount => _exit.Length;

    /// <summary>Smallest possible absorption time.</summary>
    public TInteger Minimum { get; }

    /// <summary>Whether the mathematical support has a finite upper bound.</summary>
    public bool IsBounded => _maximum.HasValue;

    /// <summary>A copy of the initial probabilities, excluding the immediate absorption state.</summary>
    public TReal[] InitialProbabilities => _initial[..StateCount];

    /// <summary>A copy of the transient transition matrix, excluding the absorbing state.</summary>
    public TReal[,] TransientTransitions
    {
        get
        {
            var matrix = new TReal[StateCount, StateCount];
           
            for (var row = 0; row < StateCount; row++)
            for (var column = 0; column < StateCount; column++)
                matrix[row, column] = _transition[row, column];
           
            return matrix;
        }
    }

    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x)
    {
        if (x < Minimum || (_maximum.HasValue && int.CreateSaturating(x) > _maximum.Value))
            return TReal.Zero;

        if (x == TInteger.Zero)
            return _initial[StateCount];

        var probabilities = StateProbabilities(x - TInteger.One);
        var sum = new CompensatedSum<TReal>();
      
        for (var index = 0; index < StateCount; index++)
            sum.Add(probabilities[index] * _exit[index]);

        return TReal.Clamp(sum.Value, TReal.Zero, TReal.One);
    }

    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;
        
        if (_maximum.HasValue && int.CreateSaturating(x) >= _maximum.Value)
            return TReal.One;

        return TReal.Clamp(StateProbabilities(x)[StateCount], TReal.Zero, TReal.One);
    }

    /// <summary>Returns the probability of not yet being absorbed after x transitions.</summary>
    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;
       
        if (_maximum.HasValue && int.CreateSaturating(x) >= _maximum.Value)
            return TReal.Zero;

        var probabilities = StateProbabilities(x);
        var sum = new CompensatedSum<TReal>();
      
        for (var index = 0; index < StateCount; index++)
            sum.Add(probabilities[index]);

        return TReal.Clamp(sum.Value, TReal.Zero, TReal.One);
    }

    /// <inheritdoc />
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
      
        if (p == TReal.Zero)
            return Minimum;
      
        if (p == TReal.One)
            return _maximum.HasValue ? TInteger.CreateChecked(_maximum.Value) : throw new OverflowException("The quantile at probability one is infinite.");

        var high = _maximum.HasValue ? TInteger.CreateSaturating(_maximum.Value) : TInteger.Max(TInteger.One, Minimum);
       
        while (!ReachesProbability(high))
        {
            if (high == TInteger.MaxValue)
                throw new OverflowException("The quantile is outside the representable range.");
          
            high = high > TInteger.MaxValue / (TInteger.One + TInteger.One) ? TInteger.MaxValue : high + high;
        }

        var low = Minimum;
      
        while (low < high)
        {
            var middle = low + (high - low) / (TInteger.One + TInteger.One);
           
            if (ReachesProbability(middle))
                high = middle;
            else
                low = middle + TInteger.One;
        }

        return low;

        bool ReachesProbability(TInteger value) => p <= TReal.One / (TReal.One + TReal.One)
            ? CumulativeDistribution(value) >= p
            : SurvivalFunction(value) <= TReal.One - p;
    }

    private UnivariateMoments<TReal> CalculateMoments()
    {
        if (_maximum == 0)
            return UnivariateMoments<TReal>.Zero;

        var size = StateCount;
        var q = new Matrix<TReal>(size, size);
        var system = Matrix<TReal>.Identity(size);
        
        for (var row = 0; row < size; row++)
        for (var column = 0; column < size; column++)
        {
            q[row, column] = _transition[row, column];
            system[row, column] -= q[row, column];
        }

        // Conditional factorial moments satisfy (I-Q)f_k = k Q f_(k-1), with (I-Q)f_1 = 1.
        var factorization = LuDecomposition<TReal>.Factor(system);
        var right = new TReal[size];
       
        Array.Fill(right, TReal.One);
       
        var conditional = factorization.Solve(right);
        var factorial = new TReal[4];
        
        for (var order = 1; order <= factorial.Length; order++)
        {
            var weighted = new CompensatedSum<TReal>();
           
            for (var state = 0; state < size; state++)
                weighted.Add(_initial[state] * conditional[state]);
           
            factorial[order - 1] = weighted.Value;

            if (order == factorial.Length)
                break;
            right = q.Multiply(conditional);
           
            for (var state = 0; state < size; state++)
                right[state] *= TReal.CreateChecked(order + 1);
            
            conditional = factorization.Solve(right);
        }

        var mean = factorial[0];
        var second = factorial[1] + mean;
        var third = factorial[2] + Numbers<TReal>.Three * factorial[1] + mean;
        var fourth = factorial[3] + Numbers<TReal>.Six * factorial[2] + Numbers<TReal>.Seven * factorial[1] + mean;
        var variance = TReal.Max(TReal.Zero, TReal.FusedMultiplyAdd(-mean, mean, second));
      
        if (variance == TReal.Zero)
            return new UnivariateMoments<TReal>(mean, variance, TReal.NaN, TReal.NaN);

        var centralThird = third - Numbers<TReal>.Three * mean * second + Numbers<TReal>.Two * mean * mean * mean;
        var centralFourth = fourth - Numbers<TReal>.Four * mean * third + Numbers<TReal>.Six * mean * mean * second - Numbers<TReal>.Three * mean * mean * mean * mean;
        
        return new UnivariateMoments<TReal>(
            mean, 
            variance, 
            centralThird / variance / TReal.Sqrt(variance),
            centralFourth / variance / variance - Numbers<TReal>.Three);
    }

    private TReal[] StateProbabilities(TInteger transitions)
    {
        var result = (TReal[])_initial.Clone();
        var power = _transition;
     
        while (transitions > TInteger.Zero)
        {
            if ((transitions & TInteger.One) != TInteger.Zero)
                result = Multiply(result, power);

            transitions >>= 1;
           
            if (transitions > TInteger.Zero)
                power = Square(power);
        }

        return result;
    }

    private static TReal[] Multiply(TReal[] vector, TReal[,] matrix)
    {
        var size = vector.Length;
        var result = new TReal[size];
       
        for (var column = 0; column < size; column++)
        {
            var sum = new CompensatedSum<TReal>();
          
            for (var row = 0; row < size; row++)
                sum.Add(vector[row] * matrix[row, column]);

            result[column] = sum.Value;
        }

        return result;
    }

    private static TReal[,] Square(TReal[,] matrix)
    {
        var size = matrix.GetLength(0);
        var result = new TReal[size, size];
        
        for (var row = 0; row < size; row++)
        for (var column = 0; column < size; column++)
        {
            var sum = new CompensatedSum<TReal>();
            for (var index = 0; index < size; index++)
                sum.Add(matrix[row, index] * matrix[index, column]);

            result[row, column] = sum.Value;
        }

        return result;
    }

    private void ValidateAbsorption()
    {
        // In a finite chain, absorption is almost sure precisely when every
        // transient state can reach some state with a nonzero exit probability.
        var reachable = new bool[StateCount];
        var pending = new Queue<int>();
       
        for (var state = 0; state < StateCount; state++)
        {
            if (_exit[state] <= TReal.Zero)
                continue;
            
            reachable[state] = true;
            pending.Enqueue(state);
        }

        while (pending.TryDequeue(out var target))
        {
            for (var source = 0; source < StateCount; source++)
            {
                if (reachable[source] || _transition[source, target] <= TReal.Zero)
                    continue;
               
                reachable[source] = true;
                pending.Enqueue(source);
            }
        }

        MathGuard.ThrowIfAny(reachable, static value => !value,
            "transientTransitions", "Every transient state must be able to reach absorption.");
    }

    private (int Minimum, int? Maximum) CalculateSupport()
    {
        var active = new bool[StateCount];
       
        for (var index = 0; index < StateCount; index++)
            active[index] = _initial[index] > TReal.Zero;

        var next = new bool[StateCount];
       
        if (!active.Contains(true))
            return (0, 0);

        int minimum = _initial[StateCount] > TReal.Zero ? 0 : -1;
       
        for (var length = 1; length <= StateCount; length++)
        {
            Array.Clear(next);
            
            for (var row = 0; row < StateCount; row++)
            {
                if (!active[row])
                    continue;

                if (minimum < 0 && _exit[row] > TReal.Zero)
                    minimum = length;

                for (var column = 0; column < StateCount; column++)
                    next[column] |= _transition[row, column] > TReal.Zero;
            }

            if (!next.Contains(true))
                return (minimum, length);

            (active, next) = (next, active);
        }

        // A path through more than N transient visits contains a cycle, so absorption
        // is possible arbitrarily late. A shortest absorbing path uses at most N visits.
        return (minimum, null);
    }
}
