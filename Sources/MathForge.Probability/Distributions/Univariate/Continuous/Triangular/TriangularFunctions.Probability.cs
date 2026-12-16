using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Triangular;

public sealed partial class TriangularFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x) 
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < Minimum || x > Maximum)
			return T.NegativeInfinity;

		if (x == Mode)
			return _logPeakDensity;

		if (x == Minimum || x == Maximum)
			return T.NegativeInfinity;

		if (x < Mode)
			return _logPeakDensity + LogDistance(x, Minimum) - _logLeftWidth;

		return _logPeakDensity + LogDistance(Maximum, x) - _logRightWidth;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.Zero;

		if (x >= Maximum)
			return T.One;

		if (x == Mode)
			return ModeProbability;

		return x < Mode ? T.Exp(LogLeftProbability(x)) : -T.ExpM1(LogRightProbability(x));
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.NegativeInfinity;

		if (x >= Maximum)
			return T.Zero;

		return x <= Mode ? LogLeftProbability(x) : LogMath.LogOneMinusExp(LogRightProbability(x));
	}

	private T LogLeftProbability(T x) 
		=> T.Min(T.Zero, Numbers<T>.Two * LogDistance(x, Minimum) - _logWidth - _logLeftWidth);

	private T LogRightProbability(T x) 
		=> T.Min(T.Zero, Numbers<T>.Two * LogDistance(Maximum, x) - _logWidth - _logRightWidth);

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotInRange(p, ProbabilityInterval);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (p == ModeProbability)
			return Mode;

		if (p < ModeProbability)
		{
			var fraction = T.Sqrt(p) * T.Sqrt(ModeProbability);
			return T.Lerp(Minimum, Maximum, fraction);
		}

		var complement = T.Sqrt(T.One - p) * T.Sqrt(ComplementaryModeProbability);
		return T.Lerp(Maximum, Minimum, complement);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.One;

		if (x >= Maximum)
			return T.Zero;

		if (x == Mode)
			return ComplementaryModeProbability;

		return x > Mode
			? T.Exp(LogRightProbability(x))
			: -T.ExpM1(LogLeftProbability(x));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.Zero;

		if (x >= Maximum)
			return T.NegativeInfinity;

		return x >= Mode
			? LogRightProbability(x)
			: LogMath.LogOneMinusExp(LogLeftProbability(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || x > Maximum)
			return T.NaN;

		if (x < Minimum)
			return T.NegativeInfinity;

		if (x == Maximum)
			return T.PositiveInfinity;

		if (x >= Mode)
			return LogTwo - LogDistance(Maximum, x);

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
