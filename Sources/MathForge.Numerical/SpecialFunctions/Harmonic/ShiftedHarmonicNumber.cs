using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.SpecialFunctions.Harmonic;

/// <summary>Sums shifted inverse powers from index one through n.</summary>
public static class ShiftedHarmonicNumber<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the sum through index n.</summary>
	[Pure]
	public static T Calculate(int n, T s, T q) 
		=> T.Exp(LogCalculate(n, s, q));

	/// <summary>Returns the natural logarithm of the sum through index n.</summary>
	[Pure]
	public static T LogCalculate(int n, T s, T q)
	{
		MathArgumentException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNotFinite(q);

		MathArgumentException.ThrowIfNegativeOrZero(q);

		if (n == 0)
			return T.NegativeInfinity;

		if (s == T.Zero)
			return T.Log(T.CreateChecked(n));

		var shift = T.One + q;

		var anchor = s >= T.Zero
			? shift
			: shift + (T.CreateChecked(n) - T.One);

		var sum = new CompensatedSum<T>();

		for (var i = 0; i < n; i++)
		{
			var relative = s >= T.Zero
				? T.CreateChecked(i) / anchor
				: (T.CreateChecked(i) - (T.CreateChecked(n) - T.One)) / anchor;

			var logRatio = relative > -T.One
				? T.LogP1(relative)
				: T.Log(shift + T.CreateChecked(i)) - T.Log(T.CreateChecked(anchor));

			sum.Add(T.Exp(-s * logRatio));
		}

		return T.Log(sum.Value) - s * T.Log(T.CreateChecked(anchor));
	}
}
