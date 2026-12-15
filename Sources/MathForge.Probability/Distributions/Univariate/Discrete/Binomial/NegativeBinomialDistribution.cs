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
	private readonly double _shape;
	private readonly double _p;
	private readonly double _logP;
	private readonly double _logQ;
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;

	/// <summary>Initializes the default parameters.</summary>
	public NegativeBinomialDistribution() : this(TReal.One, Fractions<TReal>.Half) { }

	/// <summary>Accepts boxed numeric parameters from existing callers.</summary>
	public NegativeBinomialDistribution(object shape, object probability) : this(ConvertParameter(shape, nameof(shape)), ConvertParameter(probability, nameof(probability))) { }

	/// <summary>Creates a distribution with positive shape and success probability in (0, 1].</summary>
	public NegativeBinomialDistribution(TReal shape, TReal probability)
	{
		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);
		MathArgumentException.ThrowIfNotProbability(probability);
		MathArgumentException.ThrowIfNegativeOrZero(probability);

		Shape = shape;
		Probability = probability;
		
		_shape = double.CreateChecked(shape);
		_p = double.CreateChecked(probability);
		_logP = Math.Log(_p);
		_logQ = double.LogP1(-_p);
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
	public bool IsDegenerate => P == TReal.One;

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
		ArgumentNullException.ThrowIfNull(random);
		if (IsDegenerate)
			return TInteger.Zero;

		var logRate = GammaSampler.SampleLog(random, _shape) + _logQ - _logP;
		return PoissonSampler.Sample<TInteger, double>(random, Math.Exp(logRate));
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
			return TReal.CreateSaturating(_shape * _logP);

		var k = double.CreateChecked(x);
		// C(k+r-1,k) = 1 / (k B(k,r)).
		var logMass = _shape * _logP + k * _logQ - Math.Log(k) - LogBetaFunction.Calculate(k, _shape);
		return TReal.CreateSaturating(Math.Min(0.0, logMass));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x) 
		=> TReal.Exp(LogCumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(LogCdf(double.CreateChecked(x)));
	}

	private double LogCdf(double k)
		=> IsDegenerate ? 0.0 : RegularizedIncompleteBetaFunction.LogCalculate(_p, _shape, k + 1.0);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		MathArgumentException.ThrowIfNotProbability(p);
		
		if (IsDegenerate || TReal.IsZero(p))
			return Minimum;
		
		if (p == TReal.One)
			throw new OverflowException("The quantile at probability 1 is infinite.");

		var value = double.CreateChecked(p);
		var upperTail = value > 0.5;
		var target = upperTail ? double.LogP1(-value) : Math.Log(value);
		
		bool Reached(BigInteger k) => upperTail
			? LogSurvival((double)k) <= target
			: LogCdf((double)k) >= target;

		return DiscreteProbability.Quantile<TInteger>(Reached, new BigInteger(Floats.DoubleMaxSafeInteger));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x) => TReal.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		return TReal.CreateSaturating(LogSurvival(double.CreateChecked(x)));
	}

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

	private double LogSurvival(double k)
		=> IsDegenerate ? double.NegativeInfinity : RegularizedIncompleteBetaFunction.LogComplement(_p, _shape, k + 1.0);

	#endregion

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z) => TReal.Exp(LogProbabilityGeneratingFunction(z));

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
	{
		MathArgumentException.ThrowIfNotProbability(z);
		if (z == TReal.One || IsDegenerate)
			return TReal.Zero;

		var delta = (1.0 - _p) * (1.0 - double.CreateChecked(z));
		var logBase = delta < _p ? -double.LogP1(delta / _p) : _logP - Math.Log(_p + delta);
		
		return TReal.CreateSaturating(_shape * logBase);
	}

	#endregion

	private IReadOnlyList<TInteger> CalculateModes()
	{
		if (_shape <= 1.0 || IsDegenerate)
			return Array.AsReadOnly([Minimum]);

		var location = (_shape - 1.0) * (1.0 - _p) / _p;
		var mode = TInteger.CreateChecked(Math.Floor(location));
		
		return location > 0 && double.IsInteger(location)
			? Array.AsReadOnly([mode - TInteger.One, mode])
			: Array.AsReadOnly([mode]);
	}

	private static TReal ConvertParameter(object value, string name)
	{
		ArgumentNullException.ThrowIfNull(value, name);
		return value is TReal real ? real : TReal.CreateChecked(Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture));
	}
}
