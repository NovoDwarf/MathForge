using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Summation;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates a raw moment from cumulants.</summary>
	[Pure]
	public static T RawMomentFromCumulants<T>(Func<int, T> cumulant, int order) where T : IFloatingPointIeee754<T>
		=> MomentFromCumulants(cumulant, order, false);

	/// <summary>Calculates a raw moment from central moments and the mean.</summary>
	[Pure]
	public static T RawMomentFromCentralMoments<T>(Func<int, T> centralMoment, T mean, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(centralMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		return AffineRawMoment(
			k => k switch
			{
				0 => T.One,
				1 => T.Zero,
				_ => centralMoment(k)
			}, T.One, mean, order);
	}

	/// <summary>Calculates a raw moment after an affine transformation.</summary>
	[Pure]
	public static T AffineRawMoment<T>(Func<int, T> rawMoment, T scale, T offset, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(rawMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (T.IsZero(scale))
			return IntegerPower.Calculate(offset, order);

		if (T.IsZero(offset))
			return ScaleCentralMoment(rawMoment(order), scale, order);

		var sum = new CompensatedSum<T>();
		var coefficient = T.One;

		for (long k = 0; k <= order; k++)
		{
			var moment = k == 0
				? T.One
				: rawMoment((int)k);

			if (!T.IsZero(moment))
			{
				var term = coefficient * moment * IntegerPower.Calculate(scale, (int)k) * IntegerPower.Calculate(offset, order - (int)k);
				sum.Add(term);
			}

			if (k < order)
				coefficient *= T.CreateChecked(order - k) / T.CreateChecked(k + 1);
		}

		return sum.Value;
	}
}