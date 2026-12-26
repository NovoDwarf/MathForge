using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Counts failures before the specified number of successes. Positive noninteger
/// shapes use the gamma–Poisson extension of the negative binomial law.
/// </summary>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public class NegativeBinomialDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMultipleModes<TInteger>,
	ILowerBoundedSupport<TInteger>,
	ISupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly TReal _shape;
	private readonly TReal _p;
	private readonly TReal _logP;
	private readonly TReal _logQ;
	
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;

	/// <summary>Initializes the default parameters.</summary>
	public NegativeBinomialDistribution() : this(TReal.One, Fractions<TReal>.Half) { }

	/// <summary>Creates a distribution with positive shape and success probability in (0, 1].</summary>
	public NegativeBinomialDistribution(TReal shape, TReal probability)
	{
		MathGuard.ThrowIfNotFinite(shape);
		MathGuard.ThrowIfNegativeOrZero(shape);
		MathGuard.ThrowIfNotProbability(probability);
		MathGuard.ThrowIfNegativeOrZero(probability);

		Shape = shape;
		Probability = probability;

		_shape = shape;
		_p = probability;
		_logP = TReal.Log(_p);
		_logQ = TReal.LogP1(-_p);
		_modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
	}

	/// <summary>The shape parameter, equal to the target success count for integer shapes.</summary>
	public TReal Shape { get; }

	/// <summary>The success probability on each trial.</summary>
	public TReal Probability { get; }

	/// <summary>The success probability.</summary>
	public TReal P => Probability;

	/// <summary>The complementary probability.</summary>
	public TReal Q => TReal.One - P;

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => NumericUtils.AreEqual(P, TReal.One);

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => Shape * (Q / P);

	/// <summary>The second central moment.</summary>
	public TReal Variance => Mean / P;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.Sqrt(Shape) * TReal.Sqrt(Q) / P;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => IsDegenerate ? TReal.NaN : (TReal.One + Q) / TReal.Sqrt(Shape * Q);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : (Numbers<TReal>.Six + P * P / Q) / Shape;

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes => _modes.Value;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		
		if (IsDegenerate)
			return TInteger.Zero;

		var logRate = GammaSampler<TReal>.SampleLog(random, _shape) + _logQ - _logP;
		return PoissonSampler<TReal>.Sample<TInteger>(random, TReal.Exp(logRate));
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x) => TReal.Exp(LogProbabilityMass(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (!Contains(x))
			return TReal.NegativeInfinity;

		if (x == Minimum)
			return _shape * _logP;

		var k = TReal.CreateChecked(x);
		// C(k+r-1,k) = 1 / (k B(k,r)).
		var logMass = _shape * _logP + k * _logQ - TReal.Log(k) - LogBetaFunction.Calculate(k, _shape);
		return TReal.Min(TReal.Zero, logMass);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> TReal.Exp(LogCumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x) 
		=> x < Minimum 
			? TReal.NegativeInfinity 
			: LogCdf(TReal.CreateChecked(x));

	private TReal LogCdf(TReal k)
		=> IsDegenerate ? TReal.Zero : RegularizedIncompleteBetaFunction.LogCalculate(_p, _shape, k + TReal.One);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (IsDegenerate || TReal.IsZero(p))
			return Minimum;

		MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, null, "The quantile at probability 1 is infinite.");

		var value = p;
		var upperTail = NumericUtils.GreaterThan(value, Fractions<TReal>.Half);
		var target = upperTail ? TReal.LogP1(-value) : TReal.Log(value);

		bool Reached(BigInteger k) => upperTail
			? NumericUtils.LessThanOrEqual(LogSurvival(TReal.CreateChecked(k)), target)
			: NumericUtils.GreaterThanOrEqual(LogCdf(TReal.CreateChecked(k)), target);

		return DiscreteProbability.Quantile<TInteger>(Reached, new BigInteger(long.CreateSaturating(Floats<TReal>.MaxSafeInteger)));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x) => TReal.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x) 
		=> x < Minimum ? TReal.Zero : LogSurvival(TReal.CreateChecked(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x) => TReal.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.NaN;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
	}

	private TReal LogSurvival(TReal k)
		=> IsDegenerate ? TReal.NegativeInfinity : RegularizedIncompleteBetaFunction.LogComplement(_p, _shape, k + TReal.One);

	#endregion

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z) => TReal.Exp(LogProbabilityGeneratingFunction(z));

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
	{
		MathGuard.ThrowIfNotProbability(z);
		if (NumericUtils.AreEqual(z, TReal.One) || IsDegenerate)
			return TReal.Zero;

		var delta = (TReal.One - _p) * (TReal.One - z);
		var logBase = NumericUtils.LessThan(delta, _p) ? -TReal.LogP1(delta / _p) : _logP - TReal.Log(_p + delta);

		return _shape * logBase;
	}

	#endregion

	private IReadOnlyList<TInteger> CalculateModes()
	{
		if (NumericUtils.LessThanOrEqual(_shape, TReal.One) || IsDegenerate)
			return Array.AsReadOnly([Minimum]);

		var location = (_shape - TReal.One) * (TReal.One - _p) / _p;
		var mode = TInteger.CreateChecked(TReal.Floor(location));

		return NumericUtils.GreaterThan(location, TReal.Zero) && TReal.IsInteger(location)
			? Array.AsReadOnly([mode - TInteger.One, mode])
			: Array.AsReadOnly([mode]);
	}
}
