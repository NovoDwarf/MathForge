using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Pareto;

/// <summary>Evaluates probability functions for the Pareto distribution with a positive lower bound.</summary>
public sealed partial class ParetoFunctions<T> where T : IFloatingPointIeee754<T>
{
	private static readonly Interval<T> ProbabilityInterval = Interval.Closed(T.Zero, T.One);
	
	private static readonly T LogTwo = Logs<T>.NaturalTwo;
	
	private readonly T _logShape;
	private readonly T _logScale;
	private readonly T _logStandardDeviation;

	/// <summary>Initializes the pareto functions.</summary>
	public ParetoFunctions(T shape, T scale)
	{
		MathGuard.ThrowIfNotFinite(shape);
		MathGuard.ThrowIfNegativeOrZero(shape);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Shape = shape;
		Scale = scale;

		_logShape = T.Log(shape);
		_logScale = T.Log(scale);

		_logStandardDeviation = CalculateLogStandardDeviation();

		StandardDeviation = T.Exp(_logStandardDeviation);
		Moments = CalculateMoments();
	}

	/// <summary>The shape parameter.</summary>
	public T Shape { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => NumericUtils.GreaterThan(Shape, T.One);

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => NumericUtils.GreaterThan(Shape, Numbers<T>.Two);

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => NumericUtils.GreaterThan(Shape, Numbers<T>.Three);

	/// <summary>Whether the kurtosis is finite.</summary>
	public bool HasFiniteKurtosis => NumericUtils.GreaterThan(Shape, Numbers<T>.Four);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <summary>The 0.5 quantile.</summary>
	public T Median => ScaleByExponent(LogTwo / Shape);

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.One + _logScale - _logShape + T.One / Shape;

	#endregion

	#region Numerical Helpers

	private T LogScaleRatio(T x)
	{
		var relative = (x - Scale) / Scale;

		if (T.IsFinite(relative))
			return T.LogP1(relative);

		return T.Log(x) - _logScale;
	}

	private T ScaleByExponent(T exponent)
	{
		var factor = T.Exp(exponent);

		if (T.IsFinite(factor))
			return Scale * factor;

		return T.Exp(_logScale + exponent);
	}

	#endregion
}
