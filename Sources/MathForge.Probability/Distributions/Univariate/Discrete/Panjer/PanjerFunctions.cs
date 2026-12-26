using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Panjer;

/// <summary>Evaluates probability functions for a counting law selected by the Panjer recurrence coefficients.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
internal sealed class PanjerFunctions<TInteger, TReal>
	where TInteger : struct, IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal Four = Numbers<TReal>.Four;
	private readonly TReal _sum;
	private readonly TReal _complement;

	/// <summary>Initializes the panjer functions.</summary>
	public PanjerFunctions(TReal a, TReal b, TReal sum)
	{
		A = a;
		B = b;
		_sum = sum;
		_complement = TReal.One - a;
	}

	private TReal A { get; }

	private TReal B { get; }

	/// <summary>The probability mass at zero.</summary>
	public TReal ProbabilityZero =>
		TReal.Exp(LogProbabilityZero);

	/// <summary>The natural logarithm of the mass at zero.</summary>
	public TReal LogProbabilityZero
	{
		get
		{
			if (IsDegenerate)
				return TReal.Zero;

			if (NumericUtils.AreEqual(A, TReal.Zero))
				return -B;

			return _sum * (TReal.LogP1(-A) / A);
		}
	}

	private bool IsDegenerate => NumericUtils.AreEqual(_sum, TReal.Zero);

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => _sum / _complement;

	/// <summary>The second central moment.</summary>
	public TReal Variance => StandardDeviation * StandardDeviation;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.Sqrt(_sum) / _complement;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => IsDegenerate ? TReal.NaN : (TReal.One + A) / TReal.Sqrt(_sum);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis
	{
		get
		{
			if (IsDegenerate)
				return TReal.NaN;

			var numerator = TReal.FusedMultiplyAdd(A, A + Four, TReal.One);

			return numerator / _sum;
		}
	}

	#endregion

	/// <summary>Returns the ratio of a mass to its predecessor.</summary>
	[Pure]
	public TReal RecurrenceFactor(TInteger k, TInteger? maximumSupport)
	{
		MathGuard.ThrowIfLessThanOrEqual(k, TInteger.Zero);

		if (maximumSupport is { } maximum && k > maximum)
			return TReal.Zero;

		return A + B / TReal.CreateChecked(k);
	}

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		return order switch
		{
			1 => Mean,
			2 => Variance,
			3 => Variance * ((TReal.One + A) / _complement),
			4 => Variance * ((TReal.One + Four * A + A * A) / _complement / _complement),
			_ => throw new ArgumentOutOfRangeException(nameof(order), "Only cumulants of orders 1 through 4 are supported.")
		};
	}
}
