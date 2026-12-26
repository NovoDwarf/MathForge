using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public sealed partial class BernoulliFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public T ProbabilityMass(int x)
	{
		return x switch
		{
			0 => Q,
			1 => P,
			_ => T.Zero
		};
	}

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public T LogProbabilityMass(int x)
	{
		return x switch
		{
			0 => _logQ,
			1 => _logP,
			_ => T.NegativeInfinity
		};
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(int x)
	{
		if (x < 0)
			return T.Zero;

		return x == 0 ? Q : T.One;
	}

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(int x)
	{
		if (x < 0)
			return T.NegativeInfinity;

		return x == 0 ? _logQ : T.Zero;
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public int Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, Interval.Normalized<T>());

		if (IsDegenerate || NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		return NumericUtils.LessThanOrEqual(p, Q) ? 0 : 1;
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(int x)
	{
		if (x < 0)
			return T.One;

		return x == 0 ? P : T.Zero;
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(int x)
	{
		if (x < 0)
			return T.Zero;

		return x == 0
			? _logP
			: T.NegativeInfinity;
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(int x)
	{
		if (x < Minimum)
			return T.Zero;

		if (x > Maximum)
			return T.NaN;

		return x == 0 ? Q : T.One;
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(int x)
	{
		if (x < Minimum)
			return T.NegativeInfinity;

		if (x > Maximum)
			return T.NaN;

		return x == 0 ? _logQ : T.Zero;
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(int x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
