using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates variance from the first two raw moments.</summary>
	[Pure]
	public static T VarianceFromRawMoments<T>(T m1, T m2) where T : IFloatingPointIeee754<T>
		=> T.FusedMultiplyAdd(-m1, m1, m2);

	/// <summary>Calculates the third central moment from raw moments.</summary>
	[Pure]
	public static T ThirdCentralMoment<T>(T m1, T m2, T m3) where T : IFloatingPointIeee754<T>
	{
		var square = m1 * m1;
		return T.FusedMultiplyAdd(m1, Numbers<T>.Two * square - Numbers<T>.Three * m2, m3);
	}

	/// <summary>Calculates the fourth central moment from raw moments.</summary>
	[Pure]
	public static T FourthCentralMoment<T>(T m1, T m2, T m3, T m4) where T : IFloatingPointIeee754<T>
	{
		var square = m1 * m1;
		return m4 - Numbers<T>.Four * m1 * m3 + square * (Numbers<T>.Six * m2 - Numbers<T>.Three * square);
	}

	/// <summary>Calculates a central moment from raw moments.</summary>
	[Pure]
	public static T CentralMomentFromRawMoments<T>(Func<int, T> rawMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(rawMoment);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1)
			return T.Zero;

		var mean = rawMoment(1);

		return order switch
		{
			2 => VarianceFromRawMoments(mean, rawMoment(2)),
			3 => ThirdCentralMoment(mean, rawMoment(2), rawMoment(3)),
			4 => FourthCentralMoment(mean, rawMoment(2), rawMoment(3), rawMoment(4)),
			_ => AffineRawMoment(rawMoment, T.One, -mean, order)
		};
	}

	/// <summary>Calculates a central moment from cumulants.</summary>
	[Pure]
	public static T CentralMomentFromCumulants<T>(Func<int, T> cumulant, int order) where T : IFloatingPointIeee754<T>
		=> MomentFromCumulants(cumulant, order, true);

	/// <summary>Calculates a central moment from factorial moments.</summary>
	[Pure]
	public static T CentralMomentFromFactorialMoments<T>(Func<int, T> factorialMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(factorialMoment);
		return CentralMomentFromRawMoments<T>(k => RawMomentFromFactorialMoments(factorialMoment, k), order);
	}
}