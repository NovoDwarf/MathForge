using System.Numerics;
using MathForge.Numerical.Summation;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates a raw moment from falling factorial moments.</summary>
	[Pure]
	public static T RawMomentFromFactorialMoments<T>(Func<int, T> factorialMoment, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(factorialMoment);
		return TransformFactorialMoments(factorialMoment, order, false);
	}

	/// <summary>Calculates a falling factorial moment from raw moments.</summary>
	[Pure]
	public static T FactorialMomentFromRawMoments<T>(Func<int, T> rawMoment, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(rawMoment);
		return TransformFactorialMoments(rawMoment, order, true);
	}

	/// <summary>Calculates a falling factorial moment from cumulants.</summary>
	[Pure]
	public static T FactorialMomentFromCumulants<T>(Func<int, T> cumulant, int order) where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(cumulant);
		return FactorialMomentFromRawMoments<T>(k => RawMomentFromCumulants(cumulant, k), order);
	}

	private static T TransformFactorialMoments<T>(Func<int, T> moment, int order, bool inverse) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return T.One;
			case 1: return moment(1);
		}

		var coefficients = new T[checked(order + 1)];

		Array.Fill(coefficients, T.Zero);

		coefficients[0] = T.One;

		for (var n = 1; n <= order; n++)
		{
			for (var k = n; k > 0; k--)
			{
				var multiplier = inverse ? -T.CreateChecked(n - 1) : T.CreateChecked(k);
				coefficients[k] = T.FusedMultiplyAdd(multiplier, coefficients[k], coefficients[k - 1]);
			}

			coefficients[0] = T.Zero;
		}

		var sum = new CompensatedSum<T>();

		for (var k = 1; k <= order; k++)
		{
			var value = moment(k);

			if (!T.IsZero(value) && !T.IsZero(coefficients[k]))
				sum.Add(coefficients[k] * value);
		}

		return sum.Value;
	}
}