using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Represents the success count in independent trials with individual success probabilities.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class PoissonBinomialDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	ILogMomentGeneratingFunction<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>,
	IFactorialMoments<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly double[] _probabilities;
	private readonly double[] _activeProbabilities;
	
	private readonly int _offset;
	
	private readonly double _mean;
	private readonly double _variance;
	private readonly double _thirdCumulant;
	private readonly double _fourthCumulant;
	
	private readonly Lazy<PoissonBinomialTable> _table;
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;
	
	/// <summary>Initializes the default parameters.</summary>
	public PoissonBinomialDistribution() : this([TReal.CreateChecked(0.3), TReal.CreateChecked(0.7)]) { }

	/// <summary>Initializes the success count in independent trials with individual success probabilities.</summary>
	public PoissonBinomialDistribution(
		IEnumerable<TReal> probabilities)
	{
		ArgumentNullException.ThrowIfNull(probabilities);

		var values = probabilities.ToArray();

		foreach (var probability in values) 
			MathArgumentException.ThrowIfNotProbability(probability, nameof(probabilities));

		// Canonical representation:
		// the order of independent trials is irrelevant.
		Array.Sort(values);

		Probabilities = Array.AsReadOnly(values);

		_probabilities = Array.ConvertAll(
			values,
			static p => double.CreateChecked(p));

		_offset = _probabilities.Count(p => p == 1.0);
		_activeProbabilities = [.. _probabilities.Where(p => p > 0.0 && p < 1.0)];

		Minimum = TInteger.CreateChecked(_offset);
		Maximum = TInteger.CreateChecked(_offset + _activeProbabilities.Length);

		(_mean, _variance, _thirdCumulant, _fourthCumulant) = PoissonBinomialFunctions.CalculateCumulants<double>(_probabilities);

		_table = new Lazy<PoissonBinomialTable>(() => new PoissonBinomialTable(_activeProbabilities));
		_modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
	}

	/// <summary>The probabilities associated with the components or trials.</summary>
	public IReadOnlyList<TReal> Probabilities { get; }

	/// <summary>The total number of trials.</summary>
	public int TrialCount => _probabilities.Length;

	/// <summary>The number of trials with a probability strictly between zero and one.</summary>
	public int ActiveTrialCount => _activeProbabilities.Length;

	/// <summary>The number of trials that always succeed.</summary>
	public int DeterministicSuccessCount => _offset;

	/// <summary>The number of trials that always fail.</summary>
	public int DeterministicFailureCount => TrialCount - ActiveTrialCount - _offset;
	
	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => ActiveTrialCount == 0;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum { get; }

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => IsDegenerate ? TReal.NaN : TReal.CreateSaturating(_thirdCumulant / (_variance * Math.Sqrt(_variance)));

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : TReal.CreateSaturating(_fourthCumulant / (_variance * _variance));

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes => _modes.Value;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		var successes = _offset + PoissonBinomialSampler.Sample(random, _activeProbabilities);

		return TInteger.CreateChecked(successes);
	}

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
	{
		return TReal.CreateSaturating(PoissonBinomialFunctions.FactorialMoment(_probabilities, order));
	}

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.LogFactorialMoment<double>(_probabilities, order));

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			3 => TReal.CreateSaturating(_thirdCumulant),
			4 => TReal.CreateSaturating(_fourthCumulant),
			_ => TReal.CreateSaturating(PoissonBinomialFunctions.Cumulant<double>(_activeProbabilities, order))
		};
	}

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.ProbabilityGeneratingFunction(_probabilities, double.CreateChecked(z)));

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.LogProbabilityGeneratingFunction<double>(_probabilities, double.CreateChecked(z)));

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.MomentGeneratingFunction<double>(_probabilities, double.CreateChecked(t)));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.LogMomentGeneratingFunction<double>(_probabilities, double.CreateChecked(t)));

	/// <summary>Evaluates the logarithm of the moment generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> TReal.CreateSaturating(PoissonBinomialFunctions.CumulantGeneratingFunction<double>(_probabilities, double.CreateChecked(t)));

	#endregion

	private IReadOnlyList<TInteger> CalculateModes()
	{
		if (IsDegenerate)
			return Array.AsReadOnly([Minimum]);

		var modes = _table.Value.GetModes();

		return Array.AsReadOnly(Array.ConvertAll(modes, k => TInteger.CreateChecked(_offset + k)));
	}

	private int GetIndex(TInteger x)
	{
		return int.CreateChecked(x) - _offset;
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Poisson-Binomial Distribution [Trials = {TrialCount}, Mean = {Mean}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is PoissonBinomialDistribution<TInteger, TReal> other
	                                            && Probabilities.SequenceEqual(other.Probabilities);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
	{
		var hash = new HashCode();

		hash.Add(typeof(PoissonBinomialDistribution<TInteger, TReal>));

		foreach (var probability in Probabilities)
			hash.Add(probability);

		return hash.ToHashCode();
	}

	#endregion
}
