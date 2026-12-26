using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;

namespace MathForge.Characteristics.Moments;

public static partial class MomentMath
{
	/// <summary>Calculates a cumulant from raw moments.</summary>
	[Pure]
	public static T CumulantFromRawMoments<T>(Func<int, T> moment, int order) where T : IFloatingPointIeee754<T>
		=> CumulantFromMoments(moment, order, false);

	/// <summary>Calculates a cumulant of a centered random variable.</summary>
	[Pure]
	public static T CumulantFromCentralMoments<T>(Func<int, T> moment, int order) where T : IFloatingPointIeee754<T>
		=> CumulantFromMoments(moment, order, true);

	/// <summary>Calculates a cumulant from factorial moments.</summary>
	[Pure]
	public static T CumulantFromFactorialMoments<T>(Func<int, T> factorialMoment, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(factorialMoment);
		return CumulantFromRawMoments<T>(k => RawMomentFromFactorialMoments(factorialMoment, k), order);
	}

	/// <summary>Calculates a standardized cumulant from cumulants.</summary>
	[Pure]
	public static T StandardizedCumulantFromCumulants<T>(Func<int, T> cumulant, int order) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(cumulant);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		var variance = cumulant(2);

		if (!(NumericUtils.GreaterThan(variance, T.Zero)))
			return T.NaN;

		return order switch
		{
			1 => T.Zero,
			2 => T.One,
			_ => LogMath.Scale(cumulant(order), -Fractions<T>.Half * T.CreateChecked(order) * T.Log(variance))
		};
	}

	private static T CumulantFromMoments<T>(Func<int, T> moment, int order, bool centered) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(moment);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		var length = checked(order + 1);

		var moments = new T[length];
		var cumulants = new T[length];

		moments[0] = T.One;

		for (var n = 1; n <= order; n++)
		{
			moments[n] = centered && n == 1
				? T.Zero
				: moment(n);

			var sum = new CompensatedSum<T>();

			sum.Add(moments[n]);

			var coefficient = T.One;

			for (var k = 1; k < n; k++)
			{
				var left = cumulants[k];
				var right = moments[n - k];

				if (!T.IsZero(left) && !T.IsZero(right))
					sum.Add(-coefficient * left * right);

				coefficient *= T.CreateChecked(n - k) / T.CreateChecked(k);
			}

			cumulants[n] = sum.Value;
		}

		return cumulants[order];
	}

	private static T MomentFromCumulants<T>(Func<int, T> cumulant, int order, bool centered) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(cumulant);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		var length = checked(order + 1);

		var cumulants = new T[length];
		var moments = new T[length];

		moments[0] = T.One;

		for (var n = 1; n <= order; n++)
		{
			cumulants[n] = centered && n == 1
				? T.Zero
				: cumulant(n);

			var sum = new CompensatedSum<T>();
			var coefficient = T.One;

			for (var k = 1; k <= n; k++)
			{
				var left = cumulants[k];
				var right = moments[n - k];

				if (!T.IsZero(left) && !T.IsZero(right))
					sum.Add(coefficient * left * right);

				if (k < n)
					coefficient *= T.CreateChecked(n - k) / T.CreateChecked(k);
			}

			moments[n] = sum.Value;
		}

		return moments[order];
	}
}