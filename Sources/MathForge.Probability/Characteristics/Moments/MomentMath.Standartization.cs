using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates the standardized value (z-score).</summary>
	[Pure]
	public static T Standardize<T>(T value, T mean, T deviation) where T : IFloatingPoint<T>
		=> (value - mean) / deviation;

	/// <summary>Reconstructs a value from its standardized representation.</summary>
	[Pure]
	public static T Destandardize<T>(T value, T mean, T deviation) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(value, deviation, mean);

	/// <summary>Calculates a standardized moment from a central moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(T centralMoment, T deviation, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		return !(NumericUtils.GreaterThan(deviation, T.Zero)) ? T.NaN : LogMath.Scale(centralMoment, -T.CreateChecked(order) * T.Log(deviation));
	}

	/// <summary>Calculates a central moment from a standardized moment.</summary>
	[Pure]
	public static T CentralMoment<T>(T standardizedMoment, T deviation, int order) where T : IFloatingPointIeee754<T>
		=> ScaleCentralMoment(standardizedMoment, deviation, order);

	/// <summary>Calculates a standardized cumulant.</summary>
	[Pure]
	public static T StandardizedCumulant<T>(T cumulant, T deviation, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
		return StandardizedMoment(cumulant, deviation, order);
	}

	/// <summary>Calculates a standardized moment from cumulants.</summary>
	[Pure]
	public static T StandardizedMomentFromCumulants<T>(Func<int, T> cumulant, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(cumulant);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		var variance = cumulant(2);

		if (!(NumericUtils.GreaterThan(variance, T.Zero)))
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
			default:
			{
				var logDeviation = Fractions<T>.Half * T.Log(variance);

				return CentralMomentFromCumulants<T>(
					k => k switch
					{
						1 => T.Zero,
						2 => T.One,
						_ => LogMath.Scale(cumulant(k), -T.CreateChecked(k) * logDeviation)
					}, order);
			}
		}
	}
}