using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Zeta;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for the zeta distribution on positive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
internal sealed class ZetaFunctions<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly double _s;
	private readonly double _zeta;
	private readonly double _logZeta;
	private readonly double _mean;
	private readonly double _variance;
	private readonly double _skewness;
	private readonly double _excessKurtosis;
	
	/// <summary>Initializes the zeta functions.</summary>
	public ZetaFunctions(double s)
	{
		_s = s;
		_zeta = HurwitzZetaFunction.Calculate(_s, 1.0);
		_logZeta = Math.Log(_zeta);

		_mean = CalculateMean();
		_variance = CalculateVariance();
		_skewness = CalculateSkewness();
		_excessKurtosis = CalculateExcessKurtosis();
	}

	/// <summary>The normalizing constant.</summary>
	public TReal NormalizationConstant => TReal.CreateSaturating(_zeta);

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => _s > 2.0;

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => _s > 3.0;

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => _s > 4.0;

	/// <summary>Whether the excess kurtosis is finite.</summary>
	public bool HasFiniteExcessKurtosis => _s > 5.0;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_variance));

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => TReal.CreateSaturating(_skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => TReal.CreateSaturating(_excessKurtosis);

	#endregion

	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public TReal ProbabilityMass(TInteger x) 
		=> TReal.CreateSaturating(Math.Exp(LogMassCore(x)));

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public TReal LogProbabilityMass(TInteger x)
		=> TReal.CreateSaturating(LogMassCore(x));

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public TReal CumulativeDistribution(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return TReal.CreateChecked(CumulativeCore(BigInteger.CreateChecked(x)));
	}

	private double LogMassCore(TInteger x)
	{
		if (x < TInteger.One)
			return double.NegativeInfinity;

		var integer = BigInteger.CreateChecked(x);

		return -_s * BigInteger.Log(integer) - _logZeta;
	}

	private double CumulativeCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return 0.0;

		if (x <= 64)
		{
			var count = (int)x;
			var sum = 0.0;

			for (var k = 1; k <= count; k++)
				sum += Math.Exp(-_s * Math.Log(k) - _logZeta);
			
			return Math.Clamp(sum, 0.0, 1.0);
		}

		return Math.Clamp(-double.ExpM1(LogSurvivalCore(x)), 0.0, 1.0);
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public TInteger Quantile(TReal p)
	{
		if (p == TReal.Zero)
			return TInteger.One;

		if (p == TReal.One)
		{
			throw new OverflowException("The quantile at probability 1 is infinite.");
		}

		var probability = double.CreateChecked(p);
		var upperTail = probability > 0.5;
		var target = upperTail
			? double.LogP1(-probability)
			: probability;

		bool IsBelowQuantile(BigInteger k)
		{
			return upperTail
				? LogSurvivalCore(k) > target
				: CumulativeCore(k) < target;
		}

		return DiscreteProbability.Quantile<TInteger>(k => !IsBelowQuantile(k), new BigInteger(double.MaxValue));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.One;

		return TReal.CreateChecked(SurvivalCore(BigInteger.CreateChecked(x)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		return TReal.CreateSaturating(LogSurvivalCore(BigInteger.CreateChecked(x)));
	}

	#endregion

	#region Moments

	private double CalculateMean()
		=> RawMomentCore(1);

	private double CalculateSkewness()
	{
		if (_s <= 3.0)
			return double.NaN;

		if (_s <= 4.0)
			return double.PositiveInfinity;

		if (!(_variance > 0.0))
			return double.NaN;

		var second = RawMomentCore(2);
		var third = RawMomentCore(3);

		var centralMoment =
			third
			- 3.0 * _mean * second
			+ 2.0 * _mean * _mean * _mean;

		return centralMoment /
			(_variance * Math.Sqrt(_variance));
	}

	private double CalculateExcessKurtosis()
	{
		if (_s <= 3.0)
			return double.NaN;

		if (_s <= 5.0)
			return double.PositiveInfinity;

		if (!(_variance > 0.0))
			return double.NaN;

		var second = RawMomentCore(2);
		var third = RawMomentCore(3);
		var fourth = RawMomentCore(4);

		var meanSquared = _mean * _mean;

		var centralMoment =
			fourth
			- 4.0 * _mean * third
			+ 6.0 * meanSquared * second
			- 3.0 * meanSquared * meanSquared;

		return centralMoment / (_variance * _variance) - 3.0;
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);
		return TReal.CreateSaturating(RawMomentCore(order));
	}

	private double RawMomentCore(int order)
	{
		if (order == 0)
			return 1.0;

		if (_s <= order + 1.0)
			return double.PositiveInfinity;

		return HurwitzZetaFunction.Calculate(_s - order, 1.0) / _zeta;
	}

	#endregion

	#region Numerical Helpers

	private double SurvivalCore(BigInteger x) 
		=> Math.Exp(LogSurvivalCore(x));

	private double LogSurvivalCore(BigInteger x)
	{
		if (x < BigInteger.One)
			return 0.0;

		var q = double.CreateSaturating(x + BigInteger.One);
		var logTail = HurwitzZetaFunction.LogCalculate(_s, q);

		return Math.Min(0.0, logTail - _logZeta);
	}

	private double CalculateVariance()
	{
		if (_s <= 2.0)
			return double.NaN;

		if (_s <= 3.0)
			return double.PositiveInfinity;

		var second = RawMomentCore(2);

		return Math.Max(0.0, Math.FusedMultiplyAdd(-_mean, _mean, second));
	}

	#endregion
}
