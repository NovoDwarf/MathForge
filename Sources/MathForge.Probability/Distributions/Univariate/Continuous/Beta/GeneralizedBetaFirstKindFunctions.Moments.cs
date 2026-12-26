using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

public sealed partial class GeneralizedBetaFirstKindFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> T.Exp(LogRawMoment(order));

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		return MomentMath.ScaleLogMoment(LogStandardRawMoment(order), _logScale, order);
	}

	[Pure]
	private T LogStandardRawMoment(int order)
	{
		if (order == 0)
			return T.Zero;

		if (IsUniform)
			return -T.Log(T.CreateChecked(order) + T.One);

		if (IsScaledBeta)
			return _functions.LogRawMoment(order);

		return GeneralizedBetaFunctions.LogRawMomentCore(
			Alpha, Beta, P, order);
	}

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
			case 2: return Moments.Variance;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		if (IsUniform)
		{
			var n = T.CreateChecked(order);
			return T.Exp(n * (_logScale - Logs<T>.NaturalTwo) - T.Log(n + T.One));
		}

		if (IsScaledBeta)
			return LogMath.Scale(_functions.CentralMoment(order), T.CreateChecked(order) * _logScale);

		return order switch
		{
			3 => LogMath.Scale(Moments.Skewness, Numbers<T>.Three * _logStandardDeviation),
			4 => LogMath.Scale(Moments.Kurtosis, Numbers<T>.Four * _logStandardDeviation),
			_ => CalculateLogStandardCentralMoment(order).Scale(T.CreateChecked(order) * _logScale).ToValue()
		};
	}

	[Pure]
	private SignedLog<T> CalculateLogStandardCentralMoment(int order)
		=> MomentMath.LogCentralMomentFromLogRawMoments(LogStandardRawMoment, order);

	#endregion

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return T.Zero;
		}

		if (!(NumericUtils.GreaterThan(_standardMoments.Variance, T.Zero)))
			return T.NaN;

		switch (order)
		{
			case 2: return T.One;
			case 3: return Moments.Skewness;
			case 4: return Moments.Kurtosis;
		}

		if (IsSymmetric && (order & 1) != 0)
			return T.Zero;

		if (IsUniform)
		{
			var n = T.CreateChecked(order);
			return T.Exp(Fractions<T>.Half * n * Logs<T>.NaturalThree - T.Log(n + T.One));
		}

		if (IsScaledBeta)
			return _functions.StandardizedMoment(order);

		var logStandardDeviation = Fractions<T>.Half * T.Log(_standardMoments.Variance);

		return CalculateLogStandardCentralMoment(order).Scale(-T.CreateChecked(order) * logStandardDeviation).ToValue();
	}
}
